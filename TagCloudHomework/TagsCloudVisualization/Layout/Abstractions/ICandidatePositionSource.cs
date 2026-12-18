using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Задаёт порядок перебора позиций относительно центра облака.
/// </summary>
public interface ICandidatePositionSource
{
    /// <summary>
    /// Сбрасывает состояние поиска перед раскладкой нового облака.
    /// </summary>
    void Reset();

    /// <summary>
    /// Возвращает смещения для слова заданного размера в порядке проверки.
    /// Источник может пропускать уже проверенные позиции для этого размера.
    /// </summary>
    IEnumerable<Point> GetOffsets(Size size);
}
