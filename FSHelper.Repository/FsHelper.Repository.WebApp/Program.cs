namespace FsHelper.Repository.WebApp
{
    #region

    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    using CommandLine;
    using CommandLine.Text;

    using Foreshow.Helper;
    using Foreshow.Helper.Windows;

    using FsHelper.Repository.WebApp.Extensions;
    using FsHelper.Repository.WebApp.Models;
    using FsHelper.Repository.WebApp.WinSetting;

    using log4net;
    using log4net.Repository.Hierarchy;

    using Topshelf;

    #endregion

    internal class Program
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly Version Version = Assembly.GetEntryAssembly().GetName().Version;
        #region for cmd

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool FreeConsole();

        [DllImport("kernel32", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        #endregion

        [STAThread]
        private static void Main(string[] args)
        {
            var webAppConfig = WebAppConfig.GetConfigFromRegistry();

            Logger.Debug(webAppConfig.ToString());
            Logger.Debug("Version: " + Version);
            var mode = args.Any() ? "console" : "gui"; //default to gui
            //Get a pointer to the forground window.  The idea here is that
            //IF the user is starting our application from an existing console
            //shell, that shell will be the uppermost window.  We'll get it
            //and attach to it
            var ptr = GetForegroundWindow();
            int u;
            GetWindowThreadProcessId(ptr, out u);
            var process = Process.GetProcessById(u);
            Logger.Debug("Process Name: " + process.ProcessName);
            if (process.ProcessName.Equals("cmd"))
                mode = "console";

            if (args.Any()) mode = "console";

            if (File.Exists(webAppConfig.GetConfigFile))
            {
                Logger.Debug("Log Config from "+ webAppConfig.GetConfigFile);
                webAppConfig = webAppConfig.GetConfigFromFile;

                Logger.Debug(webAppConfig.ToJsonNullIgnore());
            }
            else
            {
                Logger.Debug("No Config File, Call GUI to setup. @".Add(webAppConfig.GetConfigFile));

                mode = "gui";
                Console.WriteLine("Please set Configuration First.");
            }
            Logger.Debug("Runing in " + mode);
            Logger.Debug("args:" + args.ToJsonNullIgnore());

            if (mode.Match("console"))
            {
                var printhelp = false;
               var result = Parser.Default.ParseArguments<WebAppConfig>(args);
                Logger.Debug("Parse args. Any? " +result.Errors.Any());
                if (!result.Errors.Any())
                {
                    webAppConfig = webAppConfig.UpdateConfig(result.Value);
                }
                else
                {
                    Logger.Warn("Parse args Errors");
                    Logger.Warn(result.Errors);

                    //var helpText = HelpText.AutoBuild(result);
                    //Console.WriteLine(helpText);
                    printhelp = true;
                }
                if (!printhelp && args.Any(h => h.Equals("--help")))
                {
                    var helpText = HelpText.AutoBuild(result);
                    Console.WriteLine(helpText);
                }
                
                    Logger.Debug("WebApp Config: " + webAppConfig.ToJsonNullIgnore());
                    if (webAppConfig.IsConfigComplete)
                    {
                        //Install the Windows Service
                        Logger.Debug("Config Complete. Run Host Factory.");
                        HostFactory.Run(
                        x =>
                        {
                            x.Service<NancySelfHostService>(
                                s =>
                                {
                                    s.ConstructUsing(name => new NancySelfHostService(webAppConfig.GetHostUrl));
                                    s.WhenStarted(tc => tc.Start());
                                    s.WhenStopped(tc => tc.Stop());
                                });

                            x.RunAsLocalSystem();
                            x.UseLog4Net();
                            x.SetDescription("Fs Repository Host");
                            x.SetDisplayName("Foreshow Repository Host");
                            x.SetServiceName("FSHelperRepositoryHost");
                        });
                    }
               

               
            }
            else
            {
                Logger.Debug("Running GUI Mode.");
                // GUI Mode
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new WebAppConfigSetting(webAppConfig));
            }
        }

        
    }
}