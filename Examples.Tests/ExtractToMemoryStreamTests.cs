
using System.IO;
using System.IO.Compression;
using System.Text;
using Xunit;
using Examples.Core.GZip;

namespace Examples.Tests.GZip
{
    public class ExtractToMemoryStreamTests
    {
        [Fact]
        public void Run_ExtractsGzipToMemoryStream_WithoutErrors()
        {
            // Arrange: determine the data directory used by the example
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(dataDir);

            // The example concatenates the file name without a path separator,
            // so we must create the file with the exact same path it will use.
            string gzipFilePath = dataDir + "sample.gz";

            // Create a small gzip file for testing
            const string originalContent = "Hello, world!";
            using (FileStream fs = new FileStream(gzipFilePath, FileMode.Create, FileAccess.Write))
            using (GZipStream gz = new GZipStream(fs, CompressionMode.Compress))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(originalContent);
                gz.Write(bytes, 0, bytes.Length);
            }

            // Capture console output
            var originalOut = Console.Out;
            var consoleWriter = new StringWriter();
            Console.SetOut(consoleWriter);

            try
            {
                // Act
                ExtractToMemoryStream.Run();
            }
            finally
            {
                // Restore original console output
                Console.SetOut(originalOut);
            }

            // Assert
            string output = consoleWriter.ToString();
            Assert.Contains("Successfully Extractd to Memory Stream", output);

            // Cleanup
            if (File.Exists(gzipFilePath))
                File.Delete(gzipFilePath);
        }
    }
}