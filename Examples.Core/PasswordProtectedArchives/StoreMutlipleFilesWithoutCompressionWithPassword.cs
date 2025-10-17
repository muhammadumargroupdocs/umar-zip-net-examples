using Aspose.Zip;
using Aspose.Zip.Saving;
using System.IO;

namespace Examples.Core.PasswordProtectedArchives
{
    public class StoreMutlipleFilesWithoutCompressionWithPassword
    {
        public static void Run()
        {
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

            //ExStart: StoreMutlipleFilesWithoutCompressionWithPassword
            using (FileStream zipFile = File.Open(dataDir + "StoreMutlipleFilesWithoutCompressionWithPassword_out.zip", FileMode.Create))
            {
                using (FileStream source1 = File.Open(dataDir + "alice29.txt", FileMode.Open, FileAccess.Read))
                {
                    using (var archive = new Archive(new ArchiveEntrySettings(new StoreCompressionSettings(), new AesEcryptionSettings("p@s$", EncryptionMethod.AES256))))
                    {
                        archive.CreateEntry("alice29.txt", source1);
                        archive.Save(zipFile);
                    }
                }
            }
            //ExEnd: StoreMutlipleFilesWithoutCompressionWithPassword
        }
    }
}
