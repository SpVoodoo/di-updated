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
    /// Создаёт контейнер для выбранных стоп-слов, параметров изображения и алгоритма расцветки.
    /// </summary>
    public static IContainer Build(string stopWordsPath, WordCloudSettings settings, string colorStrategy)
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

        builder.RegisterType<CyclicColorStrategy>().Named<IWordColorStrategy>("cyclic");
        builder.RegisterType<RandomColorStrategy>().Named<IWordColorStrategy>("random");
        builder.RegisterType<GradientColorStrategy>().Named<IWordColorStrategy>("gradient");
        var strategyName = colorStrategy.Trim().ToLowerInvariant();
        builder.Register(context => context.ResolveOptionalNamed<IWordColorStrategy>(strategyName)
            ?? throw new ArgumentException($"Неизвестный алгоритм расцветки «{colorStrategy}»."));

        builder.RegisterType<BitmapImageSaver>().As<IImageSaver>();
        builder.RegisterType<CloudLayoutRenderer>().As<ICloudLayoutRenderer>();
        builder.RegisterType<WordCloudGenerator>();
        return builder.Build();
    }
}
