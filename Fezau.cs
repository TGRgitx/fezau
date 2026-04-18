using System;

class Fezau
{
    static void Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.WriteLine("Using:");
            Console.WriteLine("  Extract:  fezau <input.pak> <output_directory>");
            Console.WriteLine("  Pack:     fezau -p <input_directory> <output.pak>");
            Console.WriteLine("  Analyze:  fezau -a <input.pak>");
            Console.WriteLine("  TestWrite: fezau -t");
            Console.WriteLine("  List:     fezau -l <input.pak> <output.txt>");
            return;
        }

        if (args[0] == "-l" || args[0] == "--list")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Using: fezau -l <input.pak> <output.txt>");
                return;
            }
            ExtractFileList.Extract(args[1], args[2]);
        }
        else if (args[0] == "-a" || args[0] == "--analyze")
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Using: fezau -a <input.pak>");
                return;
            }
            AnalyzeFormat.Analyze(args[1]);
        }
        else if (args[0] == "-t" || args[0] == "--test")
        {
            AnalyzeFormat.TestWrite("");
        }
        else if (args[0] == "-p" || args[0] == "--pack")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Using: fezau -p <input_directory> <output.pak> [order_file.txt]");
                return;
            }
            string? orderFile = args.Length >= 4 ? args[3] : null;
            Pack.PackArchive(args[1], args[2], orderFile);
        }
        else
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Using: fezau <input.pak> <output_directory>");
                return;
            }
            Unpack.UnpackArchive(args[0], args[1]);
        }
    }
}
