using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace FsWeb.Repository
{
    public partial interface IWebAppRepository
    {
        Dictionary<string, string> GetExtraDataConfig();
        OperationStatus UpdateExtraDataConfig();

        OperationStatus SaveExtraDataConfig(Dictionary<string, object> dbConfig);
        OperationStatus SaveExtraDataConfig(Dictionary<string, string> extraConfig);
    }
}
