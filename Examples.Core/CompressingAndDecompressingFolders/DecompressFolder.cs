using Aspose.Zip;
using System.IO;

namespace Examples.Core.CompressingAndDecompressingFolders
{
    public class DecompressFolder
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            CompressDirectory.Run();    //Create a zip file from Directory to be decompressed later int this example

            //ExStart: DecompressFolder
            using (FileStream zipFile = File.Open(dataDir + "CompressDirectory_out.zip", FileMode.Open))
            {
                using (var archive = new Archive(zipFile))
                {
                    archive.ExtractToDirectory(dataDir + "DecompressFolder_out");
                }
            }
            //ExEnd: DecompressFolder
        }
    }
}
