
using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFolders;

namespace CompressingAndDecompressingFolders.Tests
{
    public class CompressDirectoryTests : IDisposable
    {
        private readonly string _dataDir;
        private readonly string _zipPath1;
        private readonly string _zipPath2;

        public CompressDirectoryTests()
        {
            // Compute the data directory path the same way the example does.
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            _zipPath1 = Path.Combine(_dataDir, "CompressDirectory_out.zip");
            _zipPath2 = Path.Combine(_dataDir, "CompressDirectory2_out.zip");

            // Ensure a clean state before each test.
            DeleteIfExists(_zipPath1);
            DeleteIfExists(_zipPath2);
        }

        [Fact]
        public void CompressDirectory_Run_CreatesZipFiles()
        {
            // Act
            CompressDirectory.Run();

            // Assert
            Assert.True(File.Exists(_zipPath1), $"Expected zip file not found: {_zipPath1}");
            Assert.True(File.Exists(_zipPath2), $"Expected zip file not found: {_zipPath2}");

            // Verify that the files are not empty.
            FileInfo info1 = new FileInfo(_zipPath1);
            FileInfo info2 = new FileInfo(_zipPath2);
            Assert.True(info1.Length > 0, $"Zip file {_zipPath1} is empty.");
            Assert.True(info2.Length > 0, $"Zip file {_zipPath2} is empty.");
        }

        // Cleanup created files after each test.
        public void Dispose()
        {
            DeleteIfExists(_zipPath1);
            DeleteIfExists(_zipPath2);
        }

        private void DeleteIfExists(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // Ignored – cleanup should not cause test failures.
            }
        }
    }
}