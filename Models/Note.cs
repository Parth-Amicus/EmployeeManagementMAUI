
using SQLite;

namespace EmployeeManagementMAUI.Models;

[Table("Notes")]
public class Note
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Identifies which inspection this note belongs to
    [Indexed]
    public int InspectionId { get; set; }

    // Stores the actual note written by the inspector
    public string Content { get; set; } = string.Empty;

    // Records when the note was created or last updated
    public DateTime CreatedOn { get; set; } = DateTime.Now;

    public DateTime? UpdatedOn { get; set; }
}
