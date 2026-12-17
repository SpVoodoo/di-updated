using System.Drawing;
using System.Runtime.Versioning;

namespace TagsCloudVisualization;

/// <summary>
/// Подбирает размер шрифта по частоте, измеряет слова и размещает их в облаке.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public sealed class WordCloudLayout(Func<Point, ICloudLayouter> createLayouter)
{
    /// <summary>
    /// Создаёт новую раскладку, начиная с самых частых слов.
    /// </summary>
    public IReadOnlyList<PlacedWord> Arrange(
        IReadOnlyDictionary<string, int> frequencies,
        Point center,
        string fontFamily,
        float minFontSize,
        float maxFontSize)
    {
        if (!float.IsFinite(minFontSize) || minFontSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(minFontSize));

        if (!float.IsFinite(maxFontSize) || maxFontSize < minFontSize)
            throw new ArgumentOutOfRangeException(nameof(maxFontSize));

        if (frequencies.Count == 0)
            return [];

        var minFrequency = frequencies.Values.Min();
        var maxFrequency = frequencies.Values.Max();
        var layouter = createLayouter(center);

        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        var orderedWords = frequencies.OrderByDescending(entry => entry.Value)
            .ThenBy(entry => entry.Key, StringComparer.Ordinal);

        foreach (var (word, frequency) in orderedWords)
        {
            var fontSize = CalculateFontSize(frequency, minFrequency, maxFrequency, minFontSize, maxFontSize);
            var measuredSize = MeasureWord(graphics, word, fontFamily, fontSize);
            layouter.PutNextWord(word, fontSize, measuredSize);
        }

        return layouter.PlacedWords;
    }

    private static float CalculateFontSize(
        int frequency,
        int minFrequency,
        int maxFrequency,
        float minFontSize,
        float maxFontSize)
    {
        var weight = maxFrequency == minFrequency
            ? 0.5
            : (frequency - (double)minFrequency) / (maxFrequency - (double)minFrequency);

        return (float)(minFontSize + weight * (maxFontSize - (double)minFontSize));
    }

    private static Size MeasureWord(Graphics graphics, string word, string fontFamily, float fontSize)
    {
        using var font = new Font(fontFamily, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
        return Size.Ceiling(graphics.MeasureString(word, font));
    }
}
