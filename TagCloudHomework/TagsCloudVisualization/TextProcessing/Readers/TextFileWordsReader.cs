namespace TagsCloudVisualization.TextProcessing.Readers;

/// <summary>
/// Читает текстовый файл со словами по одному на строку.
/// </summary>
public sealed class TextFileWordsReader : IWordsReader
{
    /// <inheritdoc />
    public bool CanRead(string path) =>
        string.Equals(Path.GetExtension(path), ".txt", StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public IEnumerable<string> ReadWords(string path) => File.ReadLines(path);
}
