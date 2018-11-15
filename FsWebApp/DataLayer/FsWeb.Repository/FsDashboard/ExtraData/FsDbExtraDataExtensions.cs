using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.ExtraData.Model;
using log4net;

namespace FsWeb.Repository.FsDashboard.ExtraData
{
    public static class FsDashboardExtraHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbHealthStateList FillExtraData(this FsDbHealthStateList data, ExtraDataList extraData)
        {
            if (extraData == null || !extraData.Any()) return data;

            //https://stackoverflow.com/questions/3020442/linq-joining-in-c-sharp-with-multiple-conditions
            Logger.Debug($"FillExtraData: HealthState {data.Count} with # extraData:{extraData.Count}");
            var stateData = data.Select(d =>
            {
                var ed = extraData.Filter(d);

                if (ed == null) return d;

                var replaceDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var prop in d.ParseObjectProperties())
                {
                    if (!prop.Value.IsEmpty()) replaceDic[$"%{prop.Key}%"] = prop.Value;
                }
                //fill ed
                d.HostAlias = ed.HostAlias.IsEmpty() ? d.HostAlias : ed.HostAlias.MultipleReplace(replaceDic);
                d.Widget = ed.Widget.IsEmpty()
                    ? d.Widget
                    : $"{ed.Widget.MultipleReplace(replaceDic)};{d.Widget}";
                d.TopGroup = ed.TopGroup.IsEmpty()
                    ? d.TopGroup
                    : $"{ed.TopGroup.MultipleReplace(replaceDic)};{d.TopGroup}";
                d.Group = ed.Group.IsEmpty() ? d.Group : $"{ed.Group.MultipleReplace(replaceDic)};{d.Group}";

                d.Owner = ed.Owner.IsEmpty() ? d.Owner : ed.Owner.MultipleReplace(replaceDic);

                d.Location = ed.Location.IsEmpty() ? d.Location : ed.Location.MultipleReplace(replaceDic);
                d.DisplayName = ed.DisplayName.IsEmpty() ? d.DisplayName : ed.DisplayName.MultipleReplace(replaceDic);
                d.Description = ed.Description.IsEmpty() ? d.Description : ed.Description.MultipleReplace(replaceDic);
                d.LowValue = ed.LowValue.HasValue ? ed.LowValue : d.LowValue;
                d.MiddleValue = ed.MiddleValue.HasValue ? ed.MiddleValue : d.MiddleValue;
                d.HighValue = ed.HighValue.HasValue ? ed.HighValue : d.HighValue;
                d.Formula = ed.Formula.IsEmpty() ? d.Formula : ed.Formula;

                //if (!ed.Description.IsEmpty())
                //{
                //    Logger.Debug($"FillExtraData: replaceDic: {replaceDic.ToJson()}");
                //    Logger.Debug($"FillExtraData: check d:{d.Description} ed:{ed.Description}");
                //}
                return d;
            });
            return new FsDbHealthStateList(stateData);
        }

        public static FsDbPerformanceList FillExtraData(this FsDbPerformanceList data, ExtraDataList extraData)
        {
            //https://stackoverflow.com/questions/3020442/linq-joining-in-c-sharp-with-multiple-conditions
            if (extraData == null || !extraData.Any()) return data;

            Logger.Debug($"FillExtraData: Performance {data.Count} with # extraData:{extraData.Count}");
            var perfData = data.Select(d =>
            {
                var ed = extraData.Filter(d);

                if (ed == null) return d;
                var replaceDic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var prop in d.ParseObjectProperties())
                {
                    if (!prop.Value.IsEmpty()) replaceDic[$"%{prop.Key}%"] = prop.Value;
                }
                //fill ed
                //MultiReplace %key%:value,%key%:value 
                d.HostAlias = ed.HostAlias.IsEmpty() ? d.HostAlias : ed.HostAlias.MultipleReplace(replaceDic);
                d.Widget = ed.Widget.IsEmpty()
                    ? d.Widget
                    : $"{ed.Widget.MultipleReplace(replaceDic)};{d.Widget}";
                d.TopGroup = ed.TopGroup.IsEmpty()
                    ? d.TopGroup
                    : $"{ed.TopGroup.MultipleReplace(replaceDic)};{d.TopGroup}";
                d.Group = ed.Group.IsEmpty() ? d.Group : $"{ed.Group.MultipleReplace(replaceDic)};{d.Group}";

                d.Owner = ed.Owner.IsEmpty() ? d.Owner : ed.Owner.MultipleReplace(replaceDic);

                d.Location = ed.Location.IsEmpty() ? d.Location : ed.Location.MultipleReplace(replaceDic);
                d.DisplayName = ed.DisplayName.IsEmpty() ? d.DisplayName : ed.DisplayName.MultipleReplace(replaceDic);
                d.Description = ed.Description.IsEmpty() ? d.Description : ed.Description.MultipleReplace(replaceDic);
                d.LowValue = ed.LowValue.HasValue ? ed.LowValue : d.LowValue;
                d.MiddleValue = ed.MiddleValue.HasValue ? ed.MiddleValue : d.MiddleValue;
                d.HighValue = ed.HighValue.HasValue ? ed.HighValue : d.HighValue;
                d.Formula = ed.Formula.IsEmpty() ? d.Formula : ed.Formula;
                return d;
            });
            return new FsDbPerformanceList(perfData);
        }

        public static ExtraDataFormat ToExtraDataFormat(this IEnumerable<ExtraDataFormat> list)
        {
            if (list == null || !list.Any()) return null;
            //if (list.Count() == 0) return null;
            var data = new ExtraDataFormat();
            try
            {
                data.HostAlias =
                    list.Where(w => !w.HostAlias.IsEmpty())
                        .GroupBy(g => g.HostAlias)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.Widget =
                    list.Where(w => !w.Widget.IsEmpty())
                        .GroupBy(g => g.Widget)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.TopGroup =
                    list.Where(w => !w.TopGroup.IsEmpty())
                        .GroupBy(g => g.TopGroup)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.Group = list.Where(w => !w.Group.IsEmpty())
                    .GroupBy(g => g.Group)
                    .Select(s => s.Key)
                    .JoinFormat(";", "");
                data.Owner = list.Where(w => !w.Owner.IsEmpty())
                    .GroupBy(g => g.Owner)
                    .Select(s => s.Key)
                    .JoinFormat(";", "");
                data.Location =
                    list.Where(w => !w.Location.IsEmpty())
                        .GroupBy(g => g.Location)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.DisplayName =
                    list.Where(w => !w.DisplayName.IsEmpty())
                        .GroupBy(g => g.DisplayName)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.Description =
                    list.Where(w => !w.Description.IsEmpty())
                        .GroupBy(g => g.Description)
                        .Select(s => s.Key)
                        .JoinFormat(";", "");
                data.Formula = list.FirstOrDefault(w => !w.Formula.IsEmpty())?.Formula ?? string.Empty;
                data.LowValue = list.FirstOrDefault(w => w.LowValue.HasValue)?.LowValue ?? Double.NaN;
                data.MiddleValue = list.FirstOrDefault(w => w.MiddleValue.HasValue)?.MiddleValue ?? Double.NaN;
                data.HighValue = list.FirstOrDefault(w => w.HighValue.HasValue)?.HighValue ?? Double.NaN;
            }
            catch (Exception exp)
            {
                Logger.Warn($"ToExtraDataFormat: err {list.ToJsonNullIgnore()}",exp);
            }

            return data;
            
        }

        public static ExtraDataFormat Filter(this ExtraDataList data, FsDbHealthState state)
        {
            try
            {
                if (!data.Any()) return null;
                var r = data
                    .Where(
                        s =>
                            //(s.Group.IsEmpty() || state.Group.StringFilter(s.Group))
                            // && 
                            (s.Host.IsEmpty() || state.Host.StringFilter(s.Host,matchExactly:true))
                            && (s.HostPath.IsEmpty() || state.HostPath.StringFilter(s.HostPath,matchExactly:true))
                            && (s.FullName.IsEmpty() || state.FullName.StringFilter(s.FullName, matchExactly: true))
                            && (s.MonitorName.IsEmpty() || state.MonitorName.StringFilter(s.MonitorName, matchExactly: true))
                            && (s.ExternalKey.IsEmpty() || state.ExternalKey.StringFilter(s.ExternalKey, matchExactly: true))
                            && (s.FsKey.IsEmpty() || state.FsKey.StringFilter($"^{s.FsKey}$", matchExactly: true))
                            && (s.SourceConnector.IsEmpty() || state.SourceConnector.StringFilter(s.SourceConnector, matchExactly: true))
                    );
                //Logger.Debug($"Filter: {r.Count()}");
                return r.ToExtraDataFormat();
                ;
            }
            catch (Exception exp)
            {
                Logger.Error($"ExtraDataList Filter: Error State:{state.ToJsonNullIgnore()}", exp);
                return null;
            }
        }

        public static ExtraDataFormat Filter(this ExtraDataList data, FsDbPerformance perf)
        {
            try
            {
                if (!data.Any()) return null;
                var result = data
                    .Where(
                        s =>
                            //(s.Group.IsEmpty() || perf.Group.StringFilter(s.Group))
                            //     &&
                            (s.Host.IsEmpty() || perf.Host.StringFilter(s.Host, matchExactly: true))
                            && (s.HostPath.IsEmpty() || perf.HostPath.StringFilter(s.HostPath, matchExactly: true))
                            && (s.FullName.IsEmpty() || perf.FullName.StringFilter(s.FullName, matchExactly: true))
                            && (s.MonitorName.IsEmpty() || perf.MonitorName.StringFilter(s.MonitorName, matchExactly: true))
                            && (s.ExternalKey.IsEmpty() || perf.ExternalKey.StringFilter(s.ExternalKey, matchExactly: true))
                            && (s.FsKey.IsEmpty() || perf.FsKey.StringFilter(s.FsKey, matchExactly: true))
                            && (s.SourceConnector.IsEmpty() || perf.SourceConnector.StringFilter(s.SourceConnector, matchExactly: true))
                            && (s.ObjectName.IsEmpty() || perf.ObjectName.StringFilter(s.ObjectName, matchExactly: true))
                    ).ToExtraDataFormat();
                return result;
                ;
            }
            catch (Exception exp)
            {
                Logger.Error("ExtraDataList Filter: Error ", exp);
                return null;
            }
        }

        public static List<FsExtraDataView> ToFsExtraDataViews(this List<FsHealthStateView> data, string[] fields = null)
        {
            Logger.Debug($"ToFsExtraDataViews: # of HealthState = {data.Count}");
            fields = fields ?? "Fullname".Split(',');

            var groupdata = data
                .Select(s => new FsExtraDataView(s, fields))
                .GroupBy(g => new
                {
                    //g.Group,
                    g.FsKey,
                    g.Host,
                    g.HostPath,
                    g.ExternalKey,
                    g.FullName,
                    g.SoureConnector
                })
                .Select(s => s.First())
                .ToList();


            //var groupdata= data
            //    .GroupBy(g =>
            //        new
            //        {
            //            Group = (fields.Contains("Group", StringComparer.OrdinalIgnoreCase)) ? g.Group : "All",
            //            //g.Group,
            //            Host = (fields.Contains("Host", StringComparer.OrdinalIgnoreCase)) ? g.Host : "All",
            //            HostPath = (fields.Contains("HostPath", StringComparer.OrdinalIgnoreCase)) ? g.HostPath : "All",
            //            FullName = (fields.Contains("FullName", StringComparer.OrdinalIgnoreCase)) ? g.FullName : "All",
            //            ExternalKey = (fields.Contains("ExternalKey", StringComparer.OrdinalIgnoreCase)) ? g.ExternalKey : "All",
            //            //g.FsKey,
            //            SourceConnector = (fields.Contains("ExternalKey", StringComparer.OrdinalIgnoreCase)) ? g.SourceConnector : "All"
            //        })
            //    .Select(g =>
            //        new FsExtraDataView(g.First())
            //    )
            //    .ToList();
            //Logger.Debug($"ToFsExtraDataViews: # of Group FsExtraDataView = {groupdata.Count}");
            return groupdata;
        }

        public static List<FsExtraDataView> ToFsExtraDataViews(this List<FsPerformanceView> data, string[] fields = null)
        {
            fields = fields ?? "FullName".Split(',');
            Logger.Debug($"ToFsExtraDataViews: # of Performance = {data.Count}");
            //var group = "it.Host,it.HostPath,it.FullName,it.ExternalKey";
            //if (fields.Any())
            //{

            //}
            ////https://stackoverflow.com/questions/3929041/dynamic-linq-groupby-multiple-columns
            //var groupData =  data
            //        .GroupBy($"new ({group})", "it")
            //        .Select()
            //        ;


            return data
                .Select(s => new FsExtraDataView(s, fields))
                .GroupBy(g => new
                {
                    //g.Group,
                    g.FsKey,
                    g.Host,
                    g.HostPath,
                    g.ExternalKey,
                    g.FullName,
                    g.SoureConnector,
                    g.ObjectName
                })
                .Select(s => s.First())
                .ToList();
        }
    }
}