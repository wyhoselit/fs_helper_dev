#region

using System.Collections.Generic;

#endregion

// ReSharper disable once CheckNamespace

namespace Foreshow.Helper.FET.Model
{
    public class LogStatusGroupView
    {
        public string LogType { get; set; }

        public string Status { get; set; }


        public string Description2 { get; set; }

        public int Count { get; set; }

        public List<string> Hostnames { get; set; }

        public LogStatusNodes LogStatusNodes { get; set; }


        public virtual string Information
        {
            get
            {
                return "".Add(
                    "LogType: {0} Status:{1} Description2: {2}"
                        .FormatString(LogType, Status, Description2),
                    "Count: " + Count,
                    "Hostnames: " + Hostnames.Join(),
                    "LogStatusNodes: \n" + LogStatusNodes.Information
                    );
            }
        }
    }
}