namespace FsWeb.WebApp.Modules.Extensions
{
    using System.Collections.Generic;
    using System.Diagnostics.Eventing.Reader;
    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Statistics;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.WebApp.Modules.Helper;

    public static class FsPerformanceViewExtensions
    {

        public static List<FsPerformanceView> ApplyReplace(
            this List<FsPerformanceView> perfViews,
            ApiRequestConfig config)
        {
           var replace = config.Replace.ReplaceDictionary(config.SplitBy);
            if(replace.IsNull()) return perfViews;

            return perfViews.Select(
                p =>
                    {
                        p.ObjectName = p.ObjectName.MultipleReplace(replace);
                        p.Description = p.Description.MultipleReplace(replace);
                        p.DisplayName = p.DisplayName.MultipleReplace(replace);
                        p.FullName = p.FullName.MultipleReplace(replace);
                        p.Group = p.Group.MultipleReplace(replace);
                        p.Host = p.Host.MultipleReplace(replace);
                        p.HostAlias = p.HostAlias.MultipleReplace(replace);
                        p.HostPath = p.HostPath.MultipleReplace(replace);
                        p.Location = p.Location.MultipleReplace(replace);
                        p.MonitorName = p.MonitorName.MultipleReplace(replace);
                        p.Owner = p.Owner.MultipleReplace(replace);
                        p.SourceConnector = p.SourceConnector.MultipleReplace(replace);
                        return p;
                    })
                    .ToList();
        }

        public static List<FsPerformanceView> ApplyColor(this List<FsPerformanceView> perfViews, ApiRequestConfig config)
        {
            var analysisVal = perfViews.Select(s => s.Value).ToList().GetAnalysisData();
                
            if (config.ColorRange.IsNull() || !config.ColorRange.Any())
            {
                config.ColorRange = new[]
                                                       {
                                                           analysisVal.Avg,
                                                           analysisVal.ThirdQuartile,
                                                       };

            }
            
            return perfViews.Select(
                p =>
                    {
                        if (config.ColorRange.Count() > 1)
                        {
                         
                        p.ValueColor = (p.Value <= config.ColorRange[1])
                                     ?
                                     p.Value.GetBlendedColor(
                                    config.ColorRange[1],
                                     config.ColorRangeScheme[0] ,
                                    config.ColorRangeScheme[1])
                                    :
                                    p.Value.GetBlendedColor(
                                    analysisVal.Max,
                                    config.ColorRangeScheme[1],
                                    config.ColorRangeScheme[2]);

                        }
                        else
                        {
                            p.ValueColor = (p.Value <= config.ColorRange[0])
                                               ? p.Value.GetBlendedColor(
                                                   config.ColorRange[0],
                                                   config.ColorRangeScheme[0],
                                                   config.ColorRangeScheme[1])
                                               : p.Value.GetBlendedColor(
                                                   analysisVal.Max,
                                                   config.ColorRangeScheme[1],
                                                   config.ColorRangeScheme[2])
                                               ;
                        }
                           
                        
                        return p;

                    }
                )
                .ToList()
                ;
        }

    }
}
