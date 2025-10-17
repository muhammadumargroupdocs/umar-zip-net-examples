using System.IO;
using Xunit;
using Aspose.Zip;
using Examples.Core.PasswordProtectedArchives;

namespace PasswordProtectedArchives.Tests
{
    public class PasswordProtectDirectoryTests
    {
        [Fact]
        public void Run_ShouldCreateEncryptedZipFile()
        {
            // Arrange: create a temporary work directory with required structure.
            string tempRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempRoot);

            try
            {
                // Create the expected source folder and a dummy file inside it.
                string corpusPath = Path.Combine(tempRoot, "CanterburyCorpus");
                Directory.CreateDirectory(corpusPath);
                File.WriteAllText(Path.Combine(corpusPath, "sample.txt"), "Hello World");

                // Remember the original directory and switch to the temporary one.
                string originalDir = Directory.GetCurrentDirectory();
                Directory.SetCurrentDirectory(tempRoot);

                try
                {
                    // Act: run the example method which should create the zip file.
                    PasswordProtectDirectory.Run();

                    // Assert: the zip file is created.
                    string zipPath = Path.Combine(tempRoot, "all_corpus_encrypted_out.zip");
                    Assert.True(File.Exists(zipPath), "The encrypted zip file should be created.");

                    // Optional: open the archive and verify it contains entries.
                    using (var archive = new Archive(zipPath))
                    {
                        Assert.NotEmpty(archive.Entries);
                    }
                }
                finally
                {
                    // Restore the original working directory even if the test fails.
                    Directory.SetCurrentDirectory(originalDir);
                }
            }
            finally
            {
                // Cleanup the temporary directory and all its contents.
                try
                {
                    Directory.Delete(tempRoot, true);
                }
                catch
                {
                    // Swallow any cleanup exceptions to avoid interfering with the test result.
                }
            }
        }
    }
}