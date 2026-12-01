
using EmployeeManagementMAUI.Models;

namespace EmployeeManagementMAUI.Services
{
    public class InspectionMappingService
    {
        // Converts API DTO into the app's Inspection model
        public Inspection ToInspection(InspectionDto dto)
        {
            return new Inspection
            {
                Id = int.TryParse(dto.Id, out var id) ? id : 0,
                Title = dto.Title,
                SiteName = dto.SiteName,
                Status = dto.Status,
                Priority = dto.Priority,
                ScheduledOn = dto.ScheduledOn,
                InspectorName = dto.InspectorName,
                Notes = dto.Notes
            };
        }

        // Converts the app's Inspection model into an API DTO.
        public InspectionDto ToDto(Inspection inspection)
        {
            return new InspectionDto
            {
                Id = inspection.Id.ToString(),
                Title = inspection.Title,
                SiteName = inspection.SiteName,
                Status = inspection.Status,
                Priority = inspection.Priority,
                ScheduledOn = inspection.ScheduledOn,
                InspectorName = inspection.InspectorName,
                Notes = inspection.Notes
            };
        }
    }
}
