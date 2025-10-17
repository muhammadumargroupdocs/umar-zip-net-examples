
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToCpioXzTests
    {
        [Fact]
        public void CompressToCpioXz_Run_CreatesCompressedArchive()
        {
            // Arrange: locate the Data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string archivePath = Path.Combine(dataDir, "archive.cpio.xz");

            // Ensure a clean state by deleting any existing archive file
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act: execute the example code
                CompressToCpioXz.Run();

                // Assert: the compressed archive should now exist
                Assert.True(File.Exists(archivePath), $"Expected archive file not found: {archivePath}");
            }
            finally
            {
                // Cleanup: remove the generated file to keep the test environment tidy
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
            }
        }
    }
}