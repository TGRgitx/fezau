using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class Pack
{
    public static void PackArchive(string inputDir, string outputPak, string? orderFile = null)
    {
        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine($"Directory not found: {inputDir}");
            return;
        }

        List<FileInfo> files;

        if (orderFile != null && File.Exists(orderFile))
        {
            // Use order from file
            var order = File.ReadAllLines(orderFile);
            var fileDict = Directory.GetFiles(inputDir, "*", SearchOption.AllDirectories)
                .ToDictionary(f => GetRelativePathWithoutExtension(inputDir, f), f => new FileInfo(f));

            files = new List<FileInfo>();
            foreach (var name in order)
            {
                if (fileDict.TryGetValue(name, out var fileInfo))
                {
                    files.Add(fileInfo);
                }
                else
                {
                    Console.WriteLine($"Warning: File not found for '{name}'");
                }
            }
        }
        else
        {
            // Default alphabetical order
            files = Directory.GetFiles(inputDir, "*", SearchOption.AllDirectories)
                .Select(f => new FileInfo(f))
                .OrderBy(f => f.FullName)
                .ToList();
        }

        Console.WriteLine($"Files to pack: {files.Count}");

        using (var fs = File.Create(outputPak))
        using (var writer = new BinaryWriter(fs))
        {
            writer.Write(files.Count);

            foreach (var file in files)
            {
                string relativePath = GetRelativePathWithoutExtension(inputDir, file.FullName);

                byte[] data = File.ReadAllBytes(file.FullName);

                writer.Write(relativePath);
                writer.Write(data.Length);
                writer.Write(data);

                Console.WriteLine($"Packed: {relativePath} ({data.Length} bytes)");
            }
        }

        Console.WriteLine($"Archive created: {outputPak}");
    }

    static string GetRelativePathWithoutExtension(string baseDir, string fullPath)
    {
        string relativePath = Path.GetRelativePath(baseDir, fullPath);
        relativePath = relativePath.Replace(Path.DirectorySeparatorChar, '\\');

        // Remove extension to match original format
        if (Path.HasExtension(relativePath))
        {
            relativePath = Path.Combine(
                Path.GetDirectoryName(relativePath) ?? "",
                Path.GetFileNameWithoutExtension(relativePath)
            ).Replace(Path.DirectorySeparatorChar, '\\');
        }

        return relativePath;
    }
}
