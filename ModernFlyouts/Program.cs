using ModernFlyouts.AppLifecycle;
using ModernFlyouts.Core.Interop;
using ModernFlyouts.Helpers;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace ModernFlyouts
{
    public class Program
    {
        public const string AppName = "ModernFlyouts";
        public const string AppHostName = "ModernFlyouts";

        private static readonly object logLock = new();

        [STAThread]
        private static void Main(string[] args)
        {
            LogMessage($"ModernFlyouts {AppVersion} starting; OS={RuntimeInformation.OSDescription} (build {Environment.OSVersion.Version.Build}); exe={Environment.ProcessPath}; args=[{string.Join(" ", args)}]; pid={Environment.ProcessId}");

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                LogError(e.ExceptionObject as Exception);
            };

            Thread thread = new(() => {
                try
                {
                    LogMessage("Startup thread entered");
                    AppLifecycleManager.StartApplication(args, () =>
                    {
                        LogMessage("Startup action entered");
#if RELEASE
                        try
                        {
                            Microsoft.AppCenter.AppCenter.Start("26393d67-ab03-4e26-a6db-aa76bf989c21",
                                typeof(Microsoft.AppCenter.Analytics.Analytics), typeof(Microsoft.AppCenter.Crashes.Crashes));
                        }
                        catch (Exception ex)
                        {
                            LogMessage("AppCenter start failed: " + ex.Message);
                        }
#endif
                        InitializePrivateUseClasses();

                        AppDataMigration.Perform();

                        LogMessage("Initializing NativeFlyoutHandler");
                        NativeFlyoutHandler.Instance = new NativeFlyoutHandler();
                        NativeFlyoutHandler.Instance.Initialize();

                        LogMessage("Initializing LocalizationHelper");
                        LocalizationHelper.Initialize();

                        LogMessage("Creating App");
                        var app = new App();
                        LogMessage("Entering App.Run");
                        app.Run();
                        LogMessage("App.Run exited");
                    });
                }
                catch (Exception ex)
                {
                    ReportStartupError(ex);
                }
            });

            //If you lauch directly from the host bridge it won't be STA.
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        internal static void LogMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            try
            {
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\r\n";
                lock (logLock)
                {
                    AppendLogLine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppName, "startup.log"), line);
                    AppendLogLine(Path.Combine(Path.GetTempPath(), $"{AppName}-startup.log"), line);
                    AppendLogLine(Path.Combine(AppContext.BaseDirectory, "startup.log"), line);
                }
            }
            catch
            {
            }
        }

        private static void AppendLogLine(string filePath, string line)
        {
            try
            {
                string logDirectory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                File.AppendAllText(filePath, line);
            }
            catch
            {
            }
        }

        internal static void LogError(Exception exception)
        {
            if (exception != null)
            {
                LogMessage("ERROR: " + exception);
            }
        }

        internal static void ReportStartupError(Exception exception, string message = null)
        {
            LogError(exception);

            try
            {
                string text = message ?? "ModernFlyouts failed to start.";
                if (exception != null)
                {
                    text += "\n\n" + exception.Message;
                }

                MessageBox.Show(text, AppName, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch
            {
            }
        }

        internal static void RunCommand(RunCommandType runCommandType)
        {
            switch (runCommandType)
            {
                case RunCommandType.ShowSettings:
                    {
                        if (FlyoutHandler.HasInitialized)
                        {
                            FlyoutHandler.ShowSettingsWindow();
                        }
                        else
                        {
                            FlyoutHandler.Initialized += (_, __) => FlyoutHandler.ShowSettingsWindow();
                        }
                        break;
                    }
                case RunCommandType.RestoreDefault:
                    {
                        NativeFlyoutHandler.Instance.VerifyNativeFlyoutCreated();
                        FlyoutHandler.SafelyExitApplication();
                        break;
                    }
                case RunCommandType.SafeExit:
                    {
                        FlyoutHandler.SafelyExitApplication();
                        break;
                    }
                case RunCommandType.AppUpdated:
                    {
                        //if (AppLifecycleManager.IsBuildBetaChannel)
                        //{
                        //    MessageBox.Show("App update successfully!", AppName);
                        //}

                        break;
                    }
                default:
                    break;
            }
        }

        public static string AppVersion
        {
            get => Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        internal static void InitializePrivateUseClasses()
        {
#if Screenshots
            FlyoutHandler.Initialized += (_, __) => Private.ScreenshotHelper.Initialize();
#endif
        }
    }

    internal enum RunCommandType
    {
        ShowSettings = 0,
        RestoreDefault = 1,
        SafeExit = 2,
        AppUpdated = 3
    }
}
