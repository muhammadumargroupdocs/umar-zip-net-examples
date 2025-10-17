using System;
using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Core.CancelWithToken.Tests
{
    public class CancelZStandardExtractionTests
    {
        [Fact]
        public void Run_CancelsExtractionAndWritesMessage()
        {
            // Arrange: ensure the expected data directory exists and contains a dummy archive file.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);
            string archivePath = Path.Combine(dataDir, "archive.zst");
            if (!File.Exists(archivePath))
            {
                // Create an empty placeholder file; the real extraction logic is expected to be cancelled
                // before it attempts to read the content.
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Capture console output to verify the cancellation message.
            var originalOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            try
            {
                // Act: run the example method. It should handle the cancellation internally.
                CancelZStandardExtraction.Run();
            }
            finally
            {
                // Restore the original console output.
                Console.SetOut(originalOut);
            }

            // Assert: the expected cancellation confirmation was written to the console.
            string output = writer.ToString();
            Assert.Contains("Successfully cancelled ZStandard Archive extraction", output);
        }
    }
}