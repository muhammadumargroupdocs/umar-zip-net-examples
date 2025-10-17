using System;
using System.IO;
using Aspose.Zip;
using Aspose.Zip.Rar;

namespace Examples.Core.RarExtraction
{
    public class DecompressRarEntry
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: DecompressRarEntry
            using (FileStream fs = File.OpenRead(dataDir + "plrabn12.rar"))
            {
                using (RarArchive archive = new RarArchive(fs))
                {
                    archive.Entries[0].Extract(dataDir + "plrabn12_out.txt");
                }
            }
            //ExEnd: DecompressRarEntry
        }
    }
}