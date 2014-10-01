using Foreshow.Helper.Model;
using System.Reflection;
namespace Foreshow.Helper.SCOM.SDK
{
    public interface IMPHelper
    {
        OperationStatus GetManagementGroupname();

        OperationStatus ImportMPFile(string mpFilePath);

        OperationStatus ImportAssemblyMP(Assembly assembly);

        OperationStatus UninstallMP(string mpName);
    }
}