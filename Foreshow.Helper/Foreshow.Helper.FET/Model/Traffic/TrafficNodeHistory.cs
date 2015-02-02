using System;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model.Traffic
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
                return "Traffic Data Period: {0} \n Collect at: {1}\n Total Number of Traffice Nodes: {2}"
                    .FormatString(
                        TrafficTimeRange.ToTimeRange(),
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