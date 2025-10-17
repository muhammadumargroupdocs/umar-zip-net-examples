
using System.IO;
using Xunit;
using Cpio; // Namespace containing CompressToCpioZ

namespace Cpio.Tests
{
    public class CompressToCpioZTests
    {
        [Fact]
        public void CompressToCpioZ_ShouldCreateCompressedArchive()
        {
            // Arrange: determine the data directory used by the example and ensure it exists
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create the source files expected by the example
            string file1 = Path.Combine(dataDir, "alice29.txt");
            string file2 = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(file1, "Dummy content for alice29");
            File.WriteAllText(file2, "Dummy content for lcet10");

            // Ensure any previous archive is removed
            string archivePath = Path.Combine(dataDir, "archive.cpio.z");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act: run the example method
                CompressToCpioZ.Run();

                // Assert: the compressed archive should now exist
                Assert.True(File.Exists(archivePath), $"Expected archive not found at {archivePath}");
            }
            finally
            {
                // Cleanup: remove test files and directory (if empty)
                if (File.Exists(file1)) File.Delete(file1);
                if (File.Exists(file2)) File.Delete(file2);
                if (File.Exists(archivePath)) File.Delete(archivePath);
                // Optionally delete the Data folder if it is empty
                try { Directory.Delete(dataDir); } catch { /* ignore if not empty */ }
            }
        }
    }
}