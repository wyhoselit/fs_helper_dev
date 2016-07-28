using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.RepositoryTests.JsonCheck
{
    public class topNstateAnalysisViewRaw
    {
        public object displayName { get; set; }
        public object itemType { get; set; }
        public int mappingId { get; set; }
        public int quality { get; set; }
        public DateTime timeStamp { get; set; }
        public Value value { get; set; }
    }

    public class Value
    {
        public Alertsummary alertSummary { get; set; }
        public object title { get; set; }
        public int alertState { get; set; }
        public string alertStateColor { get; set; }
        public int maintenanceCount { get; set; }
        public int totalCount { get; set; }
        public Analysisvalue analysisValue { get; set; }
        public object[] healthStateView { get; set; }
        public object[] performanceView { get; set; }
        public Topnarray[] topNArray { get; set; }
        public object[] alertAnalysisView { get; set; }
        public DateTime lastUpdateTime { get; set; }
    }

    public class Alertsummary
    {
        public int criticalCount { get; set; }
        public int warningCount { get; set; }
        public int informationCount { get; set; }
        public int onLineCount { get; set; }
        public int offLineCount { get; set; }
        public int unKnownCount { get; set; }
        public int totalCount { get; set; }
        public int criticalPercent { get; set; }
        public int warningPercent { get; set; }
        public int informationPercent { get; set; }
        public float onLinePercent { get; set; }
        public int offLinePercent { get; set; }
        public float unKnownPercent { get; set; }
    }

    public class Analysisvalue
    {
        public int completeCase { get; set; }
        public int sampleCount { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public float avg { get; set; }
        public int range { get; set; }
        public int sum { get; set; }
        public float mean { get; set; }
        public float standardDeviation { get; set; }
        public int median { get; set; }
        public int firstQuartile { get; set; }
        public int thirdQuartile { get; set; }
        public int interQuartileRange { get; set; }
        public Timerange timeRange { get; set; }
    }

    public class Timerange
    {
        public DateTime start { get; set; }
        public DateTime end { get; set; }
    }

    public class Topnarray
    {
        public string ageInSecond { get; set; }
        public string alertState { get; set; }
        public string alertStateColor { get; set; }
        public string alertStateDesc { get; set; }
        public string description { get; set; }
        public string displayName { get; set; }
        public string fullName { get; set; }
        public string group { get; set; }
        public Healthstate healthState { get; set; }
        public string host { get; set; }
        public string hostAlias { get; set; }
        public string hostPath { get; set; }
        public string inMaintenance { get; set; }
        public string inMaintenanceColor { get; set; }
        public string isAvailable { get; set; }
        public string isAvailableColor { get; set; }
        public string isHidden { get; set; }
        public string location { get; set; }
        public string modificationTime { get; set; }
        public string modificationTimeDisplay { get; set; }
        public string monitorName { get; set; }
        public Opacity opacity { get; set; }
        public string owner { get; set; }
        public Rawdata rawData { get; set; }
        public Rulename ruleName { get; set; }
        public Server server { get; set; }
        public Servicename serviceName { get; set; }
        public string sourceConnector { get; set; }
        public string url { get; set; }
        public string value { get; set; }
        public Valuedisplay valueDisplay { get; set; }
        public Visibility visibility { get; set; }
    }

    public class Healthstate
    {
    }

    public class Opacity
    {
    }

    public class Rawdata
    {
    }

    public class Rulename
    {
    }

    public class Server
    {
    }

    public class Servicename
    {
    }

    public class Valuedisplay
    {
    }

    public class Visibility
    {
    }

}
