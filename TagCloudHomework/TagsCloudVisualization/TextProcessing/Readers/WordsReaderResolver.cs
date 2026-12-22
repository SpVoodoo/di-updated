namespace TagsCloudVisualization.TextProcessing.Readers;

/// <summary>
/// Выбирает обработчик по расширению файла.
/// </summary>
public sealed class WordsReaderResolver(IEnumerable<IWordsReader> readers)
{
    /// <summary>
    /// Возвращает первый обработчик, поддерживающий формат файла.
    /// </summary>
    /// <exception cref="NotSupportedException">Для файла нет подходящего обработчика.</exception>
    public IWordsReader Resolve(string path) =>
        readers.FirstOrDefault(reader => reader.CanRead(path))
        ?? throw new NotSupportedException($"Не поддерживается формат файла «{path}».");
}
