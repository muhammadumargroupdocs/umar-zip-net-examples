using Aspose.Zip.Gzip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examples.Core.GZip
{
    public class CompressFile
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: CompressFile
            using (GzipArchive archive = new GzipArchive())
            {
                archive.SetSource(dataDir + "data.bin");
                archive.Save(dataDir + "archive.gz");
            }
            //ExEnd: CompressFile
            Console.WriteLine("Successfully Compressed a File");
        }
    }
}
