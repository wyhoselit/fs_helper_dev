using System;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class TrafficNodeHistory
    {
        private DateTime _retrievalDateTime = DateTime.Now;

        public TrafficNodeHistory()
        {
            TrafficNodes = new TrafficNodes();
        }

        public DateTime RetrievalDateTime
        {
            get { return _retrievalDateTime; }
            set { _retrievalDateTime = value; }
        }

        public DateRange TrafficTimeRange { get; set; }

        public TrafficNodes TrafficNodes { get; set; }

        public string FileName
        {
            get
            {
                return "TrafficNode-{0}-{1}.bin".FormatString(
                    TrafficTimeRange.Start.ToString("yyyyMMddHHmm"),
                    TrafficTimeRange.End.ToString("yyyyMMddHHmm")
                    );
            }
        }

        public string Infomation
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
            return Infomation;
        }
    }
}