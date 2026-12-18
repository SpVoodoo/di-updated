using System.Drawing;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class ArchimedeanSpiralTests
{
    [Test]
    public void GetOffsets_SameSize_ResumesAfterLastReturnedPosition()
    {
        var size = new Size(20, 10);
        var spiral = new ArchimedeanSpiral();
        var expected = new ArchimedeanSpiral().GetOffsets(size).Take(100).ToArray();

        var first = spiral.GetOffsets(size).Take(50).ToArray();
        var second = spiral.GetOffsets(size).Take(50).ToArray();

        Assert.That(first.Concat(second), Is.EqualTo(expected));
    }

    [Test]
    public void GetOffsets_DifferentSize_StartsAtCenter()
    {
        var spiral = new ArchimedeanSpiral();
        spiral.GetOffsets(new Size(20, 10)).First(offset => offset != Point.Empty);

        var first = spiral.GetOffsets(new Size(10, 20)).First();

        Assert.That(first, Is.EqualTo(Point.Empty));
    }
}
