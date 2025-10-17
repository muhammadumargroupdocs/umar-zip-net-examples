using Xunit;
using System;
using System.IO;
using System.Text;
using Aspose.Zip.Lzip;
using Examples.Core.Lzip;

namespace Examples.Tests.Lzip
{
    public class DecompressLzipFileTests
    {
        private readonly string _dataDir;

        public DecompressLzipFileTests()
        {
            // Resolve the data folder relative to the test assembly location.
            _dataDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\Data"));
        }

        [Fact]
        public void Run_ShouldExtractFileSuccessfully()
        {
            // Arrange
            string archivePath = Path.Combine(_dataDir, "archive.lz");
            string outputPath = Path.Combine(_dataDir, "alice29_out.txt");

            // Ensure any leftover output file from previous runs is removed.
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            // Verify the test archive exists; if not, the test cannot proceed.
            Assert.True(File.Exists(archivePath), $"Test archive not found: {archivePath}");

            // Act
            // Capture console output to verify the success message.
            using (var consoleOut = new StringWriter())
            {
                Console.SetOut(consoleOut);
                DecompressLzipFile.Run();
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });

                // Assert
                // 1) The extracted file should now exist.
                Assert.True(File.Exists(outputPath), $"Extracted file was not created: {outputPath}");

                // 2) The extracted file should contain data (non‑empty).
                var extractedBytes = File.ReadAllBytes(outputPath);
                Assert.NotEmpty(extractedBytes);

                // 3) The method should have printed the expected success message.
                string consoleMessage = consoleOut.ToString().Trim();
                Assert.Equal("Successfully Opened lzip Archive", consoleMessage);
            }
        }
    }
}