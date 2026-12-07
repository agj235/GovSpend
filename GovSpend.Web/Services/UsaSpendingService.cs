using GovSpend.Web.DTOs;
using System.Net.Http.Json;

namespace GovSpend.Web.Services;

public class UsaSpendingService : ISpendingService
{
   private readonly HttpClient _httpClient;
   public UsaSpendingService(HttpClient httpClient)
   {
      _httpClient = httpClient;
   }

   public async Task<decimal> GetTotalSpendingAsync()
{
    using var request = new HttpRequestMessage(
        HttpMethod.Get,
        "api/v2/references/toptier_agencies/");

    request.Headers.UserAgent.ParseAdd("GovSpend/1.0");
    request.Headers.Accept.ParseAdd("application/json");

    using var response = await _httpClient.SendAsync(request);

    string body = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"HTTP Status: {(int)response.StatusCode}");
    Console.WriteLine($"Response Body: {body[..Math.Min(body.Length, 500)]}");

    response.EnsureSuccessStatusCode();

    return 1500000m; // Temporary placeholder
}

   public async Task<List<AgencyDto>> GetTopTierAgenciesAsync()
   {
      AgencyResponseDto? response = await _httpClient.GetFromJsonAsync<AgencyResponseDto>("api/v2/references/toptier_agencies/");
      
      foreach (var agency in response?.Results ?? new List<AgencyDto>())
      {
         Console.WriteLine(
            $"Agency: {agency.AgencyName} | " +
            $"Obligated: {agency.ObligatedAmount}"
         );
      }
      return response?.Results ?? new List<AgencyDto>();
   }
}