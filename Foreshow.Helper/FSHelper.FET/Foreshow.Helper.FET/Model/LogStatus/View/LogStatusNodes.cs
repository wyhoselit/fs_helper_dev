// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusNodes.cs" company="">
//   
// </copyright>
// <summary>
//   The log status nodes.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model.LogStatus.View
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The log status nodes.
    /// </summary>
    public class LogStatusNodes : List<LogStatusNode>
    {
        /// <summary>
        /// Gets the information.
        /// </summary>
        public string Information
        {
            get
            {
                return this.ToJson(JsonFormatting.Indented);
            }
        }
    }
}