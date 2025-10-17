
using Xunit;
using System;
using System.IO;
using Examples.Core.CancelWithToken;

namespace Examples.Tests
{
    public class CancelLhaExtractionTests
    {
        [Fact]
        public void Run_ShouldCancelExtractionAndNotThrow()
        {
            // Arrange - clean any previous extraction output
            string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
            string outDir = Path.Combine(dataDir, "lha_out");
            if (Directory.Exists(outDir))
            {
                Directory.Delete(outDir, true);
            }

            // Act
            var exception = Record.Exception(() => CancelLhaExtraction.Run());

            // Assert - no unhandled exception was thrown
            Assert.Null(exception);

            // Assert - output directory should either not exist or be empty because extraction was cancelled
            if (Directory.Exists(outDir))
            {
                Assert.Empty(Directory.GetFiles(outDir, "*", SearchOption.AllDirectories));
            }
        }
    }
}