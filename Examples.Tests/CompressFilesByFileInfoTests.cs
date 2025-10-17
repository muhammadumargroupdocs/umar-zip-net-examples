
using System.IO;
using System.Text;
using Xunit;
using Aspose.Zip;
using Aspose.Zip.Saving;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests.CompressingAndDecompressingFiles
{
    public class CompressFilesByFileInfoTests
    {
        [Fact]
        public void Run_CreatesZipFileWithExpectedEntries()
        {
            // Arrange: create a temporary Data folder relative to the test assembly base directory
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create dummy source files that the example expects
            string file1Path = Path.Combine(dataDir, "alice29.txt");
            string file2Path = Path.Combine(dataDir, "fields.c");
            File.WriteAllText(file1Path, "Dummy content for alice29");
            File.WriteAllText(file2Path, "Dummy content for fields.c");

            // Ensure any previous output zip is removed
            string zipPath = Path.Combine(dataDir, "CompressFilesByFileInfo_out.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            try
            {
                // Act: invoke the example code
                CompressFilesByFileInfo.Run();

                // Assert: the zip file should exist and not be empty
                Assert.True(File.Exists(zipPath), "The zip file should have been created.");

                // Load the zip archive and verify it contains the two expected entries
                using (var archive = new Archive())
                {
                    using (FileStream zipStream = File.OpenRead(zipPath))
                    {
                        archive.Load(zipStream);
                    }

                    Assert.Contains(archive.Entries, e => e.Name == "alice29.txt");
                    Assert.Contains(archive.Entries, e => e.Name == "fields.c");
                }
            }
            finally
            {
                // Cleanup temporary files and directories
                if (File.Exists(file1Path)) File.Delete(file1Path);
                if (File.Exists(file2Path)) File.Delete(file2Path);
                if (File.Exists(zipPath)) File.Delete(zipPath);
                try { Directory.Delete(dataDir, true); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}