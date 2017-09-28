using FsWeb.WebApp.Core;

namespace FsWeb.WebApp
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

    using FsWeb.WebApp.Extensions;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository;
    using FsWeb.WebApp.HostServices;
    using FsWeb.WebApp.Models;
    using FsWeb.WebApp.WinSetting;

    using log4net;

    using Topshelf;

    #endregion

    internal class Program
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly Version Version = typeof(Program).Assembly.GetName().Version;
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
            try
            {

                //http://stackoverflow.com/questions/7666408/how-to-request-administrator-permissions-when-the-program-starts
                //http://stackoverflow.com/questions/227187/uac-need-for-console-application
                //http://buffered.io/posts/net-fu-signing-an-unsigned-assembly-without-delay-signing/
                //http://aspdotnetfacts.blogspot.in/2015/06/how-to-sign-unsigned-third-party.html
                //https://github.com/NancyFx/Nancy/wiki/Accessing-the-client-certificate-when-using-SSL

                var webAppConfig = WebAppConfig.GetConfigFromRegistry();

                Logger.Info(webAppConfig.ToString());
                Logger.Info("Version: " + Version);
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
                    Logger.Debug("Log Config from " + webAppConfig.GetConfigFile);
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
                    var parser = new Parser(with => with.EnableDashDash = false);

                    var result = parser.ParseArguments<WebAppConfig>(args);
                    Logger.Debug("Parse args. Any? " + result.Errors.Any());
                    if (!result.Errors.Any())
                    {
                        webAppConfig = webAppConfig.UpdateConfig(result.Value);
                    }
                    else
                    {
                        Logger.Debug("Parse args Errors");
                        Logger.Debug(result.Errors);
                        //var helpText = HelpText.AutoBuild(result);
                        //Console.WriteLine(helpText);
                        printhelp = !args.ToList().Exists(s => s.Match("install"));
                    }
                    if (!printhelp && args.Any(h => h.Equals("--help")))
                    {
                        Console.WriteLine(webAppConfig.CommandHelp);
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
                            x.SetDescription(webAppConfig.ServiceDescription);
                            x.SetDisplayName(webAppConfig.ServiceDisplayName);
                            x.SetServiceName(webAppConfig.ServiceName);
                        });
                    }
                    else
                    {
                        Logger.ErrorFormat("Config Not Complete.\n{0}", webAppConfig.ToJson());
                    }



                }
                else
                {
                    Logger.Debug("Running GUI Mode.");
                    Console.WriteLine("Config: " + webAppConfig.ToJsonNullIgnore());
                    // GUI Mode
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new WebAppConfigSetting(webAppConfig));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("WebApp Error: ",exp);
            }
        }

        
    }
}