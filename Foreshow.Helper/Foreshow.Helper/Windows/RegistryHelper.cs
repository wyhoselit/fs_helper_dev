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

        public OperationStatus RegistryWrite(RegistryKey rk, string subKey, string KeyName, object Value)
        {
          var optStatus = new OperationStatus { Status = true };

            try
            {
                Logger.Debug("Save to: ".Add(subKey, KeyName,Value));

                // I have to use CreateSubKey 
                // (create or open it if already exits), 
                // 'cause OpenSubKey open a subKey as read-only
                RegistryKey sk1 = rk.CreateSubKey(subKey);
                // Save the value
                sk1.SetValue(KeyName.ToUpper(), Value);
                optStatus.Message = "Save to: ".Add(subKey, KeyName, Value);
                return optStatus;
            }
            catch (Exception e)
            {
                return OperationStatus.CreateFromException(
                    "Writing registry: ".Add(
                    KeyName.ToUpper(),
                    e.Message),e
                    );
               
            }
        }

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
        public OperationStatus DeleteKey(RegistryKey rk,string subKey, string KeyName)
        {
            var optStatus = new OperationStatus { Status = true };

            try
            {
                // Setting
               RegistryKey sk1 = rk.CreateSubKey(subKey);
                // If the RegistrySubKey doesn't exists -> (true)
                if (sk1 == null)
                {
                    optStatus.Message = "No Key found.";
                    return optStatus;
                }
                else
                    sk1.DeleteValue(KeyName);
                return optStatus;
            }
            catch (Exception e)
            {
                return OperationStatus.CreateFromException(
                    "Writing registry: ".Add(
                    KeyName.ToUpper(),
                    e.Message),e
                    );

            }
        }

        public OperationStatus DeleteSubKeyTree(RegistryKey rk, string subKey)
        {

            try
            {
                var optStatus = new OperationStatus { Status = true };
                // Setting
                RegistryKey sk1 = rk.OpenSubKey(subKey);
                // If the RegistryKey exists, I delete it
                if (sk1 != null) rk.DeleteSubKeyTree(subKey);

                return optStatus;
            }
            catch (Exception e)
            {
                return OperationStatus.CreateFromException("Deleting SubKey " + subKey, e);

            }
        }
    }
}