
using System.IO;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace Examples.Core.PasswordProtectedArchives.Tests
{
    public class DecompressAESEncryptedStoredFileTests
    {
        [Fact]
        public void Run_ShouldExtractFileCorrectly()
        {
            // Arrange: locate the Data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create the source file(s) that the StoreMutlipleFilesWithoutCompressionWithPassword example expects.
            // The original example uses a file named "alice_aes.txt"; we also provide "alice.txt" just in case.
            string sourceContent = "Hello, Aspose.Zip!";
            string[] sourceFileNames = { "alice_aes.txt", "alice.txt" };
            foreach (string fileName in sourceFileNames)
            {
                File.WriteAllText(Path.Combine(dataDir, fileName), sourceContent);
            }

            // Act: execute the example which creates an encrypted zip and then extracts it.
            DecompressAESEncryptedStoredFile.Run();

            // Assert: the extracted file should exist and contain the same text as the original source file.
            string extractedFilePath = Path.Combine(dataDir, "alice_aesextracted_out.txt");
            Assert.True(File.Exists(extractedFilePath), "Extracted file was not created.");

            string extractedContent = File.ReadAllText(extractedFilePath);
            Assert.Equal(sourceContent, extractedContent);

            // Cleanup: remove all files generated during the test.
            foreach (string fileName in sourceFileNames)
            {
                string path = Path.Combine(dataDir, fileName);
                if (File.Exists(path))
                    File.Delete(path);
            }

            if (File.Exists(extractedFilePath))
                File.Delete(extractedFilePath);

            string zipPath = Path.Combine(dataDir, "StoreMutlipleFilesWithoutCompressionWithPassword_out.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);
        }
    }
}