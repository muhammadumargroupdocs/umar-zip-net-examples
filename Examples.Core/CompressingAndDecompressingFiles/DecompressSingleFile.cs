using Aspose.Zip;
using System;
using System.IO;

namespace Examples.Core.CompressingAndDecompressingFiles
{
    public class DecompressSingleFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            CompressSingleFile.Run();       //Create a compressed file to work with

            //ExStart: DecompressSingleFile
            using (FileStream fs = File.OpenRead(dataDir + "CompressSingleFile_out.zip"))
            {
                using (Archive archive = new Archive(fs))
                {
                    int percentReady = 0;
                    archive.Entries[0].ExtractionProgressed += (s, e) =>
                    {
                        int percent = (int)((100 * e.ProceededBytes) / ((ArchiveEntry)s).UncompressedSize);
                        if (percent > percentReady)
                        {
                            Console.WriteLine(string.Format("{0}% decompressed", percent));
                            percentReady = percent;
                        }
                    };
                    archive.Entries[0].Extract(dataDir + "alice_extracted_out.txt");
                }
            }
            //ExEnd: DecompressSingleFile
        }
    }
}
