
using System;
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX; // Reference to the example implementation

namespace CompressToTarXX.Tests
{
    public class CompressToTarXzTests
    {
        [Fact]
        public void Run_ShouldCreateTarXzArchive()
        {
            // Arrange
            // Determine the data directory used by the example (relative to the test assembly)
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string archivePath = Path.Combine(dataDir, "archive.tar.xz");

            // Ensure any previous archive is removed before the test runs
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            try
            {
                // Act
                CompressToTarXz.Run();

                // Assert
                Assert.True(File.Exists(archivePath), $"Expected archive file was not created at: {archivePath}");
            }
            finally
            {
                // Cleanup: remove the generated archive file to keep test environment clean
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
            }
        }
    }
}