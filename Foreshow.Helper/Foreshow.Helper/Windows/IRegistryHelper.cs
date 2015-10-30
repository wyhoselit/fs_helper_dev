// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRegistryHelper.cs" company="">
//   
// </copyright>
// <summary>
//   Registry Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows
{
    #region

    using Foreshow.Helper.Model;

    using Microsoft.Win32;

    #endregion

    /// <summary>
    ///     Registry Helper
    /// </summary>
    public interface IRegistryHelper
    {
        /// <summary>
        /// Reading Registry key.
        /// </summary>
        /// <param name="rk">
        /// The Registry key
        /// </param>
        /// <param name="subKey">
        /// The sub key.
        /// </param>
        /// <param name="keyName">
        /// Name of the key.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        OperationStatus RegistryRead(RegistryKey rk, string subKey, string keyName);
    }
}