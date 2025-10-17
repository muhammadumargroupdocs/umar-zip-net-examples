
using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests.CompressingAndDecompressingFiles
{
    public class DecompressSingleFileTests
    {
        [Fact]
        public void Run_ShouldDecompressFileAndCreateOutput()
        {
            // Arrange: locate the data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            string zipPath = Path.Combine(dataDir, "CompressSingleFile_out.zip");
            string extractedPath = Path.Combine(dataDir, "alice_extracted_out.txt");

            // Clean any leftover files from previous runs
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            if (File.Exists(extractedPath))
                File.Delete(extractedPath);

            // Act: execute the example code
            DecompressSingleFile.Run();

            // Assert: the zip file should exist (created by CompressSingleFile.Run())
            Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");

            // Assert: the extracted file should be created
            Assert.True(File.Exists(extractedPath), $"Extracted file not created: {extractedPath}");

            // Optional: verify extracted content is not empty
            string content = File.ReadAllText(extractedPath);
            Assert.False(string.IsNullOrWhiteSpace(content), "Extracted file is empty.");
        }
    }
}