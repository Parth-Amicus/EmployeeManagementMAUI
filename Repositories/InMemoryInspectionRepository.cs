
using EmployeeManagementMAUI.Models;
using EmployeeManagementMAUI.Services;

namespace EmployeeManagementMAUI.Repositories;

public class InMemoryInspectionRepository : IInspectionRepository
{
    // temporary inmemory collection of inspections
    private readonly List<Inspection> _inspections;

    public InMemoryInspectionRepository()
    {
        // Temporarily reuse the existing sample data
        // We will remove this dependency when we complete the migration
        _inspections = InspectionService.GetInspections().ToList();
    }

    public Task<List<Inspection>> GetAllAsync()
    {
        // Return a copy so callers cannot directly modify our internal list
        return Task.FromResult(_inspections.ToList());
    }

    public Task<Inspection?> GetByIdAsync(int id)
    {
        var inspection = _inspections.FirstOrDefault(item => item.Id == id);

        return Task.FromResult(inspection);
    }

    public Task AddAsync(Inspection inspection)
    {
        // Generate a new ID for the inspection
        inspection.Id = _inspections.Count == 0? 1: _inspections.Max(item => item.Id) + 1;

        _inspections.Add(inspection);
        
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Inspection inspection)
    {
        var existingInspection = _inspections.FirstOrDefault(
            item => item.Id == inspection.Id);

        if (existingInspection is not null)
        {
            existingInspection.Title = inspection.Title;
            existingInspection.SiteName = inspection.SiteName;
            existingInspection.Status = inspection.Status;
            existingInspection.Priority = inspection.Priority;
            existingInspection.ScheduledOn = inspection.ScheduledOn;
            existingInspection.InspectorName = inspection.InspectorName;
            existingInspection.Notes = inspection.Notes;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var inspection = _inspections.FirstOrDefault(item => item.Id == id);

        if (inspection is not null)
        {
            _inspections.Remove(inspection);
        }

        return Task.CompletedTask;
    }
}
