using System.Drawing;

namespace TagsCloudVisualization.Tests;

internal sealed class FixedWordMeasurer : IWordMeasurer
{
    public Size MeasuredSize { get; } = new(20, 10);

    public Size Measure(string word, float fontSize) => MeasuredSize;
}
