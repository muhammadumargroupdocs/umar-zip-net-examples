using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests
{
    public class DecompressStoredFileTests
    {
        [Fact]
        public void DecompressStoredFile_ShouldExtractFilesCorrectly()
        {
            // Arrange: locate the data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string extractedAlice = Path.Combine(dataDir, "alice_extracted_store_out.txt");
            string extractedAsYouLik = Path.Combine(dataDir, "asyoulik_extracted_store_out.txt");

            // Ensure any leftover extracted files are removed before the test runs
            if (File.Exists(extractedAlice)) File.Delete(extractedAlice);
            if (File.Exists(extractedAsYouLik)) File.Delete(extractedAsYouLik);

            // Act: run the example, which also creates the source zip file
            DecompressStoredFile.Run();

            // Assert: both extracted files should exist and contain data
            Assert.True(File.Exists(extractedAlice), $"Expected file '{extractedAlice}' to exist.");
            Assert.True(File.Exists(extractedAsYouLik), $"Expected file '{extractedAsYouLik}' to exist.");

            FileInfo aliceInfo = new FileInfo(extractedAlice);
            FileInfo asYouLikInfo = new FileInfo(extractedAsYouLik);
            Assert.True(aliceInfo.Length > 0, "Extracted file 'alice_extracted_store_out.txt' should not be empty.");
            Assert.True(asYouLikInfo.Length > 0, "Extracted file 'asyoulik_extracted_store_out.txt' should not be empty.");

            // Cleanup: delete the extracted files to keep the test environment clean
            File.Delete(extractedAlice);
            File.Delete(extractedAsYouLik);
        }
    }
}