using System.Drawing;
using System.Runtime.Versioning;
using Autofac;
using TagsCloudVisualization.Application;
using TagsCloudVisualization.TextProcessing;
using TagsCloudVisualization.TextProcessing.Readers;

namespace TagsCloudVisualization.Cli;

/// <summary>
/// Регистрирует зависимости генератора облака слов для консольного клиента.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public static class ContainerConfig
{
    /// <summary>
    /// Создаёт контейнер для выбранных стоп-слов и алгоритма расцветки.
    /// </summary>
    public static IContainer Build(string stopWordsPath, string colorStrategy)
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<TextFileWordsReader>().As<IWordsReader>().InstancePerLifetimeScope();
        builder.RegisterType<WordsReaderResolver>().InstancePerLifetimeScope();
        builder.RegisterType<WordNormalizer>().As<IWordPreprocessingStep>();
        builder.Register(context =>
        {
            var reader = context.Resolve<WordsReaderResolver>().Resolve(stopWordsPath);
            return new StopWordFilter(reader.ReadWords(stopWordsPath));
        }).As<IWordPreprocessingStep>();
        builder.RegisterType<WordProcessor>().As<IWordProcessor>();

        builder.RegisterType<ArchimedeanSpiral>().As<ICandidatePositionSource>();
        builder.RegisterType<PlacedWordList>().As<IPlacedWords>();
        builder.RegisterType<FontSizeCalculator>().As<IFontSizeCalculator>();
        builder.RegisterType<WordMeasurer>().As<IWordMeasurer>().InstancePerLifetimeScope();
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
