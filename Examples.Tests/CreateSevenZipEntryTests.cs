
using System.IO;
using System.Linq;
using Xunit;
using Aspose.Zip.SevenZip;
using Examples.Core.SevenZip;

namespace Examples.Tests;

public class CreateSevenZipEntryTests
{
    [Fact]
    public void CreateSevenZipEntry_ShouldCreateArchiveWithEntry()
    {
        // Arrange: create an isolated temporary working directory
        string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        string originalCurrent = Directory.GetCurrentDirectory();

        try
        {
            Directory.SetCurrentDirectory(tempDir);
            string archivePath = Path.Combine(tempDir, "archive.7z");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            // Act: run the example code
            CreateSevenZipEntry.Run();

            // Assert: the archive file must exist
            Assert.True(File.Exists(archivePath), "The archive file 'archive.7z' was not created.");

            // Further assert: the archive must contain the expected entry "file.dat"
            using (FileStream fs = File.OpenRead(archivePath))
            using (SevenZipArchive archive = new SevenZipArchive())
            {
                archive.Load(fs);
                var entry = archive.Entries.FirstOrDefault(e => e.FileName.Equals("file.dat", StringComparison.OrdinalIgnoreCase));
                Assert.NotNull(entry);
            }
        }
        finally
        {
            // Cleanup: restore original working directory and delete temp folder
            Directory.SetCurrentDirectory(originalCurrent);
            try
            {
                Directory.Delete(tempDir, true);
            }
            catch
            {
                // Ignored – cleanup failure should not cause the test to crash
            }
        }
    }
}