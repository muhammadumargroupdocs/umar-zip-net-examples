
using System.IO;
using Xunit;
using Examples.Core.SevenZip;

namespace Examples.Tests;

public class ArchiveWithEncryptedEntryTests
{
    [Fact]
    public void ArchiveWithEncryptedEntry_ShouldCreateEncryptedSevenZipArchive()
    {
        // Arrange: create a temporary working directory to avoid side effects.
        var originalDirectory = Environment.CurrentDirectory;
        var tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDirectory);
        Environment.CurrentDirectory = tempDirectory;

        // Capture console output to verify the expected message.
        var originalOut = Console.Out;
        var consoleOutput = new StringWriter();
        Console.SetOut(consoleOutput);

        try
        {
            // Act: run the example method.
            ArchiveWithEncryptedEntry.Run();

            // Assert: the 7z archive should exist and be non‑empty.
            var archivePath = Path.Combine(tempDirectory, "archive.7z");
            Assert.True(File.Exists(archivePath), "The archive file should be created.");

            var fileInfo = new FileInfo(archivePath);
            Assert.True(fileInfo.Length > 0, "The archive file should not be empty.");

            // Verify the success message was written to the console.
            var output = consoleOutput.ToString();
            Assert.Contains("Successfully Created a Seven Zip File with AES Encryption Settings", output);
        }
        finally
        {
            // Cleanup: restore original environment and delete temporary files.
            Console.SetOut(originalOut);
            try
            {
                var archivePath = Path.Combine(tempDirectory, "archive.7z");
                if (File.Exists(archivePath))
                {
                    File.Delete(archivePath);
                }
            }
            catch
            {
                // Ignored – cleanup should not fail the test.
            }

            Environment.CurrentDirectory = originalDirectory;
            try
            {
                Directory.Delete(tempDirectory, true);
            }
            catch
            {
                // Ignored – cleanup should not fail the test.
            }
        }
    }
}