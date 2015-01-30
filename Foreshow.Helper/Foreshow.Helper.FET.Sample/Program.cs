using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Sample
{
    class Program
    {
        static void Main(string[] args)
        {
            //LogStatusDemo();
           
            TrafficDemo();
        }

        private static void LogStatusDemo()
        {
            LogStatusRepository logStatusRepo = new LogStatusRepository();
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
            var logTypeStatusNodes = logStatusRepo.GetTypeStatusGroup(_filter);

            foreach (var node in logTypeStatusNodes)
            {
                
                Console.WriteLine("Log Type : {0}  Status: {1} ({2})", node.LogType, node.Status, node.Count);
            }


            Console.ReadLine();

            var logTypeNodes = logStatusRepo.GetTypeGroup();

            foreach (var node in logTypeNodes)
            {
                Console.WriteLine("Log Type : {0} ({1})", node.LogType, node.Count);
            }

            Console.ReadLine();

            var logStatusNodes = logStatusRepo.GetAllList();

            foreach (var node in logStatusNodes)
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

            var trafficGroupList = trafficRepo.GetTrafficGroupIDList();


            foreach (var view in trafficGroupList.OrderByDescending(o => o.Count).Take(10))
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
