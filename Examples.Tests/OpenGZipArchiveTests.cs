using System;
using System.IO;
using System.IO.Compression;
using Xunit;
using Examples.Core.GZip;

namespace Examples.Tests
{
    public class OpenGZipArchiveTests : IDisposable
    {
        private readonly string _dataDir;

        public OpenGZipArchiveTests()
        {
            // Compute the same data directory used by the example (..\..\..\..\Data relative to BaseDirectory)
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(_dataDir);

            // Prepare a simple gzip archive (archive.gz) containing the text "Hello World"
            string archivePath = Path.Combine(_dataDir, "archive.gz");
            using (FileStream fileStream = File.Create(archivePath))
            using (GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Compress))
            {
                byte[] content = System.Text.Encoding.UTF8.GetBytes("Hello World");
                gzipStream.Write(content, 0, content.Length);
            }
        }

        [Fact]
        public void OpenGZipArchive_ShouldExtractArchiveWithoutErrors()
        {
            // Act: run the example method
            OpenGZipArchive.Run();

            // Assert: the extracted file should exist and contain data
            string extractedFile = Path.Combine(_dataDir, "data.bin");
            Assert.True(File.Exists(extractedFile), $"Expected extracted file '{extractedFile}' to exist.");

            FileInfo info = new FileInfo(extractedFile);
            Assert.True(info.Length > 0, "Extracted file should not be empty.");
        }

        public void Dispose()
        {
            // Cleanup the Data folder created for the test
            if (Directory.Exists(_dataDir))
            {
                try
                {
                    Directory.Delete(_dataDir, recursive: true);
                }
                catch
                {
                    // Ignoring cleanup errors as they are not critical for the test outcome
                }
            }
        }
    }
}