using System;
using Aspose.Zip.Tar;

namespace Examples.Core.CompressToTarXX
{
    using Aspose.Zip.Cpio;

    public class CompressToCpioZ
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            using (var archive = new CpioArchive())
            {
                archive.CreateEntry("alice29.txt", dataDir + "alice29.txt");
                archive.CreateEntry("lcet10.txt", dataDir + "lcet10.txt");
                archive.SaveZCompressed(dataDir + "archive.cpio.z");
                
            }
            //ExEnd: CompressFile
            
        }
    }
}