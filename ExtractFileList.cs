using System;
using System.IO;
using System.Collections.Generic;

class ExtractFileList
{
    public static void Extract(string pakFile, string outputList)
    {
        var fileList = new List<string>();

        using (var fs = File.OpenRead(pakFile))
        using (var reader = new BinaryReader(fs))
        {
            int count = reader.ReadInt32();
            Console.WriteLine($"Files in archive: {count}");

            for (int i = 0; i < count; i++)
            {
                string name = reader.ReadString().Trim();
                int size = reader.ReadInt32();
                reader.BaseStream.Position += size;

                fileList.Add(name);
            }
        }

        File.WriteAllLines(outputList, fileList);
        Console.WriteLine($"File list saved to: {outputList}");
    }
}
