// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDbPerformanceList.cs" company="">
//   
// </copyright>
// <summary>
//   The fs db performance list.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Models
{
    #region

    using System;
    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     The fs db performance list.
    /// </summary>
    [Serializable]
    public class FsDbPerformanceList : List<FsDbPerformance>
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDbPerformanceList" /> class.
        /// </summary>
        public FsDbPerformanceList()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDbPerformanceList" /> class.
        /// </summary>
        /// <param name="dbPerfs">
        ///     The db perfs.
        /// </param>
        public FsDbPerformanceList(IEnumerable<FsDbPerformance> dbPerfs)
        {
            this.AddRange(dbPerfs);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="FsDbPerformanceList" /> class.
        /// </summary>
        /// <param name="dbPerfs">
        ///     The db perfs.
        /// </param>
        public FsDbPerformanceList(params FsDbPerformance[] dbPerfs)
        {
            this.AddRange(dbPerfs);
        }
    }
}