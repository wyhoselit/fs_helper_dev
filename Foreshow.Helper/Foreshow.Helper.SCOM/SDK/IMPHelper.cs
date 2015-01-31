using System.Reflection;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface IMPHelper
    {
        OperationStatus ImportMPFile(string mpFilePath);

        OperationStatus ImportAssemblyMP(Assembly assembly);

        OperationStatus UninstallMP(string mpName);
    }
}