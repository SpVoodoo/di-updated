using System.Drawing;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CircularCloudLayouterArrangeTests
{
    [Test]
    public void Arrange_CustomFontRangeAndMeasurer_PlacesLargerWordsFirst()
    {
        var calculator = new FontSizeCalculator(12f, 48f);
        var measurer = new FixedWordMeasurer();
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), calculator, measurer);
        var frequencies = new Dictionary<string, int> { ["дом"] = 1, ["кот"] = 5, ["пёс"] = 3 };
        var expected = new[] { ("кот", 48f), ("пёс", 30f), ("дом", 12f) };

        var words = layouter.Arrange(frequencies);

        Assert.That(words.Select(word => (word.Text, word.FontSize)), Is.EqualTo(expected));
        Assert.That(words.Select(word => word.Bounds.Size), Is.All.EqualTo(measurer.MeasuredSize));
    }

    [Test]
    public void Arrange_DefaultSettings_UsesSameFontSizeAndMeasuresEachWord()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            Assert.Ignore("Измерение текста использует System.Drawing.Common и работает на Windows.");

        using var layouter = new CircularCloudLayouter(Point.Empty);
        var frequencies = new Dictionary<string, int> { ["программирование"] = 2, ["кот"] = 2 };

        var words = layouter.Arrange(frequencies);

        Assert.That(words.Select(word => word.FontSize), Is.EqualTo(new[] { 40f, 40f }));
        Assert.That(words[1].Bounds.Width, Is.GreaterThan(words[0].Bounds.Width));
        Assert.That(words[0].Bounds.Height, Is.Positive);
        Assert.That(words[0].Bounds.IntersectsWith(words[1].Bounds), Is.False);
    }

    [Test]
    public void Arrange_SecondCloud_ThrowsAndPreservesFirstLayout()
    {
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), new FontSizeCalculator(), new FixedWordMeasurer());
        var firstLayout = layouter.Arrange(new Dictionary<string, int> { ["кот"] = 1 });
        var secondFrequencies = new Dictionary<string, int> { ["пёс"] = 1 };

        Assert.That(() => layouter.Arrange(secondFrequencies), Throws.InvalidOperationException);
        Assert.That(layouter.PlacedWords, Is.EqualTo(firstLayout));
    }

    [Test]
    public void Arrange_NoWords_ReturnsEmptyLayout()
    {
        using var layouter = new CircularCloudLayouter(Point.Empty);

        var words = layouter.Arrange(new Dictionary<string, int>());

        Assert.That(words, Is.Empty);
        Assert.That(layouter.PlacedWords, Is.Empty);
    }

    private sealed class FixedWordMeasurer : IWordMeasurer
    {
        public Size MeasuredSize { get; } = new(20, 10);

        public Size Measure(string word, float fontSize) => MeasuredSize;
    }
}
