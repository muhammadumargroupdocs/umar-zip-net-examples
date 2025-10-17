
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelLzipExtractonTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionWithoutThrowing()
        {
            // Arrange
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            string archivePath = Path.Combine(dataDir, "archive.lz");
            string outputPath = Path.Combine(dataDir, "lzip_out.bin");

            // Ensure a dummy archive file exists (even if it's not a valid LZIP file)
            if (!File.Exists(archivePath))
                File.WriteAllBytes(archivePath, Array.Empty<byte>());

            // Remove any previous output file
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            try
            {
                // Act
                CancelLzipExtracton.Run();

                // Assert
                // The operation should have been cancelled, therefore the output file should not exist.
                Assert.False(File.Exists(outputPath), "The extraction output file should not be created when the operation is cancelled.");
            }
            finally
            {
                // Cleanup temporary files
                if (File.Exists(archivePath))
                    File.Delete(archivePath);

                if (File.Exists(outputPath))
                    File.Delete(outputPath);
            }
        }
    }
}