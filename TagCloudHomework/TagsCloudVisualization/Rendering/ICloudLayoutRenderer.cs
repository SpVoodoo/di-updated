using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Рисует и сохраняет облако по готовой раскладке слов.
/// </summary>
public interface ICloudLayoutRenderer
{
    /// <summary>
    /// Рисует слова с указанными настройками и сохраняет изображение по заданному пути.
    /// </summary>
    void RenderAndSave(IReadOnlyList<PlacedWord> words, string outputPath, WordCloudSettings settings);
}
