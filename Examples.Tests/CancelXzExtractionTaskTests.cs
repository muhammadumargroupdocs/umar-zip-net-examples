
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelXzExtractionTaskTests
    {
        [Fact]
        public void Run_ShouldExecuteWithoutThrowingExceptions()
        {
            // Arrange: create the Data folder structure expected by the example.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create a dummy archive.xz file (empty content is sufficient for the test).
            string archivePath = Path.Combine(dataDir, "archive.xz");
            if (!File.Exists(archivePath))
            {
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Ensure any previous output file is removed.
            string outputPath = Path.Combine(dataDir, "alice29_out.txt");
            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }

            // Capture console output to verify the cancellation message.
            var consoleOut = new StringWriter();
            TextWriter originalOut = Console.Out;
            Console.SetOut(consoleOut);

            try
            {
                // Act: run the example method.
                CancelXzExtractionTask.Run();

                // Give the background task time to be cancelled/completed.
                Thread.Sleep(1500);
            }
            finally
            {
                // Restore original console output.
                Console.SetOut(originalOut);
            }

            // Assert: the method completed without throwing and the expected cancellation message was written.
            string output = consoleOut.ToString();
            Assert.Contains("Successfully cancelled xz Archive extraction", output);
        }
    }
}