using Foreshow.Helper.Model.SCOM;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System.Collections.Generic;
using Foreshow.Helper.SCOM.Helper;

namespace Foreshow.Helper.SCOM.SDK
{
    public class MonitoringHelper : IMonitoringHelper
    {
        private readonly ManagementGroup _managementGroup;

        public MonitoringHelper(SCOMManagementServer managementServer)
        {
            _managementGroup = new SCOMHelper(managementServer).GetManagementGroup();
        }

        public MonitoringHelper(ManagementGroupConnectionSettings managementGroupConnection)
        {
            _managementGroup = new SCOMHelper(managementGroupConnection).GetManagementGroup();
        }

        public MonitoringHelper(string managementServer)
        {
            _managementGroup =
                                                    new SCOMHelper(managementServer).GetManagementGroup();
        }

        public MonitoringHelper(ManagementGroup managementGroup)
        {
            _managementGroup = managementGroup;
        }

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

        public HealthStateList GetHealthStateList(string searchClass = "")
        {

            HealthStateList healthStateList = new HealthStateList(searchClass);

            var monitoringObjects = GetMonitoringObjects(searchClass);

            foreach (var monitoringObject in monitoringObjects)
            {
                healthStateList.HealthStateViews.Add(monitoringObject.ToHealthStateView());
            }

            return healthStateList;
        }
  

        public List<MonitoringObject> GetMonitoringObjects(string searchClass = "")
        {
            ////http://msdn.microsoft.com/en-us/library/hh327670.aspx
            List<MonitoringObject> monitoringObjects = new List<MonitoringObject>();
            //SystemMonitoringClass
              
            var mpClasses = GetAllClasses(searchClass);

            foreach (var mpClass in mpClasses)
            {
                EnterpriseManagementObjectCriteria criteria = new EnterpriseManagementObjectCriteria(""//string.Format("HealthState='{0}'", (int)HealthState.Error)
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
    }
}