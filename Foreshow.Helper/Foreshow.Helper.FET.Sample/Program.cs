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


        }
    }
}
