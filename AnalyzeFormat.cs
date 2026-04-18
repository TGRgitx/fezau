using System;
using System.IO;
using System.Text;

class AnalyzeFormat
{
    public static void Analyze(string pakFile)
    {
        using (var fs = File.OpenRead(pakFile))
        using (var reader = new BinaryReader(fs))
        {
            int count = reader.ReadInt32();
            Console.WriteLine($"File count: {count}");
            Console.WriteLine($"Position after count: {fs.Position}\n");

            for (int i = 0; i < count; i++)
            {
                long startPos = fs.Position;
                Console.WriteLine($"--- File {i + 1} ---");
                Console.WriteLine($"Start position: 0x{startPos:X}");

                // Read string length encoding
                byte firstByte = reader.ReadByte();
                Console.WriteLine($"First byte: 0x{firstByte:X2} ({firstByte})");

                fs.Position = startPos;
                string name = reader.ReadString();
                Console.WriteLine($"Name: '{name}'");
                Console.WriteLine($"Name length: {name.Length}");
                Console.WriteLine($"Position after name: 0x{fs.Position:X}");

                int size = reader.ReadInt32();
                Console.WriteLine($"Data size: {size} bytes");
                Console.WriteLine($"Position after size: 0x{fs.Position:X}");

                fs.Position += size;
                Console.WriteLine($"Position after data: 0x{fs.Position:X}\n");
            }
        }
    }

    public static void TestWrite(string testFile)
    {
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms))
        {
            string testStr = "other textures\\rainbow_flare.xnb";
            writer.Write(testStr);

            byte[] data = ms.ToArray();
            Console.WriteLine($"Test string: '{testStr}'");
            Console.WriteLine($"String length: {testStr.Length}");
            Console.WriteLine($"Written bytes: {data.Length}");
            Console.Write("Hex: ");
            for (int i = 0; i < Math.Min(40, data.Length); i++)
            {
                Console.Write($"{data[i]:X2} ");
            }
            Console.WriteLine();
        }
    }
}
