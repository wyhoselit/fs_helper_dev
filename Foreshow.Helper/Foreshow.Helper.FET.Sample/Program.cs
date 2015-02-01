using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Sample
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //LogStatusDemo();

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
            ITrafficRepository trafficRepo = new TrafficRepository();

            //If Log Folder is not in Traffic. config it.
            trafficRepo.Configuration.LogFolder = "Traffic";


            //trafficRepo = new TrafficRepository();

            List<TrafficGroupIDListView> trafficGroupList = trafficRepo.GetTrafficGroupIDList();


            foreach (TrafficGroupIDListView view in trafficGroupList.OrderByDescending(o => o.Count).Take(10))
            {
                Console.WriteLine("GroupID : {0} \n Interface NetworkNode: {1}", view.GroupID, view.Count);
            }

            /*

            var trafficGroup = trafficRepo.GetTrafficGroup();


            foreach (var trafficGroupView in trafficGroup)
            {
                Console.WriteLine("Group : {0} \n Interface NetworkNode: {1}", trafficGroupView.GroupId, trafficGroupView.NetworkNodeList.Count);
            }
             * */
            Console.ReadLine();
        }
    }
}