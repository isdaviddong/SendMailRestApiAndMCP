using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using sendmail.Services;

namespace sendmail.Services.Tests
{
    [TestClass()]
    public class EmailServiceTests
    {
        [TestMethod()]
        public async Task SendMailAsyncTest()
        {
            // Arrange
            var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var emailService = new EmailService(
                configuration["ACS:ConnectionString"],
                configuration["ACS:SenderAddress"]
            );
            var to = "twdeveloper@hotmail.com";
            var subject = "Test Subject";
            var body = "Test Body";

            // Act
            var result = await emailService.SendMailAsync(to, subject, body);

            // Assert
            Assert.IsTrue(result.Status == Azure.Communication.Email.EmailSendStatus.Succeeded, "Email sending failed");
        }

            [TestMethod()]
            [Ignore]
            public async Task SendMailViaWebApiTest()
            {
            // Arrange
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:57972")
            };

            var request = new
            {
                RecipientAddress = "twdeveloper@hotmail.com",
                Subject = "Test via Web API",
                PlainText = "This is a test email sent via Web API",
                Html = "<h1>Test Email</h1><p>This is a test email sent via Web API</p>"
            };

            // Act
            var response = await client.PostAsJsonAsync("/api/sendmail", request);

            // Assert
            Assert.IsTrue(response.IsSuccessStatusCode, "API call failed");

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.IsTrue(result.GetProperty("success").GetBoolean(), "Email sending failed");
            Assert.AreEqual(
                "Succeeded",
                result.GetProperty("status").GetString(),
                "Email status is not Succeeded"
            );}
    }
}
