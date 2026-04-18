using System;
using System.IO;

class Unpack
{
    public static void UnpackArchive(string pakFile, string outputDir)
    {
        if (!File.Exists(pakFile))
        {
            Console.WriteLine($"File not found: {pakFile}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        using (var fs = File.OpenRead(pakFile))
        using (var reader = new BinaryReader(fs))
        {
            try
            {
                int count = reader.ReadInt32();
                Console.WriteLine($"Files found in archive: {count}");

                for (int i = 0; i < count; i++)
                {
                    string name = reader.ReadString().Trim();
                    int size = reader.ReadInt32();
                    byte[] data = reader.ReadBytes(size);

                    // Add an extension if it doesn't exist
                    if (!Path.HasExtension(name) && size > 0)
                    {
                        name += GetExtension(data);
                    }

                    string normalizedName = name.Replace('\\', Path.DirectorySeparatorChar);
                    string outputPath = Path.Combine(outputDir, normalizedName);

                    string? dir = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        EnsureDirectory(dir);
                    }

                    try
                    {
                        File.WriteAllBytes(outputPath, data);
                        Console.WriteLine($"Extracted: {normalizedName} ({size} bytes)");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Record Error {outputPath}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading archive: {ex.Message}");
            }
        }

        Console.WriteLine("Done!");
    }

    static string GetExtension(byte[] data)
    {
        if (data.Length < 4) return ".dat";

        // .NET BinaryFormatter (01 09 FF FE ...)
        if (data[0] == 0x01 && data[1] == 0x09 && data[2] == 0xFF && data[3] == 0xFE) return ".bin";

        // XNB (X, N, B)
        if (data[0] == 0x58 && data[1] == 0x4E && data[2] == 0x42) return ".xnb";

        // OGG (O, g, g, S)
        if (data[0] == 0x4F && data[1] == 0x67 && data[2] == 0x67 && data[3] == 0x53) return ".ogg";

        return ".dat"; // Default
    }

    static void EnsureDirectory(string dir)
    {
        if (File.Exists(dir))
        {
            string newName = dir + "_file";
            Console.WriteLine($"Conflict: {dir} is a file. Rename to {newName}");
            File.Move(dir, newName);
        }
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }
}
