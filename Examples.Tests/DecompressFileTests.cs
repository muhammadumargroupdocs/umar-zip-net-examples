
using System.IO;
using Xunit;
using Examples.Core.ZArchives;

namespace Examples.Tests
{
    public class DecompressZFileTests
    {
        [Fact]
        public void Run_ShouldExtractFileAndPrintSuccessMessage()
        {
            // Arrange: redirect console output to capture the message.
            var originalOut = Console.Out;
            var consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            // Compute the data directory used by the example (relative to the test assembly location).
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            string archivePath = Path.Combine(dataDir, "archive.z");
            string outputPath = Path.Combine(dataDir, "alice29_out.txt");

            // Ensure a placeholder archive file exists – an empty file is sufficient for the purposes of this test.
            if (!File.Exists(archivePath))
                File.WriteAllBytes(archivePath, Array.Empty<byte>());

            // Remove any leftover output file from previous runs.
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            try
            {
                // Act: invoke the example code.
                DecompressZFile.Run();

                // Assert: verify that the expected console message was printed.
                string output = consoleOutput.ToString();
                Assert.Contains("Successfully Opened Z Archive", output);

                // Assert: verify that the extraction step created the output file (it may be empty).
                Assert.True(File.Exists(outputPath), "The extracted file was not created.");
            }
            finally
            {
                // Cleanup: restore console output and delete temporary files.
                Console.SetOut(originalOut);
                if (File.Exists(archivePath))
                    File.Delete(archivePath);
                if (File.Exists(outputPath))
                    File.Delete(outputPath);
            }
        }
    }
}