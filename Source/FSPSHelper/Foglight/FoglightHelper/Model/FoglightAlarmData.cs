using System;
using FSPSHelper.Helper;

namespace FoglightHelper.Model
{
    public class FoglightAlarmData : FoglightItemHostGroup
    {
        public FoglightAlarmData()
        {
        }

        public FoglightAlarmData(FoglightItemHostGroup thisHost)
        {
            this.CopyPropertiesFrom(thisHost);
        }

        public double AcknowledgedTimeRaw { get; set; }
        public DateTime AcknowledgedTime => AcknowledgedTimeRaw.UnixMillisecondToDateTime().ToLocalTime();
        public string AcknowledgedTimeDisplay => AcknowledgedTime.ToString("MM/dd HH:mm");
        public double ClearedTimeRaw { get; set; }
        public DateTime ClearedTime => ClearedTimeRaw.UnixMillisecondToDateTime().ToLocalTime();
        public string ClearedTimeDisplay => ClearedTime.ToString("MM/dd HH:mm");
        public double CreatedTimeRaw { get; set; }

        public DateTime CreatedTime => CreatedTimeRaw.UnixMillisecondToDateTime().ToLocalTime();

        //20.10.13
        public string CreatedTimeDisplay => CreatedTime.ToString("MM/dd HH:mm");

        public string Message { get; set; }
        public string RuleId { get; set; }
        public string RuleName { get; set; }
        public int Severity { get; set; }

        public string SourceId { get; set; }
        public string SourceName { get; set; }
        public string TopologyObjectId { get; set; }
        public bool Cleared { get; set; }
        public bool Acknowledged { get; set; }


        /*
         * acknowledgedTime = $item.acknowledgedTime  # "acknowledgedTime": 0,
                    clearedTime = $item.clearedTime # "clearedTime": 0,
                    createdTime = [datetimeoffset]::FromUnixTimeMilliseconds($item.createdTime).ToLocalTime().toString("MM/dd HH:mm") # "createdTime": 1597938729925,
                    createdTimeOrg = [datetimeoffset]::FromUnixTimeMilliseconds($item.createdTime).ToLocalTime().toString("yyyy/MM/dd HH:mm") # "createdTime": 1597938729925,
                    id= $item.id # "id": "c6f413b2-b25c-4ae7-84b4-3ecd657d362f",
                    message = $item.message # "message": "Missing or Outdated VMware Tools.The VMware tools on virtual machine CDP7_20130809 are either out of date or not running (Not Installed).  It is recommended that the VMware tools be brought up to date to allow the collection of all relevant data.        ",
                    ruleId = $item.ruleId # "ruleId": "3152bcca-d62e-444a-a338-e26fb546e5f6",
                    ruleName = $item.ruleName # "ruleName": "VMW Virtual Machine VMware Tools",
                    severity = $item.severity # "severity": 2,
                    severityColor = $thisSeverity.Color
                    severityAlert = $thisSeverity.Name
                    sourceID = $item.sourceID# "sourceID": "3152bcca-d62e-444a-a338-e26fb546e5f6",
                    sourceName = $item.sourceName # "sourceName": "VMW Virtual Machine VMware Tools",
                    topologyObjectID = $item.topologyObjectID # "topologyObjectID": "9ccad4db-b70d-4349-b2bb-e2b939882476",
                    cleared = $item.cleared # "cleared": false,
                    acknowledged = $item.acknowledged # "acknowledged": false
                    Name = $itemName
                    DetailName = $itemHost
                    HostGroup = $itemHostGroup
         */
    }
}