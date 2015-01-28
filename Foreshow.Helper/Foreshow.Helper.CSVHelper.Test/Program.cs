using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using Foreshow.Helper.CSVHelper.Test.Helper;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.Windows;

namespace Foreshow.Helper.CSVHelper.Test
{
    class Program
    {
        static void Main(string[] args)
        {

            //http://stackoverflow.com/questions/163162/can-you-call-directory-getfiles-with-multiple-filters

            //string supportedExtensions = "*.jpg,*.gif,*.png,*.bmp,*.jpe,*.jpeg,*.wmf,*.emf,*.xbm,*.ico,*.eps,*.tif,*.tiff,*.g01,*.g02,*.g03,*.g04,*.g05,*.g06,*.g07,*.g08";
            //foreach (string imageFile in Directory.GetFiles(_tempDirectory, "*.*", SearchOption.AllDirectories).Where(s => supportedExtensions.Contains(Path.GetExtension(s).ToLower())))
            //{
            //    //do work here
            //}
            
            //var files = Directory.EnumerateFiles("Log", "*.*", SearchOption.AllDirectories)
            //.Where(s => s.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) 
            //                    || s.EndsWith(".log", StringComparison.OrdinalIgnoreCase));
            var endfile = new List<string>
            {
                ".csv",
                ".log"
            };
            IFileHelper filehelper = new FileHelper();
            var files = filehelper.GetAllFiles("", endfile);

            foreach (var file in files)
            {
                Console.WriteLine("Log File: {0}", file);
                TestHelper( file);
                 //ConvertData( file);
                //ReadMapRecords(file);
                //CsvParseTest(file);
                //ReadAllRecords(file);
            }
            //Console.ReadLine();

        }

        private static void TestHelper(string file)
        {
            var networkEngine = new TrafficEngine();

            var networkNodeList = networkEngine.GetTrafficNodes(file);

            foreach ( var networkGroup in networkNodeList.GroupBy(g => g.GroupLabel))
            {
                
                Console.WriteLine("Group :{0}".FormatString(networkGroup.Key));
                //foreach (var groupLabel in networkNodeList.Where(g => g.GroupId  == networkGroup.Key.ToString()))
                //{
                    
                //}
                
            }

        }

        private static void ConvertData(string fileName)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            var rawDataList = new List<NetworkDataFormat>();

            using (var stream = File.OpenRead(fileName))
            using (var reader = new CsvReader(new StreamReader(stream)))
            {

                reader.Configuration.RegisterClassMap<NetworkDataMap>();
                var records = reader.GetRecords<NetworkDataFormat>();
                rawDataList.AddRange(records);

            }

            var nodeList = rawDataList.ToNetworkNodes();
            var nodeDataList = rawDataList.ToNetworkNodeDatas();

            stopWatch.Stop();
            Console.WriteLine("ReadAllRecords Time: {0}", stopWatch.Elapsed);

            Console.WriteLine("=".Repeat(100));

        }

        private static void CsvParseTest(string fileName)
        {
            using(var stream = File.OpenRead(fileName))
            using(var reader = new StreamReader(stream))
            using (var parser = new CsvParser(reader))
            {
                var stopWatch = new Stopwatch();
                stopWatch.Start();
                while (true)
                {
                    var record = parser.Read();

                    
                    if (record == null)
                    {
                        break;
                    }
                    Console.Write(record[0] + ";");
                    Console.Write(record[1] + ";");
                    Console.Write(record[2] + ";");
                    Console.WriteLine(record[3]);

                }


                stopWatch.Stop();
                Console.WriteLine("CsvParseTest Time: {0}", stopWatch.Elapsed);
                Console.ReadLine();
            }

        }

        private static void ReadMapRecords(string fileName)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            var networkData = new List<NetworkDataFormat>();

            using (var stream = File.OpenRead(fileName))
            using (var reader = new CsvReader(new StreamReader(stream)))
            {
                
                reader.Configuration.RegisterClassMap<NetworkDataMap>();
                var records = reader.GetRecords<NetworkDataFormat>();
                networkData.AddRange(records);
                
            }
            /*
            foreach (var networkDataFormat in networkData)
            {
                Console.WriteLine(networkDataFormat);
            }
            */

            Console.WriteLine("Summary in {0}".FormatString(fileName));
            Console.WriteLine("Total Record: {0}", networkData.Count);
            var idList = networkData.GroupBy(g => g.Id).ToList();
            Console.WriteLine("Total id: {0}", idList.Count);
             var groupList = networkData.GroupBy(g => g.Group).ToList();
            Console.WriteLine("Total Group: {0}", groupList.Count);

            //foreach (var id in idList)
            //{
            //    Console.WriteLine("{0}: {1}", id.Key, id.Count());
            //}
            Console.WriteLine("=".Repeat(100));
            Console.WriteLine("Group List");
            Console.WriteLine("=".Repeat(100));
            foreach (var group in groupList.OrderByDescending(g => g.Count()))
            {
                Console.WriteLine("{0}: {1}", group.Key, group.Count());
            }

            Console.WriteLine("=".Repeat(100));
            //var testList = networkData
            //    .Where(e => e.UniversalThroughputOutboundBPS.IsEmpty() == false)
            //    .GroupBy(g => g.UniversalThroughputOutboundBPS).ToList();
            //Console.WriteLine("Total id: {0}", testList.Count);
            //foreach (var test in testList)
            //{
            //    double toDouble;
            //    bool parsed = double.TryParse(test.Key, out toDouble);
            //    if (!parsed)
            //    {
            //        Console.WriteLine("Cant parse: {0}", test.Key);
            //        Console.ReadLine();
            //    }
            //    Console.WriteLine("Double {0}({1}): {2}",toDouble.ToDisplayBandwidth("b/s"), toDouble, test.Count());
            //}
            //http://stackoverflow.com/questions/20375437/convert-string-to-int-for-sum-in-linq
            var topOutBounds = networkData
                .Where(e => e.UniversalThroughputOutboundBPS.IsEmpty() == false)
                            .GroupBy(n => n.Id)
                            .Select(g=> new 
                             { 
                               Id = g.Key,
                               Group = g.First().Group,
                             Total = g.Sum(x => double.Parse( x.UniversalThroughputOutboundBPS)) 
                             })
                            .OrderByDescending(x=> x.Total)
                            .Take(20);

            Console.WriteLine("Top 20 ID list");
            Console.WriteLine("=".Repeat(100));
            foreach (var topOutBound in topOutBounds)
            {
                Console.WriteLine("{0} ({1}) {2}".FormatString(
                                                                                                               topOutBound.Id
                                                                                                               , topOutBound.Group
                                                                                                               , topOutBound.Total.ToDisplayBandwidth("b/s")
                                                                                                               ));
            }

            Console.WriteLine("=".Repeat(100));
            var topGroupOutBounds = networkData
     .Where(e => e.UniversalThroughputOutboundBPS.IsEmpty() == false)
                 .GroupBy(n => n.Group)
                 .Select(g => new
                 {
                     Group = g.Key,
                     Total = g.Sum(x => double.Parse(x.UniversalThroughputOutboundBPS))
                 })
                 .OrderByDescending(x => x.Total)
                 .Take(20);

            Console.WriteLine("Top 20 Group List");
            Console.WriteLine("=".Repeat(100));
            foreach (var topGroupOutBound in topGroupOutBounds)
            {
                Console.WriteLine("{0}  {1}".FormatString(
                                                                                                               topGroupOutBound.Group
                                                                                                               , topGroupOutBound.Total.ToDisplayBandwidth("b/s")
                                                                                                               ));
            }
            Console.WriteLine("Down Status List");
            Console.WriteLine("=".Repeat(100));
            var downStateList = networkData
                                    .Where(s => s.ResourceAPIfStatus.Contains("down"))
                                    .GroupBy(g => g.Id)
                                    .Select(d => new
                                    {
                                        Id  = d.Key,
                                        Group = d.First().Group,
                                        Count = d.Count()
                                    }
                                        
                                        )
                .ToList();
            Console.WriteLine("Total Down State: {0}".FormatString(downStateList.Count));
            foreach (var downList in downStateList)
            {
                Console.WriteLine("{0} : {1} ({2})".FormatString(
                        downList.Group
                        , downList.Id
                        , downList.Count
                    ));
            }

            stopWatch.Stop();
            Console.WriteLine("ReadAllRecords Time: {0}", stopWatch.Elapsed);

            Console.WriteLine("=".Repeat(100));

            Console.WriteLine("=".Repeat(100));
            //Console.ReadLine();

        }

        private static void ReadAllRecords(string fileName)
        {
            using (var stream = File.OpenRead(fileName))
            using (var reader = new CsvReader(new StreamReader(stream)) )
            {
                reader.Configuration.HasHeaderRecord = true;
                
                var stopWatch = new Stopwatch();
                stopWatch.Start();
                while (reader.Read())
                {
                    Console.Write(reader.GetField(0) + ";");
                    Console.Write(reader.GetField(1) + ";");
                    Console.Write(reader.GetField(2) + ";");
                    Console.WriteLine(reader.GetField(3));
                }

                stopWatch.Stop();
                Console.WriteLine("ReadAllRecords Time: {0}", stopWatch.Elapsed);
                Console.ReadLine();

            }

        }
        public class CustomTypeConverter : ITypeConverter
        {
            public bool CanConvertFrom(Type type)
            {
                throw new NotImplementedException();
            }

            public bool CanConvertTo(Type type)
            {
                throw new NotImplementedException();
            }

            public object ConvertFromString(TypeConverterOptions options, string text)
            {
                try
                {
                    if (text.IsEmpty())
                    {
                        return 0.0;
                    }

                    return Convert.ToDouble(text);
                }
                catch (Exception)
                {
                    return 0.0;
                }
            }

            public string ConvertToString(TypeConverterOptions options, object value)
            {
                return "{0}".FormatString(value.ToString());
            }
        }

        
        public sealed class NetworkDataMap : CsvClassMap<NetworkDataFormat>
        {
            //http://joshclose.github.io/CsvHelper/#reading-reading-records-manually
            public NetworkDataMap()
            {
                Map(m => m.Group).Index(0);
                Map(m => m.Id).Index(1);
                Map(m => m.Time).Index(2);
                Map(m => m.InterfaceInboundPPS).Index(3);
                Map(m => m.InterfaceOutboundPPS).Index(4);
                Map(m => m.UniversalInboundErrorPDU).Index(5);
                Map(m => m.UniversalOutboundErrorPDU).Index(6);
                Map(m => m.UniversalThroughputInboundBPS).Index(7);
                Map(m => m.UniversalThroughputOutboundBPS).Index(8);
                Map(m => m.ResourceAPIfSpeed).Index(9);
                Map(m => m.ResourceAPIfStatus).Index(10);
                Map(m => m.ResourceAPIfType).Index(11);
                Map(m => m.ResourceSysName).Index(12);
                Map(m => m.ResourceAPIfName).Index(13);
                Map(m => m.ResourceName).Index(14);
                Map(m => m.ResourceLabel).Index(15);
            }

        }




    }
}
