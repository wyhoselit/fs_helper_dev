using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncSample
{
    //http://channel9.msdn.com/Events/TechEd/Europe/2013/DEV-B318#fbid=
    public class AsyncLib
    {
        public async Task Run()
        {
            Console.WriteLine("Start Featching....");

            var tasks = new List<Task>();
            for (int i = 0; i < 100; i++)
            {
                int fileNum = i;
                tasks.Add(AsyncLibrary.FetchFile(fileNum));
            }
            await Task.WhenAll(tasks);
            Console.WriteLine("Fetched all files!");
        }
        public async Task RunAsync()
        {
            Console.WriteLine("Start Featching....");

            var tasks = new List<Task>();
            for (int i = 0; i < 100; i++)
            {
                int fileNum = i;
                tasks.Add(AsyncLibrary.FetchFileAsync(fileNum));
            }
            await Task.WhenAll(tasks);
            Console.WriteLine("Fetched all files!");
        }
    }
    //LibraryCode
    public class AsyncLibrary
    {
        public static async Task FetchFile(int fileNum)
        {
            //Don't Use like This
            await Task.Run(() =>
            {
                var contents = IO.DownloadFile();
                Console.WriteLine("Fetched File #{0}: {1}", fileNum, contents);
            });
        }
        public static async Task FetchFileAsync(int fileNum)
        {
                var contents =await IO.DownloadFileAsync();
                Console.WriteLine("Fetched File #{0}: {1}", fileNum, contents);
        }

    }

    class IO
    {
        public static string DownloadFile()
        {
            Thread.Sleep(2000);
            return "file contents";
        }

        public static async Task<string> DownloadFileAsync()
        {
            await Task.Delay(1000);
            return "file contents";
        }
    }
}
