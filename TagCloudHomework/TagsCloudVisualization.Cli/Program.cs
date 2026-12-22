using System.Drawing;
using System.Runtime.InteropServices;
using Autofac;
using Autofac.Core;
using CommandLine;
using TagsCloudVisualization.Application;

namespace TagsCloudVisualization.Cli;

internal static class Program
{
    /// <summary>
    /// Разбирает аргументы командной строки и запускает генерацию облака.
    /// </summary>
    private static int Main(string[] args)
    {
        return Parser.Default.ParseArguments<CliOptions>(args).MapResult(
            Run,
            errors => errors.Any(error => error is HelpRequestedError or VersionRequestedError) ? 0 : 1);
    }

    private static int Run(CliOptions options)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            Console.Error.WriteLine("Рендерер использует System.Drawing.Common и работает на Windows.");
            return 1;
        }

        try
        {
            var inputPath = Path.GetFullPath(options.InputPath);
            var outputPath = Path.GetFullPath(options.OutputPath);
            var stopWordsPath = Path.GetFullPath(options.StopWordsPath);
            ValidatePaths(inputPath, outputPath, stopWordsPath);

            var settings = options.ToSettings();
            using var font = new FontFamily(settings.FontFamily);
            if (!font.IsStyleAvailable(FontStyle.Regular))
                throw new ArgumentException($"Шрифт «{settings.FontFamily}» не поддерживает обычное начертание.");

            using var container = ContainerConfig.Build(stopWordsPath, options.ColorStrategy);
            using var scope = container.BeginLifetimeScope();
            var generator = scope.Resolve<WordCloudGenerator>();
            var savedPath = generator.Generate(inputPath, outputPath, settings);
            Console.WriteLine($"Облако сохранено в файл {savedPath}");
            return 0;
        }
        catch (DependencyResolutionException error) when (
            error.GetBaseException() is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Console.Error.WriteLine(error.GetBaseException().Message);
            return 1;
        }
        catch (Exception error) when (error is ArgumentException or IOException
                                        or UnauthorizedAccessException or ExternalException or NotSupportedException)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }

    private static void ValidatePaths(string inputPath, string outputPath, string stopWordsPath)
    {
        if (!File.Exists(inputPath))
            throw new FileNotFoundException($"Не найден исходный файл «{inputPath}».");
        if (!File.Exists(stopWordsPath))
            throw new FileNotFoundException($"Не найден файл стоп-слов «{stopWordsPath}».");
        if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(stopWordsPath, outputPath, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Путь к изображению должен отличаться от путей к тексту и стоп-словам.");
    }
}
