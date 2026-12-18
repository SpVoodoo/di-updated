using System.Drawing;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CircularCloudLayouterTests
{
    private const float FontSize = 12f;
    private static readonly Point DefaultCenter = new(100, 100);
    private CircularCloudLayouter? layouter;

    [TearDown]
    public void SaveLayoutOnFailure()
    {
        using var currentLayouter = layouter;
        layouter = null;

        var testContext = TestContext.CurrentContext;
        if (currentLayouter is null || testContext.Result.Outcome.Status != TestStatus.Failed ||
            !OperatingSystem.IsWindowsVersionAtLeast(6, 1))
            return;

        var outputDirectory = Directory.CreateDirectory(Path.Combine(testContext.WorkDirectory, "failed-layouts"));
        var outputPath = Path.Combine(outputDirectory.FullName, $"{testContext.Test.MethodName}-{Guid.NewGuid():N}.png");
        var renderer = new CloudLayoutRenderer(new CyclicColorStrategy(), new BitmapImageSaver());
        renderer.RenderAndSave(currentLayouter.PlacedWords, outputPath, new WordCloudSettings());
        TestContext.Out.WriteLine($"Tag cloud visualization saved to file {outputPath}");
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void PutNextWord_NonPositiveDimension_ThrowsArgumentOutOfRangeException(int width, int height)
    {
        layouter = new CircularCloudLayouter(DefaultCenter);
        var measuredSize = new Size(width, height);

        TestDelegate placeWord = () => layouter.PutNextWord("кот", FontSize, measuredSize);

        Assert.That(placeWord, Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void PutNextWord_FirstWord_IsCenteredAtCloudCenter()
    {
        var center = new Point(100, 200);
        layouter = new CircularCloudLayouter(center);
        var measuredSize = new Size(20, 10);

        var word = layouter.PutNextWord("кот", FontSize, measuredSize);

        Assert.That(word.Bounds, Is.EqualTo(new Rectangle(90, 195, 20, 10)));
    }

    [Test]
    public void PutNextWord_TwoWords_DoNotIntersect()
    {
        layouter = new CircularCloudLayouter(DefaultCenter);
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
        using var measurer = new WordMeasurer();
        layouter = new CircularCloudLayouter(
            center, positionSource, placedWords, new FontSizeCalculator(), measurer);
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
        using var measurer = new WordMeasurer();
        layouter = new CircularCloudLayouter(
            Point.Empty, positionSource, new PlacedWordList(), new FontSizeCalculator(), measurer);
        var measuredSize = new Size(10, 10);
        layouter.PutNextWord("кот", FontSize, measuredSize);

        TestDelegate placeWord = () => layouter.PutNextWord("пёс", FontSize, measuredSize);

        Assert.That(placeWord, Throws.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void PutNextWord_ManyWordsOfDifferentSizes_DoNotIntersect()
    {
        layouter = new CircularCloudLayouter(DefaultCenter);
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
        layouter = new CircularCloudLayouter(DefaultCenter);
        const int wordCount = 100;
        var measuredSize = new Size(10, 10);

        var wordBounds = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var cloudBounds = wordBounds.Aggregate(Rectangle.Union);
        var aspectRatio = cloudBounds.Width / (double)cloudBounds.Height;
        Assert.That(aspectRatio, Is.InRange(0.5, 2.0));
    }

    [Test]
    public void PutNextWord_EqualSizedWords_CloudStaysNearRequestedCenter()
    {
        var center = new Point(100, 200);
        layouter = new CircularCloudLayouter(center);
        const int wordCount = 100;
        var measuredSize = new Size(10, 10);
        var maxDistance = measuredSize.Width;

        var wordBounds = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var cloudBounds = wordBounds.Aggregate(Rectangle.Union);
        var offsetX = cloudBounds.Left + cloudBounds.Width / 2.0 - center.X;
        var offsetY = cloudBounds.Top + cloudBounds.Height / 2.0 - center.Y;
        var distance = Math.Sqrt(offsetX * offsetX + offsetY * offsetY);
        Assert.That(distance, Is.LessThanOrEqualTo(maxDistance));
    }

    [Test]
    public void PutNextWord_EqualSizedWords_CloudFillsAtLeastHalfOfItsBounds()
    {
        layouter = new CircularCloudLayouter(DefaultCenter);
        const int wordCount = 100;
        var measuredSize = new Size(10, 10);

        var wordBounds = Enumerable.Range(0, wordCount)
            .Select(index => layouter.PutNextWord($"слово-{index}", FontSize, measuredSize).Bounds)
            .ToArray();

        var cloudBounds = wordBounds.Aggregate(Rectangle.Union);
        var occupiedArea = wordBounds.Sum(bounds => bounds.Width * bounds.Height);
        var cloudArea = (double)cloudBounds.Width * cloudBounds.Height;
        Assert.That(occupiedArea / cloudArea, Is.GreaterThanOrEqualTo(0.5));
    }

    private sealed class FixedPositionSource(params Point[] offsets) : ICandidatePositionSource
    {
        public void Reset() { }

        public IEnumerable<Point> GetOffsets(Size size) => offsets;
    }
}
