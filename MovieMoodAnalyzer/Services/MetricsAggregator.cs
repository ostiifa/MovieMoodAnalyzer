using System;
using System.Collections.Generic;
using System.Linq;
using MovieMoodAnalyzer.Models;

namespace MovieMoodAnalyzer.Services;

/// <summary>
/// Считает итоговые показатели по списку замеров.
/// </summary>
public static class MetricsAggregator
{
    public static MovieReport Aggregate(string fileName, string filePath, List<FrameMetric> metrics)
    {
        var report = new MovieReport
        {
            FileName = fileName,
            FilePath = filePath,
            Metrics = metrics
        };

        if (metrics.Count == 0)
            return report;

        // Средние
        report.AverageRmsContrast = metrics.Average(m => m.RmsContrast);
        report.AverageHistogramContrast = metrics.Average(m => m.HistogramContrast);
        report.AverageBrightness = metrics.Average(m => m.AverageBrightness);

        // Медиана RMS (сортируем и берём середину)
        var sortedRms = metrics.Select(m => m.RmsContrast).OrderBy(v => v).ToList();
        report.MedianRmsContrast = sortedRms[sortedRms.Count / 2];

        // Стандартное отклонение яркости
        double meanBrightness = report.AverageBrightness;
        double sumSq = metrics.Sum(m => Math.Pow(m.AverageBrightness - meanBrightness, 2));
        report.BrightnessStdDev = Math.Sqrt(sumSq / metrics.Count);

        // Доли тёмных и ярких сцен
        report.DarkSceneRatio = (double)metrics.Count(m => m.AverageBrightness < 75) / metrics.Count;
        report.BrightSceneRatio = (double)metrics.Count(m => m.AverageBrightness > 140) / metrics.Count;

        return report;
    }
}