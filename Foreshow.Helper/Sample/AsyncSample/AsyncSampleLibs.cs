using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncSample
{
    public class AsyncSampleLibs
    {
        //http://www.infoq.com/articles/Async-API-Design
        //http://goo.gl/ryL3Ap c# write library with async 
        //http://www.albahari.com/threading/
        //http://stackoverflow.com/questions/5297076/wait-for-method-to-finish
        //http://www.codeproject.com/Articles/518856/Task-Parallel-Library-and-async-await-Functionalit


        private void PrintWithTime(string message = "Complete")
        {
            Console.WriteLine("{0} @ {1}", message, DateTime.Now.ToString("HH:mm:ss.fff"));
        }

        public void AsyncCallCompleteSample()
        {
            // The asynchronous method puts the thread id here. 
            int threadId;

            // Create an instance of the test class.
            AsyncDemo ad = new AsyncDemo();

            // Create the delegate.
            AsyncMethodCaller caller = new AsyncMethodCaller(ad.TestMethod);

            // Initiate the asychronous call.
            IAsyncResult result = caller.BeginInvoke(3000,
                out threadId, null, null);

            // Poll while simulating work. 
            while (result.IsCompleted == false)
            {
                //await Task.Delay(250); 
                Thread.Sleep(250);
                Console.Write(".");
            }

            // Call EndInvoke to retrieve the results. 
            string returnValue = caller.EndInvoke(out threadId, result);

            Console.WriteLine("\nThe call executed on thread {0}, with return value \"{1}\".",
                threadId, returnValue);
        }
        public void AsyncWithWaitHandleSample()
        {
            //https://msdn.microsoft.com/en-us/library/2e08f6yc(v=vs.110).aspx
            // The asynchronous method puts the thread id here. 
            int threadId;

            // Create an instance of the test class.
            AsyncDemo ad = new AsyncDemo();

            // Create the delegate.
            AsyncMethodCaller caller = new AsyncMethodCaller(ad.TestMethod);

            // Initiate the asychronous call.
            IAsyncResult result = caller.BeginInvoke(3000,
                out threadId, null, null);

            Thread.Sleep(0);
            Console.WriteLine("Main thread {0} does some work.",
                Thread.CurrentThread.ManagedThreadId);

            // Wait for the WaitHandle to become signaled.
            result.AsyncWaitHandle.WaitOne();

            // Perform additional processing here. 
            // Call EndInvoke to retrieve the results. 
            string returnValue = caller.EndInvoke(out threadId, result);

            // Close the wait handle.
            result.AsyncWaitHandle.Close();

            Console.WriteLine("The call executed on thread {0}, with return value \"{1}\".",
                threadId, returnValue);
        }

        public class AsyncDemo
        {
            // The method to be executed asynchronously. 
            public string TestMethod(int callDuration, out int threadId)
            {
                Console.WriteLine("Test method begins.");
                Thread.Sleep(callDuration);
                threadId = Thread.CurrentThread.ManagedThreadId;
                return String.Format("My call time was {0}.", callDuration.ToString());
            }
        }
        // The delegate must have the same signature as the method 
        // it will call asynchronously. 
        public delegate string AsyncMethodCaller(int callDuration, out int threadId);

        public void SampleTask()
        {
            // task that does not return a value
            Task t1 = new Task
            (

                () =>
                {
                    Thread.Sleep(1000);
                    PrintWithTime("Task Completed");
                }
            );
            PrintWithTime("Before Start");
            // start the task
            t1.Start();
            PrintWithTime("After Start");
            // wait for the task to finish
            t1.Wait();

            PrintWithTime("End of Main");
        }

        public void BeginInvokeSample()
        {
            Func<string, int> method = Work;
            method.BeginInvoke("test", Done, method);
            //Go();

        }

        static int Work(string s)
        {
            Thread.Sleep(1000);
            return s.Length;
        }
        static void Done(IAsyncResult cookie)
        {
            var target = (Func<string, int>)cookie.AsyncState;
            int result = target.EndInvoke(cookie);
            Console.WriteLine("String length is: " + result);
        }

        public void ThreadNaming()
        {
            Thread.CurrentThread.Name = "main";
            Thread worker = new Thread(() => Go(10));
            worker.Name = "worker";
            worker.Start();
            Go(2);
        }
        private void Go(int runTime = 5)
        {
            for (int i = 0; i < runTime; i++)
            {
                Console.WriteLine("Hello from " + Thread.CurrentThread.Name);
                Thread.Sleep(1000);
            }

        }

        //Passing Data to a Thread
        public string PassingDataToThread()
        {
            Thread t = new Thread(() => Print("Hello from t!"));
            for (int i = 0; i < 5; i++) Console.Write("x {0}", i);
            t.Start();
            t.Join();
            return "Complete" + DateTime.Now.ToString("HH:mm:ss");

        }

        private void Print(string message)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.Write("{0} #{1}", message, i);
                Thread.Sleep(1000);
            }
        }


        public string ThreadTestSample()
        {
            Thread t = new Thread(WriteY);          // Kick off a new thread
            t.Start();                            // running WriteY()

            // Simultaneously, do something on the main thread.
            for (int i = 0; i < 5; i++) Console.Write("x {0}", i);
            Console.WriteLine();

            for (int i = 0; i < 5; i++) Console.Write("X {0}", i);
            //t.Join();

            return "Test Sample Complete";
        }

        private void WriteY()
        {

            for (int i = 0; i < 100; i++)
            {
                Console.Write("y {0}", i);

                Thread.Sleep(100);
            }
        }
    }
}
