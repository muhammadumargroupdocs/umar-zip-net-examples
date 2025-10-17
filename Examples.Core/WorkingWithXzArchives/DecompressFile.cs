using System;
using System.IO;
using Aspose.Zip.Xz;

namespace Examples.Core.XzArchives
{
    public class DecompressXzFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: OpenXzArchive
            //Extracts the archive and copies extracted content to file stream.
            using (var archive = new XzArchive(dataDir + "archive.xz"))
            {
                using (var extracted = File.Create(dataDir + "alice29_out.txt"))
                {
                    archive.Extract(extracted);
                }
            }
            //ExEnd: OpenXzArchive
            Console.WriteLine("Successfully Opened xz Archive");
        }
    }
}