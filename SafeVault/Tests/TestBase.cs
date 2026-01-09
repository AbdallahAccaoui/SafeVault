using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using System.Net.Http;

namespace SafeVault.Tests
{
    public abstract class TestBase
    {
        protected HttpClient Client = null!;

        [SetUp]
        public void Setup()
        {
            var factory = new WebApplicationFactory<Program>();
            Client = factory.CreateClient();
        }
    }
}
