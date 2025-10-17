
using System.IO;
using Xunit;
using Examples.Core.Lzma;   // Namespace containing DecompressFromLzma

namespace Examples.Tests
{
    public class DecompressFromLzmaTests
    {
        [Fact]
        public void DecompressFromLzma_ShouldRunWithoutErrors()
        {
            // Arrange: replicate the data directory layout used by the example.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Ensure a placeholder LZMA archive exists to prevent FileNotFoundException.
            string archivePath = Path.Combine(dataDir, "archive.lzma");
            if (!File.Exists(archivePath))
            {
                // Write a minimal valid LZMA header (13 bytes) for an empty stream.
                // This is sufficient for many LZMA readers to consider the file valid.
                byte[] minimalLzma = new byte[] { 0x5D, 0x00, 0x00, 0x80, 0x00,
                                                  0xFF, 0xFF, 0xFF, 0xFF,
                                                  0xFF, 0xFF, 0xFF, 0xFF };
                File.WriteAllBytes(archivePath, minimalLzma);
            }

            // Ensure any previous output file is removed.
            string outputPath = Path.Combine(dataDir, "alice29_out.txt");
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            // Act: run the example method.
            DecompressFromLzma.Run();

            // Assert: the output file should have been created by the example.
            Assert.True(File.Exists(outputPath),
                $"Expected the extracted file '{outputPath}' to exist after running DecompressFromLzma.");
        }
    }
}