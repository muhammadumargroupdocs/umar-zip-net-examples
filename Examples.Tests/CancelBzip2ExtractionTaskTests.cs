using System.IO;
using System.Threading;
using Xunit;
using CancelWithToken;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelBzip2ExtractionTaskTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndWriteCancellationMessage()
        {
            // Arrange
            // Resolve the data directory used by the example (same logic as in the example)
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outputFile = Path.Combine(dataDir, "bzip2_out.bin");

            // Ensure any previous output file is removed so we can reliably assert its absence later
            if (File.Exists(outputFile))
                File.Delete(outputFile);

            // Capture console output to verify the cancellation message
            var consoleOutput = new StringWriter();
            TextWriter originalOut = Console.Out;
            Console.SetOut(consoleOutput);

            try
            {
                // Act
                CancelBzip2ExtractionTask.Run();

                // The example runs extraction on a background task and cancels after 500 ms.
                // Wait a little longer to give the task time to complete cancellation.
                Thread.Sleep(2000);

                // Assert
                // 1. The output file should not exist because the extraction was cancelled.
                Assert.False(File.Exists(outputFile), $"Output file '{outputFile}' should not exist after cancellation.");

                // 2. The expected cancellation message should have been written to the console.
                string loggedMessage = consoleOutput.ToString();
                Assert.Contains("Successfully cancelled Bzip2 Archive extraction", loggedMessage);
            }
            finally
            {
                // Restore original console output regardless of test outcome
                Console.SetOut(originalOut);
                // Cleanup any file that might have been created if cancellation failed
                if (File.Exists(outputFile))
                    File.Delete(outputFile);
            }
        }
    }
}