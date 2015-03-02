using System.Collections.Generic;

namespace Foreshow.Helper.FET.Model
{
    internal class LogStatusView
    {
    }

    public class LogStatusTypeView
    {
        public string LogType { get; set; }

        public int Count { get; set; }

        //TODO
        //public List<Hostname Group>
        public LogStatusNodes LogStatusNodes { get; set; }
    }

    public class LogStatusTypeStatusView
    {
        public string LogType { get; set; }

        public string Status { get; set; }

        public int Count { get; set; }

        //TODO
        //public List<Hostname Group>
        public LogStatusNodes LogStatusNodes { get; set; }
    }
}