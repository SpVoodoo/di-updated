using System.Drawing;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization;

/// <summary>
/// Для каждого слова случайно выбирает один из цветов палитры.
/// </summary>
public sealed class RandomColorStrategy : IWordColorStrategy
{
    /// <inheritdoc />
    public Color GetColor(PlacedWord word, int index, WordCloudSettings settings) =>
        settings.TextColors[Random.Shared.Next(settings.TextColors.Count)];
}
