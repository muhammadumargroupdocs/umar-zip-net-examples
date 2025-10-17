
using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelSevenZipExtractionTests
    {
        [Fact]
        public void CancelSevenZipExtraction_ShouldCancelAndPrintMessage()
        {
            // Arrange: redirect console output to capture the message
            var originalOut = Console.Out;
            using var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            // Act: execute the example method that performs cancellable extraction
            CancelSevenZipExtraction.Run();

            // Restore original console output
            Console.SetOut(originalOut);
            var output = consoleOutput.ToString();

            // Assert: ensure the expected cancellation confirmation was written
            Assert.Contains("Successfully cancelled 7z Archive extraction", output);
        }
    }
}