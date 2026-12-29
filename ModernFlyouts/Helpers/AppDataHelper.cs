using ModernFlyouts.Controls;
using ModernFlyouts.Core.UI;
using ModernFlyouts.UI;
using ModernFlyouts.UI.Media;
using ModernWpf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Windows.Storage;

namespace ModernFlyouts.Helpers
{
    public class AppDataHelper
    {
        private const int AppModelErrorNoPackage = 15700;
        private const string PortableSettingsFileName = "settings.json";

        private static readonly object PortableSettingsLock = new();
        private static readonly bool IsPackagedApp = DetectPackagedApp();

        private static Dictionary<string, string> portableSettings;
        private static string portableSettingsPath;
        private static bool portableSettingsLoaded;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder packageFullName);

        #region Methods

        internal static T GetValue<T>(T defaultValue, [CallerMemberName] string propertyName = "")
        {
            try
            {
                if (TryGetSetting(propertyName, out string value) && !string.IsNullOrEmpty(value))
                {
                    if (typeof(T) == typeof(string))
                    {
                        return (T)(object)value;
                    }
                    else if (typeof(T) == typeof(bool))
                    {
                        if (bool.TryParse(value, out bool result))
                        {
                            return (T)(object)result;
                        }
                    }
                    else if (typeof(T) == typeof(int))
                    {
                        if (int.TryParse(value, out int result))
                        {
                            return (T)(object)result;
                        }
                    }
                    else if (typeof(T) == typeof(double))
                    {
                        if (double.TryParse(value, out double result))
                        {
                            return (T)(object)result;
                        }
                    }
                    else if (typeof(T).IsEnum)
                    {
                        return (T)Enum.Parse(typeof(T), value);
                    }
                    else if (typeof(T) == typeof(BindablePoint))
                    {
                        if (BindablePoint.TryParse(value, out BindablePoint result))
                        {
                            return (T)(object)result;
                        }
                    }
                }
            }
            catch { }

            return defaultValue;
        }

        internal static void SetValue<T>(T value, [CallerMemberName] string propertyName = "")
        {
            SetSetting(propertyName, value?.ToString() ?? string.Empty);
        }

        internal static async Task ClearAppDataAsync()
        {
            if (IsPackagedApp)
            {
                try
                {
                    await ApplicationData.Current.ClearAsync();
                }
                catch { }
                return;
            }

            ClearPortableSettings();
        }

        internal static void SavePropertyValue(string value, string propertyName = "")
        {
            SetSetting(propertyName, value ?? string.Empty);
        }

        private static bool DetectPackagedApp()
        {
            try
            {
                int packageFullNameLength = 0;
                return GetCurrentPackageFullName(ref packageFullNameLength, null) != AppModelErrorNoPackage;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryGetSetting(string propertyName, out string value)
        {
            if (IsPackagedApp)
            {
                try
                {
                    var values = ApplicationData.Current.LocalSettings.Values;
                    if (values.ContainsKey(propertyName))
                    {
                        value = values[propertyName]?.ToString() ?? string.Empty;
                        return true;
                    }

                    value = null;
                    return false;
                }
                catch { }
            }

            lock (PortableSettingsLock)
            {
                EnsurePortableSettingsLoaded();
                return portableSettings.TryGetValue(propertyName, out value);
            }
        }

        private static void SetSetting(string propertyName, string value)
        {
            if (IsPackagedApp)
            {
                try
                {
                    ApplicationData.Current.LocalSettings.Values[propertyName] = value;
                    return;
                }
                catch { }
            }

            lock (PortableSettingsLock)
            {
                EnsurePortableSettingsLoaded();
                portableSettings[propertyName] = value;
                SavePortableSettings();
            }
        }

        private static void EnsurePortableSettingsLoaded()
        {
            if (portableSettingsLoaded)
            {
                return;
            }

            portableSettingsLoaded = true;
            portableSettings = new Dictionary<string, string>(StringComparer.Ordinal);

            try
            {
                string path = ResolvePortableSettingsPath();
                if (File.Exists(path))
                {
                    var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
                    if (loaded != null)
                    {
                        foreach (var pair in loaded)
                        {
                            if (!string.IsNullOrEmpty(pair.Key) && pair.Value != null)
                            {
                                portableSettings[pair.Key] = pair.Value;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static string ResolvePortableSettingsPath()
        {
            if (!string.IsNullOrEmpty(portableSettingsPath))
            {
                return portableSettingsPath;
            }

            string appPath = GetAppSettingsPath();
            string fallbackPath = GetFallbackSettingsPath();

            try
            {
                if (File.Exists(appPath))
                {
                    portableSettingsPath = appPath;
                }
                else if (File.Exists(fallbackPath))
                {
                    portableSettingsPath = fallbackPath;
                }
                else
                {
                    portableSettingsPath = appPath;
                }
            }
            catch
            {
                portableSettingsPath = appPath;
            }

            return portableSettingsPath;
        }

        private static string GetAppSettingsPath()
        {
            string appDirectory = null;

            try
            {
                string processPath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(processPath))
                {
                    appDirectory = Path.GetDirectoryName(processPath);
                }
            }
            catch { }

            if (string.IsNullOrEmpty(appDirectory))
            {
                appDirectory = AppContext.BaseDirectory;
            }

            return Path.Combine(appDirectory, PortableSettingsFileName);
        }

        private static string GetFallbackSettingsPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ModernFlyouts",
                PortableSettingsFileName);
        }

        private static void SavePortableSettings()
        {
            string selectedPath = ResolvePortableSettingsPath();
            string appPath = GetAppSettingsPath();
            string fallbackPath = GetFallbackSettingsPath();

            if (TryWritePortableSettings(selectedPath) ||
                (!string.Equals(selectedPath, appPath, StringComparison.OrdinalIgnoreCase) && TryWritePortableSettings(appPath)) ||
                (!string.Equals(selectedPath, fallbackPath, StringComparison.OrdinalIgnoreCase) && TryWritePortableSettings(fallbackPath)))
            {
                return;
            }
        }

        private static bool TryWritePortableSettings(string path)
        {
            string temporaryPath = path + ".tmp";

            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(portableSettings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(temporaryPath, json, new UTF8Encoding(false));
                File.Move(temporaryPath, path, true);
                portableSettingsPath = path;
                return true;
            }
            catch
            {
                try
                {
                    if (File.Exists(temporaryPath))
                    {
                        File.Delete(temporaryPath);
                    }
                }
                catch { }

                return false;
            }
        }

        private static void ClearPortableSettings()
        {
            lock (PortableSettingsLock)
            {
                EnsurePortableSettingsLoaded();
                portableSettings.Clear();

                foreach (string path in new[] { GetAppSettingsPath(), GetFallbackSettingsPath() })
                {
                    try
                    {
                        if (File.Exists(path))
                        {
                            File.Delete(path);
                        }

                        string temporaryPath = path + ".tmp";
                        if (File.Exists(temporaryPath))
                        {
                            File.Delete(temporaryPath);
                        }
                    }
                    catch { }
                }

                portableSettingsPath = null;
            }
        }

        #endregion

        #region Properties

        #region General

        public static string Language
        {
            get => GetValue(string.Empty);
            set => SetValue(value);
        }

        public static bool AudioModuleEnabled
        {
            get => GetValue(DefaultValuesStore.AudioModuleEnabled);
            set => SetValue(value);
        }

        public static bool BrightnessModuleEnabled
        {
            get => GetValue(DefaultValuesStore.BrightnessModuleEnabled);
            set => SetValue(value);
        }

        public static bool AirplaneModeModuleEnabled
        {
            get => GetValue(DefaultValuesStore.AirplaneModeModuleEnabled);
            set => SetValue(value);
        }

        public static bool LockKeysModuleEnabled
        {
            get => GetValue(DefaultValuesStore.LockKeysModuleEnabled);
            set => SetValue(value);
        }

        public static DefaultFlyout DefaultFlyout
        {
            get => GetValue(DefaultValuesStore.PreferredDefaultFlyout);
            set => SetValue(value);
        }

        public static BindablePoint DefaultFlyoutPosition
        {
            get => GetValue(DefaultValuesStore.DefaultFlyoutPosition);
        }

        public static BindablePoint FlyoutPosition
        {
            get => GetValue(DefaultValuesStore.DefaultFlyoutPosition);
        }

        public static string PreferredDisplayMonitorId
        {
            get => GetValue(string.Empty);
            set => SetValue(value);
        }

        public static string SettingsWindowPlacement
        {
            get => GetValue(string.Empty);
            set => SetValue(value);
        }

        #endregion

        #region Layout

        public static FlyoutWindowPlacementMode OnScreenFlyoutWindowPlacementMode
        {
            get => GetValue(DefaultValuesStore.OnScreenFlyoutWindowPlacementMode);
            set => SetValue(value);
        }

        public static FlyoutWindowAlignments OnScreenFlyoutWindowAlignment
        {
            get => GetValue(DefaultValuesStore.OnScreenFlyoutWindowAlignment);
            set => SetValue(value);
        }

        public static Thickness OnScreenFlyoutWindowMargin
        {
            get => GetValue(DefaultValuesStore.OnScreenFlyoutWindowMargin);
            set => SetValue(value);
        }

        public static FlyoutWindowExpandDirection OnScreenFlyoutWindowExpandDirection
        {
            get => GetValue(DefaultValuesStore.OnScreenFlyoutWindowExpandDirection);
            set => SetValue(value);
        }

        public static StackingDirection OnScreenFlyoutContentStackingDirection
        {
            get => GetValue(DefaultValuesStore.OnScreenFlyoutContentStackingDirection);
            set => SetValue(value);
        }

        #endregion

        #region Module Specific

        #region Audio module related

        public static bool ShowGSMTCInVolumeFlyout
        {
            get => GetValue(DefaultValuesStore.ShowGSMTCInVolumeFlyout);
            set => SetValue(value);
        }

        public static bool ShowVolumeControlInGSMTCFlyout
        {
            get => GetValue(DefaultValuesStore.ShowVolumeControlInGSMTCFlyout);
            set => SetValue(value);
        }

        public static bool VolumeFlyoutVerticalMode
        {
            get => GetValue(DefaultValuesStore.VolumeFlyoutVerticalMode);
            set => SetValue(value);
        }

        public static double VolumeFlyoutScale
        {
            get => GetValue(DefaultValuesStore.VolumeFlyoutScale);
            set => SetValue(value);
        }

        public static double VolumeFlyoutVerticalHeightScale
        {
            get => GetValue(DefaultValuesStore.VolumeFlyoutVerticalHeightScale);
            set => SetValue(value);
        }

        #endregion

        #region Lock keys module related

        public static bool LockKeysModule_CapsLockEnabled
        {
            get => GetValue(DefaultValuesStore.LockKeysModule_CapsLockEnabled);
            set => SetValue(value);
        }

        public static bool LockKeysModule_NumLockEnabled
        {
            get => GetValue(DefaultValuesStore.LockKeysModule_NumLockEnabled);
            set => SetValue(value);
        }

        public static bool LockKeysModule_ScrollLockEnabled
        {
            get => GetValue(DefaultValuesStore.LockKeysModule_ScrollLockEnabled);
            set => SetValue(value);
        }

        public static bool LockKeysModule_InsertEnabled
        {
            get => GetValue(DefaultValuesStore.LockKeysModule_InsertEnabled);
            set => SetValue(value);
        }

        public static double LockKeysFlyoutScale
        {
            get => GetValue(DefaultValuesStore.LockKeysFlyoutScale);
            set => SetValue(value);
        }

        #endregion

        #endregion

        #region UI

        public static TopBarVisibility TopBarVisibility
        {
            get => GetValue(DefaultValuesStore.DefaultTopBarVisibility);
            set => SetValue(value);
        }

        public static ElementTheme AppTheme
        {
            get => GetValue(DefaultValuesStore.AppTheme);
            set => SetValue(value);
        }

        public static ElementTheme FlyoutTheme
        {
            get => GetValue(DefaultValuesStore.FlyoutTheme);
            set => SetValue(value);
        }

        public static int FlyoutTimeout
        {
            get => GetValue(DefaultValuesStore.FlyoutTimeout);
            set => SetValue(value);
        }

        public static double FlyoutBackgroundOpacity
        {
            get => GetValue(DefaultValuesStore.FlyoutBackgroundOpacity);
            set => SetValue(value);
        }

        public static bool FlyoutBorderEnabled
        {
            get => GetValue(DefaultValuesStore.FlyoutBorderEnabled);
            set => SetValue(value);
        }

        public static string CustomAccentColor
        {
            get => GetValue(DefaultValuesStore.CustomAccentColor);
            set => SetValue(value);
        }

        public static bool TrayIconEnabled
        {
            get => GetValue(DefaultValuesStore.TrayIconEnabled);
            set => SetValue(value);
        }

        public static bool UseColoredTrayIcon
        {
            get => GetValue(DefaultValuesStore.UseColoredTrayIcon);
            set => SetValue(value);
        }

        public static bool FlyoutAnimationEnabled
        {
            get => GetValue(DefaultValuesStore.FlyoutAnimationEnabled);
            set => SetValue(value);
        }

        public static bool AlignGSMTCThumbnailToRight
        {
            get => GetValue(DefaultValuesStore.AlignGSMTCThumbnailToRight);
            set => SetValue(value);
        }

        public static bool UseGSMTCThumbnailAsBackground
        {
            get => GetValue(DefaultValuesStore.UseGSMTCThumbnailAsBackground);
            set => SetValue(value);
        }

        public static int MaxVerticalSessionControlsCount
        {
            get => GetValue(DefaultValuesStore.MaxVerticalSessionControlsCount);
            set => SetValue(value);
        }

        public static Orientation SessionsPanelOrientation
        {
            get => GetValue(DefaultValuesStore.SessionsPanelOrientation);
            set => SetValue(value);
        }

        #endregion

        #endregion
    }
}
