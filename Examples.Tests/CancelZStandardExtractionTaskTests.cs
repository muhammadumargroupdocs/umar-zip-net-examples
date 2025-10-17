
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Aspose.Zip.Zstandard;
using CancelWithToken;
using Xunit;

namespace CancelWithToken.Tests
{
    // Helper class to capture Console output during the test
    public sealed class ConsoleOutputCapture : IDisposable
    {
        private readonly StringWriter _stringWriter;
        private readonly TextWriter _originalOut;

        public ConsoleOutputCapture()
        {
            _originalOut = Console.Out;
            _stringWriter = new StringWriter();
            Console.SetOut(_stringWriter);
        }

        public string GetOutput() => _stringWriter.ToString();

        public void Dispose()
        {
            Console.SetOut(_originalOut);
            _stringWriter.Dispose();
        }
    }

    public class CancelZStandardExtractionTaskTests
    {
        [Fact]
        public async Task CancelZStandardExtractionTask_ShouldCancelExtractionAndPrintMessage()
        {
            // Arrange ---------------------------------------------------------
            // Determine the Data directory used by the example (four levels up from the
            // current base directory) and ensure it exists.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            string archivePath = Path.Combine(dataDir, "archive.zst");
            string outputPath = Path.Combine(dataDir, "zstandard_out.bin");

            // Clean any remnants from previous runs.
            if (File.Exists(archivePath))
                File.Delete(archivePath);
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            // Create a minimal valid Zstandard archive containing a tiny text entry.
            using (var archive = new ZstandardArchive())
            {
                byte[] content = Encoding.UTF8.GetBytes("Sample");
                archive.AddEntry("sample.txt", content);
                archive.Save(archivePath);
            }

            // Capture console output to verify the cancellation message.
            using var consoleCapture = new ConsoleOutputCapture();

            // Act -------------------------------------------------------------
            CancelZStandardExtractionTask.Run();

            // Give the background task enough time to be cancelled (500 ms delay
            // inside the example plus a safety margin).
            await Task.Delay(1500);

            // Assert ----------------------------------------------------------
            string consoleOutput = consoleCapture.GetOutput();
            Assert.Contains("Successfully cancelled ZStandard Archive extraction", consoleOutput);

            // The extraction should have been cancelled, therefore the output file
            // must not exist.
            Assert.False(File.Exists(outputPath));
        }
    }
}