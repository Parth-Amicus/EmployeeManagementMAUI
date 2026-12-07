using EmployeeManagementMAUI.Models;

namespace EmployeeManagementMAUI.Services.Interface;

public interface IApiService
{
    Task<List<Inspection>> GetInspectionsAsync();
    Task<Inspection?> GetInspectionByIdAsync(int id);
    Task<Inspection> CreateInspectionAsync(Inspection inspection);
    Task<Inspection> UpdateInspectionAsync(Inspection inspection);
   // Task DeleteInspectionAsync(int id);
}
