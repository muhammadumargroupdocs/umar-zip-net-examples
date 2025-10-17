
using System.IO;
using System.Threading;
using Xunit;
using CancelWithToken; // Namespace of the class under test

namespace CancelWithToken.Tests
{
    public class CancelXarExtractionTaskTests
    {
        [Fact]
        public void Run_ExecutesWithoutThrowingException()
        {
            // Arrange: create the expected Data directory structure relative to the test assembly's base directory.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Ensure an (empty) archive.xar file exists – Aspose.Zip.Xar can open an empty file without throwing.
            string archivePath = Path.Combine(dataDir, "archive.xar");
            if (!File.Exists(archivePath))
            {
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Clean any previous extraction output folder.
            string outputDir = Path.Combine(dataDir, "xar_out");
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }

            // Capture console output to verify (optional) the cancellation message.
            var originalOut = Console.Out;
            var consoleWriter = new StringWriter();
            Console.SetOut(consoleWriter);

            try
            {
                // Act: run the example method.
                CancelXarExtractionTask.Run();

                // Give the background task time to complete/cancel (exceeds the 500 ms cancellation delay).
                Thread.Sleep(2000);
            }
            finally
            {
                // Restore the original console output regardless of test outcome.
                Console.SetOut(originalOut);
            }

            // Assert: no unhandled exception should have bubbled up (the test would fail automatically).
            // Optional: verify the expected cancellation message appeared.
            string consoleOutput = consoleWriter.ToString();
            Assert.Contains("Successfully cancelled XAR Archive extraction", consoleOutput);
        }
    }
}