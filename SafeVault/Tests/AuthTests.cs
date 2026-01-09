using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace SafeVault.Tests.Authentication
{
    public class AuthTests : TestBase
    {
        [Test]
        public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
        {
            var response = await Client.PostAsync(
                "/auth/login",
                new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("username", "admin"),
                    new KeyValuePair<string, string>("password", "WrongPassword123")
                })
            );

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task Login_WithUnknownUser_ShouldReturnUnauthorized()
        {
            var response = await Client.PostAsync(
                "/auth/login",
                new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("username", "unknown_user"),
                    new KeyValuePair<string, string>("password", "password")
                })
            );

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }
    }
}
