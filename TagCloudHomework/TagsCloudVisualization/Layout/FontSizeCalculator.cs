namespace TagsCloudVisualization;

/// <summary>
/// Линейно распределяет размеры шрифта между заданными границами.
/// </summary>
public sealed class FontSizeCalculator : IFontSizeCalculator
{
    internal const float DefaultMinFontSize = 16f;
    internal const float DefaultMaxFontSize = 64f;

    private readonly float minFontSize;
    private readonly float maxFontSize;

    /// <summary>
    /// Задаёт минимальный и максимальный размеры шрифта в пикселях.
    /// </summary>
    public FontSizeCalculator(float minFontSize = DefaultMinFontSize, float maxFontSize = DefaultMaxFontSize)
    {
        if (!float.IsFinite(minFontSize) || minFontSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(minFontSize));

        if (!float.IsFinite(maxFontSize) || maxFontSize < minFontSize)
            throw new ArgumentOutOfRangeException(nameof(maxFontSize));

        this.minFontSize = minFontSize;
        this.maxFontSize = maxFontSize;
    }

    /// <inheritdoc />
    public float Calculate(int frequency, int minFrequency, int maxFrequency)
    {
        var weight = maxFrequency == minFrequency
            ? 0.5
            : (frequency - (double)minFrequency) / (maxFrequency - (double)minFrequency);

        return (float)(minFontSize + weight * (maxFontSize - (double)minFontSize));
    }
}
