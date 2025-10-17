
using Xunit;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Examples.Core.CompressToTarXX;
using Aspose.Zip.Tar;

namespace Examples.Tests
{
    public class CompressToTarZstdTests
    {
        [Fact]
        public void CompressToTarZstd_ShouldCreateArchiveWithEntries()
        {
            // Arrange: locate the Data folder used by the example
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string archivePath = Path.Combine(dataDir, "archive.tar.zstd");

            // Remove any existing archive that could interfere with the test
            if (File.Exists(archivePath))
                File.Delete(archivePath);

            // Act: run the example code which creates the .tar.zstd archive
            CompressToTarZstd.Run();

            // Assert: the archive file should now exist
            Assert.True(File.Exists(archivePath), $"Expected archive file was not created at '{archivePath}'.");

            // Load the generated archive and verify its contents
            using (TarArchive archive = new TarArchive())
            {
                // The Aspose API provides LoadZstandard for reading .zstd compressed tar archives
                archive.LoadZstandard(archivePath);

                // The example adds two files, so we expect exactly two entries
                Assert.Equal(2, archive.Entries.Count);

                // Collect the entry names for easy verification
                var entryNames = new HashSet<string>(archive.Entries.Select(e => e.Name));

                Assert.Contains("alice29.txt", entryNames);
                Assert.Contains("lcet10.txt", entryNames);
            }

            // Cleanup: delete the archive so subsequent test runs start from a clean state
            File.Delete(archivePath);
        }
    }
}