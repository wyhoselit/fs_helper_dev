using System;
using System.Reflection;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Models;
using log4net;
using Newtonsoft.Json;

namespace FsWeb.WebApp.Elk.ViewModels
{
    public class WebAppConnectorViewConfigViewModel : FsConnectorConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public WebAppConnectorViewConfigViewModel()
        {
            this.OperationStatus = new OperationStatus();
        }

        [JsonIgnore]
        public virtual OperationStatus OperationStatus { get; set; }

        public virtual string JsonString()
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
