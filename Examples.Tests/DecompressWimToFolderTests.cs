using System.IO;
using Xunit;
using Examples.Core.Wim; // Namespace containing DecompressWimToFolder

namespace Wim.Tests
{
    public class DecompressWimToFolderTests : IDisposable
    {
        private readonly string _baseDir;
        private readonly string _dataDir;
        private readonly string _wimFilePath;
        private readonly string _outputDir;

        public DecompressWimToFolderTests()
        {
            // Arrange: replicate the path logic used in the example
            _baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", _baseDir);
            Directory.CreateDirectory(_dataDir);

            // Ensure a placeholder .wim file exists (the actual content is not important for this test)
            _wimFilePath = Path.Combine(_dataDir, "corpus.wim");
            if (!File.Exists(_wimFilePath))
            {
                // Create an empty file; Aspose.Zip.Wim may accept it for the purpose of this test.
                File.WriteAllBytes(_wimFilePath, Array.Empty<byte>());
            }

            // Prepare output directory path (the example creates this folder)
            _outputDir = Path.Combine(_dataDir, "DecompressWim_out");
            if (Directory.Exists(_outputDir))
                Directory.Delete(_outputDir, true);
        }

        [Fact]
        public void DecompressWimToFolder_Run_ShouldCreateOutputDirectory()
        {
            // Act
            Exception caughtException = Record.Exception(() => DecompressWimToFolder.Run());

            // Assert: No exception should be thrown
            Assert.Null(caughtException);

            // Assert: Output directory should exist after extraction
            Assert.True(Directory.Exists(_outputDir), $"Expected output directory '{_outputDir}' to exist.");
        }

        // Clean up any resources created during the test
        public void Dispose()
        {
            // Delete the placeholder .wim file
            if (File.Exists(_wimFilePath))
            {
                try { File.Delete(_wimFilePath); } catch { /* ignore cleanup errors */ }
            }

            // Delete the output directory if it was created
            if (Directory.Exists(_outputDir))
            {
                try { Directory.Delete(_outputDir, true); } catch { /* ignore cleanup errors */ }
            }

            // Optionally delete the Data folder if it was created solely for this test
            // (Only delete if it's empty to avoid removing unrelated files)
            if (Directory.Exists(_dataDir))
            {
                try { Directory.Delete(_dataDir, false); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}