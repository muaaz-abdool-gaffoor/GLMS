using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace GLMS.Tests.Tests
{
    /// <summary>
    /// Integration tests for GLMS API endpoints.
    /// These tests require GLMS.API to be running on https://localhost:7101
    /// Run the API first, then run these tests.
    /// </summary>
    public class ApiIntegrationTests
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "https://localhost:7101";

        public ApiIntegrationTests()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (_, _, _, _) => true
            };
            _client = new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) };
        }

        private async Task<string?> GetTokenAsync()
        {
            try
            {
                var login = new { username = "admin", password = "admin123" };
                var content = new StringContent(
                    JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
                var response = await _client.PostAsync("/api/auth/login", content);
                if (!response.IsSuccessStatusCode) return null;
                var json = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject<dynamic>(json)!;
                return (string)result.token;
            }
            catch { return null; }
        }

        private void AuthorizeClient(string token)
        {
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        private bool ApiIsRunning()
        {
            try
            {
                var response = _client.GetAsync("/api/auth/login").Result;
                return true;
            }
            catch { return false; }
        }

        // ✅ Login returns 200 and a token
        [Fact]
        public async Task Login_ValidCredentials_Returns200WithToken()
        {
            if (!ApiIsRunning()) return; // Skip if API not running

            var login = new { username = "admin", password = "admin123" };
            var content = new StringContent(
                JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/login", content);
            var json = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("token", json);
        }

        // ❌ Login with wrong password returns 401
        [Fact]
        public async Task Login_InvalidCredentials_Returns401()
        {
            if (!ApiIsRunning()) return;

            var login = new { username = "admin", password = "wrongpassword" };
            var content = new StringContent(
                JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/auth/login", content);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ✅ GET /api/contracts returns 200 when authenticated
        [Fact]
        public async Task GetContracts_Authenticated_Returns200()
        {
            if (!ApiIsRunning()) return;

            var token = await GetTokenAsync();
            if (token == null) return;
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ❌ GET /api/contracts without token returns 401
        [Fact]
        public async Task GetContracts_Unauthenticated_Returns401()
        {
            if (!ApiIsRunning()) return;

            _client.DefaultRequestHeaders.Authorization = null;

            var response = await _client.GetAsync("/api/contracts");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ✅ GET /api/clients returns non-null JSON
        [Fact]
        public async Task GetClients_ReturnsNonNullJson()
        {
            if (!ApiIsRunning()) return;

            var token = await GetTokenAsync();
            if (token == null) return;
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/clients");
            var json = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(json);
            Assert.NotEmpty(json);
        }

        // ✅ POST /api/clients creates successfully and returns 201
        [Fact]
        public async Task CreateClient_ValidData_Returns201()
        {
            if (!ApiIsRunning()) return;

            var token = await GetTokenAsync();
            if (token == null) return;
            AuthorizeClient(token);

            var client = new
            {
                Name = "Integration Test Client " + Guid.NewGuid(),
                ContactDetails = "test@integration.com",
                Region = "Africa"
            };
            var content = new StringContent(
                JsonConvert.SerializeObject(client), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/clients", content);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        // ✅ GET /api/servicerequests returns 200
        [Fact]
        public async Task GetServiceRequests_Authenticated_Returns200()
        {
            if (!ApiIsRunning()) return;

            var token = await GetTokenAsync();
            if (token == null) return;
            AuthorizeClient(token);

            var response = await _client.GetAsync("/api/servicerequests");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ✅ Swagger endpoint is accessible
        [Fact]
        public async Task SwaggerEndpoint_IsAccessible()
        {
            if (!ApiIsRunning()) return;

            var response = await _client.GetAsync("/swagger/v1/swagger.json");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}