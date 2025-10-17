using System.IO;
using Aspose.Zip.Wim;

namespace Examples.Core.Wim
{
    public class DecompressWimToFolder
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: DecompressWimArchive
            using (FileStream fs = File.OpenRead(dataDir + "corpus.wim"))
            {
                using (WimArchive archive = new WimArchive(fs))
                {
                    archive.Images[0].ExtractToDirectory(dataDir + "DecompressWim_out");
                }
            }
            //ExEnd: DecompressWimArchive
        }
    }
}