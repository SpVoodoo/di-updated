using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class WordCloudGeneratorTests
{
    [Test]
    public void Generate_ProcessesTextAndSavesCloudWithSpecifiedSettings()
    {
        var reader = new RecordingWordsReader();
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["и"])]);
        var renderer = new RecordingRenderer();
        var settings = new WordCloudSettings { MinFontSize = 12f, MaxFontSize = 40f };
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), new FontSizeCalculator(), new FixedWordMeasurer());
        var generator = new WordCloudGenerator(new WordsReaderResolver([reader]), processor, layouter, renderer);

        generator.Generate("words.txt", "cloud.png", settings);

        Assert.That(reader.ReadPaths, Is.EqualTo(new[] { "words.txt" }));
        var output = renderer.Outputs.Single();
        Assert.That(output.Path, Is.EqualTo("cloud.png"));
        Assert.That(output.Settings, Is.SameAs(settings));
        Assert.That(output.Words.Select(word => (word.Text, word.FontSize)),
            Is.EqualTo(new[] { ("кот", 40f), ("пёс", 12f) }));
    }

    private sealed class RecordingWordsReader : IWordsReader
    {
        public List<string> ReadPaths { get; } = [];

        public bool CanRead(string path) => true;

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
