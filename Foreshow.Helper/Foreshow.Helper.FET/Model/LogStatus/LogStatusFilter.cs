using System;
using System.Collections.Generic;

namespace Foreshow.Helper.FET.Model.LogStatus
{
    public class LogStatusFilter
    {
        public string ID { get; set; }

        public string LogType { get; set; }

        public string NetworkType { get; set; }

        public string HostName { get; set; }

        public List<string> HostNames { get; set; }

        public string Description { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string Description2 { get; set; }

        public string Status { get; set; }

        public DateTime? RetrievalDateTime { get; set; }
    }
}