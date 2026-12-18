using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Хранит размещённые слова в списке и проверяет пересечения по их границам.
/// </summary>
public sealed class PlacedWordList : IPlacedWords
{
    private readonly List<PlacedWord> words = [];

    /// <inheritdoc />
    public IReadOnlyList<PlacedWord> Words => words.AsReadOnly();

    /// <inheritdoc />
    public void Clear() => words.Clear();

    /// <inheritdoc />
    public bool Intersects(Rectangle candidate)
    {
        return words.Any(word => word.Bounds.IntersectsWith(candidate));
    }

    /// <inheritdoc />
    public void Add(PlacedWord word)
    {
        words.Add(word);
    }
}
