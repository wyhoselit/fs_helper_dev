// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FetSocketTrapGroupView.cs" company="">
//   
// </copyright>
// <summary>
//   The fet socket trap group view.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System.Linq;

    #endregion

    /// <summary>
    /// The fet socket trap group view.
    /// </summary>
    public class FetSocketTrapGroupView
    {
        /// <summary>
        /// Gets or sets the node.
        /// </summary>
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
        /// Gets or sets the count.
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the fet socket traps.
        /// </summary>
        public FetSocketTraps FetSocketTraps { get; set; }

        /// <summary>
        /// Gets the get last socket trap.
        /// </summary>
        public virtual FetSocketTrap GetLastSocketTrap
        {
            get
            {
                return FetSocketTraps.OrderBy(o => o.TimeStamp).Last();
            }
        }
    }
}