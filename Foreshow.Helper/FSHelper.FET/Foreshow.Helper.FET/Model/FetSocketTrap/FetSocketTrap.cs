// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrap.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The fet socket trap.
    /// </summary>
    [Serializable]
    public class FetSocketTrap
    {
        /// <summary>
        /// Gets or sets the node.
        /// </summary>
        [Key]
        public string Node { get; set; }

        /// <summary>
        /// Gets or sets the alert group.
        /// </summary>
        public string AlertGroup { get; set; }

        /// <summary>
        /// Gets or sets the alert key.
        /// </summary>
        public string AlertKey { get; set; }

        /// <summary>
        /// Gets or sets the trap name.
        /// </summary>
        public string TrapName { get; set; }

        /// <summary>
        /// Gets or sets the severity.
        /// </summary>
        public int Severity { get; set; }

        /// <summary>
        /// Gets or sets the time stamp.
        /// </summary>
        public DateTime TimeStamp { get; set; }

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
        /// Gets or sets the last occurrence.
        /// </summary>
        public DateTime? LastOccurrence { get; set; }

        /// <summary>
        /// The information.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public virtual string Information()
        {
            return string.Empty.Add(
                "Node: " + Node, 
                "Alert Group: " + AlertGroup, 
                "Alert Key: " + AlertKey, 
                "TrapName: " + TrapName, 
                "Severity: " + Severity, 
                "Time Stamp/Last Occurence: {0}/{1}".FormatString(
                    TimeStamp.ToString("yyyy-M-d HH:mm:ss"), 
                    LastOccurrence.Value.ToString("yyyy-M-d HH:mm:ss")), 
                "Initial: " + Initial, 
                "Identifier: " + Identifier, 
                "Summary: " + Summary);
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
    }
}