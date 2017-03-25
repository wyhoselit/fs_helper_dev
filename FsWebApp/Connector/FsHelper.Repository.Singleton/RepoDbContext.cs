using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Model;

namespace FsHelper.Repository.Singleton
{

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class RepoDbContext :DbContext
    {
        public RepoDbContext()
            //: base(RepositorySingleton.GetSqlDbConnection, true)
        {

            this.Configuration.LazyLoadingEnabled = false;
            //http://stackoverflow.com/questions/12788972/set-database-timeout-in-entity-framework
            this.Database.CommandTimeout = 5 * 60; //value in sec
        }
    }
}
