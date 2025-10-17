
using System.IO;
using System.Threading.Tasks;
using Xunit;
using CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelWimExtractionTaskTests
    {
        [Fact]
        public async Task Run_ShouldCancelExtractionAndPrintMessage()
        {
            // Arrange: capture console output
            var originalOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            try
            {
                // Act: run the example method
                CancelWimExtractionTask.Run();

                // Wait enough time for the task and its continuation to finish
                await Task.Delay(2000);
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }

            // Assert: the expected cancellation message was written
            string output = writer.ToString();
            Assert.Contains("Successfully cancelled WIM Archive extraction", output);
        }
    }
}