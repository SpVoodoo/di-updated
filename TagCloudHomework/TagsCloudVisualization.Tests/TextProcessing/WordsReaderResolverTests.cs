using NUnit.Framework;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Tests.TextProcessing;

[TestFixture]
public class WordsReaderResolverTests
{
    [TestCase("words.txt")]
    [TestCase("words.new.TXT")]
    public void Resolve_TextFile_ReturnsTextReaderRegardlessOfCase(string path)
    {
        var reader = new TextFileWordsReader();
        var resolver = new WordsReaderResolver([reader]);

        Assert.That(resolver.Resolve(path), Is.SameAs(reader));
    }

    [TestCase("words.txt.unknown")]
    [TestCase("words")]
    public void Resolve_UnsupportedFormat_ReportsFilePath(string path)
    {
        var resolver = new WordsReaderResolver([new TextFileWordsReader()]);

        Assert.That(() => resolver.Resolve(path), Throws.TypeOf<NotSupportedException>().With.Message.Contains(path));
    }
}
