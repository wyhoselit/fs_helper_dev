using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper.Model;
using log4net;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class FsConnectorStateView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsConnectorStateView()
            : this(new List<FsConnectorInfo>())
        {
        }

        public FsConnectorStateView(List<FsConnectorInfo> connectorInfos)
        {
            if (connectorInfos.Any())
            {
                TotalConnectors = connectorInfos.Count;
                ActiveConnectors = connectorInfos.Count(w => w.Active);
                OnlineConnectors = connectorInfos.Count(w => w.Active && !w.Stopped);
                OfflineConnectors = connectorInfos.Count(w => w.Active && w.Stopped);
                CriticalConnectors = connectorInfos.Count(w => w.Active && w.NumberOfRetry > 0);

                StoppedConnectors = connectorInfos.Count(w => w.Stopped);
                TotalErrors = connectorInfos.Where(w => w.Active).Sum(w => w.NumberOfRetry);
                TotalDatas = connectorInfos.Where(w => w.Active).Sum(w => w.NumberOfDatas);
                if (connectorInfos.Exists(e => e.Active))
                {
                    UpdateRange = new DateRange(
                        connectorInfos.Where(w => w.Active).Min(s => s.LastUpdateTime),
                        connectorInfos.Where(w => w.Active).Max(m => m.LastUpdateTime));
                    AlertState = connectorInfos
                        .Where(w => w.Active)
                        .Min(m => m.AlertState);
                    AlertStateColor = connectorInfos
                        .Where(w => w.Active)
                        .OrderBy(o => o.AlertState)
                        .First()
                        .AlertStateColor;
                }

                ConnectorInfos = connectorInfos;
            }
        }

        public FsDbPerformanceInfo FsDbPerformanceInfo => new FsDbPerformanceInfo();
        public string FsWebVersion { get; set; }
        public int TotalConnectors { get; set; }
        public int ActiveConnectors { get; set; }
        public int OnlineConnectors { get; set; }
        public int OfflineConnectors { get; set; }
        public int CriticalConnectors { get; set; }
        public int StoppedConnectors { get; set; }
        public int TotalErrors { get; set; }
        public AlertState AlertState { get; set; } = AlertState.Unknown;
        public string AlertStateColor { get; set; }
        public double TotalDatas { get; set; }
        public DateTime CurrentDate { get; set; } = DateTime.Now;
        public DateRange UpdateRange { get; set; }
        public List<FsConnectorInfo> ConnectorInfos { get; set; } = new List<FsConnectorInfo>();
    }
}