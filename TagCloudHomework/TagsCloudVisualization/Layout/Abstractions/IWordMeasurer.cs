using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Определяет, сколько места занимает слово при заданном размере шрифта.
/// </summary>
public interface IWordMeasurer
{
    /// <summary>
    /// Возвращает ширину и высоту слова в пикселях.
    /// </summary>
    Size Measure(string word, float fontSize);
}
