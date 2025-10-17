
using System.IO;
using System.Text;
using Aspose.Zip;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests.CompressingAndDecompressingFiles
{
    public class CompressMultipleFilesTests
    {
        private readonly string _dataDir;

        public CompressMultipleFilesTests()
        {
            // Resolve the same data directory that the example uses:
            //   Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(_dataDir);
        }

        [Fact]
        public void CompressMultipleFiles_ShouldCreateZipWithTwoEntriesAndComment()
        {
            // ---------- Arrange ----------
            // Prepare source files required by the example.
            string sourceFile1 = Path.Combine(_dataDir, "alice29.txt");
            string sourceFile2 = Path.Combine(_dataDir, "asyoulik.txt");
            File.WriteAllText(sourceFile1, "Sample content for alice29.");
            File.WriteAllText(sourceFile2, "Sample content for asyoulik.");

            // Ensure any previous output is removed.
            string zipPath = Path.Combine(_dataDir, "CompressMultipleFiles_out.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            // ---------- Act ----------
            CompressMultipleFiles.Run();

            // ---------- Assert ----------
            // Verify that the zip file was created.
            Assert.True(File.Exists(zipPath), $"Expected zip file not found at '{zipPath}'.");

            // Open the zip using Aspose.Zip to inspect its contents.
            using (FileStream zipStream = File.OpenRead(zipPath))
            {
                var archive = new Archive();
                archive.Load(zipStream);

                // Verify comment.
                Assert.Equal("There are two poems from Canterbury corpus", archive.Comment);

                // Verify that both entries exist.
                bool hasAlice = false;
                bool hasAsYouLik = false;
                foreach (var entry in archive.Entries)
                {
                    if (entry.Name.Equals("alice29.txt", StringComparison.OrdinalIgnoreCase))
                        hasAlice = true;
                    if (entry.Name.Equals("asyoulik.txt", StringComparison.OrdinalIgnoreCase))
                        hasAsYouLik = true;
                }

                Assert.True(hasAlice, "Archive does not contain entry 'alice29.txt'.");
                Assert.True(hasAsYouLik, "Archive does not contain entry 'asyoulik.txt'.");
            }

            // ---------- Cleanup ----------
            // Remove created files to keep the test environment tidy.
            File.Delete(sourceFile1);
            File.Delete(sourceFile2);
            File.Delete(zipPath);
        }
    }
}