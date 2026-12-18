using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Создаёт облако слов из исходного текста и сохраняет его с заданными настройками.
/// </summary>
public sealed class WordCloudGenerator(
    IWordSource source,
    WordProcessor processor,
    ICloudLayouter layouter,
    ICloudLayoutRenderer renderer)
{
    /// <summary>
    /// Читает текст, подсчитывает частоты слов и сохраняет готовую раскладку.
    /// </summary>
    public void Generate(string inputPath, string outputPath, WordCloudSettings settings)
    {
        var frequencies = processor.Process(source.ReadWords(inputPath));
        var words = layouter.Arrange(frequencies);
        renderer.RenderAndSave(words, outputPath, settings);
    }
}
