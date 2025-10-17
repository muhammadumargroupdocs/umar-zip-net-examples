
using System.IO;
using Xunit;
using Examples.Core.Lha;

namespace Examples.Tests
{
    public class DecompressLhaToFolderTests
    {
        [Fact]
        public void DecompressLhaToFolder_Run_ShouldCreateOutputDirectory()
        {
            // Arrange
            // Resolve the same data directory the example uses.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Ensure a placeholder archive file exists – a zero‑byte .lha file is sufficient for this test.
            string archivePath = Path.Combine(dataDir, "archive.lha");
            if (!File.Exists(archivePath))
            {
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Determine the expected output folder and clean it up if it already exists.
            string outputDir = Path.Combine(dataDir, "DecompressLha_out");
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, recursive: true);
            }

            // Act
            // Run the example – any exception will cause the test to fail.
            DecompressLhaToFolder.Run();

            // Assert
            // Verify that the output directory was created.
            Assert.True(Directory.Exists(outputDir), $"Expected output directory '{outputDir}' to exist.");

            // Cleanup – remove the test artifacts.
            try
            {
                if (Directory.Exists(outputDir))
                {
                    Directory.Delete(outputDir, recursive: true);
                }
                if (File.Exists(archivePath))
                {
                    File.Delete(archivePath);
                }
                // If the data folder is empty after cleanup, delete it as well.
                if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                {
                    Directory.Delete(dataDir);
                }
            }
            catch
            {
                // Swallow any cleanup exceptions – they should not affect the test outcome.
            }
        }
    }
}