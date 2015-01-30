using System;
using System.ComponentModel.DataAnnotations;

namespace Foreshow.Helper.FET.Model
{
    [Serializable]
    public class LogStatusNode
    {
        private DateTime _retrievalDateTime = DateTime.Now;

        [Key]
        public String ID { get; set; }

        public string LogType { get; set; }

        public string NetworkType { get; set; }

        public string HostName { get; set; }

        public string Description { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string Description2 { get; set; }

        public string Status { get; set; }

        public DateTime RetrievalDateTime
        {
            get
            {
                return _retrievalDateTime;
            }
            set { _retrievalDateTime = value; }
        }
    }
}