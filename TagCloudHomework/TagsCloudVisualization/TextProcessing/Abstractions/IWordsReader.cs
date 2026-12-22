namespace TagsCloudVisualization.TextProcessing.Readers;

/// <summary>
/// Предоставляет слова из входного файла.
/// </summary>
public interface IWordsReader
{
    /// <summary>
    /// Возвращает последовательность слов из файла по указанному пути.
    /// </summary>
    IEnumerable<string> ReadWords(string path);
}
