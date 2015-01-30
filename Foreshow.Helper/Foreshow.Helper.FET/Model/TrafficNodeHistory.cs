using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNodeHistory
    {
        public TrafficNodeHistory()
        {
            TrafficNodes = new TrafficNodes();
        }

        private DateTime _retrievalDateTime = DateTime.Now;

        public DateTime RetrievalDateTime
        {
            get
            {
                return _retrievalDateTime;
            }
            set { _retrievalDateTime = value; }
        }

        public DateRange TrafficTimeRange { get; set; }

        public TrafficNodes TrafficNodes { get; set; }

        public string FileName
        {
            get
            {
                return "TrafficNode-{0}-{1}.bin".FormatString(
                        this.TrafficTimeRange.Start.ToString("yyyyMMddHHmm"),
                        this.TrafficTimeRange.End.ToString("yyyyMMddHHmm")
                    );
            }
        }
        

        public string Summary
        {
            get
            {
                return "Traffic Data Period: {0}-{1} \n Collect at: {2}\n Total Number of Traffice Nodes: {3}"
                    .FormatString(
                        TrafficTimeRange.Start.ToString("yyyy-MM-dd HH:mm"),
                        TrafficTimeRange.End.ToString("yyyy-MM-dd HH:mm"),
                        RetrievalDateTime.ToString("yyyy-MM-dd HH:mm"),
                        TrafficNodes.Count
                    );
            }
        }

        public override string ToString()
        {
            return this.Summary;
        }
    }
}