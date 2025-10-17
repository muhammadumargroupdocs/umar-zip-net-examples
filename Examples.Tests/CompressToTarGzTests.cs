
using System.IO;
using Xunit;
using CompressToTarXX; // Namespace of the example class

namespace CompressToTarXX.Tests
{
    public class CompressToTarGzTests
    {
        [Fact]
        public void CompressToTarGz_ShouldCreateGzippedTarArchive()
        {
            // ---------- Arrange ----------
            // Determine the data directory used by the example (four levels up from the test bin folder)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);

            // Ensure the directory exists
            Directory.CreateDirectory(dataDir);

            // Create the two source files expected by the example.
            // NOTE: The example concatenates the directory path with the file name (dataDir + "alice29.txt"),
            // so we must create the files using the same concatenation logic.
            string alicePath = dataDir + "alice29.txt";
            string lcetPath = dataDir + "lcet10.txt";
            File.WriteAllText(alicePath, "Dummy content for alice29.txt");
            File.WriteAllText(lcetPath, "Dummy content for lcet10.txt");

            // Path where the example will write the archive.
            string archivePath = dataDir + "archive.tar.gz";

            // Remove any leftover archive from previous runs.
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // ---------- Act ----------
                CompressToTarGz.Run();

                // ---------- Assert ----------
                // Verify that the gzipped tar archive was created.
                Assert.True(File.Exists(archivePath), $"Expected archive file '{archivePath}' to exist.");
            }
            finally
            {
                // ---------- Cleanup ----------
                // Delete the temporary files and directory created for the test.
                if (File.Exists(alicePath))
                    File.Delete(alicePath);
                if (File.Exists(lcetPath))
                    File.Delete(lcetPath);
                if (File.Exists(archivePath))
                    File.Delete(archivePath);

                // Attempt to delete the data directory if it is empty.
                try
                {
                    if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                        Directory.Delete(dataDir);
                }
                catch
                {
                    // Swallow any exceptions during cleanup – they should not affect the test result.
                }
            }
        }
    }
}