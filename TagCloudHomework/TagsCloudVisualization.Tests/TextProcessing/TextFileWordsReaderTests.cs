using NUnit.Framework;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Tests.TextProcessing;

[TestFixture]
public class TextFileWordsReaderTests
{
    [Test]
    public void ReadWords_FromTextFile_CanBeProcessedIntoWordFrequencies()
    {
        var path = Path.Combine(Path.GetTempPath(), $"word-reader-{Guid.NewGuid():N}.txt");
        IWordsReader reader = new TextFileWordsReader();
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["и"])]);
        WordFrequency[] expectedFrequencies = [new("кот", 2), new("ёж", 1)];

        try
        {
            File.WriteAllLines(path, [" КОТ ", "и", "кот", "", "ЁЖ"]);

            var frequencies = processor.Process(reader.ReadWords(path));

            Assert.That(frequencies, Is.EquivalentTo(expectedFrequencies));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
