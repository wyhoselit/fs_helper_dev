using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET;
using Microsoft.Practices.Unity;

namespace Foreshow.Helper.CSVHelper.Test
{
    public class DataServiceController
    {
        private ITrafficRepository _trafficRepository;

        public DataServiceController(ITrafficRepository trafficRepo)
        {
         //   _trafficRepository = trafficRepo ?? ModelContainer.Instance.Resolve<ITrafficRepository>();

        }

        public DataServiceController() : this(null)
        {
            
        }
    }
}
