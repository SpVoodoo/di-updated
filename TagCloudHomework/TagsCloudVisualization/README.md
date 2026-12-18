# Примеры облаков слов

Для запуска нужны Windows и .NET 10. Выполняй команды из папки `TagCloudHomework`. В каждом TXT-файле записи идут по одному слову на строку.

**Пример 1.** [cloud.txt](../Examples/Texts/cloud.txt) · Arial, 16–64 px, 800 × 600, чёрный текст на белом фоне.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/cloud.txt -o Examples/Images/default.png
```

[Облако с настройками по умолчанию](../Examples/Images/default.png)

**Пример 2.** [cloud.txt](../Examples/Texts/cloud.txt) · Georgia, 16–64 px, 800 × 600, 7 цветов на лавандовом фоне.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/cloud.txt -o Examples/Images/colored.png --font Georgia --colors "DarkSlateBlue,Teal,Crimson,RoyalBlue,Sienna,DarkMagenta,DarkGreen" --background Lavender
```

[Облако с цветным текстом и фоном](../Examples/Images/colored.png)

**Пример 3.** [space.txt](../Examples/Texts/space.txt) · Arial, 26–52 px до масштабирования, 440 × 320. Параметр `--stop-words` заменяет [стандартный список](stopwords.txt) [своим списком](../Examples/Texts/stopwords.txt).

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/space.txt -o Examples/Images/compact.png --width 440 --height 320 --min-font-size 26 --max-font-size 52 --stop-words Examples/Texts/stopwords.txt
```

[Компактное облако](../Examples/Images/compact.png)

Справка по параметрам — `dotnet run --project TagsCloudVisualization.Cli -- --help`.
