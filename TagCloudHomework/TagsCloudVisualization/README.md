# Примеры облаков слов

Для запуска нужны Windows и .NET 10. Выполняй команды из папки `TagCloudHomework`. Для исходного текста и стоп-слов программа выбирает обработчик по расширению каждого файла. Сейчас поддерживаются файлы `.txt` с одним словом на строку.

Без `-o` (`--output`) программа сохраняет облако в `cloud.png` в текущей папке. Расширение выходного файла определяет формат изображения. Поддерживаются PNG, JPEG, BMP, GIF и TIFF.

Параметры `--min-font-size` и `--max-font-size` задают размеры шрифта в пикселях до масштабирования. Если облако не помещается на холсте, программа пропорционально уменьшает его целиком.

Параметр `--colors` принимает названия цветов и коды `#RRGGBB` через запятую. Алгоритм выбирается через `--color-strategy`.

- `cyclic` (по умолчанию) - цвета палитры повторяются по кругу.
- `random` - для каждого слова программа случайно выбирает цвет из палитры.
- `gradient` - размер шрифта определяет цвет слова на градиенте. Минимальному размеру соответствует первый цвет палитры, максимальному - последний. Если оба размера совпадают, используется цвет из середины градиента.

**Пример 1.** [cloud.txt](../Examples/Texts/cloud.txt) · Arial, 16–64 px, 800 × 600, чёрный текст на белом фоне.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/cloud.txt -o Examples/Images/default.png
```

[Облако с настройками по умолчанию](../Examples/Images/default.png)

**Пример 2.** [cloud.txt](../Examples/Texts/cloud.txt) · Georgia, 16–64 px, 800 × 600, 7 цветов на бледно-фиолетовом фоне.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/cloud.txt -o Examples/Images/colored.png --font Georgia --colors "DarkSlateBlue,Teal,Crimson,RoyalBlue,Sienna,DarkMagenta,DarkGreen" --background Lavender
```

[Облако с цветным текстом и фоном](../Examples/Images/colored.png)

**Пример 3.** [space.txt](../Examples/Texts/space.txt) · Arial, 26–52 px до масштабирования, 440 × 320. Параметр `--stop-words` заменяет [стандартный список](stopwords.txt) [своим списком](../Examples/Texts/stopwords.txt).

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/space.txt -o Examples/Images/compact.png --width 440 --height 320 --min-font-size 26 --max-font-size 52 --stop-words Examples/Texts/stopwords.txt
```

[Компактное облако](../Examples/Images/compact.png)

**Пример 4.** [space.txt](../Examples/Texts/space.txt) · Градиент от бирюзового через фиолетовый к красному.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/space.txt -o Examples/Images/gradient.png --color-strategy gradient --colors "#165E66,#6348A3,#C23546" --background "#FFF9EF"
```

[Облако с градиентом по размеру шрифта](../Examples/Images/gradient.png)

**Пример 5.** [cloud.txt](../Examples/Texts/cloud.txt) · Случайная расцветка на тёмном фоне, JPEG. При повторном запуске цвета могут измениться.

```powershell
dotnet run --project TagsCloudVisualization.Cli -- -i Examples/Texts/cloud.txt -o Examples/Images/random.jpg --color-strategy random --colors "#F8DB88,#76E4CC,#C9B6FF,#FF9F9F" --background "#182338"
```

[Облако со случайной расцветкой](../Examples/Images/random.jpg)

Справка по параметрам — `dotnet run --project TagsCloudVisualization.Cli -- --help`.
