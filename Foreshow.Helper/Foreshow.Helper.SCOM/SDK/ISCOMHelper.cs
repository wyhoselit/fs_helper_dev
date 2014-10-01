using Foreshow.Helper.Model;
using Microsoft.EnterpriseManagement;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface ISCOMHelper
    {
        OperationStatus GetManagementGroupname();

        ManagementGroup GetManagementGroup();

        OperationStatus ConnectionStatus();


    }
}