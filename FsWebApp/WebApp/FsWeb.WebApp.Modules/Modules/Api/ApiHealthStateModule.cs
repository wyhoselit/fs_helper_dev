namespace FsWeb.WebApp.Modules.Api
{
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;

    using FsDashboard.Model;

    using FsWeb.Models;
    using FsWeb.Repository;

    using log4net;

    using Nancy;
    using Nancy.ModelBinding;

    public class ApiHealthStateModule :NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiHealthStateModule(IFsDashboardRepository fsDbRepo)
            : base("/api/healthstate")
        {
            this.Get["/list"] = p =>
            {
                return "Get Health State List.".ToJson();
            };


            this.Get["/field/{getProp}/{search?}"] = _ =>
            {

                //Binding request.
                FsDbHealthStateFilter filter = this.Bind<FsDbHealthStateFilter>();
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                string getProp = _.getProp;
                string search = _.search;

                Logger.Debug("getProp: " + getProp);

                //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name

                var perfList = fsDbRepo
                                .GetFsDbHealthStateList(filter)
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort)
                                .GroupBy(c => c.GetType().GetProperty(getProp).GetValue(c, null))
                                .Select(t => t.Key)
                                .Where(s => search.IsEmpty()
                                    || s.ToString()
                                    .Match(search, RegexOptions.IgnoreCase))
                                .Take(requestConfig.PageSize)
                                .ToList();
                ;

                return Response.AsJson(perfList);
            };
        }
    }
}
