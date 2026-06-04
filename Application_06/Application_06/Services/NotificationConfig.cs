using System;

namespace Application_06.Services
{
    public class NotificationConfig
    {
        private int _defaultNumberOfNotifications = 3;
        private string _notificationStyle = "Detailed";

        // Event to notify components when a property changes
        public event Action? OnConfigChanged;

        public int DefaultNumberOfNotifications
        {
            get => _defaultNumberOfNotifications;
            set
            {
                if (_defaultNumberOfNotifications != value)
                {
                    _defaultNumberOfNotifications = value;
                    NotifyStateChanged();
                }
            }
        }

        public string NotificationStyle
        {
            get => _notificationStyle;
            set
            {
                if (_notificationStyle != value)
                {
                    _notificationStyle = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnConfigChanged?.Invoke();
    }
}