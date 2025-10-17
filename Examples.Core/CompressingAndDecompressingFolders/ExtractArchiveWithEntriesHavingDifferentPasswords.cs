using Aspose.Zip;
using System.IO;

namespace Examples.Core.CompressingAndDecompressingFolders
{
    public class ExtractArchiveWithEntriesHavingDifferentPasswords
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: ExtractArchiveWithEntriesHavingDifferentPasswords
            using (FileStream zipFile = File.Open(dataDir + "\\different_password.zip", FileMode.Open))
            {
                using (Archive archive = new Archive(zipFile))
                {
                    archive.Entries[0].Extract(dataDir + "alice29_extracted_pass_out.txt", "first_pass");
                    archive.Entries[1].Extract(dataDir + "asyoulik_extracted_pass_out.txt", "second_pass");
                }
            }
            //ExEnd: ExtractArchiveWithEntriesHavingDifferentPasswords
        }
    }
}
