
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToCpioGzTests
    {
        [Fact]
        public void Run_ShouldCreateArchiveFile()
        {
            // Arrange: locate the same Data folder the example uses
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create the input files expected by the example
            string alicePath = Path.Combine(dataDir, "alice29.txt");
            string lcetPath = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(alicePath, "Alice content");
            File.WriteAllText(lcetPath, "Lcet content");

            string archivePath = Path.Combine(dataDir, "archive.cpio.gz");

            try
            {
                // Act: run the example code
                CompressToCpioGz.Run();

                // Assert: the gzipped CPIO archive should have been created
                Assert.True(File.Exists(archivePath), $"Expected archive file not found: {archivePath}");
            }
            finally
            {
                // Cleanup: remove files created during the test
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
                if (File.Exists(alicePath))
                    File.Delete(alicePath);
                if (File.Exists(lcetPath))
                    File.Delete(lcetPath);
            }
        }
    }
}