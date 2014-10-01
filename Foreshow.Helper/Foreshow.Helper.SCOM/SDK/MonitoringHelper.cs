using System.Threading.Tasks;
using Foreshow.Helper.Model;
using Foreshow.Helper.Model.SCOM;
using Foreshow.Helper.SCOM.Helper;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System.Collections.Generic;

namespace Foreshow.Helper.SCOM.SDK
{
    public class MonitoringHelper : IMonitoringHelper
    {
        private readonly ManagementGroup _managementGroup;
        private OperationStatus _monitoringHelperStatus = new OperationStatus {Status = true};

        public MonitoringHelper(SCOMManagementServer managementServer)
        {
            var scomHelper = new SCOMHelper(managementServer);
            _monitoringHelperStatus = scomHelper.ManagementGroupStatus;
            _managementGroup = scomHelper.GetManagementGroup();
        }

        public MonitoringHelper(ManagementGroupConnectionSettings managementGroupConnection)
        {
            var scomHelper = new SCOMHelper(managementGroupConnection);
            _monitoringHelperStatus = scomHelper.ManagementGroupStatus;
            _managementGroup = scomHelper.GetManagementGroup();
        }

        public MonitoringHelper(string managementServer)
        {
            var scomHelper = new SCOMHelper(managementServer);
            _monitoringHelperStatus = scomHelper.ManagementGroupStatus;
            _managementGroup =  scomHelper.GetManagementGroup();
        }

        public MonitoringHelper(ManagementGroup managementGroup)
        {
            if (managementGroup.IsNull())
            {
                _monitoringHelperStatus.Status = false;
                _monitoringHelperStatus.Message = "ManagementGroup is null";
            }
            _managementGroup = managementGroup;
        }

        public MonitoringHelper(SCOMManagementServer managemntServer, int timeout)
        {
            //http://stackoverflow.com/questions/4238345/asynchronously-wait-for-taskt-to-complete-with-timeout
        }
        /// <summary>
        /// Gets all classes.
        /// </summary>
        /// <param name="search">can input like sql query % _ .</param>
        /// <returns>IList of ManagementPackClass</returns>
        public IList<ManagementPackClass> GetAllClasses(string search = "")
        {
            IList<ManagementPackClass> mpClasses = new List<ManagementPackClass>();

            if (search.IsNotNull() && search != "")
            {
                //http://blogs.msdn.com/b/scplat/
                //http://blogs.msdn.com/b/scplat/archive/2011/02/14/using-sdk-criteria-for-querying-types.aspx
                //http://msdn.microsoft.com/en-us/library/hh352626.aspx

                //EnterpriseManagementObjectGenericPropertyName.DisplayName
                ManagementPackClassCriteria criteria = new ManagementPackClassCriteria(
                                                                                    "{1} LIKE '{0}'  OR {2} LIKE '{0}' ".FormatString(
                                                                                        search
                                                                                        , EnterpriseManagementObjectGenericPropertyName.DisplayName
                                                                                        , EnterpriseManagementObjectGenericPropertyName.Name
                                                                                    )
                                                                                    );
                mpClasses = _managementGroup.EntityTypes.GetClasses(criteria);
            }
            else
            {
                mpClasses = _managementGroup.EntityTypes.GetClasses();
            }

            return mpClasses;
        }

        /// <summary>
        /// Direct Gets the health state list.
        /// </summary>
        /// <param name="searchClass">can input like sql query % _ .</param>
        /// <returns>HealthStateList</returns>
        public HealthStateList GetHealthStateList(string searchClass = "")
        {
            var healthStateList = new HealthStateList(searchClass);

            var monitoringObjects = GetMonitoringObjects(searchClass);

            foreach (var monitoringObject in monitoringObjects)
            {
                healthStateList.HealthStateViews.Add(monitoringObject.ToHealthStateView());
            }

            return healthStateList;
        }

        /// <summary>
        /// Gets the monitoring objects.
        /// </summary>
        /// <param name="searchClass">can input like sql query % _ .</param>
        /// <returns>List of MonitoringObject</returns>
        public List<MonitoringObject> GetMonitoringObjects(string searchClass = "")
        {
            ////http://msdn.microsoft.com/en-us/library/hh327670.aspx
            var monitoringObjects = new List<MonitoringObject>();
            //SystemMonitoringClass

            var mpClasses = GetAllClasses(searchClass);

            foreach (var mpClass in mpClasses)
            {
                var criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                , mpClass);
                IObjectReader<MonitoringObject> moReader = _managementGroup.EntityObjects.GetObjectReader<MonitoringObject>(criteria, ObjectQueryOptions.Default);
                monitoringObjects.AddRange(moReader);
            }

            return monitoringObjects;
        }

        public List<PartialMonitoringObject> GetPartialMonitoringObjects(string searchClass = "")
        {
            //// http://msdn.microsoft.com/en-us/library/hh327706.aspx
            List<PartialMonitoringObject> partialMonitoringObjects = new List<PartialMonitoringObject>();

            var mpClasses = GetAllClasses(searchClass);

            foreach (var mpClass in mpClasses)
            {
                EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
                                                                                                                , mpClass);
                IObjectReader<PartialMonitoringObject> moReader = _managementGroup.EntityObjects.GetObjectReader<PartialMonitoringObject>(mpClass, ObjectQueryOptions.Default);
                partialMonitoringObjects.AddRange(moReader);
            }

            return partialMonitoringObjects;
        }

        public OperationStatus ManagementGroupStatus
        {
            get { return _monitoringHelperStatus; }
        }
    }
}