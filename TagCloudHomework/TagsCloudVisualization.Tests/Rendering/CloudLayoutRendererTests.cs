using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using NUnit.Framework;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Tests;

[TestFixture]
[SupportedOSPlatform("windows6.1")]
public class CloudLayoutRendererTests
{
    private ICloudLayoutRenderer renderer = null!;
    private string outputPath = null!;

    [SetUp]
    public void SetUp()
    {
        outputPath = Path.Combine(Path.GetTempPath(), $"cloud-layout-{Guid.NewGuid():N}.png");
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            Assert.Ignore("Рендерер использует System.Drawing.Common и работает на Windows.");
        }

        renderer = new CloudLayoutRenderer(new CyclicColorStrategy(), new BitmapImageSaver());
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(outputPath);
    }

    [Test]
    public void RenderAndSave_WordWithNegativeCoordinates_UsesConfiguredCanvasAndColors()
    {
        var settings = new WordCloudSettings
        {
            ImageWidth = 160,
            ImageHeight = 100,
            TextColors = [Color.DarkRed],
            BackgroundColor = Color.Beige
        };
        var words = ArrangeWord("текст", 32f, settings);

        renderer.RenderAndSave(words, outputPath, settings);

        using var bitmap = new Bitmap(outputPath);
        var textBounds = FindPixelBounds(bitmap, color => color != settings.BackgroundColor.ToArgb());
        Assert.That(bitmap.RawFormat.Guid, Is.EqualTo(ImageFormat.Png.Guid));
        Assert.That(bitmap.Size, Is.EqualTo(new Size(160, 100)));
        Assert.That(bitmap.GetPixel(0, 0).ToArgb(), Is.EqualTo(settings.BackgroundColor.ToArgb()));
        Assert.That(textBounds.IsEmpty, Is.False);
        Assert.That(textBounds.Left + textBounds.Width / 2f, Is.EqualTo(80f).Within(5f));

        Assert.That(FindPixelBounds(bitmap, color => color == Color.DarkRed.ToArgb()).IsEmpty, Is.False);
    }

    [Test]
    public void RenderAndSave_MoreWordsThanColors_RepeatsPaletteInOrder()
    {
        var settings = new WordCloudSettings
        {
            ImageWidth = 200,
            ImageHeight = 70,
            TextColors = [Color.DarkRed, Color.DarkBlue]
        };
        PlacedWord[] words =
        [
            new("Ш", 32f, new Rectangle(0, 0, 45, 40)),
            new("Ш", 32f, new Rectangle(60, 0, 45, 40)),
            new("Ш", 32f, new Rectangle(120, 0, 45, 40))
        ];

        renderer.RenderAndSave(words, outputPath, settings);

        using var bitmap = new Bitmap(outputPath);
        var redBounds = FindPixelBounds(bitmap, color => color == Color.DarkRed.ToArgb());
        var blueBounds = FindPixelBounds(bitmap, color => color == Color.DarkBlue.ToArgb());
        Assert.That(blueBounds.IsEmpty, Is.False);
        Assert.That(redBounds.Left, Is.LessThan(blueBounds.Left));
        Assert.That(redBounds.Right, Is.GreaterThan(blueBounds.Right));
    }

    [Test]
    public void RenderAndSave_EmptyPalette_ThrowsArgumentException()
    {
        var settings = new WordCloudSettings { TextColors = [] };

        Assert.That(() => renderer.RenderAndSave([], outputPath, settings), Throws.ArgumentException);
    }

    [Test]
    public void RenderAndSave_WordWiderThanCanvas_ScalesItToFit()
    {
        var settings = new WordCloudSettings { ImageWidth = 160, ImageHeight = 60 };
        var words = ArrangeWord("программирование", 100f, settings);
        Assert.That(words[0].Bounds.Width, Is.GreaterThan(settings.ImageWidth));

        renderer.RenderAndSave(words, outputPath, settings);

        using var bitmap = new Bitmap(outputPath);
        var textBounds = FindPixelBounds(bitmap, color => color != settings.BackgroundColor.ToArgb());
        Assert.That(textBounds.Width, Is.GreaterThan(settings.ImageWidth / 2));
        Assert.That(textBounds.Left, Is.GreaterThan(0));
        Assert.That(textBounds.Top, Is.GreaterThan(0));
        Assert.That(textBounds.Right, Is.LessThan(bitmap.Width));
        Assert.That(textBounds.Bottom, Is.LessThan(bitmap.Height));
    }

    [Test]
    public void RenderAndSave_EmptyLayout_SavesBackground()
    {
        var settings = new WordCloudSettings { ImageWidth = 32, ImageHeight = 24, BackgroundColor = Color.Beige };

        renderer.RenderAndSave([], outputPath, settings);

        using var bitmap = new Bitmap(outputPath);
        Assert.That(bitmap.GetPixel(0, 0).ToArgb(), Is.EqualTo(settings.BackgroundColor.ToArgb()));
        Assert.That(FindPixelBounds(bitmap, color => color != settings.BackgroundColor.ToArgb()), Is.EqualTo(Rectangle.Empty));
    }

    private static IReadOnlyList<PlacedWord> ArrangeWord(string word, float fontSize, WordCloudSettings settings)
    {
        using var measurer = new WordMeasurer();
        var size = measurer.Measure(word, settings.FontFamily, fontSize);
        return [new PlacedWord(word, fontSize, new Rectangle(new Point(-100, -100), size))];
    }

    private static Rectangle FindPixelBounds(Bitmap bitmap, Func<int, bool> matches)
    {
        var bounds = Rectangle.Empty;
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (!matches(bitmap.GetPixel(x, y).ToArgb()))
                    continue;

                var pixel = new Rectangle(x, y, 1, 1);
                bounds = bounds.IsEmpty ? pixel : Rectangle.Union(bounds, pixel);
            }
        }

        return bounds;
    }
}
