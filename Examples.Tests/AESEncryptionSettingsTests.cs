using System;
using System.IO;
using SevenZip;

namespace SevenZip.Tests
{
    public class AESEncryptionSettingsTests
    {
        [Fact]
        public void Run_ShouldCreateEncryptedArchiveAndWriteMessage()
        {
            // Arrange: create a temporary working directory
            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);
            var originalDir = Directory.GetCurrentDirectory();
            var originalOut = Console.Out;
            var consoleCapture = new StringWriter();

            try
            {
                Directory.SetCurrentDirectory(tempDir);          // ensure archive is created here
                Console.SetOut(consoleCapture);                 // capture console output

                // Act
                AESEncryptionSettings.Run();

                // Assert: archive file exists and has content
                var archivePath = Path.Combine(tempDir, "archive.7z");
                Assert.True(File.Exists(archivePath), "Archive file was not created.");
                Assert.True(new FileInfo(archivePath).Length > 0, "Created archive should not be empty.");

                // Assert: expected success message was written to console
                var output = consoleCapture.ToString();
                Assert.Contains("Successfully Created a Seven Zip File with AES Encryption Settings", output);
            }
            finally
            {
                // Cleanup: restore environment and delete temporary files
                Console.SetOut(originalOut);
                Directory.SetCurrentDirectory(originalDir);
                if (Directory.Exists(tempDir))
                {
                    try { Directory.Delete(tempDir, true); } catch { /* ignore cleanup failures */ }
                }
            }
        }
    }
}