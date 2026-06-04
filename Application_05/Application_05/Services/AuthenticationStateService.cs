using System;

namespace Application_05.Services
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; } = false;

        // Exact Event Name: OnStateChange
        public event Action? OnStateChange;

        public void LogIn()
        {
            if (!IsAuthenticated)
            {
                IsAuthenticated = true;
                NotifyStateChanged();
            }
        }

        public void LogOut()
        {
            if (IsAuthenticated)
            {
                IsAuthenticated = false;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnStateChange?.Invoke();
    }
}