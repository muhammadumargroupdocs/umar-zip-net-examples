using System;
using Aspose.Zip.Cpio;

namespace Examples.Core.Cpio
{
    public class CompressCpioFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            using (CpioArchive archive = new CpioArchive())
            {
                archive.CreateEntries(dataDir);
                archive.Save(dataDir + "archive.cpio");
            }
            //ExEnd: CompressFile
            Console.WriteLine("Successfully Compressed cpio Files");
        }
    }
}