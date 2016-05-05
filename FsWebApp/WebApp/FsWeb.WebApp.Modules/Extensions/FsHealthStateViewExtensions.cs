namespace FsWeb.WebApp.Modules.Extensions
{
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsDashboard.Model.ViewModel;

    using FsWeb.Models;
    using FsWeb.WebApp.Modules.Helper;

    public static class FsHealthStateViewExtensions
    {

        public static IEnumerable<FsHealthStateView> ApplyReplace(
            this IEnumerable<FsHealthStateView> stateViews,
            ApiRequestConfig config)
        {
           var replace = config.Replace.ReplaceDictionary(config.ReplaceSplit);
            if(replace.IsNull()) return stateViews;

            return 
            stateViews.Select(
                p =>
                    {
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
                    }).ToList();
        }
    }
}
