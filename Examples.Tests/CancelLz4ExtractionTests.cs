
using Xunit;
using Examples.Core.CancelWithToken;

namespace Examples.Tests.CancelWithToken
{
    public class CancelLz4ExtractionTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionWithoutThrowing()
        {
            // Arrange
            // No special arrangement needed – the example handles cancellation internally.

            // Act
            Exception? exception = Record.Exception(() => CancelLz4Extraction.Run());

            // Assert
            // The method should complete without propagating any exception,
            // even though the extraction is cancelled internally.
            Assert.Null(exception);
        }
    }
}