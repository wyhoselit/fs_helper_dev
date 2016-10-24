using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel
{
    public class FsConnectorStateView
    {
        public FsConnectorStateView()
            :this(new List<FsConnectorInfo>())
        {
            
        }

        public FsConnectorStateView(List<FsConnectorInfo> connectorInfos)
        {
            if (connectorInfos.Any())
            {
                TotalConnectors = connectorInfos.Count;
                ActiveConnectors = connectorInfos.Count(w => w.Active);
                StoppedConnectors = connectorInfos.Count(w => w.Stopped);
                TotalErrors = connectorInfos.Where(w => w.Active).Sum(w => w.NumberOfRetry);
                TotalDatas = connectorInfos.Where(w => w.Active).Sum(w => w.NumberOfDatas);
                UpdateRange = new DateRange(
                    connectorInfos.Where(w => w.Active).Min(s => s.LastUpdateTime), 
                    connectorInfos.Where(w => w.Active).Max(m => m.LastUpdateTime));
                AlertState = connectorInfos.Min(m => m.AlertState);
                AlertStateColor = connectorInfos
                                        .OrderBy(o => o.AlertState)
                                        .First()
                                        .AlertStateColor;
                ConnectorInfos = connectorInfos;
            }
        }
        public int TotalConnectors { get; set; } = 0;
        public int ActiveConnectors { get; set; } = 0;
        public int StoppedConnectors { get; set; } = 0;
        public int TotalErrors { get; set; } = 0;
        public AlertState AlertState { get; set; } = AlertState.Unknown;
        public string AlertStateColor { get; set; } 
        public double TotalDatas { get; set; } = 0;
        public DateTime CurrentDate { get; set; } = DateTime.Now;

        public DateRange UpdateRange { get; set; }
        public List<FsConnectorInfo> ConnectorInfos { get; set; } = new List<FsConnectorInfo>();
    }
}