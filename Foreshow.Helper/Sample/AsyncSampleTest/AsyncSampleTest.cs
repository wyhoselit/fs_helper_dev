using System;
using AsyncSample;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AsyncSampleTest
{
    [TestClass]
    public class AsyncSampleTest
    {
// ReSharper disable once InconsistentNaming
        private readonly AsyncSampleLibs AsyncSampleLibs = new AsyncSampleLibs();
        [TestMethod]
        public void AsyncCallCompleteSampleTest()
        {
            PrintWithTime("start");
            AsyncSampleLibs.AsyncCallCompleteSample();
            PrintWithTime();
        }

        [TestMethod]
        public void AsyncWithWaitHandleSampleTest()
        {
            PrintWithTime("start");
            AsyncSampleLibs.AsyncWithWaitHandleSample();
            PrintWithTime();
        }
        [TestMethod]
        public void SampleTaskTest()
        {
            PrintWithTime("Start");
            AsyncSampleLibs.SampleTask();
            PrintWithTime();
        }

        [TestMethod]
        public void BeginInvokeSampleTest()
        {
            PrintWithTime("Start");
            AsyncSampleLibs.BeginInvokeSample();

            PrintWithTime();
        }


        private void PrintWithTime(string message = "Complete")
        {
            Console.WriteLine("{0} @ {1}", message, DateTime.Now.ToString("HH:mm:ss.fff"));
        }
        [TestMethod]
        public void ThreadNamingTest()
        {
            PrintWithTime("start");
            AsyncSampleLibs.ThreadNaming();
            PrintWithTime();
        }
        [TestMethod]
        public void PassingDataToThreadTest()
        {
            var test = AsyncSampleLibs.PassingDataToThread();
            Console.WriteLine(test);
        }

        [TestMethod]
        public void ThreadTestSampleTest()
        {

            var result = AsyncSampleLibs.ThreadTestSample();
            Console.WriteLine("return: {0}", result);

        }

    }
}
