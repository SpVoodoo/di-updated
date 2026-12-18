using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Перебирает позиции по архимедовой спирали. Для слов одинакового размера
/// запоминает угол, с которого можно продолжить поиск.
/// </summary>
public sealed class ArchimedeanSpiral : ICandidatePositionSource
{
    private const double AngleStep = 0.1;
    private const double RadiusGrowth = 1.0;

    private SpiralCursorCache cursorCache = new();

    /// <inheritdoc />
    public void Reset() => cursorCache = new SpiralCursorCache();

    /// <inheritdoc />
    public IEnumerable<Point> GetOffsets(Size size)
    {
        var angle = cursorCache.GetStartAngle(size);
        try
        {
            while (true)
            {
                var radius = RadiusGrowth * angle;
                var offset = new Point(
                    (int)Math.Round(radius * Math.Cos(angle)),
                    (int)Math.Round(radius * Math.Sin(angle)));
                angle += AngleStep;
                yield return offset;
            }
        }
        finally
        {
            // Раскладчик прерывает перебор на первой свободной позиции, поэтому сохраняем угол в finally.
            cursorCache.Remember(size, angle);
        }
    }
}
