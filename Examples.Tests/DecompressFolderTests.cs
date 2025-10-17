
using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFolders;

namespace CompressingAndDecompressingFolders.Tests
{
    public class DecompressFolderTests : IDisposable
    {
        private readonly string _baseDir;
        private readonly string _dataDir;

        public DecompressFolderTests()
        {
            // Determine the Data folder location used by the example
            _baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", _baseDir);

            // Ensure a clean environment for each test run
            if (Directory.Exists(_dataDir))
                Directory.Delete(_dataDir, true);
            Directory.CreateDirectory(_dataDir);

            // The CompressDirectory example (called by DecompressFolder) expects a folder named
            // "CompressDirectory_in" with at least one file to zip.
            var sourceFolder = Path.Combine(_dataDir, "CompressDirectory_in");
            Directory.CreateDirectory(sourceFolder);
            File.WriteAllText(Path.Combine(sourceFolder, "sample.txt"), "Hello Aspose Zip");
        }

        [Fact]
        public void Run_ShouldDecompressArchiveSuccessfully()
        {
            // Act: execute the example method
            DecompressFolder.Run();

            // Assert: verify that the zip was created
            var zipPath = Path.Combine(_dataDir, "CompressDirectory_out.zip");
            Assert.True(File.Exists(zipPath), $"Zip file not found: {zipPath}");

            // Assert: verify that the extraction folder was created
            var outFolder = Path.Combine(_dataDir, "DecompressFolder_out");
            Assert.True(Directory.Exists(outFolder), $"Output folder not found: {outFolder}");

            // Assert: verify that the expected file was extracted and its contents match
            var extractedFile = Path.Combine(outFolder, "sample.txt");
            Assert.True(File.Exists(extractedFile), $"Extracted file not found: {extractedFile}");

            var content = File.ReadAllText(extractedFile);
            Assert.Equal("Hello Aspose Zip", content);
        }

        public void Dispose()
        {
            // Cleanup: remove the temporary Data directory after the test completes
            try
            {
                if (Directory.Exists(_dataDir))
                    Directory.Delete(_dataDir, true);
            }
            catch
            {
                // Ignored – cleanup failures should not affect test results
            }
        }
    }
}