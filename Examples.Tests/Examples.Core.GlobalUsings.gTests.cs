using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Examples.Tests
{
    public class GlobalUsingsTests
    {
        [Fact]
        public void GlobalUsings_ProvideExpectedTypes()
        {
            // Arrange: use types that rely on the global usings
            var numbers = new List<int> { 1, 2, 3 };

            // Act: perform operations using those types
            int sum = numbers.Sum(); // System.Linq
            using var client = new HttpClient(); // System.Net.Http
            CancellationToken token = CancellationToken.None; // System.Threading
            Task completed = Task.CompletedTask; // System.Threading.Tasks

            // Assert: simple verification that code runs without exceptions
            Assert.Equal(6, sum);
            Assert.NotNull(client);
            Assert.False(token.IsCancellationRequested);
            Assert.True(completed.IsCompleted);
        }
    }
}