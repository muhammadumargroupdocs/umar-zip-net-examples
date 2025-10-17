
using System.Diagnostics;
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelSevenZipExtractionTaskTests
    {
        [Fact]
        public void Run_ShouldExecuteAndPrintCancellationMessage()
        {
            // Arrange: capture console output
            var originalOut = Console.Out;
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            try
            {
                // Act: invoke the example method
                CancelSevenZipExtractionTask.Run();

                // Wait for the asynchronous cancellation message (max 5 seconds)
                var sw = Stopwatch.StartNew();
                while (sw.Elapsed < TimeSpan.FromSeconds(5))
                {
                    if (consoleOutput.ToString()
                        .Contains("Successfully cancelled 7z Archive extraction"))
                    {
                        break;
                    }

                    Thread.Sleep(100); // short pause before checking again
                }

                // Assert: verify that the expected cancellation message was written
                var output = consoleOutput.ToString();
                Assert.Contains("Successfully cancelled 7z Archive extraction", output);
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }
        }
    }
}