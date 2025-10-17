
using System.IO;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace PasswordProtectedArchives.Tests
{
    public class CompressMultipleFilesWithTraditionalEncryptionTests
    {
        [Fact]
        public void Run_ShouldCreatePasswordProtectedZipFile()
        {
            // Save the original working directory to restore later.
            string originalDirectory = Directory.GetCurrentDirectory();

            // Create an isolated temporary directory for the test.
            string tempRoot = Path.Combine(Path.GetTempPath(),
                "CompressMultipleFilesTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempRoot);

            // Path variables used by the example code (relative to the working directory).
            string corpusDir = Path.Combine(tempRoot, "CanterburyCorpus");
            string zipFileName = "CompressMultipleFilesWithTraditionalEncryption_out.zip";
            string zipFilePath = Path.Combine(tempRoot, zipFileName);

            try
            {
                // Switch the current directory to the temporary folder so that relative
                // paths used in the example resolve correctly.
                Directory.SetCurrentDirectory(tempRoot);

                // -----------------------------------------------------------------
                // Arrange: create the file structure expected by the example.
                // -----------------------------------------------------------------
                Directory.CreateDirectory(corpusDir);
                File.WriteAllText(Path.Combine(corpusDir, "alice29.txt"),
                    "Sample content for alice29.txt");
                File.WriteAllText(Path.Combine(corpusDir, "asyoulik.txt"),
                    "Sample content for asyoulik.txt");
                File.WriteAllText(Path.Combine(corpusDir, "fields.c"),
                    "int main() { return 0; }");

                // Ensure any leftover zip file from a previous run is removed.
                if (File.Exists(zipFileName))
                    File.Delete(zipFileName);

                // -----------------------------------------------------------------
                // Act: execute the example method.
                // -----------------------------------------------------------------
                CompressMultipleFilesWithTraditionalEncryption.Run();

                // -----------------------------------------------------------------
                // Assert: the zip file should exist and contain data.
                // -----------------------------------------------------------------
                Assert.True(File.Exists(zipFileName),
                    $"Expected zip file '{zipFileName}' to be created.");
                FileInfo zipInfo = new FileInfo(zipFileName);
                Assert.True(zipInfo.Length > 0,
                    $"Expected zip file '{zipFileName}' to have non‑zero size.");
            }
            finally
            {
                // -----------------------------------------------------------------
                // Cleanup: restore original directory and delete temp files.
                // -----------------------------------------------------------------
                Directory.SetCurrentDirectory(originalDirectory);

                // Delete the generated zip file if it exists.
                if (File.Exists(zipFilePath))
                {
                    try { File.Delete(zipFilePath); } catch { /* ignore */ }
                }

                // Recursively delete the temporary test directory.
                if (Directory.Exists(tempRoot))
                {
                    try { Directory.Delete(tempRoot, true); } catch { /* ignore */ }
                }
            }
        }
    }
}