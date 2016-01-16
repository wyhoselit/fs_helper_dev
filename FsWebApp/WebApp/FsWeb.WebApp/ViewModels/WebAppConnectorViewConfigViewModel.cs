namespace FsWeb.WebApp.ViewModels
{
    using System;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    using Newtonsoft.Json;

    public class WebAppConnectorViewConfigViewModel : FsConnectorConfiguration
    {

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
