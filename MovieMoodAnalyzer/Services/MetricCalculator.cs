using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace MovieMoodAnalyzer.Services;

/// <summary>
/// Считает три метрики по одному кадру.
/// Кадр уже уменьшен и переведён в оттенки серого.
/// </summary>
public static class MetricCalculator
{
    /// <summary>
    /// RMS-контраст = корень из среднего квадрата отклонения пикселей от среднего.
    /// Чем больше разброс яркостей — тем выше контраст.
    /// </summary>
    public static double CalculateRmsContrast(Image<Gray, byte> gray)
    {
        // Средняя яркость
        MCvScalar meanScalar = CvInvoke.Mean(gray);
        double mean = meanScalar.V0;

        // Среднее квадрата яркости
        double sumSq = 0;
        int total = gray.Rows * gray.Cols;

        // Проходим по всем пикселям (кадр маленький, 320px — быстро)
        for (int y = 0; y < gray.Rows; y++)
        {
            for (int x = 0; x < gray.Cols; x++)
            {
                double v = gray.Data[y, x, 0];
                sumSq += v * v;
            }
        }

        double meanSq = sumSq / total;
        double variance = meanSq - mean * mean;
        if (variance < 0) variance = 0; // защита от погрешности

        return System.Math.Sqrt(variance);
    }

    /// <summary>
    /// Контраст по гистограмме = стандартное отклонение яркости.
    /// Считается через CvInvoke.MeanStdDev — быстрее, чем вручную.
    /// </summary>
    public static double CalculateHistogramContrast(Image<Gray, byte> gray)
    {
        MCvScalar mean = new MCvScalar();
        MCvScalar stdDev = new MCvScalar();
        CvInvoke.MeanStdDev(gray, ref mean, ref stdDev);
        return stdDev.V0;
    }

    /// <summary>
    /// Средняя яркость 0..255.
    /// </summary>
    public static double CalculateAverageBrightness(Image<Gray, byte> gray)
    {
        MCvScalar mean = CvInvoke.Mean(gray);
        return mean.V0;
    }
}