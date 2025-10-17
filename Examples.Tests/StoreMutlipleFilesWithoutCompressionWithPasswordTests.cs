using System.IO;
using Xunit;
using Examples.Core.PasswordProtectedArchives;
using Aspose.Zip; // For loading the archive if needed

namespace Examples.Tests.PasswordProtectedArchives
{
    public class StoreMutlipleFilesWithoutCompressionWithPasswordTests
    {
        private static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string DataDirectory = Path.GetFullPath(@"..\..\..\..\Data", BaseDirectory);
        private const string SourceFileName = "alice29.txt";
        private const string OutputZipName = "StoreMutlipleFilesWithoutCompressionWithPassword_out.zip";

        [Fact]
        public void StoreMutlipleFilesWithoutCompressionWithPassword_ShouldCreateZipFile()
        {
            // Arrange
            Directory.CreateDirectory(DataDirectory);
            string sourceFilePath = Path.Combine(DataDirectory, SourceFileName);
            string outputZipPath = Path.Combine(DataDirectory, OutputZipName);

            // Ensure a clean state
            if (File.Exists(sourceFilePath))
                File.Delete(sourceFilePath);
            if (File.Exists(outputZipPath))
                File.Delete(outputZipPath);

            // Create a simple source file
            File.WriteAllText(sourceFilePath, "Sample content for testing password‑protected zip.");

            try
            {
                // Act
                StoreMutlipleFilesWithoutCompressionWithPassword.Run();

                // Assert
                Assert.True(File.Exists(outputZipPath), $"Expected zip file to be created at '{outputZipPath}'.");

                // Optional: Verify that the archive contains the expected entry.
                using (FileStream zipStream = File.OpenRead(outputZipPath))
                {
                    // Load the archive without providing a password (we only need to inspect entries, not extract).
                    var archive = new Archive(zipStream);
                    Assert.Single(archive.Entries);
                    Assert.Equal(SourceFileName, archive.Entries[0].Name);
                }
            }
            finally
            {
                // Cleanup test artifacts
                if (File.Exists(sourceFilePath))
                    File.Delete(sourceFilePath);
                if (File.Exists(outputZipPath))
                    File.Delete(outputZipPath);
                // Optionally delete the Data directory if it was created solely for this test
                // (skip if other files might exist there)
            }
        }
    }
}