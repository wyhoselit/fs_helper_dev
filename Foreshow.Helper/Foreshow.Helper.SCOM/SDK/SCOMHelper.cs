using Foreshow.Helper.Model;
using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using System;

namespace Foreshow.Helper.SCOM.SDK
{
    public class SCOMHelper : ISCOMHelper
    {
        private readonly ManagementGroup _managementGroup;
        private OperationStatus _scomHelperStatus = new OperationStatus{Status = true};

        public OperationStatus ManagementGroupStatus {
            get { return _scomHelperStatus; }
        } 
        public SCOMHelper(SCOMManagementServer managementServer)
        {
            try
            {
                if (managementServer.Username.IsNull() || String.IsNullOrEmpty(managementServer.Username))
                {
                    _managementGroup = new ManagementGroup(managementServer.Server);
                }
                else
                {
                    var mgConnectionSetting = new ManagementGroupConnectionSettings(managementServer.Server)
                    {
                        Domain = managementServer.Domain,
                        UserName = managementServer.Username,
                        Password = managementServer.SecurePassword.IsNotNull() ? managementServer.SecurePassword : managementServer.Password.ToSecure()
                    };
                    _managementGroup = new ManagementGroup(mgConnectionSetting);
                }
            }
            catch (Exception ex)
            {
                _scomHelperStatus = OperationStatus.CreateFromException("Initialize Management Group Error", ex);
            }
        }

        public SCOMHelper(ManagementGroupConnectionSettings managementGroupConnection)
        {
            try
            {
                _managementGroup = new ManagementGroup(managementGroupConnection);
            }
            catch (Exception ex)
            {
                _scomHelperStatus = OperationStatus.CreateFromException("Initialize Management Group Error", ex);
            }
        }
        public SCOMHelper(string managementServer)
        {
            try
            {
                _managementGroup = new ManagementGroup(managementServer);
            }
            catch (Exception ex)
            {
                _scomHelperStatus = OperationStatus.CreateFromException("Initialize Management Group Error", ex);
            }
        }

        public SCOMHelper(ManagementGroup managementGroup)
        {
            if (managementGroup.IsNull())
            {
                _scomHelperStatus.Status = false;
                _scomHelperStatus.Message = "ManagementGroup is null";
            }

            _managementGroup = managementGroup;
        }

        public ManagementGroup GetManagementGroup()
        {
            return _managementGroup;
        }

        public OperationStatus GetManagementGroupname()
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                optStatus.OperationID = _managementGroup.Name;
                return optStatus;
            }
            catch (ServerDisconnectedException sde)
            {
                return OperationStatus.CreateFromException("Connection Failed.", sde);

                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                return OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                if (_managementGroup.IsNull()) return _scomHelperStatus;
                return OperationStatus.CreateFromException("Connect to Management Server Failed.", ex);
            }
        }

        public OperationStatus ConnectionStatus()
        {
            var optStatus = new OperationStatus() { Status = true };
            try
            {
                optStatus.OperationID = _managementGroup.Name;
                optStatus.Status = _managementGroup.IsConnected;

                return optStatus;
            }
            catch (ServerDisconnectedException sde)
            {
                return OperationStatus.CreateFromException("Connection Failed.", sde);

                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                return OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                if (_managementGroup.IsNull()) return _scomHelperStatus;
                return OperationStatus.CreateFromException("Connect to Management Server Failed.", ex);
            }
        }
    }
}