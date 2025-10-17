
using System.IO;
using System.Threading.Tasks;
using Examples.Core.CancelWithToken;
using Xunit;

namespace Examples.Tests
{
    public class CancelGzipExtractionTaskTests
    {
        [Fact]
        public async Task CancelGzipExtractionTask_ShouldCancelAndWriteMessage()
        {
            // Arrange: redirect console output to capture messages
            var originalOut = Console.Out;
            using var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            try
            {
                // Act: run the example method that starts a cancellable extraction task
                CancelGzipExtractionTask.Run();

                // Wait enough time for the cancellation (500 ms) and continuation to execute
                await Task.Delay(1500);
            }
            finally
            {
                // Restore original console output regardless of test outcome
                Console.SetOut(originalOut);
            }

            // Assert: the cancellation message should have been written to the console
            string output = stringWriter.ToString();
            Assert.Contains("Successfully cancelled xz Archive extraction", output);
        }
    }
}