using System.Drawing;
using System.Runtime.Versioning;
using Autofac;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Sources;

namespace TagsCloudVisualization.Cli;

/// <summary>
/// Регистрирует зависимости генератора облака слов для консольного клиента.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public static class ContainerConfig
{
    /// <summary>
    /// Создаёт контейнер с заданным файлом стоп-слов и настройками изображения.
    /// </summary>
    public static IContainer Build(string stopWordsPath, WordCloudSettings settings)
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<TextFileWordSource>().As<IWordSource>().InstancePerLifetimeScope();
        builder.RegisterType<WordNormalizer>().As<IWordPreprocessingStep>();
        builder.Register(context => new StopWordFilter(context.Resolve<IWordSource>().ReadWords(stopWordsPath)))
            .As<IWordPreprocessingStep>();
        builder.RegisterType<WordProcessor>();

        builder.RegisterType<ArchimedeanSpiral>().As<ICandidatePositionSource>();
        builder.RegisterType<PlacedWordList>().As<IPlacedWords>();
        builder.Register(_ => new FontSizeCalculator(settings.MinFontSize, settings.MaxFontSize))
            .As<IFontSizeCalculator>();
        builder.Register(_ => new WordMeasurer(settings.FontFamily))
            .As<IWordMeasurer>()
            .InstancePerLifetimeScope();
        builder.RegisterType<CircularCloudLayouter>()
            .As<ICloudLayouter>()
            .WithParameter(TypedParameter.From(Point.Empty))
            .InstancePerLifetimeScope();

        builder.RegisterType<PngCloudLayoutRenderer>().As<ICloudLayoutRenderer>();
        builder.RegisterType<WordCloudGenerator>();
        return builder.Build();
    }
}
