
using System.Net.Http.Json;
using EmployeeManagementMAUI.Models;

namespace EmployeeManagementMAUI.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Gets all inspections from the API
    public async Task<List<Inspection>> GetInspectionsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Inspection>>("inspections")
               ?? new List<Inspection>();
    }

    // Gets a single inspection using its ID
    public async Task<Inspection?> GetInspectionByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Inspection>($"inspections/{id}");
    }

    // Creates a new inspection
    public async Task<Inspection> CreateInspectionAsync(Inspection inspection)
    {
        var response = await _httpClient.PostAsJsonAsync("inspections", inspection);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Inspection>()
               ?? throw new InvalidOperationException("Failed to create inspection.");
    }

    // Updates an existing inspection
    public async Task<Inspection> UpdateInspectionAsync(Inspection inspection)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"inspections/{inspection.Id}", inspection);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Inspection>()
               ?? throw new InvalidOperationException("Failed to update inspection.");
    }

    // Deletes an inspection using its ID
    public async Task DeleteInspectionAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"inspections/{id}");

        response.EnsureSuccessStatusCode();
    }
}
