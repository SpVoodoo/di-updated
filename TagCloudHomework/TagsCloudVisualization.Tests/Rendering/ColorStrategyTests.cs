using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class ColorStrategyTests
{
    private static readonly WordCloudSettings Settings = new()
    {
        MinFontSize = 10f,
        MaxFontSize = 50f,
        TextColors = [Color.Red, Color.Lime, Color.Blue]
    };

    [TestCase(10f, 255, 0, 0)]
    [TestCase(20f, 128, 128, 0)]
    [TestCase(30f, 0, 255, 0)]
    [TestCase(40f, 0, 128, 128)]
    [TestCase(50f, 0, 0, 255)]
    public void Gradient_UsesAllPaletteStopsByFontSize(float fontSize, int red, int green, int blue)
    {
        var word = new PlacedWord("кот", fontSize, Rectangle.Empty);

        var color = new GradientColorStrategy().GetColor(word, 0, Settings);

        Assert.That(color.ToArgb(), Is.EqualTo(Color.FromArgb(red, green, blue).ToArgb()));
    }

    [Test]
    public void Gradient_FixedFontSize_UsesMiddleOfPalette()
    {
        var settings = Settings with { MinFontSize = 24f, MaxFontSize = 24f };
        var word = new PlacedWord("кот", 24f, Rectangle.Empty);

        var color = new GradientColorStrategy().GetColor(word, 0, settings);

        Assert.That(color, Is.EqualTo(Color.Lime));
    }

    [Test]
    public void Gradient_OneColor_AlwaysUsesIt()
    {
        var settings = Settings with { TextColors = [Color.Teal] };
        var word = new PlacedWord("кот", 35f, Rectangle.Empty);

        var color = new GradientColorStrategy().GetColor(word, 2, settings);

        Assert.That(color, Is.EqualTo(Color.Teal));
    }

    [Test]
    public void Random_ChoosesOnlyColorsFromPalette()
    {
        var strategy = new RandomColorStrategy();
        var word = new PlacedWord("кот", 30f, Rectangle.Empty);

        var colors = Enumerable.Range(0, 20).Select(i => strategy.GetColor(word, i, Settings));

        Assert.That(colors, Is.All.Matches<Color>(color => Settings.TextColors.Contains(color)));
    }
}
