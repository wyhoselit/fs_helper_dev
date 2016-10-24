using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Helpers.Extensions;
using log4net;
using Nancy;
using Nancy.ModelBinding;

namespace FsWeb.WebApp.Modules.Modules.sdata
{
    public class SDataFsConnectorModule : NancyModule
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public SDataFsConnectorModule(IWebAppRepository webAppRepo)
            : base("/sdata/fsConnector")
        {
            Get["/"] = _ =>
            {
                var requestConfig = this.Bind<ApiRequestConfig>();
                requestConfig.Sort = requestConfig.Sort ?? "-active,-stopped,-numberOfRetry,-lastUpdateTime";

                var dataItem = new StatusDataItem();
                var fsState = webAppRepo
                                            .GetFsConnectorStateView();
                fsState.ConnectorInfos = fsState.ConnectorInfos
                        
                        .AsQueryable()
                        .ApplySort(requestConfig.Sort)
                        .ToList();

                dataItem.Value = fsState;

                return Negotiate
                    .WithView("index")
                    .WithModel(dataItem.Value)
                    .OrPartial(dataItem);
            };
        }
    }
}