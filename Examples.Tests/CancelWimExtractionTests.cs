
using System.IO;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelWimExtractionTests
    {
        // This test is skipped because it requires a valid WIM archive file in the Data folder.
        [Fact(Skip = "Requires the presence of a valid WIM archive in the Data folder.")]
        public void CancelWimExtraction_Run_ShouldCompleteWithoutUnhandledExceptions()
        {
            // Arrange
            // Capture console output to avoid cluttering test results.
            var originalOut = Console.Out;
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            try
            {
                // Act
                var exception = Record.Exception(() => CancelWimExtraction.Run());

                // Assert
                Assert.Null(exception);
            }
            finally
            {
                // Restore original console output.
                Console.SetOut(originalOut);
                consoleOutput.Dispose();
            }
        }
    }
}