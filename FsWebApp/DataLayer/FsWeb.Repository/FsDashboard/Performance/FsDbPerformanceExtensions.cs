using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Reflection;
using ExpressionEvaluator;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Foreshow.Helper.Statistics;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository.FsDashboard.HealthState;
using log4net;
using UnitConversionLib;

namespace FsWeb.Repository.FsDashboard.Performance
{

    #region

    #endregion

    public static class FsDbPerformanceExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static FsDbPerformanceList Except(this FsDbPerformanceList perfList, FsDbPerformanceFilter filter)
        {
            //http://stackoverflow.com/questions/853526/using-linq-to-remove-elements-from-a-listt
            return perfList.Except(perfList.Filter(filter)).ToList().ToFsDbPerformanceList();
        }

        /// <summary>
        ///     The filter.
        /// </summary>
        /// <param name="perfList">
        ///     The perf List.
        /// </param>
        /// <param name="filter">
        ///     The filter.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbPerformanceList Filter(this FsDbPerformanceList perfList, FsDbPerformanceFilter filter)
        {
            try
            {
                if (filter.IsEmpty || filter.Equals(new FsDbPerformanceFilter()) || perfList.IsNull() || !perfList.Any())
                {
                    return perfList;
                }

                var filterPerf = perfList.ToList();

                if (!filter.Query.IsEmpty())
                {
                    try
                    {
                        filterPerf = filterPerf.Where(filter.Query).ToList();
                    }
                    catch (Exception exp)
                    {
                        Logger.Warn("FsDbPerformanceList Query: Error ", exp);
                    }
                }
                if (!filter.Search.IsEmpty())
                {
                    //apply search;
                    filterPerf =
                        filterPerf.Where(
                            s =>
                                s.FsKey.StringFilter(filter.Search, filter.SplitBy)
                                || s.Widget.StringFilter(filter.Search, filter.SplitBy)
                                || s.Group.StringFilter(filter.Search, filter.SplitBy)
                                || s.TopGroup.StringFilter(filter.Search, filter.SplitBy)
                                || s.Owner.StringFilter(filter.Search, filter.SplitBy)
                                || s.Location.StringFilter(filter.Search, filter.SplitBy)
                                || s.ExternalKey.StringFilter(filter.Search, filter.SplitBy)
                                || s.DisplayName.StringFilter(filter.Search, filter.SplitBy)
                                || s.HostAlias.StringFilter(filter.Search, filter.SplitBy)
                                || s.FullName.StringFilter(filter.Search, filter.SplitBy)
                                || s.Host.StringFilter(filter.Search, filter.SplitBy)
                                || s.HostPath.StringFilter(filter.Search, filter.SplitBy)
                                || s.MonitorName.StringFilter(filter.Search, filter.SplitBy)
                                || s.Description.StringFilter(filter.Search, filter.SplitBy)
                                || s.ObjectName.StringFilter(filter.Search, filter.SplitBy)
                                || s.RawData.StringFilter(filter.Search, filter.SplitBy)
                                || s.Url.StringFilter(filter.Search, filter.SplitBy)
                                || s.Unit.StringFilter(filter.Search, filter.SplitBy)
                                || s.AlertState.ToString().StringFilter(filter.Search, filter.SplitBy)
                                || s.HealthState.ToString().StringFilter(filter.Search, filter.SplitBy)
                                || s.SourceConnector.StringFilter(filter.Search, filter.SplitBy)).ToList();
                }

                filterPerf =
                    filterPerf.Where(
                        s =>
                            s.FsKey.StringFilter(filter.FsKey, filter.SplitBy)
                            && s.Widget.StringFilter(filter.Widget, filter.SplitBy)
                            && s.Group.StringFilter(filter.Group, filter.SplitBy)
                            && s.TopGroup.StringFilter(filter.TopGroup, filter.SplitBy)
                            && s.Owner.StringFilter(filter.Owner, filter.SplitBy)
                            && s.Location.StringFilter(filter.Location, filter.SplitBy)
                            && s.ExternalKey.StringFilter(filter.ExternalKey, filter.SplitBy)
                            && s.HostAlias.StringFilter(filter.HostAlias, filter.SplitBy)
                            && s.DisplayName.StringFilter(filter.DisplayName, filter.SplitBy)
                            && s.FullName.StringFilter(filter.FullName, filter.SplitBy)
                            && s.Host.StringFilter(filter.Host, filter.SplitBy)
                            && s.HostPath.StringFilter(filter.HostPath, filter.SplitBy)
                            && s.RuleName.StringFilter(filter.RuleName, filter.SplitBy)
                            && s.Description.StringFilter(filter.Description, filter.SplitBy)
                            && (filter.InMaintenance.IsNull() || s.InMaintenance == filter.InMaintenance)
                            && (filter.IsAvailable.IsNull() || s.IsAvailable == filter.IsAvailable)
                            && s.ObjectName.StringFilter(filter.ObjectName, filter.SplitBy)
                            &&
                            (!s.AlertState.HasValue ||
                             s.AlertState.Value.ToString().StringFilter(filter.AlertStateFilter, filter.SplitBy))
                            &&
                            (!s.HealthState.HasValue ||
                             s.HealthState.Value.ToString().StringFilter(filter.HealthStateFilter, filter.SplitBy))
                            && s.RawData.StringFilter(filter.RawData, filter.SplitBy)
                            && s.Url.StringFilter(filter.Url, filter.SplitBy)
                            && s.Unit.StringFilter(filter.Unit, filter.SplitBy)
                            && s.SourceConnector.StringFilter(filter.SourceConnector, filter.SplitBy)
                            &&
                            (filter.ModifiyDateRange.IsNull() || filter.ModifiyDateRange.Includes(s.ModificationTime))
                            && s.ModificationTime.AgeFilter(filter.AgeFilter)
                            && (filter.ValueRange.IsNull() || filter.ValueRange.Includes(s.Value))).ToList();
                return filterPerf.ToFsDbPerformanceList();
            }
            catch (Exception exp)
            {
                Logger.Error("FsDbPerformanceList Filter: Error", exp);
                return perfList;
            }
        }

        /// <summary>
        ///     The to fs db health state list.
        /// </summary>
        /// <param name="list">
        ///     The list.
        /// </param>
        /// <returns>
        ///     The <see cref="FsDbHealthStateList" />.
        /// </returns>
        public static FsDbPerformanceList ToFsDbPerformanceList(this IList<FsDbPerformance> list)
        {
            return new FsDbPerformanceList(list);
        }

        /// <summary>
        ///     The to fs performance views.
        /// </summary>
        /// <param name="perfList">
        ///     The perf list.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<FsPerformanceView> ToFsPerformanceViews(this FsDbPerformanceList perfList)
        {
            try
            {
                if (perfList == null) return new List<FsPerformanceView>();

                return perfList.Select(s => s.ToFsPerformanceView()).ToList();
            }
            catch (Exception exp)
            {
                Logger.Error("ToFsPerformanceViews Error", exp);
                return new List<FsPerformanceView>();
            }
        }

        /// <summary>
        ///     The to fs performance view.
        /// </summary>
        /// <param name="perfData">
        ///     The perf data.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="FsPerformanceView" />.
        /// </returns>
        public static FsPerformanceView ToFsPerformanceView(this FsDbPerformance perfData)
        {
            if (perfData.IsNull())
            {
                return new FsPerformanceView();
            }
            try
            {
                var config = FsDashboardRepository.FsDbConfig;
                var alertStateColor = config[AlertState.Unknown + "Color"];
                if (perfData.AlertState.HasValue)
                {
                    try
                    {
                        alertStateColor = config[perfData.AlertState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                    }
                }
                var healthStateColor = config[AlertState.Unknown + "Color"];
                if (perfData.HealthState.HasValue)
                {
                    try
                    {
                        healthStateColor = config[perfData.HealthState.Value + "Color"];
                    }
                    catch (Exception)
                    {
                    }
                }
                return new FsPerformanceView
                {
                    FsKey = perfData.FsKey,
                    Widget = perfData.Widget,
                    Group = perfData.Group,
                    TopGroup = perfData.TopGroup,
                    Location = perfData.Location,
                    Owner = perfData.Owner,
                    AlertState =
                        perfData.AlertState.HasValue
                            ? (int) perfData.AlertState.Value
                            : (int) AlertState.Unknown,
                    AlertStateDesc = perfData.AlertState?.ToString() ?? AlertState.Unknown.ToString(),
                    AlertStateColor = perfData.AlertState.HasValue
                        ? alertStateColor
                        : string.Empty,
                    HealthState =
                        perfData.HealthState.HasValue
                            ? (int) perfData.HealthState.Value
                            : (int) AlertState.Unknown,
                    HealthStateDesc = perfData.HealthState?.ToString() ?? string.Empty,
                    HealthStateColor = perfData.HealthState.HasValue
                        ? healthStateColor
                        : string.Empty,
                    Description = perfData.Description,
                    DisplayName = perfData.DisplayName,
                    Host = perfData.Host,
                    FullName = perfData.FullName,
                    HostAlias = perfData.HostAlias,
                    HostPath = perfData.HostPath,
                    IsAvailable = perfData.IsAvailable,
                    IsAvailableColor = perfData.IsAvailable.HasValue
                        ? (perfData.IsAvailable.Value
                            ? config[AlertState.OnLine + "Color"]
                            : config["notAvailableColor"]
                            )
                        : config[AlertState.Unknown + "Color"],
                    InMaintenance = perfData.InMaintenance,
                    InMaintenanceColor =
                        perfData.InMaintenance.HasValue
                            ? (perfData.InMaintenance.Value
                                ? config["MaintenanceColor"]
                                : config[AlertState.OnLine + "Color"]
                                )
                            : config[AlertState.Unknown + "Color"],
                    ModificationTime = perfData.ModificationTime,
                    UpdateTime = perfData.UpdateTime,
                    RawData = perfData.RawData,
                    MonitorName = perfData.RuleName,
                    IsHidden = false,
                    Url = perfData.Url,
                    Value = perfData.Value,
                    ObjectName = perfData.ObjectName,
                    Unit = perfData.Unit,
                    SourceConnector = perfData.SourceConnector
                };
            }
            catch (Exception exp)
            {
                Logger.Error($"ToFsPerformanceView Error: {perfData.ToJsonNullIgnore()}", exp);
            }
            return new FsPerformanceView();
        }

        public static TopNPerfAnalysisView ToTopNPerfAnalysisView(this List<FsDbPerformance> dbPerformanceList)
        {
            return new FsDbPerformanceList(dbPerformanceList)
                .ToTopNPerfAnalysisView();
        }

        /// <summary>
        ///     The to top n perf analysis view.
        /// </summary>
        /// <param name="dbPerformance">
        ///     The health state.
        /// </param>
        /// <param name="config">
        ///     The config.
        /// </param>
        /// <returns>
        ///     The <see cref="TopNPerfAnalysisView" />.
        /// </returns>
        public static TopNPerfAnalysisView ToTopNPerfAnalysisView(this FsDbPerformanceList dbPerformance)
        {
            var config = FsDashboardRepository.FsDbConfig;
            var analysisView = new TopNPerfAnalysisView();
            if (dbPerformance.IsNull() || !dbPerformance.Any())
            {
                return analysisView;
            }

            analysisView.LastUpdateTime = dbPerformance.Max(t => t.UpdateTime);
            analysisView.LastModificationTime = dbPerformance.Max(t => t.ModificationTime);
            analysisView.PerformanceView = dbPerformance.ToFsPerformanceViews();
            //use by value alert.
            // no request Config
            //var alertState =
            //    dbPerformance.Where(a => a.AlertState.HasValue)
            //        .OrderBy(o => o.AlertState != null ? (int) o.AlertState.Value : (int)AlertState.Unknown)
            //        .DefaultIfEmpty(new FsDbPerformance {AlertState = AlertState.Unknown})
            //        .First()
            //        .AlertState;

            //analysisView.AlertState = (double) alertState.Value;
            //try
            //{
            //    analysisView.AlertStateColor = config[alertState + "Color"];
            //}
            //catch (Exception)
            //{
            //    Logger.WarnFormat("ToTopNPerfAnalysisView: Alert {0} Color Not Found:", alertState);
            //    analysisView.AlertStateColor = config[AlertState.Unknown + "Color"];
            //}

            var state =
                dbPerformance.Where(a => a.HealthState.HasValue)
                    .OrderBy(o => o.HealthState != null ? (int) o.HealthState.Value : (int) AlertState.Unknown)
                    .DefaultIfEmpty(new FsDbPerformance {HealthState = AlertState.Unknown})
                    .First()
                    .HealthState;

            analysisView.HealthState = (double) state.Value;
            try
            {
                analysisView.HealthStateColor = config[state + "Color"];
            }
            catch (Exception)
            {
                Logger.WarnFormat("ToTopNPerfAnalysisView: HealthState {0} Color Not Found:", state);
                analysisView.HealthStateColor = config[AlertState.Unknown + "Color"];
            }


            analysisView.AnalysisValue = dbPerformance.Select(s => s.Value).GetAnalysisData();

            analysisView.HealthStateSummary = dbPerformance.Select(s => s.HealthState).GetHealthStateSummary();
            // todo: use by value.
            //analysisView.AlertSummary = dbPerformance.Select(s => s.AlertState).GetHealthStateSummary();

            analysisView.TotalCount = dbPerformance.Count;
            analysisView.AnalysisValue.TimeRange =
                DateRange.Range(
                    dbPerformance.OrderBy(t => t.ModificationTime).First().ModificationTime,
                    dbPerformance.OrderBy(t => t.ModificationTime).Last().ModificationTime);
            //analysisView.HealthStateSummary
            analysisView.MaintenanceCount = dbPerformance.Count(m => m.InMaintenance.HasValue && m.InMaintenance.Value);
            analysisView.NotAvailableCount = dbPerformance.Count(a => a.IsAvailable.HasValue && !a.IsAvailable.Value);
            return analysisView;
        }

        public static void ApplyFormula(this FsDbPerformanceList perfList, string formula)
        {
            if (formula.IsEmpty())
            {
                return;
            }

            perfList.Select(
                p =>
                {
                    var val = p.Value;
                    try
                    {
                        formula = formula.RegReplace("val", "v");
                        var thisformula = formula.RegReplace("v", " " + p.Value.ToString() + " ");
                        //.RegReplace("v", " " + p.Value.ToString() + " ");

                        val = new CompiledExpression<double>(thisformula).Eval();
                        //Logger.Debug(formula +":"+ p.Value + ":" + thisformula+"="+val);
                    }
                    catch (Exception exp)
                    {
                        Logger.Warn("Apply Formula error: " + formula, exp);
                    }
                    p.Value = val;
                    return p;
                }).ToList().ToFsDbPerformanceList();
        }

        public static FsDbPerformanceList ApplyFormulaReturn(this FsDbPerformanceList perfList, string formula)
        {
            if (formula.IsEmpty())
            {
                return perfList;
            }

            return perfList.Select(
                p =>
                {
                    var val = p.Value;
                    try
                    {
                        formula = formula.RegReplace("val", "v");
                        var thisformula = formula.RegReplace("v", " " + p.Value.ToString() + " ");
                        //.RegReplace("v", " " + p.Value.ToString() + " ");

                        val = new CompiledExpression<double>(thisformula).Eval();
                        //Logger.Debug(formula +":"+ p.Value + ":" + thisformula+"="+val);
                    }
                    catch (Exception exp)
                    {
                        Logger.Warn("Apply Formula error: " + formula, exp);
                    }
                    p.Value = val;
                    return p;
                }).ToList().ToFsDbPerformanceList();
        }

        public static Measurable MeasureUnit(this FsPerformanceView perfData)
        {
            try
            {
                if (!Unit.ArealyRegistered("b"))
                {
                    var bit = Unit.CreateNew("b");
                    var B = bit*8;
                    Unit.Register(ref B, "B");
                    var Kb = bit*1000;
                    Unit.Register(ref Kb, "Kb");
                    var KB = B*1000;
                    Unit.Register(ref KB, "KB");

                    var Mb = Kb*1000;
                    Unit.Register(ref Mb, "Mb");

                    var MB = KB*1000;
                    Unit.Register(ref MB, "MB");

                    var Gb = Mb*1000;
                    Unit.Register(ref Gb, "Gb");

                    var GB = MB*1000;
                    Unit.Register(ref GB, "GB");
                }

                if (perfData.Unit.IsNotNull() && !Unit.ArealyRegistered(perfData.Unit))
                {
                    Unit.CreateNew(perfData.Unit);
                }
                if (!double.IsNaN(perfData.Value))
                {
                    return Measurable.Parse(perfData.Value + " " + perfData.Unit);
                }
                return Measurable.Parse(0 + " " + perfData.Unit);
            }
            catch (Exception exp)
            {
                //Todo:
                //                 System.InvalidOperationException: Unit 'Gb' is not convertible to 'MB'
                //at UnitConversionLib.Measurable.ConvertTo(Unit unt)
                //at FsDashboard.Repository.Helper.FsDashboardExtentions.<GetTStartTelDataItem>b__13(Measurable m)
                //at System.Linq.Enumerable.<>c__DisplayClass12`3.<CombineSelectors>b__11(TSource x)
                //at System.Linq.Enumerable.WhereSelectListIterator`2.MoveNext()
                //at System.Linq.Enumerable.Sum(IEnumerable`1 source)
                //at System.Linq.Enumerable.Sum[TSource](IEnumerable`1 source, Func`2 selector)
                //at FsDashboard.Repository.Helper.FsDashboardExtentions.GetTStartTelDataItem(List`1 perfViews, FsDashboardQuery dashboardQuery)

                Logger.Error("UnitConversion Error: ".Add(perfData.Value + perfData.Unit, exp.Message), exp);

                if (!Unit.ArealyRegistered("#"))
                {
                    Unit.CreateNew("#");
                }
                if (!double.IsNaN(perfData.Value))
                {
                    return Measurable.Parse(perfData.Value + " " + perfData.Unit);
                }
                return Measurable.Parse(0 + " #");
            }
        }

        public static Measurable GetMeasurable(this FsPerformanceView perfView)
        {
            try
            {
                if (!Unit.ArealyRegistered("b"))
                {
                    var bit = Unit.CreateNew("b");
                    var B = bit*8;
                    Unit.Register(ref B, "B");
                    var Kb = bit*1000;
                    Unit.Register(ref Kb, "Kb");
                    var KB = B*1000;
                    Unit.Register(ref KB, "KB");

                    var Mb = Kb*1000;
                    Unit.Register(ref Mb, "Mb");

                    var MB = KB*1000;
                    Unit.Register(ref MB, "MB");

                    var Gb = Mb*1000;
                    Unit.Register(ref Gb, "Gb");

                    var GB = MB*1000;
                    Unit.Register(ref GB, "GB");
                }

                if (perfView.Unit.Any() && !Unit.ArealyRegistered(perfView.Unit))
                {
                    Unit.CreateNew(perfView.Unit);
                }

                return Measurable.Parse(perfView.Value + " " + perfView.Unit);
            }
            catch (Exception)
            {
                if (!Unit.ArealyRegistered("#"))
                {
                    Unit.CreateNew("#");
                }
                return Measurable.Parse(perfView.Value + " #");
            }
        }

        public static Measurable GetMeasurable(this FsDbPerformance perfData)
        {
            return (new FsPerformanceView {Unit = perfData.Unit, Value = perfData.Value}.GetMeasurable());
        }
    }
}