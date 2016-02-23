namespace FsWeb.WebApp.Modules.Api
{
    using System;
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

    public class ApiPerformanceModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public ApiPerformanceModule(IFsDashboardRepository fsDbRepo) 
            : base("/api/performance")
        {
            //this.RequiresAuthentication();
            Func<Request, bool> _isNotApiClient = request => !request.Headers.UserAgent.Match("curl");

        //http://www.codeproject.com/Articles/886139/CRUD-Operations-in-NancyFx-using-ASP-NET-and
        //http://alexboyd.me/2014/03/nancyfx-ef-crud/
        //http://www.codeproject.com/Articles/680119/Creating-a-REST-Server-for-a-CRUD-Web-Application
        //http://www.c-sharpcorner.com/UploadFile/g_arora/crud-operations-in-nancyfx-using-Asp-Net-and-fluentnhibernat/

            
            Get["/"] = _ =>
            {
                FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());

                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                Logger.Debug("Request Config: " + requestConfig.ToJsonNullIgnore());

                requestConfig.Sort = requestConfig.Sort ?? "-value,-modificationTime";

                var perfView = fsDbRepo
                            .GetFsPerformanceViews(filter)
                            .AsQueryable()
                            .ApplySort(requestConfig.Sort)
                            .Skip(requestConfig.PageSize * (requestConfig.Page - 1))
                            .Take(requestConfig.PageSize)
                            .ToList();
                
                return Response.AsJson(perfView);

            };

            Post["/"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Put["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Delete["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            Patch["/{id:int}"] = _ =>
            { return HttpStatusCode.NotImplemented; };

            this.Get["/list", ctx=> _isNotApiClient.Invoke(ctx.Request)] = p =>
            {
                return "Get Performance List.";
            };

            this.Get["/list"] = p =>
                {
                    var message = "Get Performance List API.";
                    return this.Response.AsJson(message);
                };

            this.Get["/field/{getProp}/{search?}"] = _ =>
            {

                //Binding request.
                FsDbPerformanceFilter filter = this.Bind<FsDbPerformanceFilter>();
                Logger.Debug("filter: " + filter.ToJsonNullIgnore());
                ApiRequestConfig requestConfig = this.Bind<ApiRequestConfig>();
                Logger.Debug("requestConfig: " + requestConfig.ToJsonNullIgnore());

                string getProp = _.getProp;
                string search = _.search;

                Logger.Debug("getProp: " + getProp);

                //http://stackoverflow.com/questions/19540674/linq-group-by-query-using-reflected-property-name
                try
                {


                    var perfList = fsDbRepo
                                .GetFsPerformanceViews(filter)
                                .AsQueryable()
                                .ApplySort(requestConfig.Sort);
                    //c.GetType().GetProperty(getProp).GetValue(c, null)

                    var propList = perfList
                                .GroupBy(c => c.GetPropertyValue(getProp) )
                                .Select(t => t.Key)
                                .Where(s => search.IsEmpty()
                                    || s.ToString()
                                    .Match(search, RegexOptions.IgnoreCase))
                                .Take(requestConfig.PageSize)
                                .ToList();
                    return Response.AsJson(propList);
                }
                catch (Exception exp)
                {
                    return Response.AsJson(exp, HttpStatusCode.InternalServerError);
                }
                


                
            };
        }
    }
}
