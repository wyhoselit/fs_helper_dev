using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Test
{

    public class JsonStatusArray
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
        public string title { get; set; }
        public int alertState { get; set; }
        public string alertStateColor { get; set; }
        public int maintenanceCount { get; set; }
        public int totalCount { get; set; }
        public Analysisvalue analysisValue { get; set; }
        public Analysisvaluecolor analysisValueColor { get; set; }
        public object[] healthStateView { get; set; }
        public object[] performanceView { get; set; }
        public Topnarray[] topNArray { get; set; }
        public object[] alertAnalysisView { get; set; }
        public DateTime lastModificationTime { get; set; }
        public DateTime lastUpdateTime { get; set; }
        public Apirequestconfig apiRequestConfig { get; set; }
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
        public int onLinePercent { get; set; }
        public int offLinePercent { get; set; }
        public int unKnownPercent { get; set; }
    }

    public class Analysisvalue
    {
        public int completeCase { get; set; }
        public int sampleCount { get; set; }
        public int min { get; set; }
        public int max { get; set; }
        public int avg { get; set; }
        public int range { get; set; }
        public int sum { get; set; }
        public int mean { get; set; }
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

    public class Analysisvaluecolor
    {
        public string completeCase { get; set; }
        public string sampleCount { get; set; }
        public string avg { get; set; }
        public string firstQuartile { get; set; }
        public string interQuartileRange { get; set; }
        public string max { get; set; }
        public string mean { get; set; }
        public string median { get; set; }
        public string min { get; set; }
        public string range { get; set; }
        public string standardDeviation { get; set; }
        public string sum { get; set; }
        public string thirdQuartile { get; set; }
    }

    public class Apirequestconfig
    {
        public object title { get; set; }
        public string sort { get; set; }
        public int page { get; set; }
        public int pageSize { get; set; }
        public string numFormat { get; set; }
        public string formula { get; set; }
        public object lowValue { get; set; }
        public object middleValue { get; set; }
        public object highValue { get; set; }
        public object sampleCount { get; set; }
        public string[] replace { get; set; }
        public string replaceSplit { get; set; }
        public string[] fields { get; set; }
        public Inforange infoRange { get; set; }
        public Warnrange warnRange { get; set; }
        public Criticalrange criticalRange { get; set; }
        public Colorrange[] colorRanges { get; set; }
        public string infoColor { get; set; }
        public string warnColor { get; set; }
        public string criticalColor { get; set; }
        public string onLineColor { get; set; }
        public string offLineColor { get; set; }
        public string unkownColor { get; set; }
        public string maColor { get; set; }
        public string naColor { get; set; }
    }

    public class Inforange
    {
        public object min { get; set; }
        public int max { get; set; }
        public string htmlColor { get; set; }
    }

    public class Warnrange
    {
        public int min { get; set; }
        public int max { get; set; }
        public string htmlColor { get; set; }
    }

    public class Criticalrange
    {
        public int min { get; set; }
        public int max { get; set; }
        public string htmlColor { get; set; }
    }

    public class Colorrange
    {
        public int? min { get; set; }
        public int max { get; set; }
        public string htmlColor { get; set; }
    }

    public class Topnarray
    {
        public string hostAlias { get; set; }
        public string host { get; set; }
        public string alertState { get; set; }
        public string alertStateColor { get; set; }
        public string isAvailable { get; set; }
        public string isAvailableColor { get; set; }
        public string inMaintenance { get; set; }
        public string inMaintenanceColor { get; set; }
        public string modificationTime { get; set; }
        public string modificationTimeDisplay { get; set; }
        public string updateTime { get; set; }
        public string updateTimeDisplay { get; set; }
        public string sourceConnector { get; set; }
        public string displayname { get; set; }
    }

}
