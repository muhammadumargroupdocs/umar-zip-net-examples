
using System.IO;
using Xunit;
using Cpio; // Adjust if the actual namespace differs, e.g., Examples.Core.CompressToTarXX

namespace Cpio.Tests
{
    public class CompressToCpioLzTests
    {
        [Fact]
        public void Run_ShouldCreateArchiveFile()
        {
            // Arrange
            // Resolve the data directory used by the example (four levels up from the base directory)
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create dummy source files expected by the example
            string fileAlice = Path.Combine(dataDir, "alice29.txt");
            string fileLcet = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(fileAlice, "Dummy content for alice29");
            File.WriteAllText(fileLcet, "Dummy content for lcet10");

            // Ensure any previous archive is removed
            string archivePath = Path.Combine(dataDir, "archive.cpio.lz");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act
                CompressToCpioLz.Run();

                // Assert
                Assert.True(File.Exists(archivePath), $"Expected archive file '{archivePath}' was not created.");
            }
            finally
            {
                // Cleanup test artifacts
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
                if (File.Exists(fileAlice))
                    File.Delete(fileAlice);
                if (File.Exists(fileLcet))
                    File.Delete(fileLcet);
            }
        }
    }
}