using System;
using System.Windows;

namespace ModernFlyouts
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Startup += App_Startup;
            DispatcherUnhandledException += (_, e) => Program.LogError(e.Exception);
            JumpListHelper.CreateJumpList();
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                Program.LogMessage("FlyoutHandler.Initialize beginning");
                FlyoutHandler.Instance = new FlyoutHandler();
                FlyoutHandler.Instance.Initialize();
                Program.LogMessage("FlyoutHandler.Initialize completed");
            }
            catch (Exception ex)
            {
                Program.LogMessage("FlyoutHandler.Initialize failed");
                Program.ReportStartupError(ex);
                Shutdown(1);
            }
        }
    }
}
