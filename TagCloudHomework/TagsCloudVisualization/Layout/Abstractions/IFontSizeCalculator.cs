using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Определяет размер шрифта слова по его частоте в облаке.
/// </summary>
public interface IFontSizeCalculator
{
    /// <summary>
    /// Возвращает размер шрифта в пикселях с учётом диапазона частот.
    /// </summary>
    float Calculate(int frequency, int minFrequency, int maxFrequency, WordCloudSettings settings);
}
