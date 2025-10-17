
using System.IO;
using Aspose.Zip;
using Xunit;

namespace Examples.Tests.CompressingAndDecompressingFiles
{
    public class ModifyingZipFileTests
    {
        [Fact]
        public void ModifyingZipFile_ShouldFlattenInnerArchive()
        {
            // Arrange ------------------------------------------------------------
            // Determine the Data directory used by the example (relative to the test
            // assembly's base directory). The example calculates it as:
            // Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\..\Data"));
            Directory.CreateDirectory(dataDir);

            // Paths for the test archives
            string outerPath = Path.Combine(dataDir, "outer.zip");
            string flattenPath = Path.Combine(dataDir, "flatten.zip");

            // ---- Create inner archive (inner.zip) with two files ---------------
            string innerPath = Path.GetTempFileName(); // temporary file to build inner zip
            using (var innerArchive = new Archive())
            {
                // Add file1.txt
                var file1Content = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Hello"));
                innerArchive.CreateEntry("file1.txt", file1Content);

                // Add file2.txt
                var file2Content = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("World"));
                innerArchive.CreateEntry("file2.txt", file2Content);

                innerArchive.Save(innerPath);
            }

            // ---- Create outer archive (outer.zip) containing the inner archive ----
            using (var outerArchive = new Archive())
            {
                // Read the previously created inner zip into a MemoryStream
                byte[] innerBytes = File.ReadAllBytes(innerPath);
                var innerStream = new MemoryStream(innerBytes);
                outerArchive.CreateEntry("inner.zip", innerStream);

                // Optionally add another regular entry to ensure it remains untouched
                var otherContent = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Other"));
                outerArchive.CreateEntry("other.txt", otherContent);

                outerArchive.Save(outerPath);
            }

            // Act ----------------------------------------------------------------
            // Execute the example method which should read outer.zip, extract the
            // entries from inner.zip, delete the inner.zip entry and create a new
            // flatten.zip containing only the inner entries.
            Examples.Core.CompressingAndDecompressingFiles.ModifyingZipFile.Run();

            // Assert -------------------------------------------------------------
            // Verify that flatten.zip was created
            Assert.True(File.Exists(flattenPath), "flatten.zip should exist after Run().");

            // Open flatten.zip and check its entries
            using (var flattenArchive = new Archive(flattenPath))
            {
                // Should contain file1.txt and file2.txt, but not inner.zip or other.txt
                var entryNames = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (ArchiveEntry entry in flattenArchive.Entries)
                {
                    entryNames.Add(entry.Name);
                }

                Assert.Contains("file1.txt", entryNames);
                Assert.Contains("file2.txt", entryNames);
                Assert.DoesNotContain("inner.zip", entryNames);
                Assert.DoesNotContain("other.txt", entryNames);
                Assert.Equal(2, entryNames.Count);
            }

            // Cleanup ------------------------------------------------------------
            // Remove generated files and temporary directory
            try
            {
                if (File.Exists(outerPath)) File.Delete(outerPath);
                if (File.Exists(flattenPath)) File.Delete(flattenPath);
                if (File.Exists(innerPath)) File.Delete(innerPath);
                if (Directory.Exists(dataDir)) Directory.Delete(dataDir, true);
            }
            catch
            {
                // Ignoring cleanup errors – they do not affect the test outcome.
            }
        }
    }
}