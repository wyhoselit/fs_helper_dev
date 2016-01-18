using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.WebApp.HostServices
{
    using System.Diagnostics;
    using System.Reflection;
    using System.Web.Script;

    using Foreshow.Helper;
    using Foreshow.Helper.Windows;

    public static class TopshelfInstaller
    {
        private static string _topshelfAssembly;

        static TopshelfInstaller()
        {
            _topshelfAssembly = System.Reflection.Assembly.GetExecutingAssembly().GetFullPath();
        }
        //http://www.bjoernrochel.de/2010/01/09/how-to-integrate-a-topshelf-based-service-with-vs-setup-projects/
        public static void Install()
        {
           Task.Run(() => 
                ProcessHelper.RunProcessAsync(_topshelfAssembly, "install", "runas")
                )
                .Wait();
        }

        public static void Uninstall()
        {
            Task.Run(() =>
               ProcessHelper.RunProcessAsync(_topshelfAssembly, "uninstall", "runas")
               )
               .Wait();
        }

        private static void RunHidden(string arguments)
        {
            _topshelfAssembly = System.Reflection.Assembly.GetExecutingAssembly().GetFullPath();
            var startInfo = new ProcessStartInfo(_topshelfAssembly)
            {
                WindowStyle = ProcessWindowStyle.Hidden,
                Arguments = arguments,
                Verb = "runas",
                UseShellExecute = true
            };

            using (var process = Process.Start(startInfo))
            {
                process.WaitForExit();
            }
        }

        public static async Task<int> RunProcessAsync(string fileName, string args, string verbs ="", bool useShell = false)
        {
            using (var process = new Process
            {
                StartInfo =
                {
                    FileName = fileName,
                    Arguments = args,
                    Verb =  verbs,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                },
                EnableRaisingEvents = true
            })
            {
                return await RunProcessAsync(process).ConfigureAwait(false);
            }
        }
        private static Task<int> RunProcessAsync(Process process)
        {
            var tcs = new TaskCompletionSource<int>();

            process.Exited += (s, ea) => tcs.SetResult(process.ExitCode);
            process.OutputDataReceived += (s, ea) => Console.WriteLine(ea.Data);
            process.ErrorDataReceived += (s, ea) => Console.WriteLine("ERR: " + ea.Data);

            bool started = process.Start();
            if (!started)
            {
                //you may allow for the process to be re-used (started = false) 
                //but I'm not sure about the guarantees of the Exited event in such a case
                throw new InvalidOperationException("Could not start process: " + process);
            }

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            return tcs.Task;
        }
    }
}
