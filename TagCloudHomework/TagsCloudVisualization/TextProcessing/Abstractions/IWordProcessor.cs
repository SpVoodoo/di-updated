namespace TagsCloudVisualization.TextProcessing;

/// <summary>
/// Обрабатывает слова и подсчитывает их частоты.
/// </summary>
public interface IWordProcessor
{
    /// <summary>
    /// Возвращает число вхождений каждого слова после предобработки.
    /// </summary>
    IReadOnlyList<WordFrequency> Process(IEnumerable<string> words);
}
