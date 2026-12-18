using System.Drawing;

namespace TagsCloudVisualization.Application;

/// <summary>
/// Настройки шрифта, размеров и цветов облака слов.
/// </summary>
public sealed record WordCloudSettings
{
    /// <summary>Имя семейства шрифтов.</summary>
    public string FontFamily { get; init; } = WordMeasurer.DefaultFontFamily;

    /// <summary>Минимальный размер шрифта в пикселях.</summary>
    public float MinFontSize { get; init; } = FontSizeCalculator.DefaultMinFontSize;

    /// <summary>Максимальный размер шрифта в пикселях.</summary>
    public float MaxFontSize { get; init; } = FontSizeCalculator.DefaultMaxFontSize;

    /// <summary>Ширина изображения в пикселях.</summary>
    public int ImageWidth { get; init; } = 800;

    /// <summary>Высота изображения в пикселях.</summary>
    public int ImageHeight { get; init; } = 600;

    /// <summary>Палитра для выбранного алгоритма расцветки слов.</summary>
    public IReadOnlyList<Color> TextColors { get; init; } = [Color.Black];

    /// <summary>Цвет фона изображения.</summary>
    public Color BackgroundColor { get; init; } = Color.White;
}
