using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelLhaExtractionTaskTests
    {
        [Fact]
        public void CancelLhaExtractionTask_Run_ShouldCancelExtractionAndPrintMessage()
        {
            // Arrange: redirect console output to capture the cancellation message
            var originalOut = Console.Out;
            using var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            try
            {
                // Act: execute the example method
                CancelLhaExtractionTask.Run();

                // Allow time for the background task to start and be cancelled (500 ms + margin)
                Thread.Sleep(1000);
            }
            finally
            {
                // Restore original console output regardless of test outcome
                Console.SetOut(originalOut);
            }

            // Assert: the expected cancellation message was written to the console
            string output = consoleOutput.ToString();
            Assert.Contains("Successfully cancelled LHA Archive extraction", output);
        }
    }
}