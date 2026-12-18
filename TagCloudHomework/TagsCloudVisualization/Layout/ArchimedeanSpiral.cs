using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Перебирает смещения по архимедовой спирали, запоминая позицию для каждого размера слова.
/// </summary>
public sealed class ArchimedeanSpiral : ICandidatePositionSource
{
    private const double AngleStep = 0.1;
    private const double RadiusGrowth = 1.0;

    private readonly SpiralCursorCache cursorCache = new();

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
            // При выходе из foreach сохраняем следующий угол один раз за весь поиск.
            cursorCache.Remember(size, angle);
        }
    }
}
