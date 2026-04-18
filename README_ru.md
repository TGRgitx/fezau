# FEZAssetsUnpacker (fezau)

#[English version](README.md)

Архиватор для работы с проприетарным форматом .pak файлов игры FEZ.

## Возможности

- Распаковка .pak архивов
- Запаковка файлов в .pak формат
- Извлечение списка файлов с сохранением порядка
- Анализ структуры архива

## Использование

### Распаковка архива

```bash
fezau <archive.pak> <output_directory>
```

Пример:
```bash
fezau Essentials.pak Extract/Essentials
```

### Запаковка файлов

```bash
fezau -p <input_directory> <output.pak> [order_file.txt]
```

Пример:
```bash
fezau -p Extract/Essentials NewArchive.pak
```

Для точного воспроизведения оригинального архива используйте файл порядка:
```bash
fezau -p Extract/Essentials NewArchive.pak essentials_order.txt
```

### Извлечение списка файлов

```bash
fezau -l <archive.pak> <output.txt>
```

Пример:
```bash
fezau -l Essentials.pak essentials_order.txt
```

Этот список можно использовать при запаковке для сохранения оригинального порядка файлов.

### Анализ архива

```bash
fezau -a <archive.pak>
```

Показывает структуру архива: количество файлов, имена, размеры и позиции в файле.

## Формат архива

Архив имеет следующую структуру:

1. **Заголовок** (4 байта): количество файлов (int32)
2. **Записи файлов** (для каждого файла):
   - Имя файла (string с 7-битным кодированием длины)
   - Размер данных (int32)
   - Данные файла (byte[])

Имена файлов хранятся без расширений. При распаковке расширения определяются автоматически по сигнатурам:
- `.xnb` - XNA Binary (58 4E 42)
- `.ogg` - Ogg Vorbis (4F 67 67 53)
- `.bin` - .NET BinaryFormatter (01 09 FF FE)
- `.dat` - по умолчанию

## Сборка

```bash
dotnet publish -r <platform> --self-contained true -p:PublishSingleFile=true
```

Где `<platform>` - целевая платформа, например:
- `linux-x64`
- `linux-arm64`
- `win-x64`
- `osx-x64`

## Требования

- .NET 10.0 или выше