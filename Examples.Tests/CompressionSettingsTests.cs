
using System;
using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests.CompressingAndDecompressingFiles
{
    public class CompressionSettingsTests
    {
        [Fact]
        public void UsingBzip2CompressionSettings_ShouldCreateZip()
        {
            // Arrange
            string dataDir = CreateTempDataDir();

            try
            {
                // Act
                CompressionSettings.UsingBzip2CompressionSettings(dataDir);

                // Assert
                string zipPath = Path.Combine(dataDir, "Bzip2Compression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingLZMACompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingLZMACompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "LZMACompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingPPMdCompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingPPMdCompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "PPMdCompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingEnhancedDeflateCompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingEnhancedDeflateCompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "EnhancedDeflateCompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingStoreCompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingStoreCompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "StoreCompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingXzCompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingXzCompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "XzCompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        [Fact]
        public void UsingZstandardCompressionSettings_ShouldCreateZip()
        {
            string dataDir = CreateTempDataDir();

            try
            {
                CompressionSettings.UsingZstandardCompressionSettings(dataDir);
                string zipPath = Path.Combine(dataDir, "ZstandardCompression_out.zip");
                Assert.True(File.Exists(zipPath), $"Expected zip file not found: {zipPath}");
            }
            finally
            {
                CleanupTempDir(dataDir);
            }
        }

        // Helper to create a temporary data directory with a sample.txt file.
        private static string CreateTempDataDir()
        {
            string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "sample.txt"), "Sample content");
            return dir;
        }

        // Helper to clean up the temporary directory.
        private static void CleanupTempDir(string dir)
        {
            if (Directory.Exists(dir))
            {
                try
                {
                    Directory.Delete(dir, recursive: true);
                }
                catch
                {
                    // Swallow any exceptions during cleanup to avoid test failures.
                }
            }
        }
    }
}