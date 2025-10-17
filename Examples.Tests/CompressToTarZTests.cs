
using System;
using System.IO;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToTarZTests : IDisposable
    {
        private readonly string _dataDir;
        private readonly string[] _testFiles = { "alice29.txt", "lcet10.txt" };
        private readonly string _archiveFile;

        public CompressToTarZTests()
        {
            // Resolve the same data directory used by the example code
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(_dataDir);

            // Create minimal input files required for compression
            foreach (var file in _testFiles)
            {
                File.WriteAllText(Path.Combine(_dataDir, file), $"Sample content for {file}");
            }

            _archiveFile = Path.Combine(_dataDir, "archive.tar.z");

            // Ensure a previous run does not interfere with the test
            if (File.Exists(_archiveFile))
                File.Delete(_archiveFile);
        }

        [Fact]
        public void CompressToTarZ_ShouldCreateCompressedTarArchive()
        {
            // Act
            CompressToTarZ.Run();

            // Assert
            Assert.True(File.Exists(_archiveFile), $"Expected archive not found: {_archiveFile}");
            var info = new FileInfo(_archiveFile);
            Assert.True(info.Length > 0, "The generated archive should have a non‑zero size.");
        }

        // Clean up the temporary files and folder after each test execution
        public void Dispose()
        {
            if (File.Exists(_archiveFile))
                File.Delete(_archiveFile);

            foreach (var file in _testFiles)
            {
                var path = Path.Combine(_dataDir, file);
                if (File.Exists(path))
                    File.Delete(path);
            }

            try
            {
                if (Directory.Exists(_dataDir) && Directory.GetFileSystemEntries(_dataDir).Length == 0)
                    Directory.Delete(_dataDir);
            }
            catch
            {
                // Swallow any exception – the directory may be shared with other tests
            }
        }
    }
}