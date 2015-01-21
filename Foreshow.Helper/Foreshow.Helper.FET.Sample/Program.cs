using System;
using System.Collections.Generic;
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

            LogStatusRepository logStatusRepo = new LogStatusRepository();
            logStatusRepo.Configuration.LogFolder = "LogStatus";

            var _filter = new LogStatusFilter
            {
                LogType = "",
                Status = ""
            };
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


            


            ITrafficRepository trafficRepo = new TrafficRepository();

            trafficRepo.Configuration.LogFolder = "Traffic";

            trafficRepo.UpdateTrafficData();
            
            
            trafficRepo = new TrafficRepository();

            var trafficGroup =  trafficRepo.GetTrafficGroup();
           

            foreach (var trafficGroupView in trafficGroup)
            {
                Console.WriteLine("Group : {0} \n Interface NetworkNode: {1}",trafficGroupView.GroupId, trafficGroupView.NetworkNodeList.Count);
            }
            Console.ReadLine();
        }
    }
}
