using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Перебирает цвета палитры по кругу.
/// </summary>
public sealed class CyclicColorStrategy : IWordColorStrategy
{
    /// <inheritdoc />
    public Color GetColor(PlacedWord word, int index, WordCloudSettings settings) =>
        settings.TextColors[index % settings.TextColors.Count];
}
