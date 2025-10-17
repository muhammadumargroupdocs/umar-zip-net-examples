using System;
using Aspose.Zip.Tar;

namespace Examples.Core.CompressToTarXX
{
    public class CompressToTarXz
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            using (TarArchive archive = new TarArchive())
            {
                archive.CreateEntry("alice29.txt", dataDir + "alice29.txt");
                archive.CreateEntry("lcet10.txt", dataDir + "lcet10.txt");
                archive.SaveXzCompressed(dataDir + "archive.tar.xz");
            }
            //ExEnd: CompressFile
            
        }
    }
}