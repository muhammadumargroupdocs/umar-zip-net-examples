
using System.IO;
using Xunit;
using Examples.Core.PasswordProtectedArchives;

namespace PasswordProtectedArchives.Tests
{
    public class PasswordProtectWithAESTests
    {
        [Fact]
        public void Run_ShouldCreateEncryptedZipFiles()
        {
            // Arrange: compute the data directory using the same logic as the example.
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Ensure the source file exists with some dummy content.
            string sourceFilePath = Path.Combine(dataDir, "alice29.txt");
            if (!File.Exists(sourceFilePath))
            {
                File.WriteAllText(sourceFilePath, "Sample content for encryption test.");
            }

            // Expected output files.
            string[] outputFiles =
            {
                Path.Combine(dataDir, "PasswordProtectWithAES128_out.zip"),
                Path.Combine(dataDir, "PasswordProtectWithAES192_out.zip"),
                Path.Combine(dataDir, "PasswordProtectWithAES256_out.zip")
            };

            // Remove any previous output files to have a clean test run.
            foreach (var file in outputFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }

            // Act: run the example code.
            PasswordProtectWithAES.Run();

            // Assert: each output file should exist and be non‑empty.
            foreach (var file in outputFiles)
            {
                Assert.True(File.Exists(file), $"Expected output zip file not found: {file}");
                Assert.True(new FileInfo(file).Length > 0, $"Output zip file is empty: {file}");
            }

            // Cleanup: delete generated zip files (leave the source file intact).
            foreach (var file in outputFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
        }
    }
}