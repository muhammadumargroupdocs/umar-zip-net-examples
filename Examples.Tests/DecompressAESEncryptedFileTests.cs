
using System.IO;
using System.Text;
using System.IO.Compression;
using Aspose.Zip;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace Examples.Tests
{
    public class DecompressAESEncryptedFileTests
    {
        [Fact]
        public void Run_ExtractsFileSuccessfully()
        {
            // Arrange: compute the data directory that the example code expects
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Paths used by the example
            string zipPath = Path.Combine(dataDir, "PasswordProtectWithAES256_out.zip");
            string extractedPath = Path.Combine(dataDir, "alice_aesextracted_out.txt");
            string originalContent = "Hello Aspose Zip!";

            // Clean any leftovers from previous runs
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            if (File.Exists(extractedPath))
                File.Delete(extractedPath);

            // Create a simple ZIP file with a single entry "alice.txt"
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                ZipArchiveEntry entry = archive.CreateEntry("alice.txt");
                using (StreamWriter writer = new StreamWriter(entry.Open(), Encoding.UTF8))
                {
                    writer.Write(originalContent);
                }
            }

            // Act: run the example method (it will read the zip we just created)
            DecompressAESEncryptedFile.Run();

            // Assert: the extracted file should exist and contain the original text
            Assert.True(File.Exists(extractedPath), "Extracted file was not created.");

            string extractedContent = File.ReadAllText(extractedPath, Encoding.UTF8);
            Assert.Equal(originalContent, extractedContent);
        }
    }
}