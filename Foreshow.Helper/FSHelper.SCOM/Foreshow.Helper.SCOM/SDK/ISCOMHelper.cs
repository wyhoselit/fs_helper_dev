using Foreshow.Helper.Model;
using Microsoft.EnterpriseManagement;

namespace Foreshow.Helper.SCOM.SDK
{
    public interface ISCOMHelper
    {
        OperationStatus ManagementGroupStatus { get; }

        /// <summary>
        ///     Gets the management groupname.
        /// </summary>
        /// <returns></returns>
        OperationStatus GetManagementGroupname();

        /// <summary>
        ///     Gets the management group.
        /// </summary>
        /// <returns></returns>
        ManagementGroup GetManagementGroup();

        /// <summary>
        ///     Check Connections the status.
        /// </summary>
        /// <returns>OperationStatus</returns>
        OperationStatus ConnectionStatus();
    }
}