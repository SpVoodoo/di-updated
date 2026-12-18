using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Создаёт облака слов из исходного текста и сохраняет их с заданными настройками.
/// </summary>
public sealed class WordCloudGenerator(
    IWordSource source,
    WordProcessor processor,
    Func<IReadOnlyDictionary<string, int>, WordCloudSettings, IReadOnlyList<PlacedWord>> arrangeWords,
    ICloudLayoutRenderer renderer)
{
    /// <summary>
    /// Создаёт одно облако из указанного файла.
    /// </summary>
    public void Generate(string inputPath, string outputPath, WordCloudSettings settings)
    {
        GenerateMany(inputPath, (outputPath, settings));
    }

    /// <summary>
    /// Один раз читает и обрабатывает текст, затем строит отдельную раскладку для каждого изображения.
    /// </summary>
    public void GenerateMany(string inputPath, params (string OutputPath, WordCloudSettings Settings)[] outputs)
    {
        var frequencies = processor.Process(source.ReadWords(inputPath));
        foreach (var (outputPath, settings) in outputs)
        {
            var words = arrangeWords(frequencies, settings);
            renderer.Save(words, outputPath, settings);
        }
    }
}
