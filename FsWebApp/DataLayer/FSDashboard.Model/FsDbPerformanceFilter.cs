// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbPerformanceFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db performance filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.Data.SqlTypes;
using System.Linq;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Newtonsoft.Json;

namespace FsDashboard.Model
{
    #region

    

    #endregion

    /// <summary>
    ///     The fs db performance filter.
    /// </summary>
    [Serializable]
    public class FsDbPerformanceFilter : FsDbPerformance
    {
        private string _search;

        /// <summary>
        ///     The _split by.
        /// </summary>
        private string _splitBy = " ";

        public string Formula { get; set; }
        public string AgeFilter { get; set; }

        /// <summary>
        ///     Gets or sets the modifi date range.
        /// </summary>
        public DateRange ModifiyDateRange => DateRange.Range(ModDateFrom,ModDateTo);

        public DateTime?  ModDateFrom { get; set; }
        public DateTime? ModDateTo { get; set; }
        /// <summary>
        ///     Gets or sets the value range.
        /// </summary>
        public DoubleRange ValueRange => DoubleRange.Range(ValueFrom, ValueTo);

        public Double? ValueFrom { get; set; }

        public Double? ValueTo { get; set; }
        /// <summary>
        ///     Gets or sets the alert state filter.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AlertStateFilter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string HealthStateFilter { get; set; }

        public string Search
        {
            get { return _search; }
            set { _search = value.UrlUnescape(); }
        }

        public string S
        {
            get { return _search; }
            set { _search = value.UrlUnescape(); }
        }

        private string _query;
        public string Query
        {
            get
            {
                return _query;
            }
            set
            {
                _query = value.UrlUnescape(); ;
            }
        }

        public string Q
        {
            get
            {
                return _query;
            }
            set
            {
                _query = value.UrlUnescape(); ;
            }
        }
        /// <summary>
        ///     Gets or sets the split by.
        /// </summary>
        public string SplitBy
        {
            get { return _splitBy; }

            set { _splitBy = value ?? _splitBy; }
        }

        /// <summary>
        ///     Gets a value indicating whether is empty.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return Equals(new FsDbPerformanceFilter())
                       || GetType().GetProperties().All(prop => !prop.GetValue(this, null).IsNotNull());
            }
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public override string ToString()
        {
            return this.ToJsonNullIgnore(JsonFormatting.Indented);
        }
    }
}