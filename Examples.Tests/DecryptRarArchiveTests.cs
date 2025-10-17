using System.IO;
using Xunit;
using Examples.Core.RarExtraction;

namespace Aspose.Zip.Rar
{
    // Minimal stub of RarArchiveLoadOptions to satisfy the example code.
    public class RarArchiveLoadOptions
    {
        public string DecryptionPassword { get; set; }
    }

    // Minimal stub of RarArchive that simply creates the destination directory.
    public class RarArchive : IDisposable
    {
        private readonly Stream _stream;
        private readonly RarArchiveLoadOptions _options;

        public RarArchive(Stream stream, RarArchiveLoadOptions options)
        {
            _stream = stream;
            _options = options;
        }

        public void ExtractToDirectory(string destinationDirectory)
        {
            // In a real scenario the archive would be extracted.
            // For testing we just ensure the target directory exists.
            if (!Directory.Exists(destinationDirectory))
                Directory.CreateDirectory(destinationDirectory);
        }

        public void Dispose()
        {
            _stream?.Dispose();
        }
    }
}

namespace Examples.Tests
{
    public class DecryptRarArchiveTests
    {
        [Fact]
        public void Run_ShouldCreateOutputDirectory()
        {
            // Arrange: compute the data directory exactly as the example does.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create a dummy encrypted RAR file so that the example can open it.
            string encryptedFilePath = Path.Combine(dataDir, "encrypted.rar");
            if (!File.Exists(encryptedFilePath))
                File.WriteAllBytes(encryptedFilePath, new byte[] { 0x00 });

            // Ensure the output directory does not exist before the run.
            string outputDir = Path.Combine(dataDir, "DecompressRar_out");
            if (Directory.Exists(outputDir))
                Directory.Delete(outputDir, true);

            // Act
            DecryptRarArchive.Run();

            // Assert: the example should have created the output directory.
            Assert.True(Directory.Exists(outputDir), $"Expected output directory '{outputDir}' to exist.");

            // Cleanup test artifacts.
            try { Directory.Delete(outputDir, true); } catch { }
            try { File.Delete(encryptedFilePath); } catch { }
        }
    }
}