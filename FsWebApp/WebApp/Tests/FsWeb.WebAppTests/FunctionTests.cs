using System;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nancy;
using Nancy.Helpers;

namespace FsWeb.WebAppTests
{
    using System.IO;
    using System.Security.Cryptography.X509Certificates;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Repository.Helpers.FsDashboard;
    

    [TestClass]
    public class FunctionTests
    {

        [TestMethod]
        public void TestConvertAlertState()
        {
            var fsperf = new FsPerformanceView();
            //fsperf.AlertState = (double)AlertState.Critical;

            var alertState = (AlertState?)fsperf.AlertState;

            Console.WriteLine($"{alertState}");
        }


        [TestMethod]
        public async Task TestNumberFormat()
        {
            var format = "0.0";
            double value = 100.3733333333334;
            Console.WriteLine("value Format {0} : {1} = {2} ({3})",
                format,
                value,
                value.ToString(format).ParseOrDefault(value),
                value.ToDisplayNumber("", 1000,format:format));
        }

        [TestMethod]
        public async Task TestEncode()
        {
            var val = "%E8%B3%87%E6%96%99%E5%BA%AB%E5%A4%A7%E5%B0%8F%E9%9B%86";
            Console.WriteLine(HttpUtility.UrlDecode(val));
            Console.WriteLine(Uri.UnescapeDataString(val));
            Console.WriteLine(Uri.UnescapeDataString(Uri.UnescapeDataString(val)));
            string t = null;

            Console.WriteLine(t.UrlUnescape());
            Console.WriteLine("%E8%B3%87%E6%96%99%E5%BA%AB%E5%A4%A7%E5%B0%8F%E9%9B%86%E5%90%88".UrlUnescape());
        }

        [TestMethod]
        public async Task TestMatch()
        {
            var pattern = @"^(.*)\[(\d+)\]|(.*)_(\d+)";

            var matchCollection = "Test[1]".RegMatchs(pattern);
            foreach (Match match in matchCollection)
            {
                Console.WriteLine(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[3].Value);
                Console.WriteLine(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
            }
            matchCollection = "Test_1".RegMatchs(pattern);
            foreach (Match match in matchCollection)
            {
                Console.WriteLine(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[3].Value);
                Console.WriteLine(match.Groups[2].Success ? match.Groups[2].Value : match.Groups[4].Value);
            }

        }

        [TestMethod]
        public async Task ImportPfxTest()
        {
            string certPath = @"E:\Projects\FSHelper.Dev\FsWebApp\FsWebApp.p12";
            string certPass = "foreshow";

            // Create a collection object and populate it using the PFX file
            X509Certificate2Collection collection = new X509Certificate2Collection();
            collection.Import(certPath, certPass, X509KeyStorageFlags.PersistKeySet);
            foreach (X509Certificate2 cert in collection)
            {
                Console.WriteLine("Subject is: '{0}'", cert.Subject);
                Console.WriteLine("Issuer is:  '{0}'", cert.Issuer);
                Console.WriteLine("Thumbprint: " + cert.Thumbprint);
            }
        }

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
