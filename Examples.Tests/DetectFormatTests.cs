
using System.IO;
using Xunit;
using Examples.Core.FormatDetection; // Namespace of the class under test

namespace Examples.Tests;

public class DetectFormatTests
{
    [Fact]
    public void DetectFormat_Run_ShouldCompleteWithoutErrors()
    {
        // Arrange: ensure the expected Data folder exists relative to the test binary.
        // This mirrors the path resolution logic inside DetectFormat.Run.
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);

        // Create the directory if it does not exist.
        // No files are placed inside because DetectFormat should handle an empty directory gracefully.
        Directory.CreateDirectory(dataDir);

        try
        {
            // Act: invoke the method under test.
            DetectFormat.Run();

            // Assert: reaching this point means no exception was thrown.
            // Additional verification: the Data directory still exists.
            Assert.True(Directory.Exists(dataDir), "The expected Data directory should exist after execution.");
        }
        finally
        {
            // Cleanup: remove the temporary Data directory after the test.
            // Ensure we do not delete anything unexpected; only delete if it is empty.
            if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
            {
                Directory.Delete(dataDir);
            }
        }
    }
}