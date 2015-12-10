// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RegistryHelper.cs" company="">
//   
// </copyright>
// <summary>
//   Registry Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows
{
    #region

    using System;
    using System.Reflection;

    using Foreshow.Helper.Model;

    using log4net;

    using Microsoft.Win32;

    #endregion

    /// <summary>
    ///     Registry Helper
    /// </summary>
    public class RegistryHelper : IRegistryHelper
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
        public OperationStatus RegistryRead(RegistryKey rk, string subKey, string keyName)
        {
            var optStatus = new OperationStatus { Status = true };

            // Open a subKey as read-only
            try
            {
                var rkSubKey = rk.OpenSubKey(subKey);

                // If the RegistrySubKey doesn't exist -> (null)
                Logger.Debug("OpensubKey: {0}".FormatString(subKey));
                if (rkSubKey.IsNull())
                {
                    Logger.Debug("OpensubKey: {0} is null".FormatString(subKey));
                    optStatus.Status = false;
                    return optStatus;
                }

                // If the RegistryKey exists I get its value
                if (rkSubKey.GetValue(keyName.ToUpper()).IsNull())
                {
                    // or null is returned.
                    optStatus.Status = false;
                    optStatus.Message = "{0} Key is null".FormatString(keyName.ToUpper());
                }
                else
                {
                    optStatus.OperationID = rkSubKey.GetValue(keyName.ToUpper());
                }

                return optStatus;
            }
            catch (Exception e)
            {
                Logger.Error("Reading registry Fail: {0}".FormatString(keyName.ToUpper()), e);
                return OperationStatus.CreateFromException(
                    "Reading registry Fail: {0}".FormatString(keyName.ToUpper()), 
                    e);
            }
        }
    }
}