using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsHelper.Twm.Repository;

namespace FsWeb.WebApp.Modules.Twm.Helper
{
    public static class TwmDcmsExtensions
    {
        public static IEnumerable<FsHealthStateView> ApplyDcms(this IEnumerable<FsHealthStateView> stateViews,
            ITwmRepository twmRepo)
        {
            return stateViews.Select(s =>
            {
                s.ExternalKey = s.GetHealthStateKey();
                s.Owner = s.GetOwner(twmRepo);

                return s;
            }).ToList();
        }

        public static string GetOwner(this FsHealthStateView stateView, ITwmRepository twmRepo)
        {
            var owner = twmRepo.GetContactView("^" + stateView.GetHealthStateKey() + "$");
            var needPhone = stateView.AlertState == (int) AlertState.OffLine ||
                            stateView.AlertState == (int) AlertState.Critical;

            if (!owner.AdminsPhone.IsEmpty())
            {
                return needPhone ? owner.AdminsPhone : owner.Admins;
            }

            owner = twmRepo.GetContactView("^" + stateView.HostAlias + "$");
            return needPhone ? owner.AdminsPhone : owner.Admins;
        }

        public static string GetHealthStateKey(this FsHealthStateView healthStateView)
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
            return healthStateView.HostAlias;
        }
    }
}