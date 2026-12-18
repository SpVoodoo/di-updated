using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Определяет цвет слова на основе палитры облака.
/// </summary>
public interface IWordColorStrategy
{
    /// <summary>
    /// Возвращает цвет по слову, его индексу в раскладке и настройкам облака.
    /// </summary>
    Color GetColor(PlacedWord word, int index, WordCloudSettings settings);
}
