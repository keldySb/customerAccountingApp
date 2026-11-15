using finalExam_diplom_.classes.databaseTables;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Net.Http;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace finalExam_diplom_.classes
{
    public class DiagramsClass
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7070/")
        };
        public async Task<List<DiagramTable>> GetCountAsync(DateTime? dateFrom, DateTime? dateTo, string? reason, string? category)
        {
            var status = await _httpClient.GetFromJsonAsync<List<DiagramTable>>($"api/count/statuses?dateFrom={dateFrom:yyyy-MM-dd}&dateTo={dateTo:yyyy-MM-dd}&reason={reason}&category={category}");
            return status ?? new List<DiagramTable>();
        }

        public async Task<List<DiagramTable>> GetCountPrioritiesAsync(DateTime? dateFrom, DateTime? dateTo, string? reason, string? category)
        {
            var status = await _httpClient.GetFromJsonAsync<List<DiagramTable>>($"api/count/priorities?dateFrom={dateFrom:yyyy-MM-dd}&dateTo={dateTo:yyyy-MM-dd}&reason={reason}&category={category}");
            return status ?? new List<DiagramTable>();
        }
    }
}
