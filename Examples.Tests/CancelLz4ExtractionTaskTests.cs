
using System;
using Examples.Core.CancelWithToken;

namespace CancelWithToken.Tests
{
    /// <summary>
    /// Tests for <see cref="CancelLz4ExtractionTask"/>.
    /// </summary>
    public class CancelLz4ExtractionTaskTests
    {
        // The original example depends on an actual LZ4 archive file placed in a specific
        // data directory and on the Aspose.Zip library. In a typical unit‑test environment
        // those prerequisites are not available, therefore the test is marked as skipped.
        // When the required resources are present, remove the Skip attribute to run the test.
        [Fact(Skip = "Requires LZ4 archive file and Aspose.Zip library to be present in the Data folder.")]
        public void Run_ShouldExecuteWithoutThrowing()
        {
            // Act
            var exception = Record.Exception(() => CancelLz4ExtractionTask.Run());

            // Assert
            Assert.Null(exception);
        }
    }
}