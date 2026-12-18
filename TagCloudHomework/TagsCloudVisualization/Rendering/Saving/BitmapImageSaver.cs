using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace TagsCloudVisualization;

/// <summary>
/// Выбирает кодировщик System.Drawing по расширению выходного файла.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public sealed class BitmapImageSaver : IImageSaver
{
    /// <inheritdoc />
    public void Save(Bitmap image, string outputPath)
    {
        var extension = Path.GetExtension(outputPath);
        var encoder = ImageCodecInfo.GetImageEncoders().FirstOrDefault(codec =>
            codec.FilenameExtension?.Split(';').Contains("*" + extension, StringComparer.OrdinalIgnoreCase) == true);

        if (encoder is null)
            throw new ArgumentException(
                $"Неизвестный формат изображения «{extension}». Укажите расширение, например .png или .jpg.");

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);
        image.Save(outputPath, encoder, null);
    }
}
