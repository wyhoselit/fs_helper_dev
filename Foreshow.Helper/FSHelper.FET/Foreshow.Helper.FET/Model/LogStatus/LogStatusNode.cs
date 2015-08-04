#region

using System;
using System.ComponentModel.DataAnnotations;
using Foreshow.Helper.Model;

#endregion

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogStatusNode
    {
        [Key]
        public String Id { get; set; }

        public string LogType { get; set; }

        public string NetworkType { get; set; }

        public string HostName { get; set; }

        public string Description { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public virtual DateRange DateRange
        {
            get
            {
                var dateRange = new DateRange(
                    StartTime, EndTime
                    );
                return dateRange;
            }
        }

        public string Description2 { get; set; }

        public string Status { get; set; }

        public virtual string Information
        {
            get
            {
                var info = "".Add(
                    "Id: {0} LogType: {1}\n".FormatString(Id, LogType),
                    " ===  ===  ===  ===  ===  ===  ===  === ",
                    "\n\tDateRange: {0}\n".FormatString(DateRange.ToTimeRange()),
                    "\tNetworkType: {0}\n".FormatString(NetworkType),
                    "\tHostName: {0}\n".FormatString(HostName),
                    "\tDescription: {0}\n".FormatString(Description),
                    "\tDescription2: {0}\n".FormatString(Description2),
                    "\tStatus: {0}\n".FormatString(Status),
                    " ===  ===  ===  ===  ===  ===  ===  === "
                    );
                return info;
            }
        }

        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }
    }
}