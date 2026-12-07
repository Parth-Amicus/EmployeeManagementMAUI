using EmployeeManagementMAUI.Models;

namespace EmployeeManagementMAUI.Services.Interface;

public interface IStorageService
{
  
    Task<List<Inspection>> GetInspectionsAsync();
    Task<Inspection?> GetInspectionByIdAsync(int id);
    Task SaveInspectionAsync(Inspection inspection);
    Task UpdateInspectionAsync(Inspection inspection);
    Task DeleteInspectionAsync(int id);
}
