
using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelRarExtractionTests
    {
        [Fact]
        public void CancelRarExtraction_ShouldCancelAndWriteMessage()
        {
            // Arrange: capture console output
            var originalOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            // Determine the data directory used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            // Ensure the directory exists (the example assumes it does)
            Directory.CreateDirectory(dataDir);

            // The example expects a RAR file named "plrabn12.rar". If it does not exist,
            // create a minimal placeholder so that the test can run without external files.
            string rarPath = Path.Combine(dataDir, "plrabn12.rar");
            if (!File.Exists(rarPath))
            {
                // Write a simple RAR header (does not represent a valid archive,
                // but it is enough for the library to attempt extraction and respect cancellation).
                File.WriteAllBytes(rarPath, new byte[] { 0x52, 0x61, 0x72, 0x21, 0x1A, 0x07, 0x00 });
            }

            // Ensure the output directory does not exist before the run
            string outDir = Path.Combine(dataDir, "DecompressRar_out");
            if (Directory.Exists(outDir))
                Directory.Delete(outDir, true);

            try
            {
                // Act
                CancelRarExtraction.Run();
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }

            // Assert: the cancellation message should be printed to the console
            string consoleOutput = writer.ToString();
            Assert.Contains("Successfully cancelled RAR Archive extraction", consoleOutput);

            // The extraction should have been cancelled, so the output folder should not have been created
            Assert.False(Directory.Exists(outDir));
        }
    }
}