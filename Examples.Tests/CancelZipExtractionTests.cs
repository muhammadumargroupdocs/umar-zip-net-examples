
using System.IO;
using System.IO.Compression;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelZipExtractionTests
    {
        [Fact]
        public void CancelZipExtraction_ShouldCancelAndReport()
        {
            // Arrange: determine the data directory used by the example (..\..\..\..\Data)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Prepare a source folder with several large files to ensure extraction takes longer than 500 ms
            string sourceDir = Path.Combine(dataDir, "zip_source");
            Directory.CreateDirectory(sourceDir);
            for (int i = 0; i < 5; i++)
            {
                string filePath = Path.Combine(sourceDir, $"file{i}.bin");
                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    // Create a 2 MB file (filled with zeros)
                    fs.SetLength(2 * 1024 * 1024);
                }
            }

            // Create the archive.zip that the example will try to extract
            string zipPath = Path.Combine(dataDir, "archive.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            ZipFile.CreateFromDirectory(sourceDir, zipPath, CompressionLevel.Fastest, includeBaseDirectory: false);

            // Ensure the extraction output folder does not exist before the run
            string outDir = Path.Combine(dataDir, "zip_out");
            if (Directory.Exists(outDir))
                Directory.Delete(outDir, recursive: true);

            // Capture console output
            var originalOut = Console.Out;
            using var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            try
            {
                // Act: run the example (it implements its own cancellation after 500 ms)
                CancelZipExtraction.Run();
            }
            finally
            {
                // Restore the original console output regardless of test outcome
                Console.SetOut(originalOut);
            }

            string output = consoleOutput.ToString();

            // Assert: the example should have reported successful cancellation
            Assert.Contains("Successfully cancelled ZIP Archive extraction", output);

            // Assert: the extraction folder should either not exist or be empty (cancellation should prevent full extraction)
            bool outExists = Directory.Exists(outDir);
            if (outExists)
            {
                // If the folder exists, ensure it contains no extracted files
                Assert.Empty(Directory.GetFileSystemEntries(outDir));
            }

            // Cleanup generated files/folders (optional, test runner cleanup may handle this)
            if (Directory.Exists(sourceDir))
                Directory.Delete(sourceDir, recursive: true);
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            if (Directory.Exists(outDir))
                Directory.Delete(outDir, recursive: true);
        }
    }
}