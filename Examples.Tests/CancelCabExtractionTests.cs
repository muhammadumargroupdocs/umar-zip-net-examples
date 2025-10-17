
using System;
using System.IO;
using Examples.Core.CancelWithToken;

namespace Examples.Core.CancelWithToken.Tests
{
    public class CancelCabExtractionTests
    {
        [Fact]
        public void Run_ShouldHandleCancellationGracefully()
        {
            // Capture console output to verify the cancellation message.
            using var consoleOutput = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(consoleOutput);

            try
            {
                // Execute the example method.
                CancelCabExtraction.Run();

                // Verify that the expected cancellation message was printed.
                var output = consoleOutput.ToString();
                Assert.Contains("Successfully cancelled CAB Archive extraction", output);
            }
            finally
            {
                // Restore the original console output.
                Console.SetOut(originalOut);
            }
        }
    }
}