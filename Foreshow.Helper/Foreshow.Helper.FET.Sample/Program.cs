using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.FET.Sample
{
    class Program
    {
        static void Main(string[] args)
        {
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
