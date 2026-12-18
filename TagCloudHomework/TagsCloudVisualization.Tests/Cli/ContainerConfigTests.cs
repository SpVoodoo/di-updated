using System.Drawing;
using System.Runtime.Versioning;
using Autofac;
using NUnit.Framework;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.Cli;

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
        var inputPath = Path.GetTempFileName();
        var stopWordsPath = Path.GetTempFileName();
        var outputPath = Path.Combine(Path.GetTempPath(), $"cloud-{Guid.NewGuid():N}.png");

        try
        {
            File.WriteAllLines(inputPath, [" КОТ ", "кот", "пёс", " МЫШЬ "]);
            File.WriteAllText(stopWordsPath, "мышь");
            var settings = new WordCloudSettings
            {
                MinFontSize = 12f, MaxFontSize = 32f, ImageWidth = 240, ImageHeight = 120
            };
            using var container = ContainerConfig.Build(stopWordsPath, settings, "cyclic");
            using var scope = container.BeginLifetimeScope();
            var generator = scope.Resolve<WordCloudGenerator>();

            generator.Generate(inputPath, outputPath, settings);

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
    public void LifetimeScope_DisposesMeasurerAndKeepsNextLayoutEmpty()
    {
        var options = new CliOptions();
        using var container = ContainerConfig.Build(options.StopWordsPath, options.ToSettings(), options.ColorStrategy);
        IWordMeasurer measurer;
        using (var scope = container.BeginLifetimeScope())
        {
            measurer = scope.Resolve<IWordMeasurer>();
            var layouter = scope.Resolve<ICloudLayouter>();
            layouter.Arrange(new Dictionary<string, int> { ["кот"] = 1 });
        }

        Assert.That(() => measurer.Measure("кот", 20f), Throws.TypeOf<ObjectDisposedException>());
        using var nextScope = container.BeginLifetimeScope();
        Assert.That(nextScope.Resolve<ICloudLayouter>().PlacedWords, Is.Empty);
    }
}
