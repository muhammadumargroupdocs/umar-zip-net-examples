using System.IO;
using Xunit;
using Examples.Core.SevenZip;

namespace Examples.Tests
{
    public class SevenZipWithVariousCompressionMethodsTests : IDisposable
    {
        private readonly string _dataDir;
        private readonly string[] _expectedFiles;

        public SevenZipWithVariousCompressionMethodsTests()
        {
            // Arrange: compute the data directory path used by the example and ensure it exists
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(_dataDir);

            // Create a dummy file so that the archive has something to include
            File.WriteAllText(Path.Combine(_dataDir, "dummy.txt"), "test content");

            // Expected archive files created by the example
            _expectedFiles = new[]
            {
                "SevenZip_lzma2.7z",
                "SevenZip_lzma.7z",
                "SevenZip_bzip2.7z",
                "SevenZip_ppmd.7z",
                "SevenZip_store.7z"
            };

            // Ensure no leftover archive files from previous runs
            foreach (var file in _expectedFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }
        }

        [Fact]
        public void Run_ShouldCreateSevenZipFilesWithoutErrors()
        {
            // Act
            SevenZipWithVariousCompressionMethods.Run();

            // Assert: each expected archive file should exist
            foreach (var file in _expectedFiles)
            {
                Assert.True(File.Exists(file), $"Expected archive file '{file}' was not created.");
            }
        }

        // Cleanup created files and temporary data after each test run
        public void Dispose()
        {
            // Delete created archive files
            foreach (var file in _expectedFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }

            // Delete dummy file and data directory if empty
            var dummyFilePath = Path.Combine(_dataDir, "dummy.txt");
            if (File.Exists(dummyFilePath))
                File.Delete(dummyFilePath);

            // Remove the Data directory if it is empty
            try
            {
                if (Directory.Exists(_dataDir) && Directory.GetFileSystemEntries(_dataDir).Length == 0)
                    Directory.Delete(_dataDir);
            }
            catch
            {
                // Ignored – cleanup failures should not affect test results
            }
        }
    }
}