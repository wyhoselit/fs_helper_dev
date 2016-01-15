// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsPerformanceView.cs" company="">
//   
// </copyright>
// <summary>
//   The fs performance view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models.ViewModel
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    using Newtonsoft.Json;

    using UnitConversionLib;

    #endregion

    /// <summary>
    ///     The fs performance view.
    /// </summary>
    public class FsPerformanceView : FsDashboardView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public FsPerformanceView()
        {
            this.IsHidden = true;
            this.ObjectName = string.Empty;
            this.Unit = string.Empty;
        }

        public string ObjectName { get; set; }

        /// <summary>
        ///     Gets or sets the unit.
        /// </summary>
        public string Unit { get; set; }

        [JsonIgnore]
        public Measurable MeasureUnit
        {
            get
            {
                try
                {
                    if (!UnitConversionLib.Unit.ArealyRegistered("b"))
                    {
                        Unit bit = UnitConversionLib.Unit.CreateNew("b");
                        Unit B = bit * 8;
                        UnitConversionLib.Unit.Register(ref B, "B");
                        Unit Kb = bit * 1000;
                        UnitConversionLib.Unit.Register(ref Kb, "Kb");
                        Unit KB = B * 1000;
                        UnitConversionLib.Unit.Register(ref KB, "KB");

                        Unit Mb = Kb * 1000;
                        UnitConversionLib.Unit.Register(ref Mb, "Mb");

                        Unit MB = KB * 1000;
                        UnitConversionLib.Unit.Register(ref MB, "MB");

                        Unit Gb = Mb * 1000;
                        UnitConversionLib.Unit.Register(ref Gb, "Gb");

                        Unit GB = MB * 1000;
                        UnitConversionLib.Unit.Register(ref GB, "GB");
                    }

                    if (this.Unit.IsNotNull() && !UnitConversionLib.Unit.ArealyRegistered(this.Unit))
                    {
                        UnitConversionLib.Unit.CreateNew(this.Unit);
                    }

                    return Measurable.Parse(this.Value + " " + this.Unit);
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

                    Logger.Error("UnitConversion Error: ".Add(this.Value + this.Unit, exp.Message), exp);

                    if (!UnitConversionLib.Unit.ArealyRegistered("#"))
                    {
                        UnitConversionLib.Unit.CreateNew("#");
                    }
                    return Measurable.Parse(this.Value + " #");
                }
            }
        }

        public override string ToString()
        {
            return this.ToJsonNullIgnore();
        }
    }
}