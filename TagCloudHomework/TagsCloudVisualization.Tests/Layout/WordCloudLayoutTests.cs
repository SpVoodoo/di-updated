using System.Drawing;
using System.Runtime.Versioning;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
[SupportedOSPlatform("windows6.1")]
public class WordCloudLayoutTests
{
    private const string FontFamily = "Arial";
    private const float MinFontSize = 16f;
    private const float MaxFontSize = 64f;
    private readonly WordCloudLayout layout = new(center => new CircularCloudLayouter(center));

    [SetUp]
    public void SetUp()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            Assert.Ignore("Измерение текста использует System.Drawing.Common и работает на Windows.");
    }

    [Test]
    public void Arrange_DifferentFrequencies_PlacesLargerWordsFirst()
    {
        var frequencies = new Dictionary<string, int> { ["дом"] = 1, ["кот"] = 5, ["пёс"] = 3 };
        var expected = new[] { ("кот", 64f), ("пёс", 40f), ("дом", 16f) };

        var words = layout.Arrange(frequencies, Point.Empty, FontFamily, MinFontSize, MaxFontSize);

        Assert.That(words.Select(word => (word.Text, word.FontSize)), Is.EqualTo(expected));
    }

    [Test]
    public void Arrange_EqualFrequencies_UsesSameFontSizeAndMeasuresEachWord()
    {
        var frequencies = new Dictionary<string, int> { ["кот"] = 2, ["программирование"] = 2 };

        var words = layout.Arrange(frequencies, Point.Empty, FontFamily, MinFontSize, MaxFontSize);

        Assert.That(words.Select(word => word.FontSize), Is.EqualTo(new[] { 40f, 40f }));
        Assert.That(words[1].Bounds.Width, Is.GreaterThan(words[0].Bounds.Width));
        Assert.That(words[0].Bounds.Height, Is.Positive);
        Assert.That(words[0].Bounds.IntersectsWith(words[1].Bounds), Is.False);
    }

    [Test]
    public void Arrange_TwoCalls_CreatesAnIndependentLayoutEachTime()
    {
        var frequencies = new Dictionary<string, int> { ["кот"] = 1 };
        var center = new Point(100, 200);
        var firstLayout = layout.Arrange(frequencies, center, FontFamily, MinFontSize, MaxFontSize);

        var secondLayout = layout.Arrange(frequencies, center, FontFamily, MinFontSize, MaxFontSize);

        Assert.That(secondLayout, Has.Count.EqualTo(1));
        Assert.That(secondLayout, Is.EqualTo(firstLayout));
    }

    [Test]
    public void Arrange_NoWords_ReturnsAnEmptyLayout()
    {
        var frequencies = new Dictionary<string, int>();

        var words = layout.Arrange(frequencies, Point.Empty, FontFamily, MinFontSize, MaxFontSize);

        Assert.That(words, Is.Empty);
    }
}
