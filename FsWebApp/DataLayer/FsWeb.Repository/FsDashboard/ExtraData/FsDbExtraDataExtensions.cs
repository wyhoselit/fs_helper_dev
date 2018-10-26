using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Reflection;
using FsDashboard.Model.ViewModel;
using log4net;

namespace FsWeb.Repository.FsDashboard.ExtraData
{
    public static class FsDashboardExtraHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static List<FsExtraDataView> ToFsExtraDataViews(this List<FsHealthStateView> data, string[] fields = null)
        {
            Logger.Debug($"ToFsExtraDataViews: # of HealthState = {data.Count}");
            fields = fields ?? "Fullname".Split(',');

            var groupdata = data
                        .Select(s => new FsExtraDataView(s, fields))
                        .GroupBy(g => new
                        {
                            g.Group,
                            g.FsKey,
                            g.Host ,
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

        public static List<FsExtraDataView> ToFsExtraDataViews(this List<FsPerformanceView> data ,string[] fields = null)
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
                .GroupBy(
                    g =>
                        new
                        {
                            Group = (fields.Contains("Group",StringComparer.OrdinalIgnoreCase))? g.Group : "",
                            //g.Group,
                            g.Host,
                            g.HostPath,
                            g.FullName,
                            g.ExternalKey,
                            //g.FsKey,
                            g.SourceConnector,
                            g.ObjectName
                        })
                .Select(g =>
                    new FsExtraDataView(g.First())
                )
                .ToList();
        }
    }
}