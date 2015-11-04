using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Nagios.Repository
{
    public class NagiosDbContext : System.Data.Entity.DbContext
    {
        public NagiosDbContext()
            : base(NagiosRepository.GetSqlConnectionString())
        {
            
        }

    }
}
