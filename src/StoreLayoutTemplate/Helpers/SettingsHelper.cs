using System.Linq;
using System.Collections.Generic;
using Microsoft.Win32;

namespace StoreLayoutTemplate.Helpers
{
  public static class SettingsHelper
  {
    private const string RegistryPath = @"Software\StoreLayoutTemplate";
    private static readonly Dictionary<string, object> _settings = new Dictionary<string, object>();

    public static void SetValue(string key, object value)
    {
      _settings[key] = value;
      
      // Also persist to registry for permanent storage
      try
      {
        using var regKey = Registry.CurrentUser.CreateSubKey(RegistryPath);
        regKey?.SetValue(key, value?.ToString() ?? "");
      }
      catch
      {
        // Ignore registry errors - fallback to in-memory only
      }
    }

    public static object GetValue(string key)
    {
      if (_settings.ContainsKey(key))
      {
        return _settings[key];
      }

      // Try to load from registry
      try
      {
        using var regKey = Registry.CurrentUser.OpenSubKey(RegistryPath);
        var value = regKey?.GetValue(key);
        if (value != null)
        {
          _settings[key] = value;
          return value;
        }
      }
      catch
      {
        // Ignore registry errors
      }

      return null;
    }

    public static void CreateSettings()
    {
      if (GetValue(Consts.Settings.Theme) == null)
      {
        SetValue(Consts.Settings.Theme, 0);
      }
    }
  }
}