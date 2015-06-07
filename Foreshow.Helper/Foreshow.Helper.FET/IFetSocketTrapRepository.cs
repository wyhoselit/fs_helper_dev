using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET
{
    public interface IFetSocketTrapRepository
    {
        /// <summary>
        ///     Gets the configuration.
        /// </summary>
        /// <value>
        ///     The configuration.
        /// </value>
        LogFileConfiguration Configuration { get; }

        /// <summary>
        /// Gets all socket traps.
        /// </summary>
        /// <returns></returns>
        FetSocketTraps GetAllSocketTraps();

        /// <summary>
        /// Gets all socket traps.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        FetSocketTraps GetAllSocketTraps(FetSocketTrapFilter filter);

        /// <summary>
        /// Gets the node alert group.
        /// </summary>
        /// <returns></returns>
        List<FetSocketTrapGroupView> GetNodeAlertGroup();

        /// <summary>
        /// Gets the node alert group.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns></returns>
        List<FetSocketTrapGroupView> GetNodeAlertGroup(FetSocketTrapFilter filter);

        /// <summary>
        /// Updates the raw log.
        /// </summary>
        void UpdateRawLog();

        string CleanLogFolder();
    }
}
