using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading;

namespace ModernFlyouts.AppLifecycle
{
    public class AppLifecycleManager
    {
        /// <summary>
        /// This constant allows us to distinguish between beta and stable releases and will helps us to enable/disable features for a certain build.<br/>
        /// This value could be changed by adding or removing '-beta' suffix to the app version in the *.csproj.<br/>
        /// <strong>For example:</strong> 'x.y.z.i-beta' would make this value <see langword="true" /> and removing '-beta' would make this <see langword="false"/>.
        /// </summary>
        public const bool IsBuildBetaChannel =
#if BETA
            true;
#else
            false;

#endif

        #region App activation & Single instancing

        private static readonly Mutex mutex = new(true, Program.AppName);

        /// <summary>
        /// Starts the application as single instance and redirects the command line arguments from subsequent instances to the first instance.
        /// </summary>
        /// <param name="args">Commandline arguments to process or pass to the first instance.</param>
        /// <param name="action">The action to perform after the first instance has been initialized.</param>
        public static void StartApplication(string[] args, Action action)
        {
            Program.LogMessage("Acquiring single-instance mutex");
            if (mutex.WaitOne(TimeSpan.Zero, true))
            {
                Program.LogMessage("Single-instance mutex acquired");

                ProcessCommandLineArgs(args);

                CreateRemoteService(Program.AppName);

                action();
            }
            else
            {
                string processList = string.Empty;
                try
                {
                    processList = string.Join("; ", Process.GetProcessesByName(Program.AppHostName)
                        .Where(p => p.Id != Environment.ProcessId)
                        .Select(p =>
                        {
                            try
                            {
                                return $"{p.Id}:{p.MainModule?.FileName ?? p.ProcessName}";
                            }
                            catch
                            {
                                return p.Id.ToString();
                            }
                        }));
                }
                catch
                {
                }

                Program.LogMessage($"Single-instance mutex held by another instance; signaling first instance. Existing processes: [{processList}]");

                try
                {
                    SignalFirstInstance(Program.AppName, args);
                }
                catch (Exception ex)
                {
                    Program.ReportStartupError(ex, "Another instance of ModernFlyouts is already running.");
                }
            }
        }

        private static async void CreateRemoteService(string channelName)
        {
            try
            {
                using NamedPipeServerStream pipeServer = new(channelName, PipeDirection.In);
                Program.LogMessage("Named pipe server listening");
                while (true)
                {
                    await pipeServer.WaitForConnectionAsync().ConfigureAwait(false);
                    StreamReader reader = new(pipeServer);
                    var rawArgs = await reader.ReadToEndAsync();

                    Program.LogMessage($"Received args from second instance: [{rawArgs.Trim()}]");

                    IList<string> args = rawArgs.Split(JumpListHelper.arg_delimiter);

                    ProcessCommandLineArgs(args, false);

                    pipeServer.Disconnect();
                }
            }
            catch (Exception ex)
            {
                Program.LogError(ex);
            }
        }

        public static void ProcessCommandLineArgs(IList<string> args, bool isFirstInstance = true)
        {
            string arg = string.Empty;

            if (args?.Count > 0)
            {
                arg = args[0];
            }

            if (arg == string.Empty)
            {
                if (!isFirstInstance)
                {
                    Program.RunCommand(RunCommandType.ShowSettings);
                }
            }
            else if (arg.ToLowerInvariant() == JumpListHelper.arg_settings)
            {
                Program.RunCommand(RunCommandType.ShowSettings);
            }
            else if (arg.ToLowerInvariant() == JumpListHelper.arg_restore)
            {
                Program.RunCommand(RunCommandType.RestoreDefault);
            }
            else if (arg.ToLowerInvariant() == JumpListHelper.arg_exit)
            {
                Program.RunCommand(RunCommandType.SafeExit);
            }
            else if (arg.ToLowerInvariant() == JumpListHelper.arg_appupdated)
            {
                Program.RunCommand(RunCommandType.AppUpdated);
            }
        }

        private static void SignalFirstInstance(string channelName, string[] args)
        {
            string rawArgs = string.Empty;
            foreach (var arg in args)
            {
                rawArgs += arg + JumpListHelper.arg_delimiter;
            }

            using NamedPipeClientStream pipeClient = new(".", channelName, PipeDirection.Out);
            pipeClient.Connect(1000);

            StreamWriter writer = new(pipeClient) { AutoFlush = true };
            writer.Write(rawArgs);
            writer.Flush();
            writer.Close();
            pipeClient.Dispose();

            Program.LogMessage("Signaled first instance; exiting second instance");
            Environment.Exit(0);
        }

        #endregion

        /// <summary>
        /// 😠 You did your best application. Now, <strong>prepare to die!</strong> <i>*pew*</i> <i>*pew*</i> <i>*pew*</i>.
        /// </summary>
        /// <remarks>
        /// There was an issue where the <see cref="mutex"/> still being held by this instance which prevented the app from restarting after an update.
        /// So, after registering for restart, we also have to release the <see cref="mutex"/>.
        /// </remarks>
        public static void PrepareToDie()
        {
            mutex.ReleaseMutex();
            mutex.Dispose();
        }
    }
}
