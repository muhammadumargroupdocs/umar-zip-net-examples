using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests.CancelWithToken
{
    public class CancelBzip2ExtractionTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndPrintMessage()
        {
            // Arrange: capture console output
            var originalOut = Console.Out;
            using var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            try
            {
                // Act: execute the example method
                CancelBzip2Extraction.Run();
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }

            // Assert: verify the cancellation message was printed
            var output = consoleOutput.ToString();
            Assert.Contains("Successfully cancelled Bzip2 Archive extraction", output);
        }
    }
}