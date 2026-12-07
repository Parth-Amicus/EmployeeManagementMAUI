using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Services.Interface;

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

        // Sends GET requests with one retry for temporary failures

        // Sends GET requests with one retry for temporary failures
        //earlier - sendgetasync
        private async Task<HttpResponseMessage> GetAsyncException(
            string url,
            bool allowNotFound = false)
        {
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    var response = await _httpClient.GetAsync(url);

                    // Return successful responses without disposing them
                    if (response.IsSuccessStatusCode)
                    {
                        return response;
                    }

                    // Allow 404 when the caller expects a missing inspection
                    if (response.StatusCode == HttpStatusCode.NotFound &&
                        allowNotFound)
                    {
                        return response;
                    }

                    // Client errors (4xx) should not be retried
                    if ((int)response.StatusCode >= 400 &&
                        (int)response.StatusCode < 500)
                    {
                        var exception = CreateApiException(response.StatusCode);
                        response.Dispose();
                        throw exception;
                    }

                    // Retry server errors (5xx) once
                    response.Dispose();

                    if (attempt == 2)
                    {
                        throw CreateApiException(HttpStatusCode.InternalServerError);
                    }
                }
                catch (ApiException)
                {
                    throw;
                }
                catch (TaskCanceledException ex)
                {
                    if (attempt == 2)
                    {
                        throw new ApiException(
                            "The server is taking too long to respond. Please try again.",
                            ex);
                    }
                }
                catch (HttpRequestException ex)
                {
                    if (attempt == 2)
                    {
                        throw new ApiException(
                            "Unable to connect. Please check your internet connection.",
                            ex);
                    }
                }

                // Wait before retrying
                if (attempt < 2)
                {
                    await Task.Delay(1000);
                }
            }

            throw new ApiException(
                "Unable to complete the request. Please try again.");
        }


        // Sends POST and PUT requests without automatic retry
        private async Task<HttpResponseMessage> SendWithoutRetryAsync(
            Func<Task<HttpResponseMessage>> request)
        {
            try
            {
                var response = await request();

                if (!response.IsSuccessStatusCode)
                {
                    var exception = CreateApiException(response.StatusCode);
                    response.Dispose();
                    throw exception;
                }

                return response;
            }
            catch (ApiException)
            {
                throw;
            }
            catch (TaskCanceledException ex)
            {
                throw new ApiException(
                    "The server is taking too long to respond. Please try again.",
                    ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException(
                    "Unable to connect. Please check your internet connection.",
                    ex);
            }
        }

        // Creates friendly messages based on HTTP status codes
        private static ApiException CreateApiException(HttpStatusCode statusCode)
        {
            if ((int)statusCode >= 400 && (int)statusCode < 500)
            {
                return new ApiException(
                    "The request could not be completed. Please check your information.");
            }

            return new ApiException(
                "Something went wrong on the server. Please try again later.");
        }

        // Gets all inspections from the API
        public async Task<List<Inspection>> GetInspectionsAsync()
        {
            using var response = await GetAsyncException("inspections");

            var json = await response.Content.ReadAsStringAsync();

            var dtos = JsonSerializer.Deserialize<List<InspectionDto>>(
                json, _jsonOptions) ?? new List<InspectionDto>();

            return dtos
                .Select(dto => _mappingService.ToInspection(dto))
                .ToList();
        }

        // Gets a single inspection using its ID
        public async Task<Inspection?> GetInspectionByIdAsync(int id)
        {
            using var response = await GetAsyncException($"inspections/{id}", allowNotFound: true);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            var dto = JsonSerializer.Deserialize<InspectionDto>(
                json, _jsonOptions);

            return dto == null ? null : _mappingService.ToInspection(dto);
        }

        // Creates a new inspection. POST is not automatically retried
        public async Task<Inspection> CreateInspectionAsync(Inspection inspection)
        {
            var dto = _mappingService.ToDto(inspection);
            var json = JsonSerializer.Serialize(dto, _jsonOptions);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            using var response = await SendWithoutRetryAsync(
                () => _httpClient.PostAsync("inspections", content));

            var responseJson = await response.Content.ReadAsStringAsync();

            var createdDto = JsonSerializer.Deserialize<InspectionDto>(
                responseJson, _jsonOptions)
                ?? throw new ApiException("The server returned an invalid response.");

            return _mappingService.ToInspection(createdDto);
        }

       

        public async Task<Inspection> UpdateInspectionAsync(Inspection inspection)
        {
           
            if (string.IsNullOrWhiteSpace(inspection.ApiId))
            {
                throw new ApiException(
                    "This inspection has not been created on the server yet.");
            }

            var dto = _mappingService.ToDto(inspection);
            var json = JsonSerializer.Serialize(dto, _jsonOptions);

            using var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            using var response = await SendWithoutRetryAsync(
                () => _httpClient.PutAsync(
                    $"inspections/{inspection.ApiId}", content));

            var responseJson = await response.Content.ReadAsStringAsync();

            var updatedDto = JsonSerializer.Deserialize<InspectionDto>(
                responseJson, _jsonOptions)
                ?? throw new ApiException("The server returned an invalid response.");

            return _mappingService.ToInspection(updatedDto);
        }

    }
}
