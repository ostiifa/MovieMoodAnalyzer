using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MovieMoodAnalyzer.Services;

/// <summary>
/// Реализация IVideoSource: читает видеофайлы из указанной папки.
/// </summary>
public class LocalFolderVideoSource : IVideoSource
{
    private readonly string _folderPath;

    // Расширения, которые считаем видео
    private static readonly string[] VideoExtensions = { ".mp4", ".avi", ".mkv", ".mov", ".wmv" };

    public LocalFolderVideoSource(string folderPath)
    {
        _folderPath = folderPath;
    }

    public List<string> GetVideoFiles()
    {
        if (!Directory.Exists(_folderPath))
            return new List<string>();

        return Directory.GetFiles(_folderPath)
            .Where(f => VideoExtensions.Contains(Path.GetExtension(f).ToLower()))
            .OrderBy(f => f)
            .ToList();
    }
}