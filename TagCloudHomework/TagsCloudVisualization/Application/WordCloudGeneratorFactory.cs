using System.Drawing;
using System.Runtime.Versioning;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Собирает генератор для чтения слов из TXT и сохранения облака в PNG.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public static class WordCloudGeneratorFactory
{
    /// <summary>
    /// Создаёт генератор с нормализацией слов и фильтрацией по указанному файлу стоп-слов.
    /// </summary>
    public static WordCloudGenerator Create(string stopWordsPath)
    {
        var source = new TextFileWordSource();
        var filter = new StopWordFilter(source.ReadWords(stopWordsPath));
        var processor = new WordProcessor([new WordNormalizer(), filter]);
        return new WordCloudGenerator(source, processor, ArrangeWords, new PngCloudLayoutRenderer());
    }

    /// <summary>
    /// Создаёт отдельный раскладчик для каждого облака и размещает слова выбранным шрифтом.
    /// </summary>
    private static IReadOnlyList<PlacedWord> ArrangeWords(
        IReadOnlyDictionary<string, int> frequencies,
        WordCloudSettings settings)
    {
        var calculator = new FontSizeCalculator(settings.MinFontSize, settings.MaxFontSize);
        using var measurer = new WordMeasurer(settings.FontFamily);
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), calculator, measurer);

        return layouter.Arrange(frequencies);
    }
}
