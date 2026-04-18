# FEZAssetsUnpacker (fezau)

#[Русская версия](README_ru.md)

Archive tool for working with proprietary .pak file format from the FEZ game.

## Features

- Unpack .pak archives
- Pack files into .pak format
- Extract file list with preserved order
- Analyze archive structure

## Usage

### Unpack archive

```bash
fezau <archive.pak> <output_directory>
```

Example:
```bash
fezau Essentials.pak Extract/Essentials
```

### Pack files

```bash
fezau -p <input_directory> <output.pak> [order_file.txt]
```

Example:
```bash
fezau -p Extract/Essentials NewArchive.pak
```

To reproduce the original archive exactly, use an order file:
```bash
fezau -p Extract/Essentials NewArchive.pak essentials_order.txt
```

### Extract file list

```bash
fezau -l <archive.pak> <output.txt>
```

Example:
```bash
fezau -l Essentials.pak essentials_order.txt
```

This list can be used when packing to preserve the original file order.

### Analyze archive

```bash
fezau -a <archive.pak>
```

Shows archive structure: file count, names, sizes and positions in the file.

## Archive Format

The archive has the following structure:

1. **Header** (4 bytes): file count (int32)
2. **File entries** (for each file):
   - File name (string with 7-bit length encoding)
   - Data size (int32)
   - File data (byte[])

File names are stored without extensions. During unpacking, extensions are determined automatically by signatures:
- `.xnb` - XNA Binary (58 4E 42)
- `.ogg` - Ogg Vorbis (4F 67 67 53)
- `.bin` - .NET BinaryFormatter (01 09 FF FE)
- `.dat` - default

## Build

```bash
dotnet publish -r <platform> --self-contained true -p:PublishSingleFile=true
```

Where `<platform>` is the target platform, for example:
- `linux-x64`
- `linux-arm64`
- `win-x64`
- `osx-x64`

## Requirements

- .NET 10.0 or higher