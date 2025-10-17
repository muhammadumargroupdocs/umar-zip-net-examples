
using System;
using System.IO;
using Xunit;
using Examples.Core.Lzma; // Namespace of the class under test

namespace Examples.Tests
{
    public class DecompressFromLz4Tests
    {
        [Fact]
        public void DecompressFromLz4_ShouldDecompressArchiveSuccessfully()
        {
            // Arrange: determine the data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string extractedFilePath = Path.Combine(dataDir, "alice29_out.txt");

            // Ensure any previous output file does not interfere with the test
            if (File.Exists(extractedFilePath))
                File.Delete(extractedFilePath);

            // Act: run the example method
            DecompressFromLz4.Run();

            // Assert: the output file should now exist and contain data
            Assert.True(File.Exists(extractedFilePath), "The extracted file was not created.");

            FileInfo info = new FileInfo(extractedFilePath);
            Assert.True(info.Length > 0, "The extracted file appears to be empty.");

            // Cleanup: remove the file created by the example
            File.Delete(extractedFilePath);
        }
    }
}