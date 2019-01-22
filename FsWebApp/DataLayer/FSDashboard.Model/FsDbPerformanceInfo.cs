using System;
using System.Diagnostics;
using System.Reflection;
using Foreshow.Helper;
using log4net;

namespace FsDashboard.Model
{
    [Serializable]
    public class FsDbPerformanceInfo
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsDbPerformanceInfo()
        {
            //https://stackoverflow.com/questions/4679962/what-is-the-correct-performance-counter-to-get-cpu-and-memory-usage-of-a-process
            //https://stackoverflow.com/questions/2181828/why-the-cpu-performance-counter-kept-reporting-0-cpu-usage

            try
            {
                PerfProcessName = Process.GetCurrentProcess().ProcessName;
                var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                var processCounter = new PerformanceCounter("Process", "% Processor Time", PerfProcessName);
                cpuCounter.NextValue();
                processCounter.NextValue();

                PerfMemAvailableMBytes = (new PerformanceCounter("Memory", "Available MBytes")).NextValue();
                PerfProcessWorkingSetBytes =
                    (new PerformanceCounter("Process", "Working Set", PerfProcessName)).NextValue();
                PerfProcessPrivateBytes =
                    (new PerformanceCounter("Process", "Private Bytes", PerfProcessName)).NextValue();
                PerfProcessVirtualBytes =
                    (new PerformanceCounter("Process", "Virtual Bytes", PerfProcessName)).NextValue();

                PerfProcessBytesinAllHeaps =
                    (new PerformanceCounter(".NET CLR Memory", "# Bytes in all Heaps", PerfProcessName)).NextValue();
                PerfProcessUnmanagedMemoryBytes = PerfProcessPrivateBytes - PerfProcessBytesinAllHeaps;
                //https://stackoverflow.com/questions/19341032/memory-allocation-is-very-high-when-using-specific-dll-library-maybe-not-sure
                PerfNumOfLogicalThreads =
                    (new PerformanceCounter(".NET CLR LocksAndThreads", "# of current logical threads", PerfProcessName))
                        .NextValue();
                //https://blogs.msdn.microsoft.com/bclteam/2006/06/02/how-to-read-performance-counters-ryan-byington/
                //System.Threading.Thread.Sleep(1000); // 1 second wait

                PerfProcessorTimeTotal = cpuCounter.NextValue();
                //https://stackoverflow.com/questions/278071/how-to-get-the-cpu-usage-in-c
                //https://stackoverflow.com/questions/13015794/how-to-get-number-of-cpus-logical-cores-threads-in-c
                PerfProcessTime = processCounter.NextValue()/PerfProcessorCount;
            }
            catch (Exception exp)
            {
                Logger.Error("FsDbPerformanceInfo: Error", exp);
            }
        }

        /**
         * https://stackoverflow.com/questions/19341032/memory-allocation-is-very-high-when-using-specific-dll-library-maybe-not-sure
         * https://mitch-wheat.blogspot.tw/2010/11/determine-if-your-net-application-has.html
         * .NET CLR LocksAndThreads / # of current logical threads
         * If Private bytes is increasing but # bytes in all heaps is not, then unmanaged memory is leaking. If both are increasing, then managed memory is leaking.
         * If the # of current logical threads is increasing beyond what you expect, then thread stacks are leaking.
         * If Private Bytes is periodically jumping in 1MB increments with a corresponding increase in # of current logical Threads, a thread stack leak is the likely cause.
         * https://www.codeproject.com/Articles/42721/Best-Practices-No-Detecting-NET-application-memo
         * Using private bytes performance counters to detect memory leak
         * The second counter which we need to add is the 『bytes in all heaps'. So select 『.NET CLR memory' in the performance object, from the counter list, select 『Bytes in all heaps' and the select the application which has the memory leak.
         * Unmanaged memory + Bytes in all heaps = private bytes
         * https://stackoverflow.com/questions/1984186/what-is-private-bytes-virtual-bytes-working-set
         * Private Bytes refer to the amount of memory that the process executable has asked for - not necessarily the amount it is actually using. They are "private" because they (usually) exclude memory-mapped files (i.e. shared DLLs). But - here's the catch - they don't necessarily exclude memory allocated by those files. There is no way to tell whether a change in private bytes was due to the executable itself, or due to a linked library. Private bytes are also not exclusively physical memory; they can be paged to disk or in the standby page list (i.e. no longer in use, but not paged yet either).
         * Private Bytes are what your app has actually allocated, but include pagefile usage;
         * Working Set refers to the total physical memory (RAM) used by the process. However, unlike private bytes, this also includes memory-mapped files and various other resources, so it's an even less accurate measurement than the private bytes. This is the same value that gets reported in Task Manager's "Mem Usage" and has been the source of endless amounts of confusion in recent years. Memory in the Working Set is "physical" in the sense that it can be addressed without a page fault; however, the standby page list is also still physically in memory but not reported in the Working Set, and this is why you might see the "Mem Usage" suddenly drop when you minimize an application.
         * Working Set is the non-paged Private Bytes plus memory-mapped files;
         * Virtual Bytes are the total virtual address space occupied by the entire process. This is like the working set, in the sense that it includes memory-mapped files (shared DLLs), but it also includes data in the standby list and data that has already been paged out and is sitting in a pagefile on disk somewhere. The total virtual bytes used by every process on a system under heavy load will add up to significantly more memory than the machine actually has.
         * Virtual Bytes are the Working Set plus paged Private Bytes and standby list.
         * 
         */
        public int PerfProcessorCount => Environment.ProcessorCount;
        public double PerfProcessorTimeTotal { get; set; }
        public double PerfMemAvailableMBytes { get; set; }

        public string PerfMemAvailableMBytesDisplay
            => (PerfMemAvailableMBytes*1024*1024).ToDisplayNumber("B", format: "0.00");

        public string PerfProcessName { get; set; }
        public double PerfProcessWorkingSetBytes { get; set; }

        public string PerfProcessWorkingSetBytesDisplay
            => PerfProcessWorkingSetBytes.ToDisplayNumber("B", format: "0.00");

        public double PerfProcessPrivateBytes { get; set; }
        public string PerfProcessPrivateBytesDisplay => PerfProcessPrivateBytes.ToDisplayNumber("B", format: "0.00");
        public double PerfProcessVirtualBytes { get; set; }
        public string PerfProcessVirtualBytesDisplay => PerfProcessVirtualBytes.ToDisplayNumber("B", format: "0.00");
        public double PerfProcessTime { get; set; }
        public double PerfProcessBytesinAllHeaps { get; set; }

        public string PerfProcessBytesinAllHeapsDisplay
            => PerfProcessBytesinAllHeaps.ToDisplayNumber("B", format: "0.00");

        public double PerfProcessUnmanagedMemoryBytes { get; set; }

        public string PerfProcessUnmanagedMemoryBytesDisplay
            => PerfProcessUnmanagedMemoryBytes.ToDisplayNumber("B", format: "0.00");

        public double PerfNumOfLogicalThreads { get; set; }

        public override string ToString()
        {
            return $"\nTotal ProcessorTime: {PerfProcessorTimeTotal.ToDisplayNumber("%", format: "0.00")}\n" +
                   $"MEM Avail MBytes: {PerfMemAvailableMBytesDisplay}({PerfMemAvailableMBytes} MB)\n" +
                   $"Process Name : {PerfProcessName}\n" +
                   $"Processor Time: {PerfProcessTime.ToDisplayNumber("%", format: "0.00")} \n" +
                   $"WorkingSet: {PerfProcessWorkingSetBytesDisplay} ({PerfProcessWorkingSetBytes})\n" +
                   $"PrivateBytes: {PerfProcessPrivateBytesDisplay}({PerfProcessBytesinAllHeapsDisplay} Heaps+ {PerfProcessUnmanagedMemoryBytesDisplay} Unmanaged)[# of Logical Threads: {PerfNumOfLogicalThreads}]({PerfProcessPrivateBytes})\n" +
                   $"VirtualBytes: {PerfProcessVirtualBytesDisplay} ({PerfProcessVirtualBytes})";
        }
    }
}