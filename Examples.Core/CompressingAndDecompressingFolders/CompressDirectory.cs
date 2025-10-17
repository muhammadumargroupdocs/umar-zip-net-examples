using Aspose.Zip;
using System.IO;

namespace Examples.Core.CompressingAndDecompressingFolders
{
    public class CompressDirectory
    {
        public static void Run()
        {
            //ExStart: DeCompressDirectory
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            using (FileStream zipFile = File.Open(dataDir + "CompressDirectory_out.zip", FileMode.Create))
            {
                using (FileStream zipFile2 = File.Open(dataDir + "CompressDirectory2_out.zip", FileMode.Create))
                {
                    using (Archive archive = new Archive())
                    {
                        DirectoryInfo corpus = new DirectoryInfo(dataDir + "CanterburyCorpus");
                        archive.CreateEntries(corpus);
                        archive.Save(zipFile);
                        archive.Save(zipFile2);
                    }
                }
            }
            //ExEnd: DeCompressDirectory
        }
    }
}
