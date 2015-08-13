using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Status.Repository
{
    public class StatusDataConfiguration : DbConfiguration
    {
        public StatusDataConfiguration()
        {
            //http://www.martinwilley.com/net/data/efcodefirstconfig.html
            SetExecutionStrategy("System.Data.SqlClient",
                ()=> new SqlAzureExecutionStrategy());
//            SetDefaultConnectionFactory(new LocalDbConnectionFactory("v11.0"));
        }
    }
}
