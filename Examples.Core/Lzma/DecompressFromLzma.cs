using System;
using System.IO;
using Aspose.Zip.LZMA;

namespace Examples.Core.Lzma
{
    public class DecompressFromLzma
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            using (var archive = new LzmaArchive(dataDir + "archive.lzma"))
            {
                using (var extracted = File.Create(dataDir + "alice29_out.txt"))
                {
                    archive.Extract(extracted);
                }
            }
            
            Console.WriteLine("Successfully Opened Lzma Archive");
        }
    }
}