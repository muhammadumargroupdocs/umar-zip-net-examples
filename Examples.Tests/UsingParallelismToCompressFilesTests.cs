
using System.IO;
using System.Text;
using Aspose.Zip;
using Aspose.Zip.Saving;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace CompressingAndDecompressingFiles.Tests
{
    public class UsingParallelismToCompressFilesTests
    {
        [Fact]
        public void Run_CreatesZipWithTwoEntries_AndDoesNotThrow()
        {
            // Arrange
            // Determine the Data folder that the example expects (four levels up from the test assembly's base directory)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Data"));
            Directory.CreateDirectory(dataDir);

            // Create two source text files with known content
            string file1Path = Path.Combine(dataDir, "alice29.txt");
            string file2Path = Path.Combine(dataDir, "asyoulik.txt");
            File.WriteAllText(file1Path, "Lorem ipsum dolor sit amet, alice29.", Encoding.UTF8);
            File.WriteAllText(file2Path, "Lorem ipsum dolor sit amet, asyoulik.", Encoding.UTF8);

            // Expected output zip file path
            string zipPath = Path.Combine(dataDir, "UsingParallelismToCompressFiles_out.zip");

            try
            {
                // Act
                UsingParallelismToCompressFiles.Run();

                // Assert
                Assert.True(File.Exists(zipPath), $"The zip file '{zipPath}' should have been created.");

                // Validate that the zip contains the two entries with correct names.
                using (FileStream zipStream = File.OpenRead(zipPath))
                using (var archive = new Archive(zipStream))
                {
                    // Ensure exactly two entries are present.
                    Assert.Equal(2, archive.Entries.Count);

                    // Verify each expected entry exists.
                    bool hasAlice = false, hasAsYou = false;
                    foreach (var entry in archive.Entries)
                    {
                        if (entry.Name.Equals("alice29.txt", StringComparison.OrdinalIgnoreCase))
                            hasAlice = true;
                        if (entry.Name.Equals("asyoulik.txt", StringComparison.OrdinalIgnoreCase))
                            hasAsYou = true;
                    }

                    Assert.True(hasAlice, "Archive should contain 'alice29.txt'.");
                    Assert.True(hasAsYou, "Archive should contain 'asyoulik.txt'.");

                    // Optional: verify the archive comment matches what the example sets.
                    Assert.Equal("There are two poems from Canterbury corpus", archive.Comment);
                }
            }
            finally
            {
                // Cleanup: delete created files and directory if empty.
                if (File.Exists(zipPath))
                    File.Delete(zipPath);
                if (File.Exists(file1Path))
                    File.Delete(file1Path);
                if (File.Exists(file2Path))
                    File.Delete(file2Path);

                // Remove the Data folder if it is empty (ignore any exceptions).
                try
                {
                    if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                        Directory.Delete(dataDir);
                }
                catch
                {
                    // Swallow any cleanup exceptions – they should not affect test outcome.
                }
            }
        }
    }
}