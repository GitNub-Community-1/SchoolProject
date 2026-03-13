using System;

namespace FinanceHelper.Services
{
    public class ThemeService
    {
        private string _currentTheme = "light";
        
        public event Action? OnThemeChanged;
        
        public string CurrentTheme => _currentTheme;
        
        public bool IsDarkMode => _currentTheme == "dark";
        
        public void SetTheme(string theme)
        {
            if (theme != _currentTheme)
            {
                _currentTheme = theme;
                OnThemeChanged?.Invoke();
            }
        }
        
        public void ToggleTheme()
        {
            _currentTheme = _currentTheme == "light" ? "dark" : "light";
            OnThemeChanged?.Invoke();
        }
        
        public void InitializeTheme(string? savedTheme = null)
        {
            if (!string.IsNullOrEmpty(savedTheme))
            {
                _currentTheme = savedTheme;
            }
        }
    }
}
