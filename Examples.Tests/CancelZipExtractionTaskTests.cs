
using System.IO;
using System.Threading.Tasks;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelZipExtractionTaskTests
    {
        [Fact]
        public async Task Run_ShouldCancelExtractionAndPrintMessage()
        {
            // Arrange: capture console output
            var consoleOutput = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(consoleOutput);

            try
            {
                // Act: execute the example method
                CancelZipExtractionTask.Run();

                // Wait a short period to allow the asynchronous operation to complete/cancel
                await Task.Delay(2000);

                // Assert: verify that the cancellation message was written to the console
                string output = consoleOutput.ToString();
                Assert.Contains("Successfully cancelled ZIP Archive extraction", output);
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }
        }
    }
}