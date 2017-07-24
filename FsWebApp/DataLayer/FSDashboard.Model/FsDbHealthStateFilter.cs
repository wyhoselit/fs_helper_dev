// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbHealthStateFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db health state filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace FsDashboard.Model
{
    #region

    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using Newtonsoft.Json;

    #endregion

    /// <summary>
    ///     The fs db health state filter.
    /// </summary>
    [Serializable]
    public class FsDbHealthStateFilter : FsDbHealthState
    {
        /// <summary>
        ///     The _split by.
        /// </summary>
        private string _splitBy = " ";

        private string _search;

        private string _title;
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Title {
            get { return _title; }
            set { _title = value.UrlUnescape(); }
        }

        /// <summary>
        ///     Gets or sets the modifi date range.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateRange ModifiDateRange { get; set; }

        public string AgeFilter { get; set; }
        /// <summary>
        ///     Gets or sets the value range.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DoubleRange ValueRange { get; set; }

        /// <summary>
        ///     Gets or sets the alert state filter.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AlertFilter { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string HealthStateFilter { get; set; }


        public string Search
        {
            get
            {
                return _search;
            }
            set
            {
                _search = value.UrlUnescape(); ;
            }
        }

        public string S
        {
            get { return _search;
            }
            set
            {
                _search = value.UrlUnescape(); ;
            }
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
            get
            {
                return this._splitBy;
            }

            set
            {
                this._splitBy = value ?? this._splitBy;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether is empty.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return this.Equals(new FsDbHealthStateFilter())
                       || this.GetType().GetProperties().All(prop => !prop.GetValue(this, null).IsNotNull());
            }
        }

        public override string ToString()
        {
            return this.ToJsonNullIgnore(JsonFormatting.Indented);
        }
    }
}