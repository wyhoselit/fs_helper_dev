using System;
using Foreshow.Helper.Model;
using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;

namespace Foreshow.Helper.SCOM.SDK
{
    public class SCOMHelper : ISCOMHelper
    {
        private readonly ManagementGroup _managementGroup;
        private readonly OperationStatus _scomHelperStatus = new OperationStatus {Status = true};

        public SCOMHelper(SCOMManagementServer managementServer)
        {
            try
            {
                _scomHelperStatus.Stopwatch.Reset();
                _scomHelperStatus.Stopwatch.Start();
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
                        Password =
                            managementServer.SecurePassword.IsNotNull()
                                ? managementServer.SecurePassword
                                : managementServer.Password.ToSecure()
                    };
                    _managementGroup = new ManagementGroup(mgConnectionSetting);
                }
                _scomHelperStatus.Stopwatch.Stop();
            }
            catch (ServerDisconnectedException sde)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Connection Failed.", sde);
                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Initialize Management Group Error", ex);
            }
        }

        public SCOMHelper(ManagementGroupConnectionSettings managementGroupConnection)
        {
            try
            {
                _scomHelperStatus.Stopwatch.Reset();
                _scomHelperStatus.Stopwatch.Start();
                _managementGroup = new ManagementGroup(managementGroupConnection);
                _scomHelperStatus.Stopwatch.Stop();
            }
            catch (ServerDisconnectedException sde)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Connection Failed.", sde);
                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Initialize Management Group Error", ex);
            }
        }

        public SCOMHelper(string managementServer)
        {
            try
            {
                _scomHelperStatus.Stopwatch.Reset();
                _scomHelperStatus.Stopwatch.Start();
                _managementGroup = new ManagementGroup(managementServer);
                _scomHelperStatus.Stopwatch.Stop();
            }
            catch (ServerDisconnectedException sde)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Connection Failed.", sde);
                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                _scomHelperStatus.Stopwatch.Stop();
                _scomHelperStatus = OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                _scomHelperStatus.Stopwatch.Stop();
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
            _scomHelperStatus.Stopwatch.Reset();
            _scomHelperStatus.Stopwatch.Start();
            _managementGroup = managementGroup;
            _scomHelperStatus.Stopwatch.Stop();
        }

        public OperationStatus ManagementGroupStatus
        {
            get { return _scomHelperStatus; }
        }

        public ManagementGroup GetManagementGroup()
        {
            return _managementGroup;
        }

        public OperationStatus GetManagementGroupname()
        {
            var optStatus = new OperationStatus {Status = true};
            optStatus.Stopwatch.Start();
            try
            {
                optStatus.OperationID = _managementGroup.Name;
                optStatus.Stopwatch.Stop();
                return optStatus;
            }
            catch (ServerDisconnectedException sde)
            {
                optStatus = OperationStatus.CreateFromException("Connection Failed.", sde);

                return optStatus;
                // Call custom method to prompt the user for credentials if needed.
            }
            catch (ServiceNotRunningException snr)
            {
                return OperationStatus.CreateFromException("Management SDK Service not Running.", snr);
            }
            catch (Exception ex)
            {
                optStatus.Stopwatch.Stop();
                _scomHelperStatus.Stopwatch = optStatus.Stopwatch;
                if (_managementGroup.IsNull()) return _scomHelperStatus;
                return OperationStatus.CreateFromException("Connect to Management Server Failed.", ex);
            }
        }

        public OperationStatus ConnectionStatus()
        {
            var optStatus = new OperationStatus {Status = true};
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