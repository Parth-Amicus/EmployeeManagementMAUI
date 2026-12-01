
using Microsoft.Maui.Networking;

namespace EmployeeManagementMAUI.Services
{
    public class ConnectivityService
    {
        // Checks whether the device currently has internet access
        public bool IsOnline => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        // Notifies the app whenever network status changes
        public event Action<bool>? NetworkStatusChanged;

        public ConnectivityService()
        {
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
