using System.Drawing;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Настройки шрифта, размеров и цветов облака слов.
/// </summary>
public sealed record WordCloudSettings
{
    /// <summary>Имя семейства шрифтов.</summary>
    public string FontFamily { get; init; } = "Arial";

    /// <summary>Минимальный размер шрифта в пикселях до масштабирования облака.</summary>
    public float MinFontSize { get; init; } = 16f;

    /// <summary>Максимальный размер шрифта в пикселях до масштабирования облака.</summary>
    public float MaxFontSize { get; init; } = 64f;

    /// <summary>Ширина изображения в пикселях.</summary>
    public int ImageWidth { get; init; } = 800;

    /// <summary>Высота изображения в пикселях.</summary>
    public int ImageHeight { get; init; } = 600;

    /// <summary>Палитра для выбранного алгоритма расцветки слов.</summary>
    public IReadOnlyList<Color> TextColors { get; init; } = [Color.Black];

    /// <summary>Цвет фона изображения.</summary>
    public Color BackgroundColor { get; init; } = Color.White;

    /// <summary>Проверяет размеры изображения, параметры шрифта и наличие цветов в палитре.</summary>
    public void Validate()
    {
        if (ImageWidth <= 0 || ImageHeight <= 0)
            throw new ArgumentException("Ширина и высота изображения должны быть положительными.");

        if (!float.IsFinite(MinFontSize) || !float.IsFinite(MaxFontSize) || MinFontSize <= 0 || MaxFontSize < MinFontSize)
            throw new ArgumentException("Размеры шрифта должны быть положительными, минимум не может превышать максимум.");

        if (string.IsNullOrWhiteSpace(FontFamily))
            throw new ArgumentException("Укажите название шрифта.");

        if (TextColors.Count == 0)
            throw new ArgumentException("Палитра должна содержать хотя бы один цвет.", nameof(TextColors));
    }
}
