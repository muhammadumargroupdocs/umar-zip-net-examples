
using Xunit;
using System;
using System.IO;
using Examples.Core.SevenZip;

namespace Examples.Tests
{
    public class CreateSevenZipEntriesTests
    {
        [Fact]
        public void Run_ShouldCreateSevenZipArchiveFile()
        {
            // Arrange: compute the data directory used by the example
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir); // ensure it exists

            // create a dummy file so the archive has at least one entry
            string dummyFilePath = Path.Combine(dataDir, "dummy.txt");
            File.WriteAllText(dummyFilePath, "Test content");

            // ensure any previous archive is removed
            string archivePath = Path.Combine(baseDir, "SevenZip.7z");
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            // Act
            CreateSevenZipEntries.Run();

            // Assert
            Assert.True(File.Exists(archivePath), "SevenZip.7z should be created");
            FileInfo info = new FileInfo(archivePath);
            Assert.True(info.Length > 0, "Created archive should not be empty");

            // Cleanup
            File.Delete(archivePath);
            File.Delete(dummyFilePath);
            // Note: we keep the Data directory intact to avoid affecting other tests or data.
        }
    }
}