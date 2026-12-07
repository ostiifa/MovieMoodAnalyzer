using System.Collections.Generic;

namespace MovieMoodAnalyzer.Services;

/// <summary>
/// Источник видео. Сейчас — локальная папка.
/// Потом можно сделать NetworkVideoSource или UsbVideoSource — интерфейс не изменится.
/// </summary>
public interface IVideoSource
{
    // Вернуть список полных путей к видеофайлам
    List<string> GetVideoFiles();
}