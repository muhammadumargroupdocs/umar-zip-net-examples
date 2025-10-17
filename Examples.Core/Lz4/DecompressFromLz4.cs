using System;
using System.IO;
using Aspose.Zip.Lz4;

namespace Examples.Core.Lzma
{
    public class DecompressFromLz4
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            using (var archive = new Lz4Archive(dataDir + "archive.lz4"))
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