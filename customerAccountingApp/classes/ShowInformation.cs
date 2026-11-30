using finalExam_diplom_.classes.databaseTables;
using System.Net.Http;
using System.Net.Http.Json;

namespace finalExam_diplom_.classes
{
    public class GetClientsRequestsTable()
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7070/")
        };

        public async Task<List<ClientsRequestTable>> GetClientsRequestsAsync(int? statusId, string? search = null)
        {
            string url = $"api/requests?statusId={statusId}";
            if (!string.IsNullOrWhiteSpace(search))
                url += $"&search={Uri.EscapeDataString(search)}";


            var data = await _httpClient.GetFromJsonAsync<List<ClientsRequestTable>>(url);
            return data ?? new List<ClientsRequestTable>();
        }
    }
}
