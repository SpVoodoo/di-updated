using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Хранит размещённые слова одного облака и позволяет проверять пересечения.
/// </summary>
public interface IPlacedWords
{
    /// <summary>
    /// Возвращает размещённые слова в порядке добавления.
    /// </summary>
    IReadOnlyList<PlacedWord> Words { get; }

    /// <summary>
    /// Удаляет все размещённые слова.
    /// </summary>
    void Clear();

    /// <summary>
    /// Проверяет, пересекается ли заданный прямоугольник с прямоугольником уже размещённого слова.
    /// Касание границ не считается пересечением.
    /// </summary>
    bool Intersects(Rectangle candidate);

    /// <summary>
    /// Сохраняет размещённое слово.
    /// </summary>
    void Add(PlacedWord word);
}
