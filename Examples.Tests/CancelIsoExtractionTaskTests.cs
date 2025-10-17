
using System.IO;
using System.Threading.Tasks;
using Xunit;
using CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelIsoExtractionTaskTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndWriteMessage()
        {
            // Arrange: capture console output
            var originalOut = Console.Out;
            using var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            // Act: invoke the example method
            CancelIsoExtractionTask.Run();

            // Give the asynchronous extraction task time to cancel and write the message
            Task.Delay(1000).Wait();

            // Restore original console output
            Console.SetOut(originalOut);

            // Assert: the expected cancellation message was written to the console
            string consoleOutput = stringWriter.ToString();
            Assert.Contains("Successfully cancelled ISO Archive extraction", consoleOutput);
        }
    }
}