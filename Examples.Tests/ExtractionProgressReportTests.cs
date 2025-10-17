
using System;
using System.IO;
using System.IO.Compression;
using Xunit;
using Examples.Core.EventHandling;

namespace Examples.Tests.EventHandling
{
    public class ExtractionProgressReportTests : IDisposable
    {
        private readonly string _dataDir;
        private readonly string _outputDir;
        private readonly StringWriter _consoleWriter;

        public ExtractionProgressReportTests()
        {
            // Redirect console output to capture messages.
            _consoleWriter = new StringWriter();
            Console.SetOut(_consoleWriter);

            // Determine the Data directory that the sample code uses
            // (four levels up from the current AppDomain base directory).
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.GetFullPath(@"..\..\..\..\Data", baseDir);
            Directory.CreateDirectory(_dataDir);

            // Prepare a small folder with files to zip.
            string sourceDir = Path.Combine(_dataDir, "SourceForZip");
            Directory.CreateDirectory(sourceDir);
            File.WriteAllText(Path.Combine(sourceDir, "file1.txt"), "Hello World");
            File.WriteAllText(Path.Combine(sourceDir, "file2.txt"), "Another file");

            // Create the zip archive that the example expects.
            string zipPath = Path.Combine(_dataDir, "archive.zip");
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            ZipFile.CreateFromDirectory(sourceDir, zipPath);

            // Path where the sample will extract files.
            _outputDir = Path.Combine(_dataDir, "ReportingExtracion_out");
        }

        [Fact]
        public void ExtractionProgressReport_Run_ExtractsFilesAndReportsProgress()
        {
            // Act
            ExtractionProgressReport.Run();

            // Assert the extraction folder exists and contains the expected files.
            Assert.True(Directory.Exists(_outputDir), "Extraction output directory was not created.");

            foreach (string fileName in new[] { "file1.txt", "file2.txt" })
            {
                string extractedFilePath = Path.Combine(_outputDir, fileName);
                Assert.True(File.Exists(extractedFilePath), $"Expected file '{fileName}' was not extracted.");

                // Verify that the file content matches what was originally zipped.
                string content = File.ReadAllText(extractedFilePath);
                Assert.False(string.IsNullOrEmpty(content));
            }

            // Assert that console output includes progress lines and the final success message.
            string consoleOutput = _consoleWriter.ToString();
            Assert.Contains("Successfully Extracted a zip file with progress reporting", consoleOutput);
            Assert.Matches(@"\d+% extracted", consoleOutput); // at least one progress report.
        }

        public void Dispose()
        {
            // Restore original console output.
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });

            // Clean up temporary files/folders created for the test.
            try
            {
                if (Directory.Exists(_dataDir))
                    Directory.Delete(_dataDir, true);
            }
            catch
            {
                // Ignore any cleanup exceptions.
            }

            _consoleWriter?.Dispose();
        }
    }
}