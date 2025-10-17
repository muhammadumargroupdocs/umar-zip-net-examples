using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Examples.Core.CancelWithToken;
using Xunit;

namespace Examples.Tests;

public class CancelArjExtractionTaskTests
{
    [Fact]
    public async Task Run_ShouldCancelExtractionAndLogMessage()
    {
        // Arrange: determine the data folder used by the example and create a dummy ARJ file.
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
        Directory.CreateDirectory(dataDir);

        string dummyArchivePath = Path.Combine(dataDir, "archive.arj");
        // Create an empty dummy file that represents the ARJ archive.
        File.WriteAllBytes(dummyArchivePath, Array.Empty<byte>());

        // Ensure any previous output directory is removed.
        string outputDir = Path.Combine(dataDir, "arj_out");
        if (Directory.Exists(outputDir))
        {
            Directory.Delete(outputDir, true);
        }

        // Capture console output.
        var originalOut = Console.Out;
        using var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        try
        {
            // Act: run the example method.
            CancelArjExtractionTask.Run();

            // Wait enough time for the async extraction task and its continuation to finish.
            await Task.Delay(2000);
        }
        finally
        {
            // Restore original console output.
            Console.SetOut(originalOut);
        }

        // Assert: the cancellation message should have been written to the console.
        string output = consoleOutput.ToString();
        Assert.Contains("Successfully cancelled ARJ Archive extraction", output);

        // Assert: the output directory should not exist or be empty because the extraction was cancelled.
        bool outputExists = Directory.Exists(outputDir);
        if (outputExists)
        {
            // If the directory exists, it should contain no files.
            var files = Directory.GetFiles(outputDir, "*", SearchOption.AllDirectories);
            Assert.Empty(files);
        }
        else
        {
            Assert.False(outputExists);
        }

        // Cleanup: delete the dummy archive and any output folder created during the test.
        if (File.Exists(dummyArchivePath))
        {
            File.Delete(dummyArchivePath);
        }
        if (Directory.Exists(outputDir))
        {
            Directory.Delete(outputDir, true);
        }
        // Optionally remove the Data folder if it was created solely for this test.
        // (Do not delete if other test data may reside there.)
    }
}