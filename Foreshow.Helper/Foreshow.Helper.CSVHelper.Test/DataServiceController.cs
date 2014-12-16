using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET;

namespace Foreshow.Helper.CSVHelper.Test
{
    public class DataServiceController
    {
        private ITrafficRepository _trafficRepository;

        public DataServiceController(ITrafficRepository trafficRepo)
        {
            _trafficRepository = trafficRepo ?? new TrafficRepository();

        }

        public DataServiceController() : this(null)
        {
            
        }
    }
}
