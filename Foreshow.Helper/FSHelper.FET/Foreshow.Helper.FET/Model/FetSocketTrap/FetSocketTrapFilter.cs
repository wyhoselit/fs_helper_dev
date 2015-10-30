// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapFilter.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap filter.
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
    /// The fet socket trap filter.
    /// </summary>
    public class FetSocketTrapFilter
    {
        /// <summary>
        /// The _split by.
        /// </summary>
        private string _splitBy = ";";

        /// <summary>
        /// Initializes a new instance of the <see cref="FetSocketTrapFilter"/> class.
        /// </summary>
        public FetSocketTrapFilter()
        {
            Nodes = new List<string>();
            AlertGroups = new List<string>();
            AlertKeys = new List<string>();
            TrapNames = new List<string>();
            Severities = new List<int>();
        }

        /// <summary>
        /// Gets or sets the node.
        /// </summary>
        public string Node { get; set; }

        /// <summary>
        /// Gets or sets the nodes.
        /// </summary>
        public List<string> Nodes { get; set; }

        /// <summary>
        /// Gets or sets the alert group.
        /// </summary>
        public string AlertGroup { get; set; }

        /// <summary>
        /// Gets or sets the alert groups.
        /// </summary>
        public List<string> AlertGroups { get; set; }

        /// <summary>
        /// Gets or sets the alert key.
        /// </summary>
        public string AlertKey { get; set; }

        /// <summary>
        /// Gets or sets the alert keys.
        /// </summary>
        public List<string> AlertKeys { get; set; }

        /// <summary>
        /// Gets or sets the trap name.
        /// </summary>
        public string TrapName { get; set; }

        /// <summary>
        /// Gets or sets the trap names.
        /// </summary>
        public List<string> TrapNames { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        public string Severity { get; set; }

        /// <summary>
        /// Gets or sets the severities.
        /// </summary>
        public List<int> Severities { get; set; }

        /// <summary>
        /// Gets or sets the severity range.
        /// </summary>
        public DoubleRange SeverityRange { get; set; }

        /// <summary>
        /// Gets or sets the time stamp range.
        /// </summary>
        public DateRange TimeStampRange { get; set; }

        /// <summary>
        /// Gets or sets the initial.
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// Gets or sets the summary.
        /// </summary>
        public string Summary { get; set; }

        /// <summary>
        /// Gets or sets the last occurrence range.
        /// </summary>
        public DateRange LastOccurrenceRange { get; set; }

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
            return Equals(new FetSocketTrapFilter())
                   || (Node.IsEmpty() && AlertGroup.IsEmpty() && AlertKey.IsEmpty() && TrapName.IsEmpty()
                       && Severity.IsNull() && SeverityRange.IsNull() && TimeStampRange.IsNull() && Initial.IsEmpty()
                       && Identifier.IsEmpty() && Summary.IsEmpty() && LastOccurrenceRange.IsNull()
                       && (Nodes.IsNull() || !Nodes.Any()) && (AlertGroups.IsNull() || !AlertGroups.Any())
                       && (AlertKeys.IsNull() || !AlertKeys.Any()) && (TrapNames.IsNull() || !TrapNames.Any())
                       && (Severities.IsNull() || !Severities.Any()));
        }
    }
}