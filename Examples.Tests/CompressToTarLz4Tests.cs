
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToTarLz4Tests
    {
        [Fact]
        public void CompressToTarLz4_ShouldCreateLz4Archive()
        {
            // Arrange: calculate the data directory the example expects
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create the input files required by the example
            string file1 = Path.Combine(dataDir, "alice29.txt");
            string file2 = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(file1, "Sample content for alice29.");
            File.WriteAllText(file2, "Sample content for lcet10.");

            // Determine the expected output archive path and ensure a clean start
            string archivePath = Path.Combine(dataDir, "archive.tar.lz4");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act: run the example code
                CompressToTarLz4.Run();

                // Assert: the archive should exist and contain data
                Assert.True(File.Exists(archivePath), "The LZ4 compressed tar archive should be created.");

                FileInfo archiveInfo = new FileInfo(archivePath);
                Assert.True(archiveInfo.Length > 0, "The created archive file should have a non‑zero size.");
            }
            finally
            {
                // Cleanup: remove generated files and, if empty, the Data folder
                foreach (string path in new[] { file1, file2, archivePath })
                {
                    if (File.Exists(path))
                        File.Delete(path);
                }

                try
                {
                    if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                        Directory.Delete(dataDir);
                }
                catch
                {
                    // Ignored – cleanup should not fail the test
                }
            }
        }
    }
}