namespace TagsCloudVisualization.TextProcessing.Readers;

/// <summary>
/// Читает текстовый файл со словами по одному на строку.
/// </summary>
public sealed class TextFileWordsReader : IWordsReader
{
    /// <inheritdoc />
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
