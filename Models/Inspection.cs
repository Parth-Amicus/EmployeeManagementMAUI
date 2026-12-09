
using SQLite;

namespace EmployeeManagementMAUI.Models
{
    [Table("Inspections")]
    public class Inspection
    {
        [PrimaryKey, AutoIncrement]
        
        public int Id { get; set; }
        public string? ApiId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime ScheduledOn { get; set; }
        public string InspectorName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public bool PendingSync { get; set; } = false; // true when local changes still need to be sent to the API
        public string? PhotoPath { get; set; }
    }
}
