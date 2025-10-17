using Aspose.Zip.Gzip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examples.Core.GZip
{
    public class ExtractToMemoryStream
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: ExtractToMemoryStream
            //Open an archive from a stream and extract it to a MemoryStream
            var ms = new MemoryStream();
            using (GzipArchive archive = new GzipArchive(File.OpenRead(dataDir + "sample.gz")))
            {
                archive.Open().CopyTo(ms);
                Console.WriteLine(archive.Name);
            }
            //ExEnd: ExtractToMemoryStream
            Console.WriteLine("Successfully Extractd to Memory Stream");
        }
    }
}
