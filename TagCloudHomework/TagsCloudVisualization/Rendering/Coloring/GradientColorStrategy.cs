using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Определяет цвет слова по размеру шрифта, плавно переходя между цветами палитры.
/// Если минимальный и максимальный размеры совпадают, берёт цвет в середине градиента.
/// </summary>
public sealed class GradientColorStrategy : IWordColorStrategy
{
    /// <inheritdoc />
    public Color GetColor(PlacedWord word, int index, WordCloudSettings settings)
    {
        var colors = settings.TextColors;
        var range = settings.MaxFontSize - settings.MinFontSize;
        var fraction = range == 0 ? 0.5f : (word.FontSize - settings.MinFontSize) / range;
        var position = Math.Clamp(fraction, 0f, 1f) * (colors.Count - 1);
        var left = (int)position;
        if (position == left)
            return colors[left];

        var start = colors[left];
        var end = colors[left + 1];
        var weight = position - left;
        int Blend(int from, int to) => (int)MathF.Round(from + (to - from) * weight);

        return Color.FromArgb(Blend(start.A, end.A), Blend(start.R, end.R),
            Blend(start.G, end.G), Blend(start.B, end.B));
    }
}
