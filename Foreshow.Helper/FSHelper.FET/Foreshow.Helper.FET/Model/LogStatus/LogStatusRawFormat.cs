namespace Foreshow.Helper.FET.Model
{
    public class LogStatusRawFormat
    {
        //Log_Type,Network_Type,Host_name,ID,Description_1,Start_Time,End_Time,Description_2,Status
        public string LogType { get; set; }

        public string NetworkType { get; set; }

        public string HostName { get; set; }

        public string ID { get; set; }

        public string Description { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public string Description2 { get; set; }

        public string Status { get; set; }
    }
}