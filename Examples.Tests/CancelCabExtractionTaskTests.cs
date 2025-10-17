
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    public class CancelCabExtractionTaskTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndWriteMessage()
        {
            // Arrange
            // Determine the data directory that the example code will use.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create an (empty) dummy archive.cab file so that the constructor does not fail with FileNotFound.
            string archivePath = Path.Combine(dataDir, "archive.cab");
            if (!File.Exists(archivePath))
            {
                File.WriteAllBytes(archivePath, Array.Empty<byte>());
            }

            // Ensure the output directory does not exist before the test runs.
            string outputDir = Path.Combine(dataDir, "cab_out");
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }

            // Capture console output.
            var consoleOutput = new StringWriter();
            TextWriter originalOut = Console.Out;
            Console.SetOut(consoleOutput);

            try
            {
                // Act
                CancelCabExtractionTask.Run();

                // Wait long enough for the cancellation (500 ms) and the continuation to fire.
                Thread.Sleep(1500);
            }
            finally
            {
                // Restore original console output.
                Console.SetOut(originalOut);
            }

            // Assert
            // The continuation should have printed a success message.
            string output = consoleOutput.ToString();
            Assert.Contains("Successfully cancelled CAB Archive extraction", output);

            // The output directory should not have been created because the operation was cancelled.
            Assert.False(Directory.Exists(outputDir), "Output directory should not exist after cancellation.");

            // Cleanup created files/directories.
            if (File.Exists(archivePath))
            {
                File.Delete(archivePath);
            }

            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }

            // Optionally remove the temporary Data directory if it is empty.
            try
            {
                if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                {
                    Directory.Delete(dataDir);
                }
            }
            catch
            {
                // Ignored – clean‑up failures should not affect test outcome.
            }
        }
    }
}