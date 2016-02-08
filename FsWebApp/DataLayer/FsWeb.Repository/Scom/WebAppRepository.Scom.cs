using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Repository
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    public partial class WebAppRepository
    {
        public OperationStatus SaveScomConnectorConfig(ScomConnectorConfiguration scomConnector)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {

            }
            catch (Exception ex)
            {
                Logger.Error("Save Scom Connector Error".Add(scomConnector.ToJsonNullIgnore()));
                return OperationStatus.CreateFromException("Save Scom Error.",ex);
            }
            return opStatus;
        }
    }
}
