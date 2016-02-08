using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        Foreshow.Helper.Model.OperationStatus SaveScomConnectorConfig(Models.ScomConnectorConfiguration scomConnector);
 
    }
}
