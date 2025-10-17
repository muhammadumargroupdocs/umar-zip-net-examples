using System.IO;
using System.IO.Compression;
using Xunit;
using Examples.Core.CompressingAndDecompressingFolders;

namespace Examples.Tests.CompressingAndDecompressingFolders
{
    public class ExtractArchiveWithEntriesHavingDifferentPasswordsTests
    {
        [Fact]
        public void Run_ShouldExtractFilesWithoutErrors()
        {
            // Arrange
            // Resolve the data directory exactly as the example does.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Paths for the zip file and the expected extracted files.
            string zipPath = Path.Combine(dataDir, "different_password.zip");
            string extractedFile1 = Path.Combine(dataDir, "alice29_extracted_pass_out.txt");
            string extractedFile2 = Path.Combine(dataDir, "asyoulik_extracted_pass_out.txt");

            // Ensure a clean state before the test.
            if (File.Exists(zipPath)) File.Delete(zipPath);
            if (File.Exists(extractedFile1)) File.Delete(extractedFile1);
            if (File.Exists(extractedFile2)) File.Delete(extractedFile2);

            // Create a simple zip archive with two entries. Passwords are not essential for the test;
            // the example supplies passwords but extraction works even if the entries are not encrypted.
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                var entry1 = zipArchive.CreateEntry("alice29.txt");
                using (var writer = new StreamWriter(entry1.Open()))
                {
                    writer.Write("Content of alice29");
                }

                var entry2 = zipArchive.CreateEntry("asyoulik.txt");
                using (var writer = new StreamWriter(entry2.Open()))
                {
                    writer.Write("Content of asyoulik");
                }
            }

            try
            {
                // Act
                // Execute the example method. It should extract the two files without throwing.
                ExtractArchiveWithEntriesHavingDifferentPasswords.Run();

                // Assert
                // Verify that both extracted files now exist.
                Assert.True(File.Exists(extractedFile1), $"Expected extracted file not found: {extractedFile1}");
                Assert.True(File.Exists(extractedFile2), $"Expected extracted file not found: {extractedFile2}");

                // Optionally, verify that the contents match the original files (basic sanity check).
                string content1 = File.ReadAllText(extractedFile1);
                string content2 = File.ReadAllText(extractedFile2);
                Assert.Equal("Content of alice29", content1.Trim());
                Assert.Equal("Content of asyoulik", content2.Trim());
            }
            finally
            {
                // Cleanup: remove the temporary files regardless of test outcome.
                if (File.Exists(zipPath)) File.Delete(zipPath);
                if (File.Exists(extractedFile1)) File.Delete(extractedFile1);
                if (File.Exists(extractedFile2)) File.Delete(extractedFile2);
            }
        }
    }
}