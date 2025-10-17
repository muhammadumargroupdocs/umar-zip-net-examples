
using System.IO;
using System.Text;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelGzipExtractionTests
    {
        [Fact]
        public void Run_ShouldExecuteWithoutUncaughtException()
        {
            // Capture console output
            var originalOut = Console.Out;
            try
            {
                using var consoleOutput = new StringWriter();
                Console.SetOut(consoleOutput);

                // Act
                CancelGzipExtraction.Run();

                // Assert: no unhandled exception occurred.
                var output = consoleOutput.ToString();
                if (!string.IsNullOrEmpty(output))
                {
                    Assert.Contains("Successfully cancelled gzip Archive extraction", output);
                }
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }
    }
}

