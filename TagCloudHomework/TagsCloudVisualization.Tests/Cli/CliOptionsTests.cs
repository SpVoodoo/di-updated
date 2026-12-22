using System.Drawing;
using CommandLine;
using NUnit.Framework;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.Cli;

namespace TagsCloudVisualization.Tests.Cli;

[TestFixture]
public class CliOptionsTests
{
    [Test]
    public void Parse_OnlyInput_UsesDefaultOutputAndSettings()
    {
        var options = Parse("-i", "my words.txt");

        Assert.That(options.ColorStrategy, Is.EqualTo("cyclic"));
        Assert.That(options.InputPath, Is.EqualTo("my words.txt"));
        Assert.That(options.OutputPath, Is.EqualTo("cloud.png"));
        Assert.That(options.StopWordsPath, Is.EqualTo(Path.Combine(AppContext.BaseDirectory, "stopwords.txt")));

        var settings = options.ToSettings();
        var defaults = new WordCloudSettings();
        Assert.That(settings.FontFamily, Is.EqualTo(defaults.FontFamily));
        Assert.That(settings.MinFontSize, Is.EqualTo(defaults.MinFontSize));
        Assert.That(settings.MaxFontSize, Is.EqualTo(defaults.MaxFontSize));
        Assert.That(settings.ImageWidth, Is.EqualTo(defaults.ImageWidth));
        Assert.That(settings.ImageHeight, Is.EqualTo(defaults.ImageHeight));
        Assert.That(settings.TextColors, Is.EqualTo(defaults.TextColors));
        Assert.That(settings.BackgroundColor, Is.EqualTo(defaults.BackgroundColor));
    }

    [Test]
    public void Parse_CustomOptions_AppliesFontSizeAndPalette()
    {
        var options = Parse("--input", "words.txt", "--output", "custom.jpg",
            "--font", "Times New Roman", "--min-font-size", "12", "--max-font-size", "40",
            "--width", "640", "--height", "320", "--color-strategy", "gradient",
            "--colors", "Teal, #FF8800", "--background", "#FFFAF0");

        var settings = options.ToSettings();

        Assert.That(options.OutputPath, Is.EqualTo("custom.jpg"));
        Assert.That(options.ColorStrategy, Is.EqualTo("gradient"));
        Assert.That(settings.FontFamily, Is.EqualTo("Times New Roman"));
        Assert.That(settings.MinFontSize, Is.EqualTo(12f));
        Assert.That(settings.MaxFontSize, Is.EqualTo(40f));
        Assert.That(settings.ImageWidth, Is.EqualTo(640));
        Assert.That(settings.ImageHeight, Is.EqualTo(320));
        Assert.That(settings.TextColors, Is.EqualTo(new[] { Color.Teal, Color.FromArgb(255, 136, 0) }));
        Assert.That(settings.BackgroundColor, Is.EqualTo(Color.FromArgb(255, 250, 240)));
    }

    [Test]
    public void Parse_StopWordsFile_UsesProvidedPath()
    {
        var options = Parse("-i", "words.txt", "-o", "cloud.png", "--stop-words", "my stop words.txt");

        Assert.That(options.StopWordsPath, Is.EqualTo("my stop words.txt"));
    }

    [TestCase("--width", "0")]
    [TestCase("--height", "-1")]
    [TestCase("--min-font-size", "0")]
    [TestCase("--max-font-size", "1")]
    [TestCase("--colors", "Red,,Blue")]
    [TestCase("--background", "#XYZ123")]
    public void ToSettings_InvalidOption_ThrowsArgumentException(string option, string value)
    {
        var options = Parse("-i", "words.txt", "-o", "cloud.png", option, value);

        Assert.That(() => options.ToSettings(), Throws.ArgumentException);
    }

    private static CliOptions Parse(params string[] args) =>
        Parser.Default.ParseArguments<CliOptions>(args).Value;
}
