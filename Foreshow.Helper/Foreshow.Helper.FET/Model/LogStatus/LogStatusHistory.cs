using System;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogStatusHistory
    {
        private DateTime _retrievalDateTime = DateTime.Now;

        public LogStatusHistory()
        {
            LogStatusNodes = new LogStatusNodes();
        }

        public DateTime RetrievalDateTime
        {
            get { return _retrievalDateTime; }
            set { _retrievalDateTime = value; }
        }

        public DateRange LogStatusTimeRange { get; set; }

        public LogStatusNodes LogStatusNodes { get; set; }

        public string FileName
        {
            get
            {
                try
                {
                    return "LogStatusNode-{0}-{1}.bin".FormatString(
                        LogStatusTimeRange.Start.Value.ToString("yyyyMMddHHmm"),
                        LogStatusTimeRange.End.Value.ToString("yyyyMMddHHmm")
                        );
                }
                catch (Exception)
                {
                    return "LogStatusNode-{0}.bin".FormatString(
                        Guid.NewGuid());
                }
            }
        }

        public virtual string Information
        {
            get
            {
                return "LogStatusNode Data Period: {0} \n Collect at: {1}\n Total Number of LogStatus Nodes: {2}"
                    .FormatString(
                        LogStatusTimeRange.ToTimeRange(),
                        RetrievalDateTime.ToString("yyyy-MM-dd HH:mm"),
                        LogStatusNodes.Count
                    );
            }
        }

        public override string ToString()
        {
            return Information;
        }
    }
}