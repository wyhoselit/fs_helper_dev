#region

using Foreshow.Helper.Model;
using Microsoft.Win32;

#endregion

namespace Foreshow.Helper.Windows
{
    /// <summary>
    ///     Registry Helper
    /// </summary>
    public interface IRegistryHelper
    {
        /// <summary>
        ///     Reading Registry key.
        /// </summary>
        /// <param name="rk">The Registry key</param>
        /// <param name="subKey">The sub key.</param>
        /// <param name="keyName">Name of the key.</param>
        /// <returns></returns>
        OperationStatus RegistryRead(RegistryKey rk, string subKey, string keyName);
    }
}