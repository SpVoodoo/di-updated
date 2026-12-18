using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Сохраняет готовое изображение облака.
/// </summary>
public interface IImageSaver
{
    /// <summary>
    /// Записывает изображение в файл по заданному пути.
    /// </summary>
    void Save(Bitmap image, string outputPath);
}
