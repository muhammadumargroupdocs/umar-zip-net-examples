
using System.IO;
using Xunit;
using Examples.Core.RarExtraction;

namespace Examples.Tests.RarExtraction
{
    public class DecompressRarArchiveTests
    {
        [Fact]
        public void Run_ShouldExtractFiles_ToOutputDirectory()
        {
            // Arrange: locate the Data folder used by the example (four levels up from the test binary)
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outputDir = Path.Combine(dataDir, "DecompressRar_out");

            // Ensure a clean environment before execution
            if (Directory.Exists(outputDir))
                Directory.Delete(outputDir, recursive: true);

            try
            {
                // Act: execute the example method
                DecompressRarArchive.Run();

                // Assert: the output directory should be created
                Assert.True(Directory.Exists(outputDir),
                    $"Expected output directory '{outputDir}' to exist after extraction.");

                // Assert: at least one file should have been extracted
                string[] extractedFiles = Directory.GetFiles(outputDir, "*", SearchOption.AllDirectories);
                Assert.NotEmpty(extractedFiles);
            }
            finally
            {
                // Cleanup: remove the output directory after the test finishes
                if (Directory.Exists(outputDir))
                    Directory.Delete(outputDir, recursive: true);
            }
        }
    }
}