using NUnit.Framework;
using SafeVault.Security;
using System;

namespace SafeVault.Tests
{
    [TestFixture]
    public class TestInputValidation
    {
        [Test]
        public void TestForSQLInjection()
        {
            // Simulate an attacker trying to inject SQL
            var maliciousInput = "'; DROP TABLE Users; --";

            var ex = Assert.Throws<ArgumentException>(() =>
                InputSanitizer.SanitizeUsername(maliciousInput)
            );

            Assert.That(ex.Message, Is.EqualTo("Username contains invalid characters."));
        }

        [Test]
        public void TestForXSS()
        {
            // Simulate an attacker trying to inject JavaScript
            var maliciousInput = "<script>alert('xss');</script>";

            var ex = Assert.Throws<ArgumentException>(() =>
                InputSanitizer.SanitizeUsername(maliciousInput)
            );

            Assert.That(ex.Message, Is.EqualTo("Username contains invalid characters."));

            // Test email also
            var emailAttack = "attacker@example.com<script>";
            var exEmail = Assert.Throws<ArgumentException>(() =>
                InputSanitizer.SanitizeEmail(emailAttack)
            );

            Assert.That(exEmail.Message, Is.EqualTo("Invalid email format."));
        }

        [Test]
        public void TestValidInputsPass()
        {
            var username = "Safe_User123";
            var email = "safe.user@example.com";

            var cleanUsername = InputSanitizer.SanitizeUsername(username);
            var cleanEmail = InputSanitizer.SanitizeEmail(email);

            Assert.AreEqual("Safe_User123", cleanUsername);
            Assert.AreEqual("safe.user@example.com", cleanEmail);
        }
    }
}
