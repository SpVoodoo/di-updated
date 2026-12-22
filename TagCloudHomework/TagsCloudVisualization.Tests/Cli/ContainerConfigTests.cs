using System.Drawing;
using System.Runtime.Versioning;
using Autofac;
using NUnit.Framework;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.Cli;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Tests.Cli;

[TestFixture]
[SupportedOSPlatform("windows6.1")]
public class ContainerConfigTests
{
    [SetUp]
    public void SetUp()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            Assert.Ignore("Измерение и отрисовка текста требуют Windows.");
    }

    [Test]
    public void Generate_UsesConfiguredStopWordsAndFontSizesAndSavesImage()
    {
        var inputPath = Path.Combine(Path.GetTempPath(), $"words-{Guid.NewGuid():N}.txt");
        var stopWordsPath = Path.Combine(Path.GetTempPath(), $"stopwords-{Guid.NewGuid():N}.txt");
        var outputPath = Path.Combine(Path.GetTempPath(), $"cloud-{Guid.NewGuid():N}.png");

        try
        {
            File.WriteAllLines(inputPath, [" КОТ ", "кот", "пёс", " МЫШЬ "]);
            File.WriteAllText(stopWordsPath, "мышь");
            var settings = new WordCloudSettings
            {
                MinFontSize = 12f, MaxFontSize = 32f, ImageWidth = 240, ImageHeight = 120
            };
            using var container = ContainerConfig.Build(stopWordsPath, "cyclic");
            using var scope = container.BeginLifetimeScope();
            var generator = scope.Resolve<WordCloudGenerator>();

            var savedPath = generator.Generate(inputPath, outputPath, settings);

            Assert.That(savedPath, Is.EqualTo(outputPath));
            var words = scope.Resolve<ICloudLayouter>().PlacedWords;
            Assert.That(words.Select(word => (word.Text, word.FontSize)),
                Is.EqualTo(new[] { ("кот", 32f), ("пёс", 12f) }));
            using var image = new Bitmap(outputPath);
            Assert.That(image.Size, Is.EqualTo(new Size(240, 120)));
        }
        finally
        {
            File.Delete(inputPath);
            File.Delete(stopWordsPath);
            File.Delete(outputPath);
        }
    }

    [Test]
    public void Generate_WithAdditionalReader_SelectsInputAndStopWordsReadersIndependently()
    {
        var stopWordsPath = Path.Combine(Path.GetTempPath(), $"stopwords-{Guid.NewGuid():N}.txt");
        var outputPath = Path.ChangeExtension(stopWordsPath, ".png");
        try
        {
            File.WriteAllText(stopWordsPath, "пёс");
            using var container = ContainerConfig.Build(stopWordsPath, "cyclic");
            using var scope = container.BeginLifetimeScope(builder =>
                builder.RegisterInstance(new TestWordsReader()).As<IWordsReader>());
            var generator = scope.Resolve<WordCloudGenerator>();

            generator.Generate("words.test", outputPath, new WordCloudSettings());

            var words = scope.Resolve<ICloudLayouter>().PlacedWords;
            Assert.That(words.Select(word => word.Text), Is.EqualTo(new[] { "кот" }));
        }
        finally
        {
            File.Delete(stopWordsPath);
            File.Delete(outputPath);
        }
    }

    [Test]
    public void Generate_TwiceInOneScope_AppliesNewFontAndImageSize()
    {
        var inputPath = Path.Combine(Path.GetTempPath(), $"words-{Guid.NewGuid():N}.txt");
        var firstPath = Path.ChangeExtension(inputPath, ".first.png");
        var secondPath = Path.ChangeExtension(inputPath, ".second.png");
        try
        {
            File.WriteAllLines(inputPath, ["слово", "слово", "кот"]);
            var first = new WordCloudSettings { MinFontSize = 12f, MaxFontSize = 32f };
            var second = first with
            {
                FontFamily = "Courier New", MinFontSize = 24f, MaxFontSize = 60f,
                ImageWidth = 480, ImageHeight = 240
            };
            using var container = ContainerConfig.Build(new CliOptions().StopWordsPath, "cyclic");
            using var scope = container.BeginLifetimeScope();
            var generator = scope.Resolve<WordCloudGenerator>();

            generator.Generate(inputPath, firstPath, first);
            generator.Generate(inputPath, secondPath, second);

            var words = scope.Resolve<ICloudLayouter>().PlacedWords;
            Assert.That(words.Select(word => word.FontSize), Is.EqualTo(new[] { 60f, 24f }));
            using var firstImage = new Bitmap(firstPath);
            using var secondImage = new Bitmap(secondPath);
            Assert.That(firstImage.Size, Is.EqualTo(new Size(first.ImageWidth, first.ImageHeight)));
            Assert.That(secondImage.Size, Is.EqualTo(new Size(second.ImageWidth, second.ImageHeight)));
            using var graphics = Graphics.FromImage(secondImage);
            using var font = new Font(second.FontFamily, second.MaxFontSize, GraphicsUnit.Pixel);
            Assert.That(words[0].Bounds.Size, Is.EqualTo(Size.Ceiling(graphics.MeasureString("слово", font))));
        }
        finally
        {
            File.Delete(inputPath);
            File.Delete(firstPath);
            File.Delete(secondPath);
        }
    }

    [Test]
    public void LifetimeScope_DisposesMeasurerAndKeepsNextLayoutEmpty()
    {
        var options = new CliOptions();
        using var container = ContainerConfig.Build(options.StopWordsPath, options.ColorStrategy);
        IWordMeasurer measurer;
        using (var scope = container.BeginLifetimeScope())
        {
            measurer = scope.Resolve<IWordMeasurer>();
            var layouter = scope.Resolve<ICloudLayouter>();
            layouter.Arrange([new("кот", 1)], options.ToSettings());
        }

        Assert.That(() => measurer.Measure("кот", options.Font, 20f), Throws.TypeOf<ObjectDisposedException>());
        using var nextScope = container.BeginLifetimeScope();
        Assert.That(nextScope.Resolve<ICloudLayouter>().PlacedWords, Is.Empty);
    }

    private sealed class TestWordsReader : IWordsReader
    {
        public bool CanRead(string path) => Path.GetExtension(path) == ".test";

        public IEnumerable<string> ReadWords(string path) => ["кот", "пёс"];
    }
}
