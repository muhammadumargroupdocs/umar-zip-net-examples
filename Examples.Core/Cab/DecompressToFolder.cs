using System.IO;
using Aspose.Zip.Cab;

namespace Examples.Core.Cab
{
    public class DecompressCabToFolder
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: DecompressCabArchive
            using (FileStream fs = File.OpenRead(dataDir + "archive.cab"))
            {
                using (CabArchive archive = new CabArchive(fs))
                {
                    archive.ExtractToDirectory(dataDir + "DecompressCab_out");
                }
            }
            //ExEnd: DecompressCabArchive
        }
    }
}