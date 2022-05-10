using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FSPSHelper.Helper;
using FSWebMonitor;

namespace FsWebMonitor.Console
{
    internal class Program
    {
        private static StreamWriter _resultFile;
        private static string _path;

        private static void Main(string[] args)
        {
            var fsWepHelper = new FsWebHelper(new
            {
                javascript = false,
                plugin = false
            });
            var outFolder = $"{Environment.CurrentDirectory}\\Output";
            if (!Directory.Exists(outFolder)) Directory.CreateDirectory(outFolder);
            var resultFolder = $"{Environment.CurrentDirectory}\\Result";
            if (!Directory.Exists(resultFolder)) Directory.CreateDirectory(resultFolder);
            _path = $"{outFolder}\\NTAResult_{DateTime.Now.ToString("yy_MM_dd_HHmm")}.txt";

            if (!File.Exists(_path))
                using (_resultFile = File.CreateText(_path))
                {
                    _resultFile.Write("");
                }

            //dynamic ntaRaw = fsWepHelper.GetNTARaw("www.google.com");

            //foreach (KeyValuePair<string, object> property in ntaRaw)
            //{

            //    System.Console.WriteLine($"{property.Key}= {property.Value.ToString()}");
            //}
            //https://www.foreshow.com.tw,
            var testUrls = new List<string>();
            if (args.Length > 0)
            {
                System.Console.WriteLine("Get Url from args.");
                testUrls = args.ToList();
            }
            else
            {
                var testUrl =
                    "https://www.google.com https://www.epa.gov.tw/ https://www.dep.gov.taipei/ https://www.hccepb.gov.tw/ https://www.hcepb.gov.tw/ http://www.foreshow.com.tw/fs https://www.foreshow.com.tw";
                //testUrl ="https://www.foreshow.com.tw";
                testUrl = "http://10.2.5.10:8080/jscriptpopup.htm http://10.2.5.10:8080";
                //testUrl = "https://www.epa.gov.tw/ https://ienv.epa.gov.tw/";

                testUrl = "http://10.2.5.10:81 http://10.2.5.10:8080 http://a0-igss-t.epa.gov.tw/igss2/ https://www.epa.gov.tw/";
                testUrl = "http://10.2.5.10:81 http://10.2.5.10:8080";
                testUrls = testUrl.Split(' ').ToList();
            }

            if (!testUrls.Any())
            {
                System.Console.WriteLine("No Urls found.");
                return;
            }
            var getApdex = false;

            foreach (var testUrl in testUrls)
            {
                var resultFile = Path.Combine(resultFolder, $"{testUrl.GetFileNameSafe()}.json");
                var setting = new
                {
                    username = "webmonitor",
                    password = "@user12345678",
                    Title = "test",
                    rootFolder= outFolder,
                    addDatetime = false,
                    CaptureName = testUrl,
                    folder = $"{outFolder}\\Capture",
                    CacheFolder = $"{outFolder}\\Cache"
                };

                var optStatus =fsWepHelper.SaveNTACache(testUrl, setting);

                System.Console.WriteLine(optStatus.TraceLog);

                //var nta = fsWepHelper.GetNTA(testUrl,setting);
                if (!getApdex)
                {
                    continue;
                }
                var apdex = fsWepHelper.GetApdex(testUrl,setting);

                Output("".PadLeft(105, '-'));
                //System.Console.WriteLine($"..url: 12345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345 ..");
                Output($"..url: {testUrl.PadRight(95)} ..");
                Output($"..Apdex: {apdex.Apdex.ToString().PadRight(95)} ..");
                Output($"..Max: {apdex.Max.ToString().PadRight(95)} ..");
                Output($"..Avg: {apdex.Average.ToString().PadRight(95)} ..");
                Output($"..Min: {apdex.Min.ToString().PadRight(95)} ..");

                //System.Console.WriteLine($"...........................................pageLoad: 000000 ms...........................................");
                //System.Console.WriteLine($"................       0000        .....................................       0000      ................");
                //System.Console.WriteLine($"......Redirect....AppCache ....   DNS  ....   TCP  ....Request ....Response....Processing..  Load  ......");
                //System.Console.WriteLine($"......  0000  ....   0000  ....  0000  ....  0000  ....  0000  ....  0000  ....   0000   ..  0000  ......");
                //System.Console.WriteLine($"................................ Critical Rendering Path CRP[Processing] ................................");
                //System.Console.WriteLine($"......... domInteractive ..................... domContentLoad ..................... domComplete .........");
                //System.Console.WriteLine($"......... 12345678901234 ..................... 12345678901234 ..................... 12345678901 .........");


                apdex.WriteJsonFile(resultFile);

                foreach (var ntaTime in apdex.NavigationTimeAnalyses)
                {

                    Output(
                        $"...........................................pageLoad: {ntaTime.PageLoadTime.ToString().PadLeft(6)} ms...........................................");
                    Output(
                        "................Resource Timing: ms.....................................Render Timing: ms................");
                    var resourcePercent = Convert.ToInt32(102 * ntaTime.ResourceTime / ntaTime.PageLoadTime);
                    var renderPercent = Convert.ToInt32(102 * ntaTime.RenderTime / ntaTime.PageLoadTime);
                    var split = " > ";
                    if (resourcePercent < renderPercent) split = " < ";
                    if (resourcePercent == renderPercent) split = " = ";
                    Output(ntaTime.ResourceTime.ToString().PadRight(resourcePercent, '.') + split +
                           ntaTime.RenderTime.ToString().PadRight(renderPercent, '.'));
                    //Output(
                    //$"................       {ntaTime.ResourceTime.ToString().PadLeft(4)}        .....................................       {ntaTime.RenderTime.ToString().PadLeft(4)}      ................");
                    Output(
                        "......Redirect....AppCache ....   DNS  ....   TCP  ....Request ....Response....Processing..  Load  ......");
                    Output(
                        $"......  {ntaTime.RedirectTime.ToString().PadLeft(4)}  ....   {ntaTime.AppCacheTime.ToString().PadLeft(4)}  ....  {ntaTime.DnsTime.ToString().PadLeft(4)}  ....  {ntaTime.TcpTime.ToString().PadLeft(4)}  ....  {ntaTime.RequestTime.ToString().PadLeft(4)}  ....  {ntaTime.ResponseTime.ToString().PadLeft(4)}  ....   {ntaTime.ProcessTime.ToString().PadLeft(4)}   ..  {ntaTime.LoadTime.ToString().PadLeft(4)}  ......");
                    //Output(
                    //    "................................ Critical Rendering Path CRP[Processing] ................................");
                    //Output(
                    //    "......... domInteractive ..................... domContentLoad ..................... domComplete .........");
                    //Output(
                    //    $"......... {ntaTime.CRPInteractive.ToString().PadLeft(14)} ..................... {ntaTime.CRPDCL.ToString().PadLeft(14)} ..................... {ntaTime.CRPComplete.ToString().PadLeft(11)} .........");

                    //System.Console.WriteLine($"Redirect: {ntaTime.RedirectTime} ms");
                    //System.Console.WriteLine($"AppCache:.... {ntaTime.AppCacheTime} ms");
                    //System.Console.WriteLine($"DNS:............. {ntaTime.DnsTime} ms");
                    //System.Console.WriteLine($"TCP:................. {ntaTime.TcpTime} ms");
                    //System.Console.WriteLine($"Request:................. {ntaTime.RequestTime}");
                    //System.Console.WriteLine($"Response:................... {ntaTime.ResponseTime} ms");
                    //System.Console.WriteLine($"Processing:..................... {ntaTime.ProcessTime} ms");
                    //System.Console.WriteLine($"Load:...............................{ntaTime.LoadTime} ms");
                    //System.Console.WriteLine(ntaTime.ToString());
                    fsWepHelper.SaveScreenshot(testUrl, $"{Environment.CurrentDirectory}\\screenshots");
                }

                Output("".PadLeft(105, '-'));
                //var ntaTime = fsWepHelper.GetNTA(testUrl);

            }

            System.Console.WriteLine($"Save Result in : {_path}");
            System.Console.Write("Press Enter to exit");
            System.Console.Read();
        }

        private static void Output(string msg)
        {
            System.Console.WriteLine(msg);
            using (_resultFile = File.AppendText(_path))
            {
                _resultFile.WriteLine(msg);
            }
        }
    }
}