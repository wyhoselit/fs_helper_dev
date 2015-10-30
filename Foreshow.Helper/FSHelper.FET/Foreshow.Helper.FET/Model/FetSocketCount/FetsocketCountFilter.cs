// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetsocketCountFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket count filter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The fet socket count filter.
    /// </summary>
    public class FetSocketCountFilter
    {
        /// <summary>
        /// The _split by.
        /// </summary>
        private string _splitBy = ";";

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketCountFilter"/> class.
        /// </summary>
        public FetSocketCountFilter()
        {
            Initials = new List<string>();
        }

        /// <summary>
        /// Gets or sets the time stamp range.
        /// </summary>
        public DateRange TimeStampRange { get; set; }

        /// <summary>
        /// Gets or sets the initial.
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// Gets or sets the initials.
        /// </summary>
        public List<string> Initials { get; set; }

        /// <summary>
        /// Gets or sets the col 1.
        /// </summary>
        public string Col1 { get; set; }

        /// <summary>
        /// Gets or sets the col 2.
        /// </summary>
        public DoubleRange Col2 { get; set; }

        /// <summary>
        /// Gets or sets the col 3.
        /// </summary>
        public DoubleRange Col3 { get; set; }

        /// <summary>
        /// Gets or sets the col 4.
        /// </summary>
        public DoubleRange Col4 { get; set; }

        /// <summary>
        /// Gets or sets the split by.
        /// </summary>
        public string SplitBy
        {
            get
            {
                return _splitBy;
            }

            set
            {
                _splitBy = value;
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return this.ToJson(JsonFormatting.Indented);
        }

        /// <summary>
        /// The is empty.
        /// </summary>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public bool IsEmpty()
        {
            return Equals(new FetSocketCountFilter())
                   || (TimeStampRange.IsNull() && Initial.IsEmpty() && Col1.IsEmpty() && Col2.IsNull() && Col3.IsNull()
                       && Col4.IsNull() && (Initials.IsNull() || !Initials.Any()));
        }
    }
}