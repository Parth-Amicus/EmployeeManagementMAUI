
using System.Net.Http;
using System.Text;
using System.Text.Json;
using EmployeeManagementMAUI.Models;

namespace EmployeeManagementMAUI.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly InspectionMappingService _mappingService;

        private readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        public ApiService(
            HttpClient httpClient,
            InspectionMappingService mappingService)
        {
            _httpClient = httpClient;
            _mappingService = mappingService;
        }

        // Gets all inspections from the API.
        public async Task<List<Inspection>> GetInspectionsAsync()
        {
            var response = await _httpClient.GetAsync("inspections");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var dtos = JsonSerializer.Deserialize<List<InspectionDto>>(
                json, _jsonOptions) ?? new List<InspectionDto>();

            return dtos
                .Select(dto => _mappingService.ToInspection(dto))
                .ToList();
        }

        // Gets a single inspection using its ID.
        public async Task<Inspection?> GetInspectionByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"inspections/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var dto = JsonSerializer.Deserialize<InspectionDto>(
                json, _jsonOptions);

            return dto == null ? null : _mappingService.ToInspection(dto);
        }

        // Creates a new inspection.
        public async Task<Inspection> CreateInspectionAsync(Inspection inspection)
        {
            var dto = _mappingService.ToDto(inspection);

            var json = JsonSerializer.Serialize(dto, _jsonOptions);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("inspections", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            var createdDto = JsonSerializer.Deserialize<InspectionDto>(
                responseJson, _jsonOptions)
                ?? throw new InvalidOperationException("Invalid API response.");

            return _mappingService.ToInspection(createdDto);
        }

        // Updates an existing inspection.
        public async Task<Inspection> UpdateInspectionAsync(Inspection inspection)
        {
            var dto = _mappingService.ToDto(inspection);

            var json = JsonSerializer.Serialize(dto, _jsonOptions);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(
                $"inspections/{inspection.Id}", content);

            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            var updatedDto = JsonSerializer.Deserialize<InspectionDto>(
                responseJson, _jsonOptions)
                ?? throw new InvalidOperationException("Invalid API response.");

            return _mappingService.ToInspection(updatedDto);
        }
    }
}
