
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelRarExtractionTaskTests
    {
        [Fact]
        public void CancelRarExtractionTask_ShouldCancelAndPrintMessage()
        {
            // Arrange: resolve the same data directory the example uses
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outputDir = Path.Combine(dataDir, "DecompressRar_out");

            // Ensure a clean state before the test runs
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }

            // Capture console output
            var consoleWriter = new StringWriter();
            TextWriter originalOut = Console.Out;
            Console.SetOut(consoleWriter);

            try
            {
                // Act: run the example code which starts a task that should be cancelled
                CancelRarExtractionTask.Run();

                // Wait a moment for the cancellation token to fire and for the continuation to write to console
                Thread.Sleep(1500);
            }
            finally
            {
                // Restore the original console output
                Console.SetOut(originalOut);
            }

            // Assert: the expected cancellation message should have been printed
            string output = consoleWriter.ToString();
            Assert.Contains("Successfully cancelled RAR Archive extraction", output, StringComparison.OrdinalIgnoreCase);

            // Cleanup any partially extracted files that might have been created before cancellation
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }
        }
    }
}