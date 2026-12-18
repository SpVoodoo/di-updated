using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Последовательно размещает слова в облаке.
/// </summary>
public interface ICloudLayouter
{
    /// <summary>
    /// Слова текущей раскладки в порядке размещения.
    /// </summary>
    IReadOnlyList<PlacedWord> PlacedWords { get; }

    /// <summary>
    /// Создаёт новую раскладку, размещая слова в порядке убывания частоты.
    /// Последующие вызовы не изменяют возвращённый список.
    /// </summary>
    IReadOnlyList<PlacedWord> Arrange(IReadOnlyDictionary<string, int> frequencies, WordCloudSettings settings);

    /// <summary>
    /// Добавляет слово в текущую раскладку на первое свободное место подходящего размера.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Измеренная ширина или высота меньше либо равна нулю.</exception>
    PlacedWord PutNextWord(string text, float fontSize, Size measuredSize);
}
