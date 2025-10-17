
using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests.CancelWithToken
{
    public class CancelXzExtractionTests
    {
        [Fact]
        public void CancelXzExtraction_Run_ShouldCompleteWithoutUnhandledExceptions()
        {
            // Arrange: capture console output to verify the cancellation message.
            var originalOut = Console.Out;
            using var outputWriter = new StringWriter();
            Console.SetOut(outputWriter);

            try
            {
                // Act: execute the example method.
                CancelXzExtraction.Run();

                // Assert: no exception should escape the method and the expected message should be printed.
                string consoleOutput = outputWriter.ToString();
                Assert.Contains("Successfully cancelled xz Archive extraction", consoleOutput);
            }
            finally
            {
                // Restore the original console output regardless of test outcome.
                Console.SetOut(originalOut);
            }
        }
    }
}