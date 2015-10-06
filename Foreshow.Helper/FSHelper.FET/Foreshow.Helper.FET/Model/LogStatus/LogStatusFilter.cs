#region

using System;
using System.Collections.Generic;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    public class LogStatusFilter
    {
        private string _splitBy = " ";

        public LogStatusFilter()
        {
            Ids = new List<string>();
            HostNames = new List<string>();
            LogTypes = new List<string>();
            Description2s = new List<string>();
        }

        public string Id { get; set; }

        public List<string> Ids { get; set; }
        public string LogType { get; set; }

        public List<string> LogTypes { get; set; }
        public string NetworkType { get; set; }

        public string HostName { get; set; }

        public List<string> HostNames { get; set; }

        public string Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string Description2 { get; set; }

        public List<string> Description2s { get; set; }

        public string Status { get; set; }

        public DateTime? RetrievalDateTime { get; set; }

        public string SplitBy
        {
            get { return _splitBy; }
            set { _splitBy = value; }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}