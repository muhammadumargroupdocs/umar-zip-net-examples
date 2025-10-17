namespace Examples.Core.Zstandard;

using System;
using Aspose.Zip.Zstandard;

public class CompressZStandardFile
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        //ExStart: CompressFile
        using (ZstandardArchive archive = new ZstandardArchive())
        {
            archive.SetSource(dataDir + "alice29.txt");
            archive.Save(dataDir + "archive.zst");
        }
        //ExEnd: CompressFile
        Console.WriteLine("Successfully Compressed a zstandard file");
    }
}
