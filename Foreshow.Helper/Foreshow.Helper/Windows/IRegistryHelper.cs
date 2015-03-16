#region

using Foreshow.Helper.Model;
using Microsoft.Win32;

#endregion

namespace Foreshow.Helper.Windows
{
    public interface IRegistryHelper
    {
        OperationStatus RegistryRead(RegistryKey rk, string subKey, string keyName);
    }
}