using System.IO;
using Xunit;
using Xunit.Sdk;
using Examples.Core.Xar;

namespace Examples.Tests
{
    public class DecompressXarToFolderTests
    {
        [Fact]
        public void Run_ShouldExtractArchiveToOutputFolder()
        {
            // Arrange: compute the same data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outputDir = Path.Combine(dataDir, "DecompressXar_out");
            string sampleFile = Path.Combine(dataDir, "sample.xar");

            // Skip the test if the sample archive is not present
            if (!File.Exists(sampleFile))
                throw new SkipException($"Required file not found: {sampleFile}");

            // Ensure a clean state before running the example
            if (Directory.Exists(outputDir))
                Directory.Delete(outputDir, recursive: true);

            // Act
            DecompressXarToFolder.Run();

            // Assert that the output directory was created and contains extracted files
            Assert.True(Directory.Exists(outputDir), $"Output directory was not created: {outputDir}");
            var extractedFiles = Directory.GetFiles(outputDir, "*", SearchOption.AllDirectories);
            Assert.NotEmpty(extractedFiles);
        }
    }
}