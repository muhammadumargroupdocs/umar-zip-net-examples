using System;
using Aspose.Zip.Xz;

namespace Examples.Core.XzArchives
{
    public class CompressXzFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            
            using (XzArchive archive = new XzArchive())
            {
                archive.SetSource(dataDir + "alice29.txt");
                archive.Save(dataDir + "archive.xz");
            }
            //ExEnd: CompressFile
            Console.WriteLine("Successfully Compressed a xz file");
        }
    }
}