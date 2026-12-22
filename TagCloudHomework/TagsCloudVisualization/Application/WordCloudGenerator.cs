using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Создаёт облако слов из исходного текста и сохраняет его с заданными настройками.
/// </summary>
public sealed class WordCloudGenerator(
    WordsReaderResolver readerResolver,
    IWordProcessor processor,
    ICloudLayouter layouter,
    ICloudLayoutRenderer renderer)
{
    /// <summary>
    /// Читает слова из файла, подсчитывает их частоты и сохраняет изображение облака.
    /// </summary>
    /// <returns>Путь к сохранённому изображению.</returns>
    public string Generate(string inputPath, string outputPath, WordCloudSettings settings)
    {
        var reader = readerResolver.Resolve(inputPath);
        var frequencies = processor.Process(reader.ReadWords(inputPath));
        var words = layouter.Arrange(frequencies, settings);
        renderer.RenderAndSave(words, outputPath, settings);
        return outputPath;
    }
}
