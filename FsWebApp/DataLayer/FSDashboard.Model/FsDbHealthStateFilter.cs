// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbHealthStateFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db health state filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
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
    public class FsDbHealthStateFilter : FsDbHealthState
    {
        /// <summary>
        ///     The _split by.
        /// </summary>
        private string _splitBy = " ";

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Title { get; set; }

        /// <summary>
        ///     Gets or sets the modifi date range.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DateRange ModifiDateRange { get; set; }

        /// <summary>
        ///     Gets or sets the value range.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DoubleRange ValueRange { get; set; }

        /// <summary>
        ///     Gets or sets the alert state filter.
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AlertStateFilter { get; set; }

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