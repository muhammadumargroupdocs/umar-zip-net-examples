using System.IO;
using Xunit;
using Examples.Core.Bzip2;

namespace Examples.Tests;

public class CompressBzip2FileTests
{
    [Fact]
    public void CompressBzip2File_ShouldCreateArchiveAndPrintSuccessMessage()
    {
        // Arrange: compute the data directory the example expects
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
        Directory.CreateDirectory(dataDir);

        // Create a dummy source file that the example will compress
        string sourcePath = Path.Combine(dataDir, "alice29.txt");
        File.WriteAllText(sourcePath, "Sample content for Bzip2 compression test.");

        // Ensure any previous archive is removed
        string archivePath = Path.Combine(dataDir, "archive.bz2");
        if (File.Exists(archivePath))
            File.Delete(archivePath);

        // Capture console output
        var consoleOutput = new StringWriter();
        TextWriter originalOut = Console.Out;
        Console.SetOut(consoleOutput);

        try
        {
            // Act: run the example method
            CompressBzip2File.Run();
        }
        finally
        {
            // Restore original console output regardless of test outcome
            Console.SetOut(originalOut);
        }

        // Assert: the archive file should exist and have a non‑zero size
        Assert.True(File.Exists(archivePath), $"Expected archive file at '{archivePath}' was not created.");
        Assert.True(new FileInfo(archivePath).Length > 0, "The created archive file should not be empty.");

        // Assert: the success message should have been written to the console
        string output = consoleOutput.ToString();
        Assert.Contains("Successfully Compressed a bzip2 file", output);
        
        // Cleanup: delete temporary files (optional, test isolation)
        File.Delete(sourcePath);
        File.Delete(archivePath);
    }
}