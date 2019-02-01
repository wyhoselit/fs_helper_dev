using System;
using System.Linq;
using System.Reflection;
using Foreshow.Helper;
using FsDashboard.Model;
using FSHelper.Icinga.Model;
using log4net;

namespace FsWeb.Repository.Connectors.Icinga.Helpers
{

    #region

    #endregion

    public static class IcingaHealthStateExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The to fs db health state list.
        /// </summary>
        /// <param name="icingaServices">
        ///     The icinga services.
        /// </param>
        /// <param name="dbName">
        ///     The db name.
        /// </param>
        /// <param name="config"></param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbHealthStateList ToFsDbHealthStateList(
            this IcingaServiceStateViews icingaServices,
            IcingaConfiguration config)
        {
            if (icingaServices.IsNull())
            {
                return null;
            }
            var stateList = new FsDbHealthStateList();
            if (icingaServices.Any())
            {
                stateList.AddRange(icingaServices.Select(s => s.ToFsDbHealthState(config)));
            }

            return stateList;
        }

        /// <summary>
        ///     The to fs db health state.
        /// </summary>
        /// <param name="view">
        ///     The service state.
        /// </param>
        /// <param name="dbName">
        ///     The db name.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthState" />.
        /// </returns>
        public static FsDbHealthState ToFsDbHealthState(
            this IcingaServiceStateView view,
            IcingaConfiguration config)
        {
            var isAvail = !(view.ServiceCurrentState != 0 && view.ServicePerfData.Trim().Length == 0);
            var healthState = (view.ServiceCurrentState == 0)
                ? AlertState.OnLine
                : AlertState.Critical;
            if (view.ServiceOutput.StringFilter(
                    "No output" +
                    "|Connection refused" +
                    "|timeout" +
                    "|timed out", "|") ||
                view.ServiceCurrentState == 3
                )
            {
                healthState = AlertState.Unknown;
            }
            var pathGroup = view.ServiceDisplayName
                .RegReplace(@"(.*?)_.*", "$1");
            var hostPath = $"{view.HostAlias};{view.HostAddress}:{pathGroup}";
            return new FsDbHealthState
            {
                FsKey = $"{view.HostDisplayName};{view.ServiceDisplayName}@{config.GetConfigId()}",
                TopGroup = view.HostGroup,
                Group = view.ServiceGroup,
                DisplayName = view.ServiceDisplayName,
                HealthState = healthState,
                AlertState = healthState,
                HostAlias = view.HostAlias,
                MonitorName = view.ServiceDisplayName,
                Description = view.ServiceOutput,
                Host = view.HostDisplayName,
                HostPath = hostPath,
                FullName =
                    $"{view.HostDisplayName};{view.HostAddress};{view.ServiceDisplayName}",
                Value = view.ServiceCurrentState,
                RawData = view.RawData,
                ModificationTime = view.StatusUpdateTime,
                UpdateTime = DateTime.Now,
                SourceConnector = $"IcingaRepo.{config.GetConfigId()}",
                IsAvailable = isAvail
            };
        }
    }
}