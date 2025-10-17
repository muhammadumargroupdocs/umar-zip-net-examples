
using System.IO;
using Aspose.Zip;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace Examples.Tests.PasswordProtectedArchives
{
    public class CompressFilesWithIndividualPasswordsTests
    {
        [Fact]
        public void CompressFilesWithIndividualPasswords_ShouldCreateZipWithThreeEntries()
        {
            // Arrange: locate the Data folder used by the example (four levels up from the test bin folder)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // Create sample source files expected by the example
            string file1 = Path.Combine(dataDir, "alice29.txt");
            string file2 = Path.Combine(dataDir, "asyoulik.txt");
            string file3 = Path.Combine(dataDir, "fields.c");

            File.WriteAllText(file1, "Alice content");
            File.WriteAllText(file2, "As you like content");
            File.WriteAllText(file3, "Fields content");

            string zipPath = Path.Combine(dataDir, "CompressFilesWithIndividualPasswords_out.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            try
            {
                // Act: run the example method
                CompressFilesWithIndividualPasswords.Run();

                // Assert: the zip file should exist
                Assert.True(File.Exists(zipPath), "The output zip file was not created.");

                // Open the zip with Aspose.Zip to verify its contents
                using (var archive = new Archive(zipPath))
                {
                    var entries = archive.Entries;
                    Assert.Equal(3, entries.Count); // exactly three entries

                    string[] expectedNames = { "alice29.txt", "asyoulik.txt", "fields.c" };
                    foreach (string expected in expectedNames)
                    {
                        Assert.Contains(entries, e => e.Name.Equals(expected, StringComparison.Ordinal));
                    }
                }
            }
            finally
            {
                // Cleanup temporary files
                if (File.Exists(zipPath))
                    File.Delete(zipPath);

                if (File.Exists(file1))
                    File.Delete(file1);
                if (File.Exists(file2))
                    File.Delete(file2);
                if (File.Exists(file3))
                    File.Delete(file3);
            }
        }
    }
}