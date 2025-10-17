
using System.IO;
using System.Text;
using Aspose.Zip;
using Aspose.Zip.Saving;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests
{
    public class StoreMultipleFilesWithoutCompressionTests
    {
        [Fact]
        public void Run_ShouldCreateZipWithTwoEntries()
        {
            // Arrange: locate the data directory used by the example and the expected output zip file
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outZipPath = Path.Combine(dataDir, "StoreMultipleFilesWithoutCompression_out.zip");

            // Ensure a clean state before running the example
            if (File.Exists(outZipPath))
                File.Delete(outZipPath);

            // Act: execute the example method
            StoreMultipleFilesWithoutCompression.Run();

            // Assert: the zip file should have been created
            Assert.True(File.Exists(outZipPath), $"Expected zip file was not created at path: {outZipPath}");

            // Additional verification: open the zip and confirm it contains the two expected entries
            using (FileStream zipStream = File.OpenRead(outZipPath))
            using (Archive archive = new Archive(zipStream, new ArchiveLoadOptions() { Encoding = Encoding.ASCII }))
            {
                // The example adds exactly two files
                Assert.Equal(2, archive.Entries.Count);
                // Verify entry names match the input file names
                Assert.Contains(archive.Entries, e => e.Name == "alice29.txt");
                Assert.Contains(archive.Entries, e => e.Name == "lcet10.txt");
                // Ensure the entries were stored without compression (method: IsStored)
                foreach (var entry in archive.Entries)
                {
                    Assert.True(entry.CompressionSettings is StoreCompressionSettings, $"Entry {entry.Name} is not stored without compression.");
                }
            }

            // Cleanup: remove the generated zip file after verification
            if (File.Exists(outZipPath))
                File.Delete(outZipPath);
        }
    }
}