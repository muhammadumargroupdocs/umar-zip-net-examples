
using System.IO;
using Aspose.Zip;
using Aspose.Zip.Loading;
using Aspose.Zip.Saving;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace PasswordProtectedArchives.Tests
{
    public class PasswordPrtoectArchiveWithTraditionalPasswordTests
    {
        [Fact]
        public void Run_CreatesEncryptedZip_AndCanBeOpenedWithPassword()
        {
            // Arrange: determine the data directory used by the example (..\..\..\..\Data)
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create a source file that will be added to the archive
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            const string fileContent = "Hello World";
            File.WriteAllText(sourceFilePath, fileContent);

            // Ensure any previous output zip is removed
            string zipFilePath = Path.Combine(dataDir, "CompressWithTraditionalEncryption_out.zip");
            if (File.Exists(zipFilePath))
                File.Delete(zipFilePath);

            try
            {
                // Act: run the example method which creates the encrypted zip
                PasswordPrtoectArchiveWithTraditionalPassword.Run();

                // Assert: the zip file should exist
                Assert.True(File.Exists(zipFilePath), "The encrypted zip file was not created.");

                // Attempt to open the zip using the same password and read the entry
                using (FileStream zipStream = File.OpenRead(zipFilePath))
                {
                    // Load settings with the password matching the example
                    var loadSettings = new ArchiveLoadSettings(null, new TraditionalEncryptionSettings("p@s$"));
                    using var archive = new Archive(zipStream, loadSettings);

                    // The archive should contain exactly one entry
                    Assert.Single(archive.Entries);
                    var entry = archive.Entries[0];

                    // Read the entry content
                    using var entryStream = entry.Open();
                    using var reader = new StreamReader(entryStream);
                    string extractedContent = reader.ReadToEnd();

                    // Verify that the content matches what we wrote
                    Assert.Equal(fileContent, extractedContent);
                }
            }
            finally
            {
                // Cleanup: delete created files and directory
                if (File.Exists(sourceFilePath))
                    File.Delete(sourceFilePath);
                if (File.Exists(zipFilePath))
                    File.Delete(zipFilePath);
                // Optionally delete the Data folder if it was created empty
                try { Directory.Delete(dataDir, true); } catch { /* ignore if not empty or in use */ }
            }
        }
    }
}