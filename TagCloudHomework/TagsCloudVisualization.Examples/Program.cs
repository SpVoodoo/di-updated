using System.Drawing;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Examples;

internal static class Program
{
    /// <summary>
    /// Читает слова из текстовых файлов и сохраняет три примера облаков.
    /// </summary>
    private static int Main()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            Console.Error.WriteLine("PNG-рендерер использует System.Drawing.Common и работает на Windows.");
            return 1;
        }

        var source = new TextFileWordSource();
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["и", "в", "на"])]);
        var textDirectory = Path.Combine(AppContext.BaseDirectory, "Texts");
        var cloudFrequencies = processor.Process(source.ReadWords(Path.Combine(textDirectory, "cloud.txt")));
        var spaceFrequencies = processor.Process(source.ReadWords(Path.Combine(textDirectory, "space.txt")));

        var outputDirectory = Directory.CreateDirectory("Images").FullName;
        var renderer = new PngCloudLayoutRenderer();
        var defaults = new WordCloudSettings();

        SaveExample(renderer, Path.Combine(outputDirectory, "default.png"), cloudFrequencies, defaults);
        SaveExample(renderer, Path.Combine(outputDirectory, "colored.png"), cloudFrequencies, defaults with
        {
            FontFamily = "Georgia",
            TextColors =
            [
                Color.DarkSlateBlue, Color.Teal, Color.Crimson, Color.RoyalBlue,
                Color.Sienna, Color.DarkMagenta, Color.DarkGreen
            ],
            BackgroundColor = Color.Lavender
        });
        SaveExample(renderer, Path.Combine(outputDirectory, "compact.png"), spaceFrequencies, defaults with
        {
            ImageWidth = 440,
            ImageHeight = 320,
            MinFontSize = 26f,
            MaxFontSize = 52f
        });

        return 0;
    }

    /// <summary>
    /// Создаёт облако по частотам слов и сохраняет его с заданными настройками.
    /// </summary>
    private static void SaveExample(
        ICloudLayoutRenderer renderer,
        string outputPath,
        IReadOnlyDictionary<string, int> frequencies,
        WordCloudSettings settings)
    {
        var calculator = new FontSizeCalculator(settings.MinFontSize, settings.MaxFontSize);
        using var measurer = new WordMeasurer(settings.FontFamily);
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), calculator, measurer);

        var words = layouter.Arrange(frequencies);
        renderer.Save(words, outputPath, settings);
        Console.WriteLine($"Облако сохранено в файл {outputPath}");
    }
}
