using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogHistory
    {
        private DateTime _retrievalDateTime = DateTime.Now;

        public LogHistory()
        {
            
        }
        public DateTime RetrievalDateTime
        {
            get { return _retrievalDateTime; }
            set { _retrievalDateTime = value; }
        }

        public DateRange TimeRange { get; set; }

        public Object Data { get; set; }

        public string FileName
        {
            get
            {
                try
                {
                    return "LogHistory-{0}-{1}.bin".FormatString(
                    TimeRange.Start.Value.ToString("yyyyMMddHHmm"),
                    TimeRange.End.Value.ToString("yyyyMMddHHmm")
                    );
                }
                catch (Exception)
                {
                    return "LogHistory-{0}.bin".FormatString(
                        Guid.NewGuid());
                }

            }
        }

        public virtual string Information
        {
            get
            {
                return "Log Data Period: {0} \n Collect at: {1}"
                    .FormatString(
                        TimeRange.ToTimeRange(),
                        RetrievalDateTime.ToString("yyyy-MM-dd HH:mm")
                    );
            }
        }

        public override string ToString()
        {
            return Information;
        }

    }
}
