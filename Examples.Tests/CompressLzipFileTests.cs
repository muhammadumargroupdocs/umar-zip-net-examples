
using System.IO;
using Xunit;
using Examples.Core.Lzip;

namespace Examples.Tests
{
    public class CompressLzipFileTests
    {
        [Fact]
        public void CompressLzipFile_ShouldCreateArchiveSuccessfully()
        {
            // Arrange
            // Determine the same data directory used by the example.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string sourceFile = Path.Combine(dataDir, "alice29.txt");
            string archiveFile = Path.Combine(dataDir, "archive.lz");

            // Ensure the source file exists; otherwise the test cannot proceed.
            // If the source is missing, the test will fail with a clear message.
            Assert.True(File.Exists(sourceFile), $"Source file '{sourceFile}' does not exist.");

            // Remove any previous archive to have a clean start.
            if (File.Exists(archiveFile))
                File.Delete(archiveFile);

            try
            {
                // Act
                CompressLzipFile.Run();

                // Assert
                Assert.True(File.Exists(archiveFile), $"Archive file '{archiveFile}' was not created.");
            }
            finally
            {
                // Cleanup: delete the created archive to keep the test environment tidy.
                if (File.Exists(archiveFile))
                    File.Delete(archiveFile);
            }
        }
    }
}