using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.Twm.Repository;
using log4net;

namespace FsWeb.WebApp.Modules.Twm.Helper
{
    public static class TwmDcmsExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static IEnumerable<FsHealthStateView> ApplyDcms(this IEnumerable<FsHealthStateView> stateViews,
            ITwmRepository twmRepo)
        {
            /*FsWeb.WebApp.Modules.Twm.Helper.TwmDcmsExtensions.ApplyDcms(System.Collections.Generic.IEnumerable`1 < FsDashboard.Model.ViewModel.FsHealthStateView >, FsHelper.Twm.Repository.ITwmRepository)*/
            try
            {
                return stateViews
                            .Select(s =>
                            {
                                s.ExternalKey = s.GetHealthStateKey();
                                s.Owner = s.GetOwner(twmRepo);

                                return s;
                            }).ToList();
            }
            catch (Exception exp) 
            {
                Logger.Error("ApplyDcms: Error", exp);
                return stateViews;
            }
            
        }

        public static string GetOwner(this FsHealthStateView stateView, ITwmRepository twmRepo)
        {
            //於 System.Linq.Enumerable.ToList[[System.__Canon, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
            //於 FsHelper.Twm.Repository.TwmRepository.GetAllDcmsSettings()
            try
            {
                var owner = twmRepo.GetContactView("^" + stateView.GetHealthStateKey() + "$");
                var needPhone = stateView.AlertState == (int)AlertState.OffLine ||
                                stateView.AlertState == (int)AlertState.Critical;

                if (!owner.AdminsPhone.IsEmpty())
                {
                    return needPhone ? owner.AdminsPhone : owner.Admins;
                }

                owner = twmRepo.GetContactView("^" + stateView.HostAlias + "$");
                return needPhone ? owner.AdminsPhone : owner.Admins;
            }
            catch (Exception exp)
            {
                Logger.Error("GetOwner: Error", exp);
            }
            return string.Empty;
        }

        public static string GetHealthStateKey(this FsHealthStateView healthStateView)
        {
            try
            {
                if (healthStateView.MonitorName.Match("GPU_URLcheck_"))
                {
                    //GPU_URLcheck_TCS_AP1 <urlcheck: http://rv2vm014:8011/cps/welcome.htm>
                    var key = healthStateView.MonitorName.RegReplace(".*_URLcheck_(.*) <.*>", "$1");

                    return $".*:{key}";
                }
                if (healthStateView.FullName.Match("Microsoft.SQLServer"))
                {
                    return $"{healthStateView.HostAlias}:{healthStateView.DisplayName}";
                }
                if (healthStateView.DisplayName.Match(".*;Process:.*"))
                {
                    //RV2VM018;Process: IRP02
                    var host = healthStateView.HostAlias;
                    var instance = healthStateView.DisplayName.RegReplace(".*;Process: (.*)", "$1");
                    return $"{host}:{instance}";
                }
                if (healthStateView.DisplayName.Match("Port_.*_.*"))
                {
                    //Port_Server_Instance
                    return healthStateView.DisplayName.RegReplace("Port_(.*)_(.*)", "$1:$2");
                }
                if (healthStateView.DisplayName.Match("Port_.*"))
                {
                    //Port_Server
                    return healthStateView.DisplayName.RegReplace("Port_(.*)", "$1");
                }
                if (!healthStateView.HostAlias.Match("://") && healthStateView.HostAlias.Match(":"))
                {
                    //"PH88N151:9998"
                    return healthStateView.HostAlias.RegReplace("(.*):.*", "$1");
                }
            }
            catch (Exception exp)
            {
                Logger.Error($"GetHealthStateKey: {healthStateView.ToJson()} error", exp);
            }
           
            return healthStateView.HostAlias;
        }
    }
}