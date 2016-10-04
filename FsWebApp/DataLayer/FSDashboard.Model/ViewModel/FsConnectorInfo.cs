using System;

namespace FsDashboard.Model.ViewModel
{
    public class FsConnectorInfo
    {
        public string ConnectorId { get; set; }
        public string Connector { get; set; }
        public int Id { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public bool Active { get; set; }
        public bool Stopped { get; set; }
        public int NumberOfRetry { get; set; }
        public double NumberOfDatas { get; set; }
        public string Message { get; set; }
        public string ExceptionMessage { get; set; }
    }
}