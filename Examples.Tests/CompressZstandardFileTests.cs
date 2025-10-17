
using System.IO;
using Xunit;
using Examples.Core.Zstandard;

namespace Examples.Tests
{
    public class CompressZStandardFileTests
    {
        [Fact]
        public void CompressZStandardFile_Run_CompressesFileSuccessfully()
        {
            // Arrange
            // Determine the data directory used by the example (four levels up from the test binary).
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create a dummy source file that the example expects.
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            File.WriteAllText(sourceFilePath, "Sample content for compression test.");

            // Ensure any previous archive file is removed.
            string archiveFilePath = Path.Combine(dataDir, "archive.zst");
            if (File.Exists(archiveFilePath))
                File.Delete(archiveFilePath);

            try
            {
                // Act
                CompressZStandardFile.Run();

                // Assert
                // Verify that the archive file was created and has a non‑zero size.
                Assert.True(File.Exists(archiveFilePath), "The compressed .zst file was not created.");
                FileInfo archiveInfo = new FileInfo(archiveFilePath);
                Assert.True(archiveInfo.Length > 0, "The compressed .zst file is empty.");
            }
            finally
            {
                // Cleanup: remove test files to avoid side effects on other tests.
                if (File.Exists(sourceFilePath))
                    File.Delete(sourceFilePath);
                if (File.Exists(archiveFilePath))
                    File.Delete(archiveFilePath);
                // Optionally delete the data directory if it was created for the test only.
                // Directory.Delete(dataDir, true);
            }
        }
    }
}