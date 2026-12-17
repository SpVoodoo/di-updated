using System.Drawing;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CircularCloudLayouterTests
{
    private const float FontSize = 12f;
    private ICloudLayouter layouter = null!;

    [SetUp]
    public void SetUp()
    {
        layouter = new CircularCloudLayouter(new Point(100, 100));
    }

    [TearDown]
    public void SaveLayoutOnFailure()
    {
        var testContext = TestContext.CurrentContext;
        if (testContext.Result.Outcome.Status != TestStatus.Failed || !OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            return;

        var outputDirectory = Directory.CreateDirectory(Path.Combine(testContext.WorkDirectory, "failed-layouts"));
        var outputPath = Path.Combine(outputDirectory.FullName, $"{testContext.Test.MethodName}-{Guid.NewGuid():N}.png");
        new PngCloudLayoutRenderer().Save(layouter.PlacedWords.Select(word => word.Bounds), outputPath);
        TestContext.Out.WriteLine($"Tag cloud visualization saved to file {outputPath}");
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void PutNextWord_NonPositiveDimension_ThrowsArgumentOutOfRangeException(int width, int height)
    {
        var measuredSize = new Size(width, height);

        TestDelegate placeWord = () => layouter.PutNextWord("кот", FontSize, measuredSize);

        Assert.That(placeWord, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void PutNextWord_FirstWord_IsCenteredAtCloudCenter()
    {
        var center = new Point(100, 200);
        var measuredSize = new Size(20, 10);
        layouter = new CircularCloudLayouter(center);

        var word = layouter.PutNextWord("кот", FontSize, measuredSize);

        Assert.That(word.Bounds, Is.EqualTo(new Rectangle(90, 195, 20, 10)));
    }

    [Test]
    public void PutNextWord_TwoWords_DoNotIntersect()
    {
        var measuredSize = new Size(20, 10);
        var firstWord = layouter.PutNextWord("кот", FontSize, measuredSize);

        var secondWord = layouter.PutNextWord("пёс", FontSize, measuredSize);

        Assert.That(secondWord.Bounds.IntersectsWith(firstWord.Bounds), Is.False);
    }

    [Test]
    public void PutNextWord_WithCustomDependencies_StoresWordAtFirstFreePosition()
    {
        var center = new Point(100, 100);
        var positionSource = new FixedPositionSource(Point.Empty, new Point(40, 0));
        var placedWords = new PlacedWordList();
        layouter = new CircularCloudLayouter(center, positionSource, placedWords);
        var measuredSize = new Size(10, 10);
        var firstWord = layouter.PutNextWord("кот", FontSize, measuredSize);
        var expectedWord = new PlacedWord("пёс", 18f, new Rectangle(135, 95, 10, 10));

        var secondWord = layouter.PutNextWord("пёс", 18f, measuredSize);

        Assert.That(secondWord, Is.EqualTo(expectedWord));
        Assert.That(layouter.PlacedWords, Is.EqualTo(new[] { firstWord, expectedWord }));
        Assert.That(placedWords.Intersects(expectedWord.Bounds), Is.True);
    }

    [Test]
    public void PutNextWord_WhenAllCandidatesAreOccupied_ThrowsInvalidOperationException()
    {
        var positionSource = new FixedPositionSource(Point.Empty);
        layouter = new CircularCloudLayouter(Point.Empty, positionSource, new PlacedWordList());
        var measuredSize = new Size(10, 10);
        layouter.PutNextWord("кот", FontSize, measuredSize);

        TestDelegate placeWord = () => layouter.PutNextWord("пёс", FontSize, measuredSize);

        Assert.That(placeWord, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void PutNextWord_ManyWordsOfDifferentSizes_DoNotIntersect()
    {
        const int wordCount = 30;
        var random = new Random(42);
        var sizes = Enumerable.Range(0, wordCount)
            .Select(_ => new Size(random.Next(5, 31), random.Next(5, 31)))
            .ToArray();

        var words = sizes.Select((size, index) => layouter.PutNextWord($"слово-{index}", FontSize, size)).ToArray();

        for (var i = 0; i < words.Length; i++)
        {
            for (var j = i + 1; j < words.Length; j++)
            {
                Assert.That(words[i].Bounds.IntersectsWith(words[j].Bounds), Is.False,
                    $"Word {words[i].Text} {words[i].Bounds} intersects word {words[j].Text} {words[j].Bounds}.");
            }
        }
    }

    [Test]
    public void PutNextWord_EqualSizedWords_CloudHasComparableWidthAndHeight()
    {
        var measuredSize = new Size(10, 10);
        const int wordCount = 100;

        var rectangles = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var bounds = rectangles.Aggregate(Rectangle.Union);
        var aspectRatio = bounds.Width / (double)bounds.Height;
        Assert.That(aspectRatio, Is.InRange(0.5, 2.0));
    }

    [Test]
    public void PutNextWord_EqualSizedWords_CloudStaysNearRequestedCenter()
    {
        var center = new Point(100, 200);
        var measuredSize = new Size(10, 10);
        const int wordCount = 100;
        var maxDistance = measuredSize.Width;
        layouter = new CircularCloudLayouter(center);

        var rectangles = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var bounds = rectangles.Aggregate(Rectangle.Union);
        var offsetX = bounds.Left + bounds.Width / 2.0 - center.X;
        var offsetY = bounds.Top + bounds.Height / 2.0 - center.Y;
        var distance = Math.Sqrt(offsetX * offsetX + offsetY * offsetY);
        Assert.That(distance, Is.LessThanOrEqualTo(maxDistance));
    }

    [Test]
    public void PutNextWord_EqualSizedWords_CloudFillsAtLeastHalfOfItsBounds()
    {
        const int wordCount = 100;
        var measuredSize = new Size(10, 10);

        var rectangles = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var bounds = rectangles.Aggregate(Rectangle.Union);
        var occupiedArea = rectangles.Sum(rectangle => rectangle.Width * rectangle.Height);
        var boundsArea = (double)bounds.Width * bounds.Height;
        Assert.That(occupiedArea / boundsArea, Is.GreaterThanOrEqualTo(0.5));
    }

    private sealed class FixedPositionSource(params Point[] offsets) : ICandidatePositionSource
    {
        public IEnumerable<Point> GetOffsets() => offsets;
    }
}
