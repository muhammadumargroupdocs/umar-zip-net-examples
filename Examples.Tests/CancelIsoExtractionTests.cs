
using System.IO;
using System.Threading;
using Xunit;
using Examples.Core.CancelWithToken;
using Aspose.Zip.Iso;

namespace Examples.Tests
{
    // Minimal stub implementations to allow compilation without the real Aspose library.
    // These classes mimic the necessary members used by the example.
    namespace Aspose.Zip.Iso
    {
        public class IsoLoadOptions
        {
            public CancellationToken CancellationToken { get; set; }
        }

        public class IsoArchive : IDisposable
        {
            private readonly CancellationToken _cancellationToken;

            public IsoArchive(string path, IsoLoadOptions options)
            {
                _cancellationToken = options?.CancellationToken ?? CancellationToken.None;
            }

            public void ExtractToDirectory(string destination)
            {
                // Simulate some work that respects the cancellation token.
                // If the token is already cancelled, throw immediately.
                if (_cancellationToken.IsCancellationRequested)
                    throw new OperationCanceledException(_cancellationToken);

                // Simulate a short delay.
                Thread.Sleep(100);

                // Check again after the delay.
                if (_cancellationToken.IsCancellationRequested)
                    throw new OperationCanceledException(_cancellationToken);
            }

            public void Dispose()
            {
                // No resources to clean up in the stub.
            }
        }
    }

    public class CancelIsoExtractionTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndPrintMessage()
        {
            // Capture console output.
            var originalOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            try
            {
                // Act: execute the example method.
                CancelIsoExtraction.Run();
            }
            finally
            {
                // Restore original console output.
                Console.SetOut(originalOut);
            }

            // Assert: expected cancellation message appears in the output.
            var output = writer.ToString();
            Assert.Contains("Successfully cancelled ISO Archive extraction", output);
        }
    }
}