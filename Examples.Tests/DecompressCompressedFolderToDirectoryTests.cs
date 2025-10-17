
using System.IO;
using Aspose.Zip;
using Examples.Core.PasswordProtectedArchives;
using Xunit;

namespace Examples.Tests
{
    /// <summary>
    /// Tests for <see cref="DecompressCompressedFolderToDirectory"/>.
    /// </summary>
    public class DecompressCompressedFolderToDirectoryTests : IDisposable
    {
        private readonly string _workingDir;

        public DecompressCompressedFolderToDirectoryTests()
        {
            // Create isolated temporary working directory for the test.
            _workingDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_workingDir);

            // Switch the process current directory to the temporary location.
            Directory.SetCurrentDirectory(_workingDir);

            // Prepare an encrypted zip file named "all_corpus_encrypted.zip" as expected by the example.
            string zipPath = Path.Combine(_workingDir, "all_corpus_encrypted.zip");
            using (var archive = new Archive(zipPath, new ArchiveCreationOptions { EncryptionPassword = "p@s$" }))
            {
                // Add a simple text entry.
                var entry = archive.AddEntry("test.txt");
                using (var entryStream = entry.OpenWrite())
                using (var writer = new StreamWriter(entryStream))
                {
                    writer.Write("Hello World");
                }
            }
        }

        [Fact]
        public void Run_ShouldExtractEncryptedZipToDirectory()
        {
            // Act: execute the example method.
            DecompressCompressedFolderToDirectory.Run();

            // Assert: the output directory must exist.
            string outputDir = Path.Combine(_workingDir, "all_corpus_decrypted");
            Assert.True(Directory.Exists(outputDir), "The output directory was not created.");

            // Assert: the extracted file must be present.
            string extractedFile = Path.Combine(outputDir, "test.txt");
            Assert.True(File.Exists(extractedFile), "The expected extracted file does not exist.");

            // Assert: the file content must match the original.
            string content = File.ReadAllText(extractedFile);
            Assert.Equal("Hello World", content);
        }

        public void Dispose()
        {
            // Restore a safe current directory before cleanup.
            try
            {
                Directory.SetCurrentDirectory(Path.GetTempPath());
                if (Directory.Exists(_workingDir))
                {
                    Directory.Delete(_workingDir, true);
                }
            }
            catch
            {
                // Swallow any cleanup exceptions to avoid test failures.
            }
        }
    }
}