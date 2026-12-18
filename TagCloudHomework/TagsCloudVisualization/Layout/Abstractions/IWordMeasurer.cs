using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Измеряет слово с учётом семейства и размера шрифта.
/// </summary>
public interface IWordMeasurer
{
    /// <summary>
    /// Возвращает ширину и высоту слова в пикселях.
    /// </summary>
    Size Measure(string word, string fontFamily, float fontSize);
}
