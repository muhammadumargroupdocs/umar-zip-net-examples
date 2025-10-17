
using System.IO;
using Xunit;
using Examples.Core.CompressToTarXX;

namespace Examples.Tests
{
    public class CompressToCpioBz2Tests
    {
        [Fact]
        public void CompressToCpioBz2_ShouldCreateArchiveFile()
        {
            // Arrange
            // Resolve the same data directory used by the example.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string archivePath = Path.Combine(dataDir, "archive.tcpiobz2");

            // Ensure a clean start – delete any leftover archive from previous runs.
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            // Act
            // Run the example method – any exception will cause the test to fail.
            CompressToCpioBz2.Run();

            // Assert
            // Verify that the expected archive file was created and is not empty.
            Assert.True(File.Exists(archivePath), $"Expected archive file '{archivePath}' was not created.");

            FileInfo info = new FileInfo(archivePath);
            Assert.True(info.Length > 0, "Created archive file is empty.");

            // Cleanup – remove the generated file so the test can be run repeatedly.
            File.Delete(archivePath);
        }
    }
}