
using System.IO;
using Aspose.Zip;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests
{
    public class CompressSingleFileTests
    {
        [Fact]
        public void CompressSingleFile_ShouldCreateZipContainingSourceFile()
        {
            // Arrange: locate the Data folder used by the example and ensure required files exist
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir); // create if missing

            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            // Write a simple test file – the content does not matter for the zip creation
            File.WriteAllText(sourceFilePath, "Test content for compression.");

            string zipPath = Path.Combine(dataDir, "CompressSingleFile_out.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath); // ensure a clean start

            try
            {
                // Act: run the example method which performs the compression
                CompressSingleFile.Run();

                // Assert: the zip file should exist and not be empty
                Assert.True(File.Exists(zipPath), "Expected zip file was not created.");
                FileInfo zipInfo = new FileInfo(zipPath);
                Assert.True(zipInfo.Length > 0, "Created zip file is empty.");

                // Further assert: the archive should contain the expected entry
                using (FileStream zipStream = File.OpenRead(zipPath))
                using (var archive = new Archive(zipStream))
                {
                    var entry = archive.GetEntry("alice29.txt");
                    Assert.NotNull(entry);
                }
            }
            finally
            {
                // Cleanup: remove files created for the test
                try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { /* ignore */ }
                try { if (File.Exists(sourceFilePath)) File.Delete(sourceFilePath); } catch { /* ignore */ }

                // Remove the Data directory if it is empty (optional, safe to ignore failures)
                try { if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0) Directory.Delete(dataDir); } catch { /* ignore */ }
            }
        }
    }
}