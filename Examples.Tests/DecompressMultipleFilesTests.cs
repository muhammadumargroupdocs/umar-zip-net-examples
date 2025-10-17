
using System.IO;
using Xunit;
using Examples.Core.CompressingAndDecompressingFiles;

namespace Examples.Tests
{
    public class DecompressMultipleFilesTests
    {
        [Fact]
        public void DecompressMultipleFiles_Run_ShouldExtractFilesSuccessfully()
        {
            // Arrange: locate the Data folder used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Create the source files that CompressMultipleFiles expects
            string aliceFile = Path.Combine(dataDir, "alice.txt");
            string asyoulikFile = Path.Combine(dataDir, "asyoulik.txt");
            File.WriteAllText(aliceFile, "Alice content");
            File.WriteAllText(asyoulikFile, "As You Like it content");

            // Define expected output files
            string zipFile = Path.Combine(dataDir, "CompressMultipleFiles_out.zip");
            string aliceExtracted = Path.Combine(dataDir, "alice_extracted_out.txt");
            string asyoulikExtracted = Path.Combine(dataDir, "asyoulik_extracted_out.txt");

            // Ensure a clean start
            if (File.Exists(zipFile)) File.Delete(zipFile);
            if (File.Exists(aliceExtracted)) File.Delete(aliceExtracted);
            if (File.Exists(asyoulikExtracted)) File.Delete(asyoulikExtracted);

            try
            {
                // Act
                DecompressMultipleFiles.Run();

                // Assert: output files should exist
                Assert.True(File.Exists(zipFile), $"Expected zip file not found: {zipFile}");
                Assert.True(File.Exists(aliceExtracted), $"Expected extracted file not found: {aliceExtracted}");
                Assert.True(File.Exists(asyoulikExtracted), $"Expected extracted file not found: {asyoulikExtracted}");

                // Verify that the extracted contents match the originals
                string originalAlice = File.ReadAllText(aliceFile);
                string originalAsyoulik = File.ReadAllText(asyoulikFile);
                string extractedAlice = File.ReadAllText(aliceExtracted);
                string extractedAsyoulik = File.ReadAllText(asyoulikExtracted);

                Assert.Equal(originalAlice, extractedAlice);
                Assert.Equal(originalAsyoulik, extractedAsyoulik);
            }
            finally
            {
                // Cleanup created files so the test does not affect other runs
                try { if (File.Exists(zipFile)) File.Delete(zipFile); } catch { }
                try { if (File.Exists(aliceExtracted)) File.Delete(aliceExtracted); } catch { }
                try { if (File.Exists(asyoulikExtracted)) File.Delete(asyoulikExtracted); } catch { }
                try { if (File.Exists(aliceFile)) File.Delete(aliceFile); } catch { }
                try { if (File.Exists(asyoulikFile)) File.Delete(asyoulikFile); } catch { }
                try
                {
                    // Remove the Data folder if it is empty
                    if (Directory.Exists(dataDir) && Directory.GetFileSystemEntries(dataDir).Length == 0)
                        Directory.Delete(dataDir);
                }
                catch { }
            }
        }
    }
}