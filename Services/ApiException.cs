
namespace EmployeeManagementMAUI.Services
{
    // Represents an API failure with a user-friendly message
    public class ApiException : Exception
    {
        public ApiException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
