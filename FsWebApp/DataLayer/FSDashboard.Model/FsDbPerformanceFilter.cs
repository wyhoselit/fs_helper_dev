// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbPerformanceFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db performance filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Model
{
    #region

    using System.Linq;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    ///     The fs db performance filter.
    /// </summary>
    public class FsDbPerformanceFilter : FsDbPerformance
    {
        /// <summary>
        ///     The _split by.
        /// </summary>
        private string _splitBy = " ";

        private string _search;

        /// <summary>
        ///     Gets or sets the title.
        /// </summary>
        public string Title { get; set; }


        public string Formula { get; set; }

        public string AgeFilter { get; set; }

        /// <summary>
        ///     Gets or sets the modifi date range.
        /// </summary>
        public DateRange ModifiDateRange { get; set; }

        /// <summary>
        ///     Gets or sets the value range.
        /// </summary>
        public DoubleRange ValueRange { get; set; }

        /// <summary>
        ///     Gets or sets the alert state filter.
        /// </summary>
        public string AlertStateFilter { get; set; }
        public string Search
        {
            get
            {
                return _search;
            }
            set
            {
                _search = value;
            }
        }

        public string S
        {
            get
            {
                return _search;
            }
            set
            {
                _search = value;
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
                return this.Equals(new FsDbPerformanceFilter()) 
                       || this.GetType().GetProperties().All(prop => !prop.GetValue(this, null).IsNotNull());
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