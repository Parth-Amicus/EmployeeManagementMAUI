
using Microsoft.Maui.Networking;

namespace EmployeeManagementMAUI.Services
{
    public class ConnectivityService
    {
        // Checks whether the device currently has internet access
        public bool IsOnline => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        // Notifies the app whenever network status changes
        // defines an event that classes can subscribe to 
        public event Action<bool>? NetworkStatusChanged;

        public ConnectivityService()
        {
            //+= means subscribe - Whenever MAUI detects a connectivity change, execute my OnConnectivityChanged method
            Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
        }

        private void OnConnectivityChanged(
            object? sender,
            ConnectivityChangedEventArgs e)
        {
            NetworkStatusChanged?.Invoke(IsOnline);
        }
    }
}
