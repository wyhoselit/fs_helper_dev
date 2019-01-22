using System;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class FsConnectorInfo
    {
        public string ConnectorId { get; set; }
        public string ConfigLink { get; set; }
        public string Connector { get; set; }
        public int Id { get; set; }
        public DateTime CurrentTime { get; set; } = DateTime.Now;
        public DateTime LastUpdateTime { get; set; }

        public string LastUpdateTimeDisplay
            => $"{LastUpdateTime.ToString("HH:mm")} ({LastUpdateTime.ToRelativeShortString()})";

        public bool Active { get; set; }
        public bool Stopped { get; set; }
        public int NumberOfRetry { get; set; }
        public double NumberOfDatas { get; set; }
        public string Message { get; set; }
        public string ExceptionMessage { get; set; }
        public AlertState AlertState { get; set; }
        public string AlertStateColor { get; set; }
    }
}