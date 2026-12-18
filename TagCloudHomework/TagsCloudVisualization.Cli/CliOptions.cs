using System.Drawing;
using System.Globalization;
using CommandLine;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Cli;

/// <summary>
/// Параметры запуска генератора облака слов.
/// </summary>
public class CliOptions
{
    private static readonly WordCloudSettings Defaults = new();

    [Option('i', "input", Required = true, HelpText = "Путь к TXT-файлу, по одному слову на строку.")]
    public string InputPath { get; set; } = "";

    [Option('o', "output", Required = true, HelpText = "Путь к изображению. Расширение задаёт формат, например .png или .jpg.")]
    public string OutputPath { get; set; } = "";

    [Option("stop-words", HelpText = "Путь к TXT со стоп-словами вместо стандартного списка, по одному на строку.")]
    public string StopWordsPath { get; set; } = Path.Combine(AppContext.BaseDirectory, "stopwords.txt");

    [Option("font", HelpText = "Название шрифта.")]
    public string Font { get; set; } = Defaults.FontFamily;

    [Option("min-font-size", HelpText = "Минимальный размер шрифта в пикселях.")]
    public float MinFontSize { get; set; } = Defaults.MinFontSize;

    [Option("max-font-size", HelpText = "Максимальный размер шрифта в пикселях.")]
    public float MaxFontSize { get; set; } = Defaults.MaxFontSize;

    [Option("width", HelpText = "Ширина изображения в пикселях.")]
    public int Width { get; set; } = Defaults.ImageWidth;

    [Option("height", HelpText = "Высота изображения в пикселях.")]
    public int Height { get; set; } = Defaults.ImageHeight;

    [Option("color-strategy", HelpText = "Расцветка слов: cyclic (по умолчанию), random или gradient.")]
    public string ColorStrategy { get; set; } = "cyclic";

    [Option("colors", HelpText = "Цвета слов через запятую, например «Teal,#FF8800».")]
    public string? Colors { get; set; }

    [Option("background", HelpText = "Цвет фона, например White или #FFFFFF.")]
    public string? Background { get; set; }

    /// <summary>
    /// Проверяет параметры изображения и преобразует их в настройки облака.
    /// </summary>
    public WordCloudSettings ToSettings()
    {
        if (Width <= 0 || Height <= 0)
            throw new ArgumentException("Ширина и высота изображения должны быть положительными.");

        if (!float.IsFinite(MinFontSize) || !float.IsFinite(MaxFontSize) || MinFontSize <= 0 || MaxFontSize < MinFontSize)
            throw new ArgumentException("Размеры шрифта должны быть положительными, минимум не может превышать максимум.");

        if (string.IsNullOrWhiteSpace(Font))
            throw new ArgumentException("Укажите название шрифта.");

        return Defaults with
        {
            FontFamily = Font.Trim(),
            MinFontSize = MinFontSize,
            MaxFontSize = MaxFontSize,
            ImageWidth = Width,
            ImageHeight = Height,
            TextColors = Colors?.Split(',').Select(ParseColor).ToArray() ?? Defaults.TextColors,
            BackgroundColor = Background is null ? Defaults.BackgroundColor : ParseColor(Background)
        };
    }

    private static Color ParseColor(string value)
    {
        var name = value.Trim();
        if (name.Length == 7 && name[0] == '#' &&
            int.TryParse(name.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var rgb))
            return Color.FromArgb(255, Color.FromArgb(rgb));

        var color = Color.FromName(name);
        if (color.IsKnownColor)
            return color;

        throw new ArgumentException($"Неизвестный цвет «{name}». Укажите название цвета или код #RRGGBB.");
    }
}
