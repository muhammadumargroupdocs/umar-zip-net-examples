
using System.IO;
using System.IO.Compression;
using Xunit;
using Examples.Core.FormatDetection;

namespace FormatDetection.Tests
{
    public class ExtractDetectingTests
    {
        [Fact]
        public void Run_ShouldExtractArchivesAndCreateOutputDirectory()
        {
            // Arrange: locate the data directory used by the implementation
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Ensure a clean environment
            foreach (var file in Directory.GetFiles(dataDir, "archive.*"))
                File.Delete(file);
            foreach (var dir in Directory.GetDirectories(dataDir, "*_out"))
                Directory.Delete(dir, true);

            // Create a simple ZIP archive named "archive.zip" containing a single text file
            string zipPath = Path.Combine(dataDir, "archive.zip");
            using (FileStream fs = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                ZipArchiveEntry entry = zip.CreateEntry("test.txt");
                using (StreamWriter writer = new StreamWriter(entry.Open()))
                {
                    writer.Write("hello");
                }
            }

            try
            {
                // Act
                ExtractDetecting.Run();

                // Assert: an output directory ending with "_out" should have been created
                string[] outDirs = Directory.GetDirectories(dataDir, "*_out");
                Assert.Single(outDirs); // only one archive processed in this test
                string outDir = outDirs[0];
                Assert.True(Directory.Exists(outDir), $"Expected output directory '{outDir}' does not exist.");

                // The extracted file should exist and contain the expected content
                string extractedFilePath = Path.Combine(outDir, "test.txt");
                Assert.True(File.Exists(extractedFilePath), $"Extracted file '{extractedFilePath}' not found.");

                string content = File.ReadAllText(extractedFilePath);
                Assert.Equal("hello", content);
            }
            finally
            {
                // Cleanup: remove created files and directories
                if (File.Exists(zipPath))
                    File.Delete(zipPath);

                foreach (var dir in Directory.GetDirectories(dataDir, "*_out"))
                {
                    try { Directory.Delete(dir, true); } catch { /* ignore cleanup errors */ }
                }
            }
        }
    }
}