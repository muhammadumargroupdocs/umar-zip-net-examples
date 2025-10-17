
using System;
using System.IO;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelArjExtractionTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndHandleOperationCanceledException()
        {
            // Arrange: ensure the expected Data folder exists (the example code uses this path).
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            Directory.CreateDirectory(dataDir);

            // Act: execute the example method and capture any exception.
            var exception = Record.Exception(() => CancelArjExtraction.Run());

            // Assert: the method should complete without throwing unexpected exceptions.
            Assert.Null(exception);
        }
    }
}