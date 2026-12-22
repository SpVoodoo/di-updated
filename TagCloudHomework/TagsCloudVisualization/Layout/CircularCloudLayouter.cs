using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Размещает слова вокруг заданного центра, пропуская занятые позиции.
/// </summary>
public class CircularCloudLayouter : ICloudLayouter, IDisposable
{
    private readonly Point center;
    private readonly ICandidatePositionSource positionSource;
    private readonly IPlacedWords placedWords;
    private readonly IFontSizeCalculator fontSizeCalculator;
    private readonly IWordMeasurer wordMeasurer;
    private readonly IDisposable? ownedMeasurer;

    /// <summary>
    /// Создаёт раскладчик, который ищет свободное место по архимедовой спирали.
    /// </summary>
    public CircularCloudLayouter(Point center)
        : this(center, new ArchimedeanSpiral(), new PlacedWordList(), new FontSizeCalculator(), new WordMeasurer())
    {
        ownedMeasurer = wordMeasurer as IDisposable;
    }

    /// <summary>
    /// Порядок проверки позиций задаёт <paramref name="positionSource"/>.
    /// За освобождение переданного измерителя отвечает вызывающий код.
    /// </summary>
    public CircularCloudLayouter(
        Point center,
        ICandidatePositionSource positionSource,
        IPlacedWords placedWords,
        IFontSizeCalculator fontSizeCalculator,
        IWordMeasurer wordMeasurer)
    {
        this.center = center;
        this.positionSource = positionSource;
        this.placedWords = placedWords;
        this.fontSizeCalculator = fontSizeCalculator;
        this.wordMeasurer = wordMeasurer;
    }

    /// <summary>
    /// Освобождает измеритель, созданный самим раскладчиком.
    /// </summary>
    public void Dispose()
    {
        ownedMeasurer?.Dispose();
    }

    /// <inheritdoc />
    public IReadOnlyList<PlacedWord> PlacedWords => placedWords.Words;

    /// <inheritdoc />
    public IReadOnlyList<PlacedWord> Arrange(IReadOnlyList<WordFrequency> frequencies, WordCloudSettings settings)
    {
        settings.Validate();
        placedWords.Clear();
        positionSource.Reset();

        if (frequencies.Count == 0)
            return [];

        var minFrequency = frequencies.Min(entry => entry.Frequency);
        var maxFrequency = frequencies.Max(entry => entry.Frequency);
        var orderedWords = frequencies.OrderByDescending(entry => entry.Frequency)
            .ThenBy(entry => entry.Word, StringComparer.Ordinal);

        foreach (var (word, frequency) in orderedWords)
        {
            var fontSize = fontSizeCalculator.Calculate(frequency, minFrequency, maxFrequency, settings);
            var measuredSize = wordMeasurer.Measure(word, settings.FontFamily, fontSize);
            PutNextWord(word, fontSize, measuredSize);
        }

        return PlacedWords.ToArray();
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">Источник позиций исчерпан, а свободное место не найдено.</exception>
    public PlacedWord PutNextWord(string text, float fontSize, Size measuredSize)
    {
        if (measuredSize.Width <= 0 || measuredSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(measuredSize), measuredSize, "Высота и ширина измеренного слова должны быть больше 0.");
        }

        foreach (var offset in positionSource.GetOffsets(measuredSize))
        {
            var word = TryPlaceWord(text, fontSize, measuredSize, offset);
            if (word is not null)
                return word;
        }

        throw new InvalidOperationException("Источник позиций исчерпан, свободное место для слова не найдено.");
    }

    private PlacedWord? TryPlaceWord(string text, float fontSize, Size measuredSize, Point offset)
    {
        var location = new Point(
            center.X + offset.X - measuredSize.Width / 2,
            center.Y + offset.Y - measuredSize.Height / 2);
        var bounds = new Rectangle(location, measuredSize);

        if (placedWords.Intersects(bounds))
            return null;

        var word = new PlacedWord(text, fontSize, bounds);
        placedWords.Add(word);
        return word;
    }
}
