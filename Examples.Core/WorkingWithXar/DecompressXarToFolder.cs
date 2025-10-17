using System.IO;
using Aspose.Zip.Xar;

namespace Examples.Core.Xar
{
    public class DecompressXarToFolder
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: DecompressXarArchive
            using (FileStream fs = File.OpenRead(dataDir + "sample.xar"))
            {
                using (XarArchive archive = new XarArchive(fs))
                {
                    archive.ExtractToDirectory(dataDir + "DecompressXar_out");
                }
            }
            //ExEnd: DecompressXarArchive
        }
    }
}