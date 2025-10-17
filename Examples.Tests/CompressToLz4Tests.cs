
using System.IO;
using Xunit;
using Examples.Core.Lzma;

namespace Examples.Tests
{
    public class CompressToLz4Tests
    {
        [Fact]
        public void CompressToLz4_ShouldCreateArchiveFile()
        {
            // Arrange: compute the Data directory path used by the example
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create a source file that will be compressed
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            File.WriteAllText(sourceFilePath, "Sample text for LZ4 compression.");

            // Ensure any previous archive file is removed
            string archiveFilePath = Path.Combine(dataDir, "archive.lz4");
            if (File.Exists(archiveFilePath))
                File.Delete(archiveFilePath);

            // Capture console output
            var originalOut = Console.Out;
            try
            {
                using var sw = new StringWriter();
                Console.SetOut(sw);

                // Act: run the example
                CompressToLz4.Run();

                // Assert: console output contains the success message
                string consoleOutput = sw.ToString();
                Assert.Contains("Successfully Compressed a File", consoleOutput);
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }

            // Assert: the archive file was created
            Assert.True(File.Exists(archiveFilePath), "The LZ4 archive file was not created.");

            // Cleanup temporary files
            File.Delete(sourceFilePath);
            File.Delete(archiveFilePath);
        }
    }
}