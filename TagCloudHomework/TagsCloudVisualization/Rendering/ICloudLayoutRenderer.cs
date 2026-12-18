using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Сохраняет изображение готовой раскладки слов.
/// </summary>
public interface ICloudLayoutRenderer
{
    /// <summary>
    /// Сохраняет изображение раскладки по заданному пути с указанными настройками.
    /// </summary>
    void Save(IReadOnlyList<PlacedWord> words, string outputPath, WordCloudSettings settings);
}
