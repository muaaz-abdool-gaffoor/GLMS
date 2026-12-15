using GLMS.Web.Models;
using Newtonsoft.Json;
using System.Text;

namespace GLMS.Web.ApiServices
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AttachToken()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        private async Task<string> SafeGetAsync(string url)
        {
            AttachToken();
            var response = await _httpClient.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException("Not logged in.");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // ── Clients ──────────────────────────────────────────
        public async Task<List<Client>> GetClientsAsync()
        {
            var response = await SafeGetAsync("api/clients");
            return JsonConvert.DeserializeObject<List<Client>>(response) ?? new();
        }

        public async Task<Client?> GetClientAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.GetAsync($"api/clients/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Client>(json);
        }

        public async Task<bool> CreateClientAsync(Client client)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(client);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/clients", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(client);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/clients/{client.Id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<(bool Success, string Error)> DeleteClientAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.DeleteAsync($"api/clients/{id}");
            if (response.IsSuccessStatusCode) return (true, "");
            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }

        // ── Contracts ─────────────────────────────────────────
        public async Task<List<Contract>> GetContractsAsync(
            DateTime? startDate = null, DateTime? endDate = null, ContractStatus? status = null)
        {
            var query = new List<string>();
            if (startDate.HasValue) query.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            if (endDate.HasValue) query.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            if (status.HasValue) query.Add($"status={status.Value}");
            var url = "api/contracts" + (query.Any() ? "?" + string.Join("&", query) : "");
            var response = await SafeGetAsync(url);
            return JsonConvert.DeserializeObject<List<Contract>>(response) ?? new();
        }

        public async Task<Contract?> GetContractAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.GetAsync($"api/contracts/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Contract>(json);
        }

        public async Task<bool> CreateContractAsync(Contract contract)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(contract);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/contracts", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateContractAsync(Contract contract)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(contract);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/contracts/{contract.Id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateContractStatusAsync(int id, ContractStatus newStatus)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(newStatus);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PatchAsync($"api/contracts/{id}/status", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<(bool Success, string Error)> DeleteContractAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.DeleteAsync($"api/contracts/{id}");
            if (response.IsSuccessStatusCode) return (true, "");
            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }

        // ── Service Requests ──────────────────────────────────
        public async Task<List<ServiceRequest>> GetServiceRequestsAsync()
        {
            var response = await SafeGetAsync("api/servicerequests");
            return JsonConvert.DeserializeObject<List<ServiceRequest>>(response) ?? new();
        }

        public async Task<ServiceRequest?> GetServiceRequestAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.GetAsync($"api/servicerequests/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ServiceRequest>(json);
        }

        public async Task<(bool Success, string Error)> CreateServiceRequestAsync(ServiceRequest request)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/servicerequests", content);
            if (response.IsSuccessStatusCode) return (true, "");
            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }

        public async Task<bool> UpdateServiceRequestAsync(ServiceRequest request)
        {
            AttachToken();
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/servicerequests/{request.Id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteServiceRequestAsync(int id)
        {
            AttachToken();
            var response = await _httpClient.DeleteAsync($"api/servicerequests/{id}");
            return response.IsSuccessStatusCode;
        }

        // ── Auth ──────────────────────────────────────────────
        public async Task<string?> LoginAsync(string username, string password)
        {
            var json = JsonConvert.SerializeObject(new { username, password });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/auth/login", content);
            if (!response.IsSuccessStatusCode) return null;
            var result = JsonConvert.DeserializeObject<dynamic>(
                await response.Content.ReadAsStringAsync());
            return result?.token;
        }
    }
}