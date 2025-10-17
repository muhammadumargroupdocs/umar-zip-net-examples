namespace Examples.Core.Lzip;

using System;
using Aspose.Zip.Lzip;

public class CompressLzipFile
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        //ExStart: CompressFile
        using (LzipArchive archive = new LzipArchive())
        {
            archive.SetSource(dataDir + "alice29.txt");
            archive.Save(dataDir + "archive.lz");
        }
        //ExEnd: CompressFile
        Console.WriteLine("Successfully Compressed a lzip file");
    }
}
