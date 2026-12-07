using System.Collections.Generic;
using System.IO;
using System.Text;
using MovieMoodAnalyzer.Models;

namespace MovieMoodAnalyzer.Services;

public static class CsvExporter
{
    /// <summary>
    /// Экспорт итоговой таблицы по нескольким фильмам.
    /// </summary>
    public static void ExportReports(string path, List<MovieReport> reports)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Фильм;Ср.RMS;Медиана RMS;Ср.яркость;СКО яркости;Тёмные;Яркие;Настроение");

        foreach (var r in reports)
        {
            sb.AppendLine(
                $"{r.FileName};{r.AverageRmsContrast:F2};{r.MedianRmsContrast:F2};" +
                $"{r.AverageBrightness:F1};{r.BrightnessStdDev:F1};" +
                $"{r.DarkSceneRatio:P0};{r.BrightSceneRatio:P0};{r.MoodLabel}");
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Экспорт замеров одного фильма (подробно по времени).
    /// </summary>
    public static void ExportMetrics(string path, MovieReport report)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Время_сек;RMS_контраст;Гист_контраст;Яркость");

        foreach (var m in report.Metrics)
        {
            sb.AppendLine($"{m.TimeSeconds:F1};{m.RmsContrast:F2};" +
                          $"{m.HistogramContrast:F2};{m.AverageBrightness:F1}");
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }
}