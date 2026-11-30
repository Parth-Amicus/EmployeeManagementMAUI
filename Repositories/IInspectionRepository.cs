
using EmployeeManagementMAUI.Models;
namespace EmployeeManagementMAUI.Repositories;

public interface IInspectionRepository
{
    //operations that inspection repo must implement
   // Task means operation complete async 
    Task<List<Inspection>> GetAllAsync();
    Task<Inspection?> GetByIdAsync(int id);
    Task AddAsync(Inspection inspection);
    Task UpdateAsync(Inspection inspection);
    Task DeleteAsync(int id);
}
