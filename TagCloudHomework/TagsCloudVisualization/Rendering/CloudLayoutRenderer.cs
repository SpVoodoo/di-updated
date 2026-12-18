using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.Versioning;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Рисует облако слов и передаёт изображение на сохранение.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public sealed class CloudLayoutRenderer(IWordColorStrategy colorStrategy, IImageSaver imageSaver) : ICloudLayoutRenderer
{
    private const float Padding = 10f;

    /// <inheritdoc />
    public void RenderAndSave(IReadOnlyList<PlacedWord> words, string outputPath, WordCloudSettings settings)
    {
        if (settings.TextColors.Count == 0)
            throw new ArgumentException("Палитра должна содержать хотя бы один цвет.", nameof(settings));

        using var bitmap = new Bitmap(settings.ImageWidth, settings.ImageHeight);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(settings.BackgroundColor);

            if (words.Count > 0)
            {
                CenterAndScale(graphics, bitmap.Size, words);
                DrawWords(graphics, words, settings);
            }
        }

        imageSaver.Save(bitmap, outputPath);
    }

    /// <summary>
    /// Центрирует раскладку и при необходимости уменьшает её, чтобы она поместилась на холсте.
    /// </summary>
    private static void CenterAndScale(Graphics graphics, Size canvas, IReadOnlyList<PlacedWord> words)
    {
        var bounds = words.Select(word => word.Bounds).Aggregate(Rectangle.Union);
        var paddingX = Math.Min(Padding, (canvas.Width - 1) / 2f);
        var paddingY = Math.Min(Padding, (canvas.Height - 1) / 2f);
        var scaleX = (canvas.Width - 2 * paddingX) / bounds.Width;
        var scaleY = (canvas.Height - 2 * paddingY) / bounds.Height;
        var scale = Math.Min(1f, Math.Min(scaleX, scaleY));
        var offsetX = (canvas.Width - bounds.Width * scale) / 2 - bounds.Left * scale;
        var offsetY = (canvas.Height - bounds.Height * scale) / 2 - bounds.Top * scale;

        using var transform = new Matrix(scale, 0, 0, scale, offsetX, offsetY);
        graphics.Transform = transform;
    }

    /// <summary>
    /// Рисует слова с выбранным алгоритмом расцветки.
    /// </summary>
    private void DrawWords(Graphics graphics, IReadOnlyList<PlacedWord> words, WordCloudSettings settings)
    {
        graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

        using var brush = new SolidBrush(Color.Black);
        for (var i = 0; i < words.Count; i++)
        {
            var word = words[i];
            brush.Color = colorStrategy.GetColor(word, i, settings);
            using var font = new Font(settings.FontFamily, word.FontSize, FontStyle.Regular, GraphicsUnit.Pixel);
            graphics.DrawString(word.Text, font, brush, word.Bounds.Location);
        }
    }
}
