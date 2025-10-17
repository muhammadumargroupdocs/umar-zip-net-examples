
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToTarBz2Tests
    {
        [Fact]
        public void Run_CreatesTarBz2Archive()
        {
            // Arrange: compute the data directory exactly as the example does
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create the files that the example expects
            string file1 = Path.Combine(dataDir, "alice29.txt");
            string file2 = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(file1, "Sample content for alice29.txt");
            File.WriteAllText(file2, "Sample content for lcet10.txt");

            // Ensure any previous archive is removed
            string archivePath = Path.Combine(dataDir, "archive.tar.bz2");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act: run the example method
                CompressToTarBz2.Run();

                // Assert: the archive file should now exist and be non‑empty
                Assert.True(File.Exists(archivePath), "The archive.tar.bz2 file was not created.");
                Assert.True(new FileInfo(archivePath).Length > 0, "The created archive file is empty.");
            }
            finally
            {
                // Clean up test artifacts
                if (File.Exists(file1))
                    File.Delete(file1);
                if (File.Exists(file2))
                    File.Delete(file2);
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
                // Optionally remove the data directory if it was created solely for the test
                if (Directory.Exists(dataDir) && Directory.GetFiles(dataDir).Length == 0)
                    Directory.Delete(dataDir);
            }
        }
    }
}