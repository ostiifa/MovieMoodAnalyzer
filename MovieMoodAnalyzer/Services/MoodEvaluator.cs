using MovieMoodAnalyzer.Models;

namespace MovieMoodAnalyzer.Services;


public static class MoodEvaluator
{
    public static void Evaluate(MovieReport report)
    {
        double contrast = report.AverageRmsContrast;
        double brightness = report.AverageBrightness;
        double brightRatio = report.BrightSceneRatio;
        double darkRatio = report.DarkSceneRatio;


        if ((brightness > 85 && brightRatio > 0.10) || brightness > 95)
        {
            report.MoodLabel = "Светлое / лёгкое";
            report.MoodImage = "/Images/happy.png";
            report.MoodReason =
                $"Средняя яркость ({brightness:F1}) и доля ярких сцен ({brightRatio:P0}) указывают на светлую палитру. " +
                "Это характерно для комедий, мультфильмов и семейного кино.";
            return;
        }

        if ((darkRatio > 0.45 && brightRatio < 0.10) || (brightness < 70 && contrast > 45))
        {
            report.MoodLabel = "Мрачное / напряжённое";
            report.MoodImage = "/Images/dark.png";
            report.MoodReason =
                $"Высокая доля тёмных сцен ({darkRatio:P0}) при низком количестве ярких ({brightRatio:P0}) и контрасте {contrast:F1}. " +
                "Тёмные сцены с резкими перепадами света создают ощущение тревоги, тайны или напряжения.";
            return;
        }

 
        if (brightness < 70 && contrast <= 45)
        {
            report.MoodLabel = "Гнетущее / депрессивное";
            report.MoodImage = "/Images/sad.png";
            report.MoodReason =
                $"Низкая яркость ({brightness:F1}) при умеренном контрасте ({contrast:F1}). " +
                "Равномерно тёмное изображение без резких вспышек создаёт давящее ощущение.";
            return;
        }

        if (contrast > 50 && brightness > 60)
        {
            report.MoodLabel = "Динамичное / энергичное";
            report.MoodImage = "/Images/energy.png";
            report.MoodReason =
                $"Высокий контраст ({contrast:F1}) при умеренной яркости ({brightness:F1}). " +
                "Резкие перепады света и насыщенная картинка — признак боевиков и активных сцен.";
            return;
        }

        report.MoodLabel = "Нейтральное";
        report.MoodImage = "/Images/neutral.png";
        report.MoodReason =
            $"Показатели в среднем диапазоне: яркость {brightness:F1}, контраст {contrast:F1}, " +
            $"тёмные сцены {darkRatio:P0}, яркие сцены {brightRatio:P0}. " +
            "Визуальный ряд не даёт выраженного эмоционального смещения.";
    }
}