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
    public void GenerateMany_ProcessesTextOnceAndArrangesEachCloudWithItsSettings()
    {
        var source = new RecordingWordSource();
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["и"])]);
        var renderer = new RecordingRenderer();
        var generator = new WordCloudGenerator(source, processor, ArrangeWords, renderer);
        var first = new WordCloudSettings { MaxFontSize = 40f };
        var second = new WordCloudSettings { MaxFontSize = 60f };

        generator.GenerateMany("words.txt", ("first.png", first), ("second.png", second));

        Assert.That(source.ReadPaths, Is.EqualTo(new[] { "words.txt" }));
        Assert.That(renderer.Outputs, Is.EqualTo(new[]
        {
            ("first.png", first, "кот", 40f),
            ("second.png", second, "кот", 60f)
        }));
    }

    private static IReadOnlyList<PlacedWord> ArrangeWords(
        IReadOnlyDictionary<string, int> frequencies, WordCloudSettings settings)
    {
        var (word, frequency) = frequencies.Single();
        Assert.That(frequency, Is.EqualTo(2));
        return [new PlacedWord(word, settings.MaxFontSize, new Rectangle(0, 0, 20, 10))];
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
        }
    }

    private sealed class RecordingRenderer : ICloudLayoutRenderer
    {
        public List<(string Path, WordCloudSettings Settings, string Word, float FontSize)> Outputs { get; } = [];

        public void Save(IReadOnlyList<PlacedWord> words, string outputPath, WordCloudSettings settings)
        {
            var word = words.Single();
            Outputs.Add((outputPath, settings, word.Text, word.FontSize));
        }
    }
}
