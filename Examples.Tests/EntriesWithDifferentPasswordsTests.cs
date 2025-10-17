using System.IO;
using Xunit;
using Examples.Core.SevenZip;

namespace Examples.Tests
{
    public class EntriesWithDifferentPasswordsTests
    {
        [Fact]
        public void Run_ShouldCreateArchiveWithoutErrors()
        {
            // Arrange: create a temporary working folder and dummy input files
            string originalDirectory = Directory.GetCurrentDirectory();
            string tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDirectory);
            Directory.SetCurrentDirectory(tempDirectory);

            // Create minimal binary files required by the example
            File.WriteAllBytes("data1.bin", new byte[] { 0x01, 0x02 });
            File.WriteAllBytes("data2.bin", new byte[] { 0x03, 0x04 });
            File.WriteAllBytes("data3.bin", new byte[] { 0x05, 0x06 });

            try
            {
                // Act: execute the example method
                EntriesWithDifferentPasswords.Run();

                // Assert: the archive file should have been created
                Assert.True(File.Exists("archive.7z"), "The archive.7z file was not created.");
            }
            finally
            {
                // Cleanup: restore the original directory and delete the temporary folder
                Directory.SetCurrentDirectory(originalDirectory);

                // Ensure all files are unlocked before deletion
                try
                {
                    Directory.Delete(tempDirectory, true);
                }
                catch
                {
                    // If deletion fails (e.g., file lock), ignore – test environment cleanup will handle it
                }
            }
        }
    }
}