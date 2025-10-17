
using System.IO;
using Xunit;
using Examples.Core.Lzma; // Namespace where CompressToLzma resides

namespace Examples.Tests.Lzma
{
    public class CompressToLzmaTests
    {
        [Fact]
        public void Run_ShouldCreateLzmaArchive()
        {
            // Arrange
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            // Compute the same data directory that the example uses:
            // Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            string dataDir = Path.GetFullPath(Path.Combine("..", "..", "..", "..", "Data"), baseDir);

            // Ensure the directory exists
            Directory.CreateDirectory(dataDir);

            // Prepare a source file (alice29.txt) with some content
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            File.WriteAllText(sourceFilePath, "Sample text for LZMA compression test.");

            // Define the expected archive path
            string archivePath = Path.Combine(dataDir, "archive.lzma");

            // Remove any previous archive that could interfere with the test
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act
                CompressToLzma.Run();

                // Assert
                Assert.True(File.Exists(archivePath), $"Expected archive file not found at '{archivePath}'.");

                // Additional sanity check: the archive should have non‑zero length
                FileInfo archiveInfo = new FileInfo(archivePath);
                Assert.True(archiveInfo.Length > 0, "The created LZMA archive file is empty.");
            }
            finally
            {
                // Cleanup: delete test files and directory to keep the test environment clean
                if (File.Exists(sourceFilePath))
                    File.Delete(sourceFilePath);

                if (File.Exists(archivePath))
                    File.Delete(archivePath);

                // Remove the Data folder if it is empty
                if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                    Directory.Delete(dataDir);
            }
        }
    }
}