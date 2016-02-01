using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.WebAppTests
{
    using System.IO;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    [TestClass]
    public class FunctionTests
    {
        [TestMethod]
        public async Task AssemblyTests()
        {



            Console.WriteLine("Get Version: " + System.Reflection.Assembly.GetExecutingAssembly().GetVersion());
            Console.WriteLine("Helper Path: " + System.Reflection.Assembly.GetExecutingAssembly().GetFullPath());
            Console.WriteLine("Helper FileName: " + System.Reflection.Assembly.GetExecutingAssembly().GetFileName());
            Console.WriteLine("Helper Folder: " + System.Reflection.Assembly.GetExecutingAssembly().GetFolder());

            Console.WriteLine("Codebase: " +System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
            Console.WriteLine("Codebase Path: " + new Uri(System.Reflection.Assembly.GetExecutingAssembly().CodeBase).LocalPath);
            Console.WriteLine("Location: " + System.Reflection.Assembly.GetExecutingAssembly().Location);
            Console.WriteLine("AppDomain.CurrentDomain.BaseDirectory: " + AppDomain.CurrentDomain.BaseDirectory);
        }

        [TestMethod]
        public async Task TestString()
        {

        }


    }

            
}
