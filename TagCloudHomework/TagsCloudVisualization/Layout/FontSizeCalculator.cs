using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Размер шрифта линейно зависит от частоты слова.
/// Если все слова встречаются одинаково часто, используется середина заданного диапазона.
/// </summary>
public sealed class FontSizeCalculator : IFontSizeCalculator
{
    /// <inheritdoc />
    public float Calculate(int frequency, int minFrequency, int maxFrequency, WordCloudSettings settings)
    {
        var weight = maxFrequency == minFrequency
            ? 0.5
            : (frequency - (double)minFrequency) / (maxFrequency - (double)minFrequency);

        return (float)(settings.MinFontSize + weight * (settings.MaxFontSize - (double)settings.MinFontSize));
    }
}
