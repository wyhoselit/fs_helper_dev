using System.Collections.Generic;

namespace Foreshow.Helper.FET.Model.LogStatus
{
    internal class LogStatusView
    {
    }

    public class TypeView
    {
        public string LogType { get; set; }

        public int Count { get; set; }

        //TODO
        //public List<Hostname Group>
        public List<LogStatusNode> LogStatusNodes { get; set; }
    }

    public class TypeStatusView
    {
        public string LogType { get; set; }

        public string Status { get; set; }

        public int Count { get; set; }

        //TODO
        //public List<Hostname Group>
        public List<LogStatusNode> LogStatusNodes { get; set; }
    }
}