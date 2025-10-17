
using System.IO;
using Xunit;
using Examples.Core.RarExtraction;

namespace Examples.Tests
{
    public class DecompressRarEntryTests
    {
        [Fact]
        public void Run_ShouldExtractFirstEntryWithoutErrors()
        {
            // Arrange
            // Build the same data directory path used by the example.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            // Ensure the directory exists (creates it if missing).
            Directory.CreateDirectory(dataDir);

            // Define the expected output file path.
            string outputFile = Path.Combine(dataDir, "plrabn12_out.txt");

            // If an artefact from a previous run exists, delete it to have a clean state.
            if (File.Exists(outputFile))
                File.Delete(outputFile);

            // Act
            // Capture any exception thrown by the method.
            Exception exception = Record.Exception(() => DecompressRarEntry.Run());

            // Assert
            // Verify that no exception was thrown.
            Assert.Null(exception);

            // Verify that the output file was created by the extraction.
            Assert.True(File.Exists(outputFile), $"Expected output file '{outputFile}' was not created.");

            // Optional cleanup: remove the output file after verification.
            // Comment out if you want to inspect the file manually.
            File.Delete(outputFile);
        }
    }
}