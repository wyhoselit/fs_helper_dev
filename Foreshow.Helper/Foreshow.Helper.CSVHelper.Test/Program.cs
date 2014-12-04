using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;

namespace Foreshow.Helper.CSVHelper.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //http://msdn.microsoft.com/en-us/library/ms171890.aspx

            //http://msdn.microsoft.com/en-us/library/dd383571.aspx

            //http://stackoverflow.com/questions/163162/can-you-call-directory-getfiles-with-multiple-filters

            //string supportedExtensions = "*.jpg,*.gif,*.png,*.bmp,*.jpe,*.jpeg,*.wmf,*.emf,*.xbm,*.ico,*.eps,*.tif,*.tiff,*.g01,*.g02,*.g03,*.g04,*.g05,*.g06,*.g07,*.g08";
            //foreach (string imageFile in Directory.GetFiles(_tempDirectory, "*.*", SearchOption.AllDirectories).Where(s => supportedExtensions.Contains(Path.GetExtension(s).ToLower())))
            //{
            //    //do work here
            //}
            
            var files = Directory.EnumerateFiles("Log", "*.*", SearchOption.AllDirectories)
            .Where(s => s.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) 
                                || s.EndsWith(".log", StringComparison.OrdinalIgnoreCase));
            
            foreach (var file in files)
            {
                Console.WriteLine("Log File: {0}", file);
                ReadMapRecords(file);
                //CsvParseTest(file);
                //ReadAllRecords(file);
            }
            Console.ReadLine();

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
            Console.WriteLine("Total Record: {0}", networkData.Count);
            var idList = networkData.GroupBy(g => g.Id).ToList();
            Console.WriteLine("Total id: {0}", idList.Count);
            foreach (var id in idList)
            {
                //Console.WriteLine("{0}: {1}", id.Key, id.Count());
            }
            stopWatch.Stop();
            Console.WriteLine("ReadAllRecords Time: {0}", stopWatch.Elapsed);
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

        public sealed class NetworkDataMap : CsvClassMap<NetworkDataFormat>
        {
            public NetworkDataMap()
            {
                Map(m => m.Group).Index(0);
                Map(m => m.Id).Index(1);
                Map(m => m.Time).Index(2);
                Map(m => m.InterfaceInboundPPS).Index(3);

            }

        }

          public class NetworkDataFormat
    {
        //group,id,time,
        //"raw(AP~Generic~Interface~Inbound Broadcast (pps))","raw(AP~Generic~Interface~Outbound Broadcast (pps))",
        //"raw(AP~Generic~Universal~Errors~Inbound Errors (PDUs))","raw(AP~Generic~Universal~Errors~Outbound Errors (PDUs))",
        //"raw(AP~Generic~Universal~Throughput~Inbound Throughput (bps))",
        //"raw(AP~Generic~Universal~Throughput~Outbound Throughput (bps))",
        //resource[AP_ifSpeed],resource[AP_ifStatus],resource[AP_ifType],
        //resource[sysName],resource[AP.ifName],resourceName,resourceLabel

        public string Group { get; set; }

        public string Id { get; set; }

        public DateTime Time { get; set; }

        public string InterfaceInboundPPS { get; set; }

        public string InterfaceOutboundPPS { get; set; }

        public string UniversalInboundErrorPDU { get; set; }

        public string UniversalOutboundErrorPDU { get; set; }

        public string UniversalThroughputInboundBPS { get; set; }

        public string UniversalThroughputOutboundBPS { get; set; }

        public string ResourceAPIfSpeed { get; set; }

        public string ResourceAPIfStatus { get; set; }

        public string ResourceAPIfType { get; set; }

        public string ResourceSysName { get; set; }

        public string ResourceAPIfName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceLabel { get; set; }

        public override string ToString()
        {
            return this.ToJson();
        }
    }



    }
}
