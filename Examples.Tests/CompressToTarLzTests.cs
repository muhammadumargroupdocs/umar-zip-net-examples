
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToTarLzTests
    {
        [Fact]
        public void CompressToTarLz_ShouldCreateLzippedArchive()
        {
            // Arrange: determine the data directory used by the example
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);

            // Ensure the directory exists (create if necessary)
            Directory.CreateDirectory(dataDir);

            // Create the files that the example expects
            string file1Path = Path.Combine(dataDir, "alice29.txt");
            string file2Path = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(file1Path, "Sample content for alice29.txt");
            File.WriteAllText(file2Path, "Sample content for lcet10.txt");

            // Path of the expected archive
            string archivePath = Path.Combine(dataDir, "archive.tar.lz");

            // Remove any previous archive to avoid false positives
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act: run the example
                CompressToTarLz.Run();

                // Assert: the archive file should have been created
                Assert.True(File.Exists(archivePath), $"Archive file was not created at '{archivePath}'.");
            }
            finally
            {
                // Cleanup: delete the test files and archive
                if (File.Exists(file1Path))
                    File.Delete(file1Path);
                if (File.Exists(file2Path))
                    File.Delete(file2Path);
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
                // Optionally delete the Data folder if it is empty
                try { Directory.Delete(dataDir); } catch { /* ignore if not empty or fails */ }
            }
        }
    }
}