using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Измеряет слова с помощью System.Drawing для выбранного семейства шрифтов.
/// </summary>
public sealed class WordMeasurer(string fontFamily = WordMeasurer.DefaultFontFamily) : IWordMeasurer, IDisposable
{
    internal const string DefaultFontFamily = "Arial";

    private Bitmap? bitmap;
    private Graphics? graphics;
    private bool disposed;

    /// <inheritdoc />
    public Size Measure(string word, float fontSize)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            throw new PlatformNotSupportedException("Измерение текста с помощью System.Drawing требует Windows.");

        bitmap ??= new Bitmap(1, 1);
        graphics ??= Graphics.FromImage(bitmap);
        using var font = new Font(fontFamily, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
        return Size.Ceiling(graphics.MeasureString(word, font));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            graphics?.Dispose();
            bitmap?.Dispose();
        }

        disposed = true;
    }
}
