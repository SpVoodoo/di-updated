using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
[SupportedOSPlatform("windows6.1")]
public class BitmapImageSaverTests
{
    [SetUp]
    public void SetUp()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            Assert.Ignore("Сохранение изображений через System.Drawing требует Windows.");
    }

    [TestCase(".jpg")]
    [TestCase(".JPEG")]
    public void Save_JpegExtension_WritesJpeg(string extension)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{extension}");
        try
        {
            using var bitmap = new Bitmap(10, 10);

            new BitmapImageSaver().Save(bitmap, path);

            using var result = new Bitmap(path);
            Assert.That(result.RawFormat.Guid, Is.EqualTo(ImageFormat.Jpeg.Guid));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Test]
    public void Save_UnknownExtension_RejectsOutput()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.unknown");
        using var bitmap = new Bitmap(10, 10);

        Assert.That(() => new BitmapImageSaver().Save(bitmap, path), Throws.ArgumentException);
        Assert.That(File.Exists(path), Is.False);
    }
}
