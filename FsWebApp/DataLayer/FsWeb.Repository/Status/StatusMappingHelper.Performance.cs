namespace FsWeb.Repository.Status
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model.ViewModel;

    #endregion

    public partial class StatusMappingHelper
    {
        //public string TopNHealthStateGroupAnalysisViewMappingCsv(
        //    string serverPath = @"Objects/User View/",
        //    string dpPath = @"/HealthState/TopNStateGroupView/",
        //    string query = "",
        //    int top = 10,
        //    int group = 2)
        //{
        //    return this.TopNHealthStateGroupAnalysisViewMapping(serverPath, dpPath, query, top, group).ToCsvFormat();
        //}

        //public List<StatusDataMappingFormat> TopNHealthStateGroupAnalysisViewMapping(
        //    string serverPath = @"Objects/User View/",
        //    string dpPath = @"/HealthState/TopNStateGroupView/",
        //    string query = "",
        //    int top = 10,
        //    int group = 2)
        //{
        //    query = query.TrimStart('?');
        //    var replacePath = new Dictionary<string, string>();
        //    replacePath.Add(@"\.value", "");
        //    replacePath.Add("StateSummary", "Alert");
        //    replacePath.Add(@"\.", "");
        //    replacePath.Add(@"\]\[0\]", @"]");

        //    var finalFixed = new Dictionary<string, string>();
        //    finalFixed.Add("AlertStateColor/Value", "AlertLevel/Description");
        //    finalFixed.Add("AlertState/Value", "AlertLevel/Value");

        //    //finalFixed.Add("FullName/Value", "FullName/Description");
        //    finalFixed.Add("HostAlias/Value", "FullName/Value");
        //    finalFixed.Add("DisplayName/Value", "FullName/Description");

        //    finalFixed.Add("ModificationTimeDisplay/Value", "ModificationTime/Description");

        //    finalFixed.Add(@"\]/Value", "]Value/Value");
        //    finalFixed.Add("MonitorName/Value", "Value/Description");
        //    finalFixed.Add("Display/Value", "Value/DisplayName");

        //    finalFixed.Add("Group/Value", "Description/Value");
        //    finalFixed.Add("FullName/Value", "Description/Description");

        //    finalFixed.Add("Visibility/Value", "Visibility/Description");
        //    finalFixed.Add("Opacity/Value", "Visibility/Value");

        //    var mapping =
        //        this.GetTopNHealthStateGroupViewProperties(top, group)
        //            .Select(
        //                s =>
        //                new StatusDataMappingFormat
        //                    {
        //                        ServerItemBrowsePath =
        //                            Path.Combine(
        //                                serverPath,
        //                                s.MultipleReplace(replacePath) + "/Value")
        //                            .MultipleReplace(finalFixed),
        //                        DataProviderBrowsePath = Path.Combine(dpPath, s) + "?" + query
        //                    })
        //            .ToList();
        //    var notUse = new[]
        //                     {
        //                         "RawData", "IsAvailable", "Server", "Description/", "IsMaintenance", "isHidden", "Url",
        //                         "Rulename", "ServiceName", "HealthState", "Host", "Location", "Owner", "SourceConnector",
        //                         "AnalysisValue"
        //                     };
        //    return
        //        mapping.Except(
        //            mapping.Where(
        //                w => notUse.Any(f => w.ServerItemBrowsePath.Contains(f, StringComparison.OrdinalIgnoreCase))))
        //            .ToList();
        //}

        public List<StatusDataMappingFormat> TopNPerformanceAnalysisViewMapping(
            string serverPath = @"Objects/User View/",
            string dpPath = @"/sdata/Performance/topNPerfAnalysisView/",
            string query = "",
            List<string> browseList = null, 
            int top = 10)
        {
            query = query.TrimStart('?');
            var replacePath = new Dictionary<string, string>();
            //replacePath.Add(@"\.value", "");
            //replacePath.Add("StateSummary", "Alert");
            replacePath.Add(@"\.", "_");

            var finalFixed = new Dictionary<string, string>();

            finalFixed.Add("AlertStateColor/Value", "AlertState/Description");
            finalFixed.Add("AlertState/Value", "AlertState/Value");

            finalFixed.Add("DisplayName/Value", "DisplayName/Description");
            finalFixed.Add("HostAlias/Value", "DisplayName/Value");
            //finalFixed.Add("DisplayName/Value", "FullName/DisplayName");

            finalFixed.Add("ModificationTimeDisplay/Value", "ModificationTime/Description");

            //finalFixed.Add(@"\]/Value", "]Value/Value");
            finalFixed.Add("ValueColor/Value", "Value/Description");
            //finalFixed.Add("MonitorName/Value", "Value/Description");

            finalFixed.Add("Display/Value", "Value/DisplayName");

            //finalFixed.Add("Group/Value", "Description/Value");
            finalFixed.Add("FullName/Value", "Description/Description");

            finalFixed.Add("Visibility/Value", "Visibility/Description");
            finalFixed.Add("Opacity/Value", "Visibility/Value");
            finalFixed.Add("performanceView_", "Top");
            var mapping =
                GetTopNPerformanceViewProperties(top)
                    .Select(
                        s =>
                        new StatusDataMappingFormat
                            {
                                ServerItemBrowsePath =
                                    Path.Combine(
                                        serverPath,
                                        s.MultipleReplace(replacePath) + "/Value")
                                    .MultipleReplace(finalFixed),
                                DataProviderBrowsePath = dpPath + "?" + query + "@@" + s.Replace("PerformanceView", "TopNArray")
                            })
                    .ToList();
            if (browseList.IsNull())
            {
                return mapping;
                browseList = new List<string>()
                             {
                                 "Group"
                                 //"Group", "RawData", "IsAvailable", "Server", "Description/", "isHidden",
                                 //"Url",  "Rulename", "ServiceName", "Host", "Location",
                                 //"Owner", "SourceConnector"
                             };
            }
            return mapping.Where(
                w => browseList.Any(f => w.ServerItemBrowsePath.Match(f+"/"))
                ).ToList();


            //return
            //    mapping.Except(
            //        mapping.Where(
            //            w => notUse.Any(f => w.ServerItemBrowsePath.Match(f))))
            //        .ToList();
        }

        public string TopNPerformanceAnalysisViewMappingCsv(
            string serverPath = @"Objects/User View/",
            string dpPath = @"/sdata/Performance/topNPerfAnalysisView/",
            string query = "",
            List<string> browseList = null, 
            int top = 10)
        {
            return this.TopNPerformanceAnalysisViewMapping(serverPath, 
                dpPath, 
                query,
                browseList, 
                top).ToCsvFormat();
        }

        public List<string> GetTopNPerformanceViewProperties(int topN)
        {
            var obj = new TopNPerfAnalysisView();

            for (var top = 0; top < topN; top++)
            {
                obj.PerformanceView.Add(new FsPerformanceView());
            }
            var jsonDic = obj.ParseJsonProperties();

            //string summaryValue = "Title,AlertState,AlertStateColor,MaintenanceCount,TotalCount";
            //var mappingList = summaryValue.Split(",").Select(prop => prop).ToList();
            //mappingList.AddRange(new AnalysisValue().GetPropertyToList("AnalysisValue"));

            //mappingList.AddRange(new HealthStateSummary().GetPropertyToList("AlertSummary"));
            //mappingList.AddRange(new FsPerformanceView().GetPropertyTopToList(topN, name, except));

            return jsonDic.Select(s => s.Key).ToList();
        }

        public static List<string> GetTopNPerformanceGroupViewProperties(
            int topN,
            int group = 2,
            string name = "Top",
            string except = "")
        {
            string summaryValue = "Title,AlertState,AlertStateColor,MaintenanceCount,TotalCount";
            var mappingList = summaryValue.Split(",").Select(prop => prop + ".Value").ToList();
            mappingList.AddRange(new AnalysisValue().GetPropertyToList("AnalysisValue"));

            mappingList.AddRange(new HealthStateSummary().GetPropertyToList("StateSummary"));
            mappingList.AddRange(new FsHealthStateView().GetPropertyTopGroupToList(topN, group, name, except));

            return mappingList;
        }
    }
}