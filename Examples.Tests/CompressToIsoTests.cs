
using System.IO;
using Xunit;
using Examples.Core.Iso;

namespace Examples.Tests.Iso
{
    public class CompressToIsoTests
    {
        [Fact]
        public void Run_ShouldCreateIsoArchiveWithoutErrors()
        {
            // Arrange
            // Compute the same data directory that the example uses.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create a dummy source file that the example expects.
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            File.WriteAllText(sourceFilePath, "Dummy content for ISO test.");

            string isoPath = Path.Combine(dataDir, "archive_out.iso");

            // Ensure any previous output is removed.
            if (File.Exists(isoPath))
                File.Delete(isoPath);

            try
            {
                // Act
                CompressToIso.Run();

                // Assert
                Assert.True(File.Exists(isoPath), $"ISO archive was not created at expected path: {isoPath}");
            }
            finally
            {
                // Cleanup: remove created files and directory.
                if (File.Exists(sourceFilePath))
                    File.Delete(sourceFilePath);
                if (File.Exists(isoPath))
                    File.Delete(isoPath);
                // Optionally remove the Data folder if it is empty.
                if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                    Directory.Delete(dataDir);
            }
        }
    }
}