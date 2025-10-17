using System;
using System.IO;
using Aspose.Zip.Z;

namespace Examples.Core.ZArchives
{
    public class DecompressZFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: OpenGZipArchive
            //Extracts the archive and copies extracted content to file stream.
            using (var archive = new ZArchive(dataDir + "archive.z"))
            {
                using (var extracted = File.Create(dataDir + "alice29_out.txt"))
                {
                    archive.Extract(extracted);
                }
            }
            //ExEnd: OpenGZipArchive
            Console.WriteLine("Successfully Opened Z Archive");
        }
    }
}