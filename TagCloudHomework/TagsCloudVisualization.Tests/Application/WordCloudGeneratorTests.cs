using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class WordCloudGeneratorTests
{
    [Test]
    public void Generate_ProcessesTextAndSavesCloudWithSpecifiedSettings()
    {
        var source = new RecordingWordSource();
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["и"])]);
        var renderer = new RecordingRenderer();
        var settings = new WordCloudSettings { MinFontSize = 12f, MaxFontSize = 40f };
        var calculator = new FontSizeCalculator(settings.MinFontSize, settings.MaxFontSize);
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), calculator, new FixedWordMeasurer());
        var generator = new WordCloudGenerator(source, processor, layouter, renderer);

        generator.Generate("words.txt", "cloud.png", settings);

        Assert.That(source.ReadPaths, Is.EqualTo(new[] { "words.txt" }));
        var output = renderer.Outputs.Single();
        Assert.That(output.Path, Is.EqualTo("cloud.png"));
        Assert.That(output.Settings, Is.SameAs(settings));
        Assert.That(output.Words.Select(word => (word.Text, word.FontSize)),
            Is.EqualTo(new[] { ("кот", 40f), ("пёс", 12f) }));
    }

    private sealed class RecordingWordSource : IWordSource
    {
        public List<string> ReadPaths { get; } = [];

        public IEnumerable<string> ReadWords(string path)
        {
            ReadPaths.Add(path);
            yield return " Кот ";
            yield return "и";
            yield return "КОТ";
            yield return "пёс";
        }
    }

    private sealed class RecordingRenderer : ICloudLayoutRenderer
    {
        public List<(string Path, WordCloudSettings Settings, IReadOnlyList<PlacedWord> Words)> Outputs { get; } = [];

        public void RenderAndSave(IReadOnlyList<PlacedWord> words, string outputPath, WordCloudSettings settings)
        {
            Outputs.Add((outputPath, settings, words));
        }
    }
}
