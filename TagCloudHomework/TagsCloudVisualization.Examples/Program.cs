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
        var generator = new WordCloudGenerator(source, processor, ArrangeWords, new PngCloudLayoutRenderer());

        var textDirectory = Path.Combine(AppContext.BaseDirectory, "Texts");
        var outputDirectory = Directory.CreateDirectory("Images").FullName;
        var defaultPath = Path.Combine(outputDirectory, "default.png");
        var coloredPath = Path.Combine(outputDirectory, "colored.png");
        var compactPath = Path.Combine(outputDirectory, "compact.png");

        var defaults = new WordCloudSettings();
        var colored = defaults with
        {
            FontFamily = "Georgia",
            TextColors =
            [
                Color.DarkSlateBlue, Color.Teal, Color.Crimson, Color.RoyalBlue,
                Color.Sienna, Color.DarkMagenta, Color.DarkGreen
            ],
            BackgroundColor = Color.Lavender
        };
        var compact = defaults with
        {
            ImageWidth = 440,
            ImageHeight = 320,
            MinFontSize = 26f,
            MaxFontSize = 52f
        };

        generator.GenerateMany(Path.Combine(textDirectory, "cloud.txt"),
            (defaultPath, defaults),
            (coloredPath, colored));
        Console.WriteLine($"Облако сохранено в файл {defaultPath}");
        Console.WriteLine($"Облако сохранено в файл {coloredPath}");

        generator.Generate(Path.Combine(textDirectory, "space.txt"), compactPath, compact);
        Console.WriteLine($"Облако сохранено в файл {compactPath}");
        return 0;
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
