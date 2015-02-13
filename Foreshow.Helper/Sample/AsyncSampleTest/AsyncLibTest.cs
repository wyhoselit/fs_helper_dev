using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AsyncSample;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AsyncSampleTest
{
    [TestClass]
    public class AsyncLibTest
    {
        [TestMethod]
        [TestCategory("Async")]
        public void RunAwaitAsync()
        {
            var tasks = new List<Task>();
            //var asyncLibrary = new AsyncLibrary();
            PrintWithTime("Start RunAsync");
            for (int i = 0; i < 100; i++)
            {
                int fileNum = i;
                tasks.Add(AsyncLibrary.FetchFileAsync(fileNum));
            }
            PrintWithTime("await Task");

            PrintWithTime("await 1 Task");
            PrintWithTime("await 2 Task");
            Task.WhenAll(tasks).Wait();
            PrintWithTime("await Task");
            PrintWithTime();
        }

        [TestMethod]
        [TestCategory("Async")]
        public void RunTest()
        {
            //https://msdn.microsoft.com/en-us/magazine/dn818493.aspx
            // This workaround is necessary on Xamarin,
            // which doesn't support async unit test methods.
            PrintWithTime("start");
            var tasks = new List<Task>();
            var asyncLib = new AsyncLib();
            tasks.Add(asyncLib.RunAsync());
            
            PrintWithTime("After Run");
            Task.WhenAll(tasks).Wait();
            PrintWithTime();
        }


        private void PrintWithTime(string message = "Complete")
        {
            Console.WriteLine("{0} @ {1}", message, DateTime.Now.ToString("HH:mm:ss.fff"));
        }
    }
}