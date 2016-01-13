using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Repository.WebApp.ViewModels
{
    using Foreshow.Helper.Model;

    using FsHelper.Repository.Models;

    using Newtonsoft.Json;

    public class WebAppConnectorViewConfigViewModel : WebAppConnectorConfiguration
    {

        public WebAppConnectorViewConfigViewModel()
        {
            OperationStatus = new OperationStatus();
        }

        [JsonIgnore]
        public virtual OperationStatus OperationStatus { get; set; }

        public virtual string ToJson()
        {
            try
            {

                return this.ToJson();
            }
            catch (Exception exp)
            {
                return "Json Error: " + exp.Message;
            }
        }

    }
}
