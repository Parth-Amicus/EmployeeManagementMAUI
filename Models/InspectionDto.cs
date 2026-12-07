using System.Text.Json.Serialization;
namespace EmployeeManagementMAUI.Models
{
    // Represents inspection data exchanged with the REST API
    public class InspectionDto
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] // if ID is null don't include the id in output because in post req new inspection does not have a servrer id 
        public string? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime ScheduledOn { get; set; }
        public string InspectorName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
