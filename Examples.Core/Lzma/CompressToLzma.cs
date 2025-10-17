using System;
using Aspose.Zip.LZMA;

namespace Examples.Core.Lzma
{
    public class CompressToLzma
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            
            using (LzmaArchive archive = new LzmaArchive())
            {
                archive.SetSource(dataDir + "alice29.txt");
                archive.Save(dataDir + "archive.lzma");
            }
            //ExEnd: CompressFile
            Console.WriteLine("Successfully Compressed a File");
        }
    }
}