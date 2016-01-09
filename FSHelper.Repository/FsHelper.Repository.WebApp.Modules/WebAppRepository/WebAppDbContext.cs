using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.Modules.WebAppRepository
{
    using System.Data.Entity;
    using System.Reflection;

    using Foreshow.Helper.Repository.Model;

    using log4net;

    [DbConfigurationType(typeof(MultipleDbConfiguration))]
    public class WebAppDbContext :DbContext
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppDbContext()
            : base(WebAppRepository.GetSQLiteConnection, true)
        {
            
        }
    }
}
