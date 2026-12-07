using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using MovieMoodAnalyzer.Models;
using MovieMoodAnalyzer.Services;

namespace MovieMoodAnalyzer.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly VideoSampler _sampler = new();

    public ObservableCollection<string> VideoFiles { get; } = new();
    public ObservableCollection<MovieReport> Reports { get; } = new();
    public ObservableCollection<FrameMetric> CurrentMetrics { get; } = new();

    private string? _selectedFile;
    public string? SelectedFile
    {
        get => _selectedFile;
        set { _selectedFile = value; OnPropertyChanged(); }
    }

    private MovieReport? _selectedReport;
    public MovieReport? SelectedReport
    {
        get => _selectedReport;
        set
        {
            _selectedReport = value;
            OnPropertyChanged();
            CurrentMetrics.Clear();
            if (_selectedReport != null)
                foreach (var m in _selectedReport.Metrics)
                    CurrentMetrics.Add(m);
        }
    }

    private double _intervalSeconds = 2.0;
    public double IntervalSeconds
    {
        get => _intervalSeconds;
        set { _intervalSeconds = value; OnPropertyChanged(); }
    }

    private double _skipLastMinutes = 5.0;
    public double SkipLastMinutes
    {
        get => _skipLastMinutes;
        set { _skipLastMinutes = value; OnPropertyChanged(); }
    }

    private double _progress;
    public double Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(); }
    }

    private string _status = "Готов";
    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    private bool _isAnalyzing;
    public bool IsAnalyzing
    {
        get => _isAnalyzing;
        set { _isAnalyzing = value; OnPropertyChanged(); }
    }

    private CancellationTokenSource? _cts;

    public ICommand BrowseFolderCommand { get; }
    public ICommand AnalyzeAllCommand { get; }
    public ICommand AnalyzeSelectedCommand { get; }
    public ICommand CancelCommand { get; }

    public MainViewModel()
    {
        BrowseFolderCommand = new RelayCommand(_ => BrowseFolder());

        AnalyzeAllCommand = new RelayCommand(
            async _ => await AnalyzeAsync(VideoFiles.ToList()),
            _ => !IsAnalyzing && VideoFiles.Count > 0);

        AnalyzeSelectedCommand = new RelayCommand(
            async _ => await AnalyzeAsync(new List<string> { SelectedFile! }),
            _ => !IsAnalyzing && SelectedFile != null);

        CancelCommand = new RelayCommand(_ => Cancel(), _ => IsAnalyzing);
    }

    private void BrowseFolder()
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog() == true)
        {
            VideoFiles.Clear();
            var source = new LocalFolderVideoSource(dialog.FolderName);
            foreach (var f in source.GetVideoFiles())
                VideoFiles.Add(f);

            Status = $"Найдено файлов: {VideoFiles.Count}";
        }
    }

    private async Task AnalyzeAsync(List<string> filesToAnalyze)
    {
        IsAnalyzing = true;
        _cts = new CancellationTokenSource();

        var progress = new Progress<double>(p => Progress = p);

        try
        {
            foreach (var file in filesToAnalyze)
            {
                Status = $"Анализ: {Path.GetFileName(file)}";
                Progress = 0;

                var metrics = await Task.Run(() =>
                    _sampler.Analyze(file, IntervalSeconds, SkipLastMinutes, progress, _cts.Token));

                var report = MetricsAggregator.Aggregate(
                    Path.GetFileName(file), file, metrics);
                MoodEvaluator.Evaluate(report);

                var existing = Reports.FirstOrDefault(r => r.FilePath == file);
                if (existing != null) Reports.Remove(existing);

                Reports.Add(report);
            }

            Status = "Готово";
            SelectedReport = Reports.LastOrDefault();
        }
        catch (OperationCanceledException)
        {
            Status = "Отменено";
        }
        catch (Exception ex)
        {
            Status = $"Ошибка: {ex.Message}";
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsAnalyzing = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void Cancel()
    {
        _cts?.Cancel();
    }
}