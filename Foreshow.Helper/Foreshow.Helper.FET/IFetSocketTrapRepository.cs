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

        FetSocketTraps GetAllSocketTraps();

        FetSocketTraps GetAllSocketTraps(FetSocketTrapFilter filter);

    }
}
