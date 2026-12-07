using System;
using System.Collections.Generic;
using System.Threading;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using MovieMoodAnalyzer.Models;

namespace MovieMoodAnalyzer.Services;

public class VideoSampler
{
    private const int TargetWidth = 320;

    public List<FrameMetric> Analyze(
        string videoPath,
        double intervalSeconds,
        double skipLastMinutes,
        IProgress<double> progress,
        CancellationToken token)
    {
        var results = new List<FrameMetric>();

        using var capture = new VideoCapture(videoPath);
        if (!capture.IsOpened)
            throw new Exception($"Не удалось открыть видео: {videoPath}");

        double fps = capture.Get(CapProp.Fps);
        double totalFrames = capture.Get(CapProp.FrameCount);
        if (fps <= 0) fps = 25;

        double totalSeconds = totalFrames / fps;
        double skipSeconds = skipLastMinutes * 60;
        double endSeconds = totalSeconds - skipSeconds;

        if (endSeconds < totalSeconds * 0.5)
            endSeconds = totalSeconds * 0.9;

        double endFrame = endSeconds * fps;

        int frameStep = (int)Math.Round(fps * intervalSeconds);
        if (frameStep < 1) frameStep = 1;

        int currentFrame = 0;
        Mat gray = new Mat();
        bool isEndOfVideo = false;

        while (!isEndOfVideo)
        {
            token.ThrowIfCancellationRequested();

            for (int i = 0; i < frameStep; i++)
            {
                if (currentFrame >= endFrame)
                {
                    isEndOfVideo = true;
                    break;
                }

                if (!capture.Grab())
                {
                    isEndOfVideo = true;
                    break;
                }
                currentFrame++;
            }

            if (isEndOfVideo) break;

            if (!capture.Retrieve(gray)) break;

            double scale = (double)TargetWidth / gray.Width;
            int newHeight = (int)(gray.Height * scale);

            using var resized = new Mat();
            CvInvoke.Resize(gray, resized, new System.Drawing.Size(TargetWidth, newHeight));

            using var grayFrame = new Image<Gray, byte>(resized);

            var metric = new FrameMetric
            {
                TimeSeconds = currentFrame / fps,
                RmsContrast = MetricCalculator.CalculateRmsContrast(grayFrame),
                HistogramContrast = MetricCalculator.CalculateHistogramContrast(grayFrame),
                AverageBrightness = MetricCalculator.CalculateAverageBrightness(grayFrame)
            };

            results.Add(metric);

            if (endFrame > 0)
                progress?.Report(Math.Min(100, currentFrame / endFrame * 100));
        }

        gray.Dispose();
        progress?.Report(100);
        return results;
    }
}