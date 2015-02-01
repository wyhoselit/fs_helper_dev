using System;
using Foreshow.Helper.Model;
using log4net;
using Microsoft.Win32;

namespace Foreshow.Helper.Windows
{
    public class RegistryHelper : IRegistryHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(RegistryHelper));
        /**
         * RegistryRead function

            * input: the key name (string)
            * output: value of the key (string
         *

         */

        public OperationStatus RegistryRead(RegistryKey rk, string subKey, string keyName)
        {
            var optStatus = new OperationStatus {Status = true};

            // Open a subKey as read-only
            try
            {
                RegistryKey rkSubKey = rk.OpenSubKey(subKey);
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
                Logger.Error(
                    "Reading registry Fail: {0}".FormatString(keyName.ToUpper())
                    , e);
                return OperationStatus.CreateFromException(
                    "Reading registry Fail: {0}".FormatString(keyName.ToUpper())
                    , e);
            }
        }
    }
}