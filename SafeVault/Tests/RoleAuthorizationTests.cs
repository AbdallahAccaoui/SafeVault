using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace SafeVault.Tests.Authorization
{
    public class RoleAuthorizationTests : TestBase
    {
        private async Task LoginAs(string username, string password)
        {
            var response = await Client.PostAsync(
                "/auth/login",
                new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("username", username),
                    new KeyValuePair<string, string>("password", password)
                })
            );

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task AdminDashboard_WithoutLogin_ShouldReturnUnauthorized()
        {
            var response = await Client.GetAsync("/admin/dashboard");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task AdminDashboard_WithUserRole_ShouldReturnForbidden()
        {
            await LoginAs("regular_user", "UserPassword123");

            var response = await Client.GetAsync("/admin/dashboard");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }

        [Test]
        public async Task AdminDashboard_WithAdminRole_ShouldReturnOk()
        {
            await LoginAs("admin", "AdminPassword123");

            var response = await Client.GetAsync("/admin/dashboard");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }
}
