using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CircularCloudLayouterArrangeTests
{
    [Test]
    public void Arrange_CustomFontRangeAndMeasurer_PlacesLargerWordsFirst()
    {
        var settings = new WordCloudSettings { MinFontSize = 12f, MaxFontSize = 48f };
        var measurer = new FixedWordMeasurer();
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), new FontSizeCalculator(), measurer);
        var frequencies = new Dictionary<string, int> { ["дом"] = 1, ["кот"] = 5, ["пёс"] = 3 };
        var expected = new[] { ("кот", 48f), ("пёс", 30f), ("дом", 12f) };

        var words = layouter.Arrange(frequencies, settings);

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

        var words = layouter.Arrange(frequencies, new WordCloudSettings());

        Assert.That(words.Select(word => word.FontSize), Is.EqualTo(new[] { 40f, 40f }));
        Assert.That(words[1].Bounds.Width, Is.GreaterThan(words[0].Bounds.Width));
        Assert.That(words[0].Bounds.Height, Is.Positive);
        Assert.That(words[0].Bounds.IntersectsWith(words[1].Bounds), Is.False);
    }

    [Test]
    public void Arrange_SecondCloud_StartsAtCenterAndPreservesFirstLayout()
    {
        using var layouter = new CircularCloudLayouter(
            Point.Empty, new ArchimedeanSpiral(), new PlacedWordList(), new FontSizeCalculator(), new FixedWordMeasurer());
        var settings = new WordCloudSettings();
        var firstLayout = layouter.Arrange(new Dictionary<string, int> { ["кот"] = 2, ["пёс"] = 1 }, settings);

        var secondLayout = layouter.Arrange(new Dictionary<string, int> { ["ёж"] = 1 }, settings);

        Assert.That(firstLayout.Select(word => word.Text), Is.EqualTo(new[] { "кот", "пёс" }));
        Assert.That(secondLayout.Single().Text, Is.EqualTo("ёж"));
        Assert.That(secondLayout.Single().Bounds, Is.EqualTo(firstLayout[0].Bounds));
        Assert.That(layouter.PlacedWords, Is.EqualTo(secondLayout));
    }

    [Test]
    public void Arrange_InvalidFontRange_PreservesPreviousLayout()
    {
        using var layouter = new CircularCloudLayouter(Point.Empty);
        var firstWord = layouter.PutNextWord("кот", 20f, new Size(20, 10));
        var settings = new WordCloudSettings { MinFontSize = 32f, MaxFontSize = 12f };

        Assert.That(() => layouter.Arrange(new Dictionary<string, int>(), settings), Throws.ArgumentException);
        Assert.That(layouter.PlacedWords, Is.EqualTo(new[] { firstWord }));
    }

    [Test]
    public void Arrange_NoWords_ClearsPreviousLayout()
    {
        using var layouter = new CircularCloudLayouter(Point.Empty);
        layouter.PutNextWord("кот", 20f, new Size(20, 10));

        var words = layouter.Arrange(new Dictionary<string, int>(), new WordCloudSettings());

        Assert.That(words, Is.Empty);
        Assert.That(layouter.PlacedWords, Is.Empty);
    }
}
