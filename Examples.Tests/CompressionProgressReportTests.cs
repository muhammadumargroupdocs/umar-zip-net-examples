
using System.IO;
using Xunit;
using Examples.Core.EventHandling;

namespace Examples.Tests
{
    public class CompressionProgressReportTests
    {
        [Fact]
        public void CompressionProgressReport_ShouldCompressAndReportProgress()
        {
            // Arrange: determine the data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create a dummy source file that the example will compress
            string sourceFilePath = Path.Combine(dataDir, "lcet10.txt");
            File.WriteAllText(sourceFilePath, "Sample text content for compression test.");

            // Ensure any previous output zip is removed
            string outZipPath = Path.Combine(dataDir, "reported_out.zip");
            if (File.Exists(outZipPath))
                File.Delete(outZipPath);

            // Act: run the example method
            CompressionProgressReport.Run();

            // Assert: verify that the zip file was created
            Assert.True(File.Exists(outZipPath), "The zip file should be created after Run() completes.");

            // Cleanup temporary files (optional for test isolation)
            File.Delete(sourceFilePath);
            File.Delete(outZipPath);
        }
    }
}