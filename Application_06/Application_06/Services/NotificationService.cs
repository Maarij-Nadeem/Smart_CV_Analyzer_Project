using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application_06.Services
{
    public class NotificationService
    {
        private readonly NotificationConfig _config;

        // Step 3: Injecting NotificationConfig into NotificationService
        public NotificationService(NotificationConfig config)
        {
            _config = config;
        }

        // Step 1: Exact method signature required by assignment
        public async Task<List<string>> GetNotificationsAsync(int numberOfNotifications)
        {
            await Task.Delay(10); // Simulate async operation cleanly

            var mockPool = new List<string>
            {
                "Vehicle Service Booking #1024 pending review.",
                "Engine diagnostic logs synchronized successfully.",
                "Brake pad inventory running low in warehouse.",
                "System Update: Daily database maintenance complete.",
                "New operational prompt updated by front desk."
            };

            var selected = new List<string>();
            for (int i = 0; i < numberOfNotifications; i++)
            {
                selected.Add(mockPool[i % mockPool.Count]);
            }

            return selected;
        }

        // Expose configuration style to components directly
        public string GetDefaultStyle() => _config.NotificationStyle;
        public int GetDefaultCount() => _config.DefaultNumberOfNotifications;
    }
}