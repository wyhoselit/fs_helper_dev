using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using Foreshow.Helper.FET.Helpers.Traffic;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.FET.Model.LogStatus;
using Foreshow.Helper.FET.Model.Traffic;

namespace Foreshow.Helper.FET.Sample
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //LogStatusDemo();
            //var filter = new TrafficFilter
            //{
            //    GroupIds = new List<string> { "FKHPE" }
            //};
           

            TrafficDemo();
        }

        private static void LogStatusDemo()
        {
            var logStatusRepo = new LogStatusRepository();
            logStatusRepo.Configuration.LogFolder = "LogStatus";

            //List<string> test = 
            var _filter = new LogStatusFilter
            {
                LogType = "T",
                Status = "2",
                Description2 = "",
                HostName = "sdf"
            };
            //_filter.HostNames.Add("sdfasd","");
            List<TypeStatusView> logTypeStatusNodes = logStatusRepo.GetTypeStatusGroup(_filter);

            foreach (TypeStatusView node in logTypeStatusNodes)
            {
                Console.WriteLine("Log Type : {0}  Status: {1} ({2})", node.LogType, node.Status, node.Count);
            }


            Console.ReadLine();

            List<TypeView> logTypeNodes = logStatusRepo.GetTypeGroup();

            foreach (TypeView node in logTypeNodes)
            {
                Console.WriteLine("Log Type : {0} ({1})", node.LogType, node.Count);
            }

            Console.ReadLine();

            List<LogStatusNode> logStatusNodes = logStatusRepo.GetAllList();

            foreach (LogStatusNode node in logStatusNodes)
            {
                Console.WriteLine("Log Type : {0}  ID {1}", node.LogType, node.ID);
            }
        }

        private static void TrafficDemo()
        {
            LogFileConfiguration config = new LogFileConfiguration
            {
                LogFolder = "Traffic"
            };
            ITrafficRepository trafficRepo = new TrafficRepository(config);

            //If Log Folder is not in Traffic. config it.
            //trafficRepo.Configuration.LogFolder = "Traffic";

            TrafficNodes allNodes = trafficRepo.GetTrafficNodes();
            foreach (var trafficNode in allNodes.Filter(new TrafficFilter
                                                            {
                                                                NetworkNodeId = "A-NH3F-S-3750G-175.129_If"
                                                            })
            )
            {
                PrintTrafficNode(trafficNode);
            }
            
            Console.Write("Sample for Get Filtered Node Value. Press Enter");
            Console.ReadLine();

            TrafficNodes emptyNodes = allNodes.GetEmptyValue();
            if(emptyNodes.Count > 0 )
            Console.WriteLine("Number of Empty value are {0} on Total{1} {2}%.",
                            emptyNodes.Count,
                            allNodes.Count,
                            100* emptyNodes.Count/ allNodes.Count
                        );

            foreach (var trafficNode in emptyNodes.Take(20))
            {
                PrintTrafficNode(trafficNode);
            }

            Console.Write("Sample for Empty Value. Press Enter");
            Console.ReadLine();

            var filter = new TrafficFilter
            {
                GroupId =  "FKHPE",
                GroupIds = new List<string> { "NH220-" }
            };

            List<TrafficGroupIDListView> trafficFilterList = trafficRepo.GetTrafficGroupIdList(filter);

            foreach (TrafficGroupIDListView view in trafficFilterList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}", view.GroupID, view.Count);
            }

            Console.WriteLine("This is All Nodes with Filter list. Press Enter to Cont.");
            Console.ReadLine();

            var groupSummaryList = trafficRepo.GetTrafficGroupSummary(filter);
            Console.WriteLine("Group Traffic Summary : ");
            
            Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}",
                            "InterfaceInboundPPS",
                            "InterfaceOutboundPPS",
                            "UniversalInboundErrorPDU",
                            "UniversalOutboundErrorPDU",
                            "UniversalThroughputInboundBPS",
                            "UniversalThroughputOutboundBPS",
                            "Last Time"
                        );
            foreach (var trafficGroupView in groupSummaryList)
            {
                Console.WriteLine("GroupID: {0}",trafficGroupView.GroupId);
                Console.WriteLine("====================================");
                
                Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}",
                            trafficGroupView.InterfaceInboundPPS,
                            trafficGroupView.InterfaceOutboundPPS,
                            trafficGroupView.UniversalInboundErrorPDU,
                            trafficGroupView.UniversalOutboundErrorPDU,
                            trafficGroupView.UniversalThroughputInboundBPS,
                            trafficGroupView.UniversalThroughputOutboundBPS,
                            trafficGroupView.Time.ToString("yyyy-MM-dd HH:mm:ss")
                        );
                Console.WriteLine("====================================");
            }

            Console.WriteLine("This is All Nodes Summary with Filter list. Press Enter to Cont.");
            
            Console.ReadLine();

            Console.WriteLine("All GroupID List");
            List<TrafficGroupIDListView> trafficGroupList = trafficRepo.GetTrafficGroupIdList();


            foreach (TrafficGroupIDListView view in trafficGroupList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}", view.GroupID, view.Count);
            }

            Console.WriteLine("This is All Group list without. Press Enter to Cont.");
            Console.ReadLine();
        }

        private static void PrintTrafficNode(TrafficNode trafficNode)
        {
            if (trafficNode != null)
            {
                Console.WriteLine(trafficNode.Information);
            }
            
        }
    }
}