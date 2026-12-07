using System.Collections.Generic;
namespace MovieMoodAnalyzer.Models;

public class MovieReport
{
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public List<FrameMetric> Metrics { get; set; } = new();
    public double AverageRmsContrast { get; set; }
    public double MedianRmsContrast { get; set; }
    public double AverageHistogramContrast { get; set; }
    public double AverageBrightness { get; set; }
    public double BrightnessStdDev { get; set; }  
    public double DarkSceneRatio { get; set; }   
    public double BrightSceneRatio { get; set; } 
    public string MoodLabel { get; set; } = "";
    public string MoodReason { get; set; } = ""; 
    public string MoodImage { get; set; } = "/Images/neutral.png";
}