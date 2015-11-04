using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.Entity;

namespace FSHelper.Nagios.Repository
{
    [DbConfigurationType(typeof(MySqlEFConfiguration))]
    public class NagiosDbContext : DbContext
    {
        public NagiosDbContext()
            : base(NagiosRepository.GetSqlConnectionString())
        {
            
        }

        public NagiosDbContext(DbConnection existingConnection, bool contextOwnsConnection)
            :base (existingConnection, contextOwnsConnection)
        {
            
        }
    }
}
