using System.IO;
using Xunit;
using Examples.Core.Zstandard;

namespace Examples.Tests
{
    public class DecompressZStandardFileTests
    {
        [Fact]
        public void Run_ShouldExecuteWithoutThrowing()
        {
            // Arrange: ensure the expected data directory exists.
            // The example calculates the data folder as four levels up from the base directory.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Optionally create a placeholder archive file if it does not exist.
            // The real example expects a valid Zstandard archive; for the purpose of this test
            // we only need the file to be present so that the method can attempt to open it.
            string archivePath = Path.Combine(dataDir, "archive.zst");
            if (!File.Exists(archivePath))
            {
                // Create an empty file as a placeholder.
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Act
            Exception caught = Record.Exception(() => DecompressZStandardFile.Run());

            // Assert
            // The test passes if no exception is thrown during execution.
            Assert.Null(caught);
        }
    }
}