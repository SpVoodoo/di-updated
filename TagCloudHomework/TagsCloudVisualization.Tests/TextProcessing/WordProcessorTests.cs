using NUnit.Framework;
using TagsCloudVisualization.TextProcessing;

namespace TagsCloudVisualization.Tests.TextProcessing;

[TestFixture]
public class WordProcessorTests
{
    [Test]
    public void Process_CountsEachNormalizedWordOnce()
    {
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter([" И "])]);
        var words = new[] { " Кот ", "И", "кот", "", "  ", "ПЁС" };

        var result = processor.Process(words);

        Assert.That(result, Is.EquivalentTo([new WordFrequency("кот", 2), new WordFrequency("пёс", 1)]));
    }

    [Test]
    public void Process_WhenAllWordsAreFilteredOut_ReturnsAnEmptyResult()
    {
        var processor = new WordProcessor([new WordNormalizer(), new StopWordFilter(["в", "на"])]);
        var words = new[] { " В ", "на", "\t" };

        var result = processor.Process(words);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Process_CountsWordsAfterApplyingTheConfiguredSteps()
    {
        var processor = new WordProcessor([new WordNormalizer(), new ReplaceWord("коты", "кот")]);
        var words = new[] { "КОТЫ", "кот" };

        var result = processor.Process(words);

        Assert.That(result.Single(), Is.EqualTo(new WordFrequency("кот", 2)));
    }

    private sealed class ReplaceWord(string original, string replacement) : IWordPreprocessingStep
    {
        public IEnumerable<string> Apply(IEnumerable<string> words) =>
            words.Select(word => word == original ? replacement : word);
    }
}
