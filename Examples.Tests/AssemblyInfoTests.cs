
using System.Reflection;
using System.Runtime.InteropServices;
using Xunit;

namespace Properties.Tests
{
    public class AssemblyInfoTests
    {
        [Fact]
        public void AssemblyInfo_Attributes_ShouldMatchExpectedValues()
        {
            // Get the assembly that contains this test class (should also contain the AssemblyInfo attributes)
            Assembly assembly = typeof(AssemblyInfoTests).Assembly;

            // Verify AssemblyTrademark attribute is present and has an empty string value
            var trademarkAttr = assembly.GetCustomAttribute<AssemblyTrademarkAttribute>();
            Assert.NotNull(trademarkAttr);
            Assert.Equal(string.Empty, trademarkAttr.Trademark);

            // Verify AssemblyCulture attribute is present and has an empty string value
            var cultureAttr = assembly.GetCustomAttribute<AssemblyCultureAttribute>();
            Assert.NotNull(cultureAttr);
            Assert.Equal(string.Empty, cultureAttr.Culture);

            // Verify ComVisible attribute is present and is set to false
            var comVisibleAttr = assembly.GetCustomAttribute<ComVisibleAttribute>();
            Assert.NotNull(comVisibleAttr);
            Assert.False(comVisibleAttr.Value);

            // Verify Guid attribute is present and has the expected GUID value
            var guidAttr = assembly.GetCustomAttribute<GuidAttribute>();
            Assert.NotNull(guidAttr);
            Assert.Equal("632ecff8-0f2b-41ca-81b3-3a6b22d920a6", guidAttr.Value);
        }
    }
}