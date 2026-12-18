using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Задаёт порядок перебора позиций относительно центра одного облака.
/// </summary>
public interface ICandidatePositionSource
{
    /// <summary>
    /// Возвращает смещения для слова заданного размера в порядке проверки.
    /// Источник может пропускать уже проверенные позиции для этого размера.
    /// </summary>
    IEnumerable<Point> GetOffsets(Size size);
}
