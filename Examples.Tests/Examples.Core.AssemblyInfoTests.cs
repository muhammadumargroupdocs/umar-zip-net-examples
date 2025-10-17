using System.Reflection;
using Xunit;

namespace Examples.Core.Tests
{
    public class AssemblyInfoTests
    {
        private readonly Assembly _assembly;

        public AssemblyInfoTests()
        {
            // Load the target assembly by its simple name ("Examples.Core").
            // The test project must reference the Examples.Core project.
            _assembly = Assembly.Load("Examples.Core");
        }

        [Fact]
        public void AssemblyAttributes_ShouldMatchExpectedValues()
        {
            // ----- AssemblyCompanyAttribute -----
            var companyAttr = _assembly.GetCustomAttribute<AssemblyCompanyAttribute>();
            Assert.NotNull(companyAttr); // Ensure the attribute exists.
            Assert.Equal("Examples.Core", companyAttr.Company);

            // ----- AssemblyConfigurationAttribute -----
            var configAttr = _assembly.GetCustomAttribute<AssemblyConfigurationAttribute>();
            Assert.NotNull(configAttr);
            Assert.Equal("Debug", configAttr.Configuration);

            // ----- AssemblyFileVersionAttribute -----
            var fileVerAttr = _assembly.GetCustomAttribute<AssemblyFileVersionAttribute>();
            Assert.NotNull(fileVerAttr);
            Assert.Equal("1.0.0.0", fileVerAttr.Version);

            // ----- AssemblyInformationalVersionAttribute -----
            var infoVerAttr = _assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            Assert.NotNull(infoVerAttr);
            Assert.Equal("1.0.0", infoVerAttr.InformationalVersion);

            // ----- AssemblyProductAttribute -----
            var productAttr = _assembly.GetCustomAttribute<AssemblyProductAttribute>();
            Assert.NotNull(productAttr);
            Assert.Equal("Examples.Core", productAttr.Product);

            // ----- AssemblyTitleAttribute -----
            var titleAttr = _assembly.GetCustomAttribute<AssemblyTitleAttribute>();
            Assert.NotNull(titleAttr);
            Assert.Equal("Examples.Core", titleAttr.Title);

            // ----- AssemblyVersion (from AssemblyName) -----
            var version = _assembly.GetName().Version;
            Assert.NotNull(version);
            Assert.Equal(new Version("1.0.0.0"), version);
        }
    }
}