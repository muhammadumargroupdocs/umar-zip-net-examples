
using System.IO;
using Xunit;
using Examples.Core.ZArchives;

namespace Examples.Tests
{
    public class CompressZFileTests : IDisposable
    {
        private readonly string _baseDir;
        private readonly string _dataDir;
        private readonly string _sourceFilePath;
        private readonly string _archiveFilePath;

        public CompressZFileTests()
        {
            // Determine the data directory that CompressZFile.Run expects.
            // It resolves to Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory)
            _baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", _baseDir);

            // Ensure the Data folder exists.
            Directory.CreateDirectory(_dataDir);

            // Paths for the source text file and the resulting archive.
            _sourceFilePath = Path.Combine(_dataDir, "alice29.txt");
            _archiveFilePath = Path.Combine(_dataDir, "archive.z");

            // Create a dummy source file with known content.
            File.WriteAllText(_sourceFilePath, "The quick brown fox jumps over the lazy dog.");
        }

        [Fact]
        public void CompressZFile_Run_ShouldCreateArchiveFile()
        {
            // Act
            CompressZFile.Run();

            // Assert
            Assert.True(File.Exists(_archiveFilePath), "The archive file was not created.");

            // Additional sanity check: the archive should have a size greater than the source file
            // (compression may not always increase size, but for this dummy data it's unlikely to be zero).
            long sourceSize = new FileInfo(_sourceFilePath).Length;
            long archiveSize = new FileInfo(_archiveFilePath).Length;

            Assert.True(archiveSize > 0, "The archive file size should be greater than zero.");
            // In many cases compression reduces size; however, we simply ensure it exists and is non‑empty.
        }

        // Cleanup created files and directories after each test run.
        public void Dispose()
        {
            try
            {
                if (File.Exists(_sourceFilePath))
                    File.Delete(_sourceFilePath);
                if (File.Exists(_archiveFilePath))
                    File.Delete(_archiveFilePath);
                // Remove the Data folder if it became empty.
                if (Directory.Exists(_dataDir) && Directory.GetFileSystemEntries(_dataDir).Length == 0)
                    Directory.Delete(_dataDir);
            }
            catch
            {
                // Swallow any cleanup exceptions to avoid interfering with test results.
            }
        }
    }
}