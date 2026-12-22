namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Применяет шаги предобработки в заданном порядке и подсчитывает частоты слов.
/// </summary>
public sealed class WordProcessor(IEnumerable<IWordPreprocessingStep> steps) : IWordProcessor
{
    private readonly IWordPreprocessingStep[] preprocessingSteps = steps.ToArray();

    /// <inheritdoc />
    public IReadOnlyList<WordFrequency> Process(IEnumerable<string> words)
    {
        foreach (var step in preprocessingSteps)
            words = step.Apply(words);

        return words.CountBy(word => word, StringComparer.Ordinal)
            .Select(pair => new WordFrequency(pair.Key, pair.Value))
            .ToArray();
    }
}
