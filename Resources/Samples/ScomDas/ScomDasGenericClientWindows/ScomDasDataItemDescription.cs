/////// SUBSCRIPTIONS work with opcserver but not with opcfoundation. 
/////// Not sure if it will work with silverlight.  So its not being used in ProcessMonitor right now

/////// Windows app uses System.Timers.Timer for multithreading.
/////// Silverlight uses DispatcherTimer which is not multithreading, which might be an issue.  I might change this to System.Threading.Timer or browsertimer.

using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

using System.Collections.Generic;
using System.Diagnostics;

using GenericBinding;
using GenericBinding.Interfaces;

using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;

using System.Xml;
using System.Xml.Linq;
using System.IO;

namespace ScomDasGenericClient
{

    /// <summary>
    /// A Description of an available data item that could be bound to for process data items. The designer asks for Data Item 
    /// Descritptions to show as available objects in the data binding tree while doing configuration. DataItemDescriptions can
    /// describe folders, items or attributes.
    /// </summary>
    public class ScomDasDataItemDescription : IGenericDataItemDescription
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="parent"></param>
        public ScomDasDataItemDescription(ScomDasDataItemDescription parent, ManagementGroup mg, ScomDasGenericClient dataSource)
        {
            Parent = parent;
            _mg = mg;
            _dataSource = dataSource;

            FilterAttribute = "*";
            FilterFolder = "*";
            FilterTag = "*";

            GetSystemViewTypes();
        }

        // v2.5 
        private void GetSystemViewTypes()
        {
            // Microsoft.SystemCenter.EventViewType ==> not use
            // Microsoft.SystemCenter.UrlViewType
            viewCriteria = new MonitoringViewTypeCriteria("Name = 'Microsoft.SystemCenter.AlertViewType' or Name = 'Microsoft.SystemCenter.StateViewType' or Name='Microsoft.SystemCenter.PerformanceViewType' or Name='Microsoft.SystemCenter.DashboardViewType'");
            viewTypes = _mg.GetMonitoringViewTypes(viewCriteria);
            
            foreach (MonitoringViewType mvt in viewTypes)
            {
                switch (mvt.Name)
                {
                    case "Microsoft.SystemCenter.AlertViewType":
                        AlertViewId = mvt.Id;
                        break;
                    case "Microsoft.SystemCenter.StateViewType":
                        StateViewId = mvt.Id;
                        break;
                    case "Microsoft.SystemCenter.PerformanceViewType":
                        PerfViewId = mvt.Id;
                        break;
                    case "Microsoft.SystemCenter.DashboardViewType":
                        DashboardViewId = mvt.Id;
                        break;
                }
            }
        }

        #region Properties


        ManagementGroup _mg = null;

        ReadOnlyCollection<MonitoringViewType> viewTypes = null;
        MonitoringViewTypeCriteria viewCriteria = null;

        Guid AlertViewId = new Guid();
        Guid StateViewId = new Guid();
        Guid PerfViewId = new Guid();
        Guid DashboardViewId = new Guid();


        /// <summary>
        /// Our parent data source
        /// </summary>
        ScomDasGenericClient _dataSource = null;


        /// <summary>
        /// List of child or sub items
        /// </summary>
        List<IGenericDataItemDescription> _items = new List<IGenericDataItemDescription>();

        public List<IGenericDataItemDescription> Items
        {
            get { return _items; }
        }

        /// <summary>
        /// Our parent description if we are nested
        /// </summary>
        public IGenericDataItemDescription Parent { get; set; }

        public string[] fullpathSplit { get; set; }
        public string[] fulldescSplit { get; set; }

        /// <summary>
        /// The string identifier of this node
        /// </summary>
        public string PathPart { get; set; }

        /// <summary>
        /// True if we have sub folders
        /// </summary>
        public bool HasChildren { get; set; }

        /// <summary>
        /// True if the item we are describing can be bound to
        /// </summary>
        public bool IsBindable { get; set; }

        /// <summary>
        /// A description of this item
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The text to disply to the user for this item
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// A filter to apply when providing a list of attributes
        /// </summary>
        public string FilterAttribute { get; set; }

        /// <summary>
        /// A filter to apply when providing a list of folders
        /// </summary>
        public string FilterFolder { get; set; }

        /// <summary>
        /// A list to apply when providing a list of tags
        /// </summary>
        public string FilterTag { get; set; }

        #endregion


        /// <summary>
        /// Browse for items within the datasource
        /// </summary>
        public List<IGenericDataItemDescription> Browse()
        {
            return Browse(0, int.MaxValue);
        }

        /// <summary>
        /// Browse for items within the datasource
        /// </summary>
        public List<IGenericDataItemDescription> Browse(int startPosition, int numberOfItems)
        {
            // if we could have more than 1000 propertieds we could implement paging by returning
            // only values between startPosition and startPosition+numberOfItems
            
            if (this.Parent == null) // we're at root
                return SetRootFolders();

            if (!this.PathPart.Contains(@"\")) // this's an impossible condition
                return null;

            List<IGenericDataItemDescription> _list = null;

            this.fullpathSplit = this.PathPart.Split(@"\".ToCharArray());

            if (this.Description.Contains("perfView"))
            {
                this.fulldescSplit = this.Description.Split(@"\".ToCharArray());

                _list = GetServers();
            }
            else if (this.Description.Contains("dashboardView"))
            {
                this.fulldescSplit = this.Description.Split(@"\".ToCharArray());
                _list = GetDashboardPanels();
            }
            else
            {
                switch (this.Description)
                {
                    case "Server":
                        this.fulldescSplit = this.Parent.Description.Split(@"\".ToCharArray());
                        _list = GetPerObjects();
                        break;
                    case "Object":
                        this.fulldescSplit = this.Parent.Parent.Description.Split(@"\".ToCharArray());
                        _list = GetPerCounters();
                        break;
                    case "Counter":
                        this.fulldescSplit = this.Parent.Parent.Parent.Description.Split(@"\".ToCharArray());
                        _list = GetPerInstance();
                        break;
                    case "Instance": // DataItems are Available Attributes
                        _list = _items;
                        break;
                    case "AlertView": // DataItems are Available Attributes
                        _list = _items;
                        break;
                    case "StateView": // DataItems are Available Attributes  StateProperties
                        _list = _items;
                        break;
                    case "AlertProperties": // DataItems are Available Attributes
                        _list = _items;
                        break;
                    case "StateProperties": // DataItems are Available Attributes 
                        _list = _items;
                        break;
                    case "alertView":
                        _list = GetAlertStateView(true);
                        break;
                    case "stateView": 
                        _list = GetAlertStateView(false);
                        break;
                    default:
                        _list = SetOtherFolders();
                        break;
                }
            }
            return _list;
        }

        private List<IGenericDataItemDescription> GetAlertStateView(bool alertView)
        {
            string displayname="StateView";
            string description = "StateView";
            string displayname2 = "StateProperties";
            string description2 = "StateProperties";
            string displayname3 = "StateCount";
            string description3 = "StateCount"; 

            if (alertView)
            {
                displayname = "AlertView";
                description = "AlertView";
                displayname2 = "AlertProperties";
                description2 = "AlertProperties";
                displayname3 = "AlertCount";
                description3 = "AlertCount";
            }

            string viewname = this.DisplayName;
            viewname = viewname.Substring(viewname.IndexOf(")")+2);


            ScomDasDataItemDescription desc1 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc1.HasChildren = false;
            desc1.IsBindable = true;
            desc1.DisplayName = displayname;
            desc1.PathPart = PathPart + @"\" + desc1.DisplayName;
            desc1.Description = description;

            ScomDasDataItemDescription desc2 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc2.HasChildren = false;
            desc2.IsBindable = true;
            desc2.DisplayName = displayname2;
            desc2.PathPart = PathPart + @"\" + desc2.DisplayName;
            desc2.Description = description2;

            ScomDasDataItemDescription desc5 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc5.HasChildren = false;
            desc5.IsBindable = true;
            desc5.DisplayName = displayname3;
            desc5.PathPart = PathPart + @"\" + desc5.DisplayName;
            desc5.Description = description3;

            ScomDasDataItemDescription desc3 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc3.HasChildren = false;
            desc3.IsBindable = true;
            desc3.DisplayName = "ViewName";
            desc3.PathPart = PathPart + @"\" + desc3.DisplayName + "|" + viewname;
            desc3.Description = "ViewName";

            IGenericDataItemDescription parentDataItem = this.Parent;
            string viewpath = null;

            while (parentDataItem !=null)
            {
                if (string.IsNullOrEmpty(viewpath))
                    viewpath = parentDataItem.DisplayName + "/";
                else
                    viewpath = parentDataItem.DisplayName + "/" + viewpath;
                parentDataItem = parentDataItem.Parent;

            }

            ScomDasDataItemDescription desc4 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc4.HasChildren = false;
            desc4.IsBindable = true;
            desc4.DisplayName = "ViewPath";
            desc4.PathPart = PathPart + @"\" + desc4.DisplayName + "|" + viewpath;
            desc4.Description = "ViewPath";

            _items.Add(desc1);
            _items.Add(desc2);
            _items.Add(desc3);
            _items.Add(desc4);
            _items.Add(desc5);

            if (!alertView)
            {
                ScomDasDataItemDescription desc6 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc6.HasChildren = false;
                desc6.IsBindable = true;
                desc6.DisplayName = "StateHealthy";
                desc6.PathPart = PathPart + @"\" + desc6.DisplayName;
                desc6.Description = description;
                _items.Add(desc6);

                ScomDasDataItemDescription desc7 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc7.HasChildren = false;
                desc7.IsBindable = true;
                desc7.DisplayName = "StateGray";
                desc7.PathPart = PathPart + @"\" + desc7.DisplayName;
                desc7.Description = description;
                _items.Add(desc7);

                ScomDasDataItemDescription desc8 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc8.HasChildren = false;
                desc8.IsBindable = true;
                desc8.DisplayName = "StateCritical";
                desc8.PathPart = PathPart + @"\" + desc8.DisplayName;
                desc8.Description = description;
                _items.Add(desc8);

                ScomDasDataItemDescription desc9 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc9.HasChildren = false;
                desc9.IsBindable = true;
                desc9.DisplayName = "StateWarning";
                desc9.PathPart = PathPart + @"\" + desc9.DisplayName;
                desc9.Description = description;
                _items.Add(desc9);

                ScomDasDataItemDescription desc10 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc10.HasChildren = false;
                desc10.IsBindable = true;
                desc10.DisplayName = "StateMaintenance";
                desc10.PathPart = PathPart + @"\" + desc10.DisplayName;
                desc10.Description = description;
                _items.Add(desc10);

                ScomDasDataItemDescription desc11 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc11.HasChildren = false;
                desc11.IsBindable = true;
                desc11.DisplayName = "StateNotMonitor";
                desc11.PathPart = PathPart + @"\" + desc11.DisplayName;
                desc11.Description = description;
                _items.Add(desc11);

            }

            List<IGenericDataItemDescription> list = _items.OrderBy(x => x.DisplayName).ToList();
            return list;

        }

        // v2.5
        private List<IGenericDataItemDescription> SetOtherFolders()
        {
            string s = this.fullpathSplit[this.fullpathSplit.Length - 1];
             ReadOnlyCollection<MonitoringFolder> folders = _mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='"+ s +"'"));
            
            if (folders.Count == 0)
                 return null;
            MonitoringHierarchyNode<MonitoringFolder> mhn = _mg.GetMonitoringFolderHierarchy(folders[0]);
            setViews(mhn, false);
            setFolders(mhn);
            return _items;
        }

        private List<IGenericDataItemDescription> SetOtherFolder()
        {
            string directoryString = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
                + @"\Mobiform Software\StatusServerConfig";
            //string fileString = directoryString + @"\fsscomdas.xml";
            string fileString = directoryString + @"\" + this._dataSource.DisplayName + @".xml";


            XElement root = XElement.Load(fileString);

            string s = this.fullpathSplit[this.fullpathSplit.Length-1];

            var theNodes = from node in root.Descendants()
                           where (string)node.Element("Name") == s
                           select node;

            var nodes = from sub in theNodes.Elements()
                        where (sub.Name == "View" || sub.Name == "Folder")
                        select sub;

            foreach (XElement n in nodes)
            {
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);               

                if (n.Name.ToString() == "View")
                {
                    if (n.Attribute("TypeID").Value == "Alert" || n.Attribute("TypeID").Value == "State")
                    {
                        desc.IsBindable = true;
                        desc.HasChildren = false; 
                    }
                    else if (n.Attribute("TypeID").Value == "Perf")
                    {
                        desc.IsBindable = false;
                        desc.HasChildren = true;
                    }
                }

                if (n.Name.ToString() == "Folder") 
                {
                    desc.IsBindable = false;
                    desc.HasChildren = (n.Attribute("ChildNodes").Value == "True");
                }

                desc.DisplayName = n.Attribute("DisplayName").Value;
                desc.Description = n.Attribute("DisplayName").Value;
                desc.PathPart = PathPart + @"\" + n.Element("Name").Value;
                _items.Add(desc);

            } // end for
            return _items;
        }

           private void GetPerformanceCounterValue()
        {
            ScomDasDataItemDescription desc = null;
            string DisplayName = "";
            for (int i = 1; i < 7; i++)
            {
                desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                switch (i)
                {
                    case 1:
                        DisplayName = "Counter Name";
                        break;
                    case 2:
                        DisplayName = "Description";
                        break;
                    case 3:
                        DisplayName = "Last Sampled Value";
                        break;
                    case 4:
                        DisplayName = "Object Full Name";
                        break;
                    case 5:
                        DisplayName = "Time Added";
                        break;
                    case 6:
                        DisplayName = "Time Sampled";
                        break;
                }
                desc.HasChildren = false;
                desc.IsBindable = true;
                desc.DisplayName = DisplayName;
                desc.PathPart = PathPart + @"\" + DisplayName;
                _items.Add(desc);
            } //end for
        }

        private void GetPerformanceCounter(MonitoringObject mObject)
        {
            ReadOnlyCollection<MonitoringPerformanceData> PerformanceData = mObject.GetMonitoringPerformanceData();
            if (PerformanceData.Count>0)
            {
                foreach (MonitoringPerformanceData perfData in PerformanceData)
                {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc.HasChildren = false;
                        desc.IsBindable = false;
                        desc.DisplayName = perfData.ObjectName + @"_" + perfData.CounterName;
                        desc.PathPart = PathPart + @"\" + desc.DisplayName;
                        _items.Add(desc);
                }
            }
        }


        /// <summary>
        /// To list Counters by ClassName and Object Path
        /// </summary>
        /// <param name="ClassName"></param>
        /// <param name="ObjectPath"></param>
        private void GetCounterList(string ClassName, string ObjectPath)
        {
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name='" + ClassName + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = _mg.GetMonitoringClasses(classCriteria);
            MonitoringObjectGenericCriteria ObjectCriteria = new MonitoringObjectGenericCriteria("Path='" + ObjectPath + "'");
            // There should only be one item in the monitoringObjects collection.
            ReadOnlyCollection<MonitoringObject> monitoringObjects = _mg.GetMonitoringObjects(ObjectCriteria, monitoringClasses[0]);
            if (monitoringObjects.Count > 0)
            {
                GetPerformanceCounter(monitoringObjects[0]);
            }
        }
        /// <summary>
        /// To list Counters by ClassName, Object Path and Object DisplayName
        /// </summary>
        /// <param name="ClassName"></param>
        /// <param name="ObjectPath"></param>
        /// <param name="DisplayName"></param>
        private void GetCounterList(string ClassName, string ObjectPath, string DisplayName)
        {
            if (DisplayName.Contains(@";")) //for SQL instance ONLY
            {
                string[] displayname = DisplayName.Split(@";".ToCharArray());
                DisplayName = displayname[1];
            }
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name='" + ClassName + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = _mg.GetMonitoringClasses(classCriteria);
            MonitoringObjectGenericCriteria ObjectCriteria = new MonitoringObjectGenericCriteria("Path LIKE '" + ObjectPath + "%' and DisplayName='" + DisplayName + "'");
            // There should only be one item in the monitoringObjects collection.
            ReadOnlyCollection<MonitoringObject> monitoringObjects = _mg.GetMonitoringObjects(ObjectCriteria, monitoringClasses[0]);
            if (monitoringObjects.Count > 0)
            {
                GetPerformanceCounter(monitoringObjects[0]);
            }
        }

        private void GetRelatedObjectForSQLServer(string ClassName, string ObjectPath, string DisplayName)
        {
            if (DisplayName.Contains(@";")) //for SQL instance ONLY
            {
                string[] displayname = DisplayName.Split(@";".ToCharArray());
                DisplayName = displayname[1];
            }
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name='" + ClassName + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = _mg.GetMonitoringClasses(classCriteria);
            MonitoringObjectGenericCriteria ObjectCriteria = new MonitoringObjectGenericCriteria("Path LIKE '" + ObjectPath + "%' and DisplayName='" + DisplayName + "'");
            // There should only be one item in the monitoringObjects collection.
            ReadOnlyCollection<MonitoringObject> monitoringObjects = _mg.GetMonitoringObjects(ObjectCriteria, monitoringClasses[0]);
            if (monitoringObjects.Count > 0)
            {
                ReadOnlyCollection<MonitoringObject> relatedMonitoringObjects = monitoringObjects[0].GetRelatedMonitoringObjects();
                if (relatedMonitoringObjects.Count > 0)
                {
                    ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                    desc.HasChildren = true;
                    desc.IsBindable = false;
                    desc.DisplayName = relatedMonitoringObjects[0].DisplayName;
                    desc.PathPart = PathPart + @"\" + relatedMonitoringObjects[0].DisplayName;
                    _items.Add(desc);
                }
            }
        }
        private void GetRelatedObjectCounterListForSQLServer(string ClassName, string ObjectPath, string DisplayName)
        {
            if (DisplayName.Contains(@";")) //for SQL instance ONLY. ex.  "MSSQLSERVER;master"
            {
                string[] displayname = DisplayName.Split(@";".ToCharArray());
                DisplayName = displayname[1];
            }
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name='" + ClassName + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = _mg.GetMonitoringClasses(classCriteria);
            MonitoringObjectGenericCriteria ObjectCriteria = new MonitoringObjectGenericCriteria("Path LIKE '" + ObjectPath + "%' and DisplayName='" + DisplayName + "'");
            // There should only be one item in the monitoringObjects collection.
            ReadOnlyCollection<MonitoringObject> monitoringObjects = _mg.GetMonitoringObjects(ObjectCriteria, monitoringClasses[0]);
            if (monitoringObjects.Count > 0)
            {
                ReadOnlyCollection<MonitoringObject> relatedMonitoringObjects = monitoringObjects[0].GetRelatedMonitoringObjects();
                if (relatedMonitoringObjects.Count > 0)
                {
                    foreach (MonitoringPerformanceData perfData in relatedMonitoringObjects[0].GetMonitoringPerformanceData())
                    {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc.HasChildren = false;
                        desc.IsBindable = false;
                        desc.DisplayName = perfData.ObjectName + @"_" + perfData.CounterName;
                        desc.PathPart = PathPart + @"\" + desc.DisplayName;
                        _items.Add(desc);
                    }
                }
            }
        }

        private List<IGenericDataItemDescription> GetPerInstance()
        {
            //[0]perfView/[1]classCriteria/[2]objectName/[3]counterName/[4]targetName
            //  perfView/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList

            string strClass = this.fulldescSplit[1];
            string serverPath = this.fullpathSplit[this.fullpathSplit.Length - 3];
            string objName = this.fullpathSplit[this.fullpathSplit.Length - 2];
            string counterName = this.fullpathSplit[this.fullpathSplit.Length - 1];

            string instanceName = this.fulldescSplit[4];
            string targetGroupName = this.fulldescSplit[5];
            string ruleList = "";

            if (!string.IsNullOrEmpty(this.fulldescSplit[6]))
                ruleList = GetRuleList(this.fulldescSplit[6]);

            string oldPerfCriteria = GetPerfCriteriaString(objName, counterName, instanceName, ruleList);
            string strPerfCriteria = "";
            if (oldPerfCriteria != "")
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "' AND " + oldPerfCriteria;
            else
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "'";

            MonitoringPerformanceDataReader mpdataReader = GetMoPerfDataReader(targetGroupName, strPerfCriteria, strClass);

            List<string> instancelist = new List<string>();
            while (mpdataReader.Read())
            {
                MonitoringPerformanceData mpdata = mpdataReader.GetMonitoringPerformanceData();
                ScomDasDataItemDescription desc1 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc1.HasChildren = false;
                desc1.IsBindable = true;
                if (String.IsNullOrEmpty(mpdata.InstanceName))
                    desc1.DisplayName = "Value";
                else
                    desc1.DisplayName = mpdata.InstanceName;
                desc1.PathPart = PathPart + @"\" + desc1.DisplayName;
                desc1.Description = "Instance";

                string displayName = "";
                string description = "";
                string value = "";
                for (int i = 0; i < 10; i++)
                {
                    switch (i)
                    {
                        case 0:
                            if (String.IsNullOrEmpty(mpdata.InstanceName))
                                displayName = "Value";
                            else
                                displayName = mpdata.InstanceName;
                            break;
                        case 1:
                            displayName = "TimeAdded";
                            value = mpdata.MonitoringObjectPath;
                            break;
                        case 2:
                            displayName = "TimeSampled";
                            value = mpdata.MonitoringObjectPath;
                            break;
                        case 3:
                            displayName = "PathName";
                            value = mpdata.MonitoringObjectPath;
                            break;
                        case 4:
                            displayName = "ObjectName";
                            value = mpdata.ObjectName;
                            break;
                        case 5:
                            displayName = "CounterName";
                            value = mpdata.CounterName;
                            break;
                        case 6:
                            displayName = "InstanceName";
                            value = mpdata.InstanceName;
                            break;
                        case 7:
                            displayName = "PerfCounterName";
                            value = mpdata.ObjectName + ";" + mpdata.CounterName;
                            break;
                        case 8:
                            displayName = "RuleDisplayName";
                            value = mpdata.MonitoringRuleDisplayName;
                            break;
                        case 9:
                            displayName = "RuleDescription";
                            value = mpdata.MonitoringRuleDescription;
                            break;
                    }

                    ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                    if (i == 0)
                    {
                        displayName = "Instance|" + displayName;
                        description = "Instance";
                        desc.PathPart = PathPart + @"\" + displayName;
                    }
                    else
                    {
                        description = displayName;
                        desc.PathPart = PathPart + @"\" + displayName + "|" + value;
                    }

                    desc.HasChildren = false;
                    desc.IsBindable = true;
                    desc.DisplayName = "(" + i + ") " + displayName;
                    desc.Description = description;

                    /// mod for 2.6.0926.02
                    ///if (!instancelist.Contains(displayName))
                    ///{
                        instancelist.Add(displayName);
                        _items.Add(desc);
                    ///}
                } //end for
            }

            List<IGenericDataItemDescription> _list = _items.OrderBy(x => x.DisplayName).ToList();
            return _list;
        }

        // V2.6 GetPerCounters
        private List<IGenericDataItemDescription> GetPerCounters()
        {
            //  perfView/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList

            string viewName = this.fullpathSplit[this.fullpathSplit.Length - 3];
            string serverPath = this.fullpathSplit[this.fullpathSplit.Length - 2];
            string strClass = this.fulldescSplit[1];
            string objName = this.fullpathSplit[this.fullpathSplit.Length - 1];
            //string objName = this.fulldescSplit[2];
            string counterName = this.fulldescSplit[3];
            string instanceName = this.fulldescSplit[4];
            string targetGroupName = this.fulldescSplit[5];
   
            string ruleList = "";

            if (!string.IsNullOrEmpty(this.fulldescSplit[6]))
                ruleList = GetRuleList(this.fulldescSplit[6]);

            string oldPerfCriteria = GetPerfCriteriaString(objName, counterName, instanceName, ruleList);
            string strPerfCriteria = "";
            if (oldPerfCriteria != "")
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "' AND " + oldPerfCriteria;
            else
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "'";

            MonitoringPerformanceDataReader mpdataReader = GetMoPerfDataReader(targetGroupName, strPerfCriteria, strClass);

            List<string> counterlist = new List<string>();
            while (mpdataReader.Read())
            {
                MonitoringPerformanceData mpdata = mpdataReader.GetMonitoringPerformanceData();
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc.HasChildren = true;
                desc.IsBindable = false;
                desc.DisplayName = mpdata.CounterName;
                desc.PathPart = PathPart + @"\" + desc.DisplayName;
                desc.Description = "Counter";
                if (!counterlist.Contains(desc.DisplayName))
                {
                    counterlist.Add(desc.DisplayName);
                    _items.Add(desc);
                }
            }

            List<IGenericDataItemDescription> _list = _items.OrderBy(x => x.DisplayName).ToList();
            return _list;
        }
        private void SetPerCounters(ReadOnlyCollection<PartialMonitoringObject> pMOs, MonitoringPerformanceDataCriteria mPerfDataCriteria)
        {
            List<string> objlist = new List<string>();
            foreach (PartialMonitoringObject pmo in pMOs)
            {
                ReadOnlyCollection<MonitoringPerformanceData> PerformanceData =
                    PerformanceData = pmo.GetMonitoringPerformanceData(mPerfDataCriteria);

                if (PerformanceData.Count > 0)
                {
                    foreach (MonitoringPerformanceData mpd in PerformanceData)
                    {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc.HasChildren = true;
                        desc.IsBindable = false;
                        desc.DisplayName = mpd.CounterName;
                        desc.PathPart = PathPart + @"\" + desc.DisplayName;
                        desc.Description = "Counter";
                        if (!objlist.Contains(desc.DisplayName))
                        {
                            objlist.Add(desc.DisplayName);
                            _items.Add(desc);
                        }
                    }
                }
                # region relatedObjects
                ReadOnlyCollection<PartialMonitoringObject> partialRelatedObjects = pmo.GetRelatedPartialMonitoringObjects();
                if (partialRelatedObjects.Count > 0)
                {
                    foreach (PartialMonitoringObject relatedObject in partialRelatedObjects)
                    {
                        ReadOnlyCollection<MonitoringPerformanceData> PerformanceData2 =
                            PerformanceData2 = relatedObject.GetMonitoringPerformanceData(mPerfDataCriteria);

                        if (PerformanceData2.Count > 0)
                        {
                            foreach (MonitoringPerformanceData mpd in PerformanceData2)
                            {
                                ScomDasDataItemDescription desc2 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                                desc2.HasChildren = true;
                                desc2.IsBindable = false;
                                desc2.DisplayName = mpd.CounterName;
                                desc2.PathPart = PathPart + @"\" + desc2.DisplayName;
                                desc2.Description = "Counter";
                                if (!objlist.Contains(desc2.DisplayName))
                                {
                                    objlist.Add(desc2.DisplayName);
                                    _items.Add(desc2);
                                }
                            }
                        }
                    }
                }
                # endregion relatedObjects
            } // end for MonitoringObject
        }

        // V2.6 / QC: 2012/08/27
        private List<IGenericDataItemDescription> GetPerObjects()
        {
            //[0]perfView/[1]classCriteria/[2]objectName/[3]counterName/[4]targetName
            //  perfView/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList

            string viewName = this.fullpathSplit[this.fullpathSplit.Length - 2];
            string serverPath = this.fullpathSplit[this.fullpathSplit.Length - 1];

            string strClass = this.fulldescSplit[1];
            string objName = this.fulldescSplit[2];
            string counterName = this.fulldescSplit[3];
            string instanceName = this.fulldescSplit[4];
            string targetGroupName = this.fulldescSplit[5];
            string ruleList = "";

            if (!string.IsNullOrEmpty(this.fulldescSplit[6]))
                ruleList = GetRuleList(this.fulldescSplit[6]);

            string oldPerfCriteria = GetPerfCriteriaString(objName, counterName, instanceName, ruleList);
            string strPerfCriteria = "";
            if (oldPerfCriteria != "")
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "' AND " + oldPerfCriteria;
            else
                strPerfCriteria = "MonitoringObjectPath = '" + serverPath + "'";

            MonitoringPerformanceDataReader mpdataReader = GetMoPerfDataReader(targetGroupName, strPerfCriteria, strClass);

            List<string> objlist = new List<string>();
            while (mpdataReader.Read())
            {
                MonitoringPerformanceData mpdata = mpdataReader.GetMonitoringPerformanceData();
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);

                desc.HasChildren = true;
                desc.IsBindable = false;
                desc.DisplayName = mpdata.ObjectName;
                desc.PathPart = PathPart + @"\" + desc.DisplayName;
                desc.Description = "Object";
                if (!objlist.Contains(desc.DisplayName))
                {
                    objlist.Add(desc.DisplayName);
                    _items.Add(desc);
                }
            }

            List<IGenericDataItemDescription> _list = _items.OrderBy(x => x.DisplayName).ToList();
            return _list;
        }
        private void SetPerObjects(ReadOnlyCollection<PartialMonitoringObject> pMOs, MonitoringPerformanceDataCriteria mPerfDataCriteria)
        {
            List<string> objlist = new List<string>();
            foreach (PartialMonitoringObject pmo in pMOs)
            {
                ReadOnlyCollection<MonitoringPerformanceData> PerformanceData =
                    PerformanceData = pmo.GetMonitoringPerformanceData(mPerfDataCriteria);

                if (PerformanceData.Count > 0)
                {
                    foreach (MonitoringPerformanceData mpd in PerformanceData)
                    {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc.HasChildren = true;
                        desc.IsBindable = false;
                        desc.DisplayName = mpd.ObjectName;
                        desc.PathPart = PathPart + @"\" + desc.DisplayName;
                        desc.Description = "Object";
                        if (!objlist.Contains(desc.DisplayName))
                        {
                            objlist.Add(desc.DisplayName);
                            _items.Add(desc);
                        }
                    }
                }
                # region relatedObjects
                ReadOnlyCollection<PartialMonitoringObject> partialRelatedObjects = pmo.GetRelatedPartialMonitoringObjects();
                if (partialRelatedObjects.Count > 0)
                {
                    foreach (PartialMonitoringObject relatedObject in partialRelatedObjects)
                    {
                        ReadOnlyCollection<MonitoringPerformanceData> PerformanceData2 =
                            PerformanceData2 = relatedObject.GetMonitoringPerformanceData(mPerfDataCriteria);

                        if (PerformanceData2.Count > 0)
                        {
                            foreach (MonitoringPerformanceData mpd in PerformanceData2)
                            {
                                ScomDasDataItemDescription desc2 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                                desc2.HasChildren = true;
                                desc2.IsBindable = false;
                                desc2.DisplayName = mpd.ObjectName;
                                desc2.PathPart = PathPart + @"\" + desc2.DisplayName;
                                desc2.Description = "Object";
                                if (!objlist.Contains(desc2.DisplayName))
                                {
                                    objlist.Add(desc2.DisplayName);
                                    _items.Add(desc2);
                                }
                            }
                        }
                    }
                }
                # endregion relatedObjects
            } // end for MonitoringObject
        }

        // v 2.6  / QC: 2012/08/27
        private List<IGenericDataItemDescription> GetServers()
        {
            string viewName = this.fullpathSplit[this.fullpathSplit.Length - 1];
            // fulldesc:
            // perfView/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList(with a ; to split rules)

            string strClass = this.fulldescSplit[1];
            string objName = this.fulldescSplit[2];
            string counterName = this.fulldescSplit[3];
            string instanceName = this.fulldescSplit[4];
            string targetGroupName = this.fulldescSplit[5];
            string ruleList = "";

            if (!string.IsNullOrEmpty(this.fulldescSplit[6]))
                ruleList = GetRuleList(this.fulldescSplit[6]);


            string strPerfCriteria = GetPerfCriteriaString(objName, counterName, instanceName, ruleList);

            MonitoringPerformanceDataReader mpdataReader = GetMoPerfDataReader(targetGroupName, strPerfCriteria, strClass);

            List<string> serverlist = new List<string>();
            List<string> counterlist = new List<string>();
            while (mpdataReader.Read())
            {
                MonitoringPerformanceData mpdata = mpdataReader.GetMonitoringPerformanceData();
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc.HasChildren = true;
                desc.IsBindable = false;
                desc.DisplayName = mpdata.MonitoringObjectPath;
                desc.PathPart = PathPart + @"\" + desc.DisplayName;
                desc.Description = "Server";
                if (!serverlist.Contains(desc.DisplayName))
                {
                    serverlist.Add(desc.DisplayName);
                    _items.Add(desc);
                }

                ScomDasDataItemDescription desc1 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc1.HasChildren = false;
                desc1.IsBindable = true;
                string ObjectCounter = mpdata.ObjectName.ToSafeString() + @"\" + mpdata.CounterName.ToSafeString();
                desc1.DisplayName = "TopN by " + ObjectCounter;
                desc1.PathPart = PathPart + @"\TopN|" + ObjectCounter;
                desc1.Description = "TopN";
                if (!counterlist.Contains(ObjectCounter))
                {
                    counterlist.Add(ObjectCounter);
                    _items.Add(desc1);
                }
            }

            List<IGenericDataItemDescription> list = _items.OrderBy(x => x.DisplayName).ToList();

            //List<IGenericDataItemDescription> list2 = _items.Select(i => new { i.HasChildren, i.IsBindable, i.DisplayName, i.PathPart, i.Description })
            //    .Distinct().OrderByDescending(i => i.DisplayName).Cast<IGenericDataItemDescription>().ToList();

            return list;
        }

        private string GetRuleList(string p)
        {
            string ruleList = "";
            if (p.Contains(";"))
            {
                string[] ruleListSplit = p.Split(@";".ToCharArray());
                foreach (string rule in ruleListSplit)
                {
                    if (string.IsNullOrEmpty(ruleList))
                        ruleList = " MonitoringRuleId = '" + rule + "'";
                    else
                        ruleList = ruleList + " or  MonitoringRuleId = '" + rule + "'";
                }
            }
            else
                ruleList = " MonitoringRuleId = '" + p + "'";

            return ruleList;
        }

        private MonitoringPerformanceDataReader GetMoPerfDataReader(string targetGroupName, string strPerfCriteria, string strClass)
        {
            MonitoringPerformanceDataReader mpdataReader = null;

            # region PerformanceDataCriteria

            MonitoringPerformanceDataCriteria perfCriteria = null;
            try
            {
                if (!String.IsNullOrEmpty(strPerfCriteria))
                    perfCriteria = new MonitoringPerformanceDataCriteria(strPerfCriteria);
            }
            catch (Exception ex)
            { LogUtility.LogMessage(ex.Message + "  GetServer: perfCriteria: " + strPerfCriteria); }

            # endregion PerformanceDataCriteria

            MonitoringClass mclass = GetClass(strClass);
            if (string.IsNullOrEmpty(targetGroupName))
            {
                if (mclass != null)
                {
                    if (perfCriteria != null)
                        mpdataReader = _mg.GetMonitoringPerformanceDataReader(perfCriteria, mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);
                    else
                    { mpdataReader = _mg.GetMonitoringPerformanceDataReader(mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive); }
                }
                else
                {
                    if (perfCriteria != null)
                        mpdataReader = _mg.GetMonitoringPerformanceDataReader(perfCriteria);
                }
            }
            else // based on Target Group targetGroup
            {
                MonitoringObjectGroup moGroup = GetGroup(targetGroupName);
                if (moGroup == null)
                    return null;
                if (mclass != null)
                {
                    if (perfCriteria != null)
                        mpdataReader = moGroup.GetMonitoringPerformanceDataReader(perfCriteria, mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);
                    else
                    { mpdataReader = moGroup.GetMonitoringPerformanceDataReader(mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive); }
                }
                else
                {
                    if (perfCriteria != null)
                        mpdataReader = moGroup.GetMonitoringPerformanceDataReader(perfCriteria);
                }
            }
            return mpdataReader;
        }

        private string GetPerfCriteriaString(string objName, string counterName, string instanceName, string ruleList)
        {
            string strPerfCriteria = "";
            if (objName != "")
            {
                string equation1 = " = ";
                if (objName.Contains("%"))
                    equation1 = " LIKE ";
                strPerfCriteria = "ObjectName" + equation1 + "'" + objName + "'";
            }
            if (counterName != "")
            {
                string equation2 = " = ";
                if (counterName.Contains("%"))
                    equation2 = " LIKE ";
                if (String.IsNullOrEmpty(strPerfCriteria))
                    strPerfCriteria = "CounterName" + equation2 + "'" + counterName + "'";
                else
                    strPerfCriteria = strPerfCriteria + " AND CounterName" + equation2 + "'" + counterName + "'";
            }

            if (instanceName != "")
            {
                string equation3 = " = ";
                if (instanceName.Contains("%"))
                    equation3 = " LIKE ";
                if (String.IsNullOrEmpty(strPerfCriteria))
                    strPerfCriteria = "InstanceName" + equation3 + "'" + instanceName + "'";
                else
                    strPerfCriteria = strPerfCriteria + " AND InstanceName" + equation3 + "'" + instanceName + "'";
            }

            if (ruleList != "")
            {
                if (String.IsNullOrEmpty(strPerfCriteria))
                    strPerfCriteria = ruleList;
                else
                    strPerfCriteria = strPerfCriteria + " AND " + ruleList;
            }

            return strPerfCriteria;
        }

        private MonitoringClass GetClass(string id)
        {
            try
            {
                ReadOnlyCollection<MonitoringClass> mClasses = _mg.GetMonitoringClasses(
                    new MonitoringClassCriteria("Id = '" + id + "'"));

                if (mClasses.Count == 0)
                    return null;
                else
                    return mClasses[0];
            }
            catch
            {
                return null;
            }
        }
        private MonitoringObjectGroup GetGroup(string p)
        {
            bool isGroupName = true; // is not Guid
            if (p.Contains("$MPElement[Name"))
            {
                string[] idSpliter = p.Split(@"=".ToCharArray());
                p = idSpliter[1].Replace("'", "").Replace("\"", "").Replace("]$", "");
            }
            else
                isGroupName = false; // is Guid

            MonitoringObjectGroup retGroup = null;
            ReadOnlyCollection<MonitoringObjectGroup> groups = _mg.GetRootMonitoringObjectGroups();
            foreach (MonitoringObjectGroup group in groups)
            {
                if (isGroupName)
                {
                    if (group.FullName == p)
                    {
                        retGroup = group;
                        break;
                    }
                }
                else if (group.Id.ToString() == p)
                {
                    retGroup = group;
                    break;
                }
            }
            return retGroup;
        }

        private void SetServers(ReadOnlyCollection<PartialMonitoringObject> pMOs, MonitoringPerformanceDataCriteria mPerfDataCriteria, MonitoringClass mClass)
        {
            List<string> serverlist = new List<string>();
            List<string> counterlist = new List<string>();
            foreach (PartialMonitoringObject pmo in pMOs)
            {
                ReadOnlyCollection<MonitoringPerformanceData> PerformanceData = null;
                if (mPerfDataCriteria == null)
                    PerformanceData = pmo.GetMonitoringPerformanceData(mClass);
                else
                    PerformanceData = pmo.GetMonitoringPerformanceData(mPerfDataCriteria, mClass);

                if (PerformanceData.Count > 0)
                {
                    foreach (MonitoringPerformanceData mpd in PerformanceData)
                    {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc.HasChildren = true;
                        desc.IsBindable = false;
                        desc.DisplayName = mpd.MonitoringObjectPath;
                        desc.PathPart = PathPart + @"\" + desc.DisplayName;
                        desc.Description = "Server";
                        if (!serverlist.Contains(desc.DisplayName))
                        {
                            serverlist.Add(desc.DisplayName);
                            _items.Add(desc);
                        }

                        ScomDasDataItemDescription desc1 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        desc1.HasChildren = false;
                        desc1.IsBindable = true;
                        desc1.DisplayName = "TopN by " + mpd.CounterName.ToSafeString();
                        string ObjectCounter = mpd.ObjectName.ToSafeString() + @"\" + mpd.CounterName.ToSafeString();
                        desc1.PathPart = PathPart + @"\TopN|" + ObjectCounter;
                        desc1.Description = mClass.Name;
                        if (!counterlist.Contains(ObjectCounter))
                        {
                            counterlist.Add(ObjectCounter);
                            _items.Add(desc1);
                        }
                    }
                }
                else
                    LogUtility.LogMessage("SetServers:  PerformanceData.Count = 0");
                # region relatedObjects
                ReadOnlyCollection<PartialMonitoringObject> partialRelatedObjects = pmo.GetRelatedPartialMonitoringObjects();
                if (partialRelatedObjects.Count > 0)
                {
                    foreach (PartialMonitoringObject relatedObject in partialRelatedObjects)
                    {
                        ReadOnlyCollection<MonitoringPerformanceData> PerformanceData2 = null;
                        if (mPerfDataCriteria == null)
                            PerformanceData2 = relatedObject.GetMonitoringPerformanceData();
                        else
                            PerformanceData2 = relatedObject.GetMonitoringPerformanceData(mPerfDataCriteria);

                        if (PerformanceData2.Count > 0)
                        {
                            foreach (MonitoringPerformanceData mpd in PerformanceData2)
                            {
                                ScomDasDataItemDescription desc2 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                                desc2.HasChildren = true;
                                desc2.IsBindable = false;
                                desc2.DisplayName = mpd.MonitoringObjectPath;
                                desc2.PathPart = PathPart + @"\" + desc2.DisplayName;
                                desc2.Description = "Server";
                                if (!serverlist.Contains(desc2.DisplayName))
                                {
                                    serverlist.Add(desc2.DisplayName);
                                    _items.Add(desc2);
                                }

                                ScomDasDataItemDescription desc3 = new ScomDasDataItemDescription(this, _mg, _dataSource);
                                desc3.HasChildren = false;
                                desc3.IsBindable = true;
                                desc3.DisplayName = "TopN by " + mpd.CounterName.ToSafeString();
                                string ObjectCounter = mpd.ObjectName.ToSafeString() + @"\" + mpd.CounterName.ToSafeString();
                                desc3.PathPart = PathPart + @"\TopN|" + ObjectCounter;
                                desc3.Description = "TopN";
                                if (!counterlist.Contains(ObjectCounter))
                                {
                                    counterlist.Add(ObjectCounter);
                                    _items.Add(desc3);
                                }

                            }
                        }
                    }
                }
                # endregion relatedObjects
            } // end for MonitoringObject
        }

        private List<IGenericDataItemDescription> GetDashboardPanels()
        {
            string strClassCriteria = this.fulldescSplit[1]; // not use
            string viewCriteria = this.fulldescSplit[2];

             List<IGenericDataItemDescription> list = setViews(viewCriteria);
            return list;
        }

        private void GetServerList(string ClassName)
        {
            string strClassCriteria = "Name='" + ClassName + "'";
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria(strClassCriteria);
            // There should only be one item in the monitoringClasses collection.
            ReadOnlyCollection<MonitoringClass> monitoringClasses = _mg.GetMonitoringClasses(classCriteria);
            ReadOnlyCollection<MonitoringObject> monitoringObjects = _mg.GetMonitoringObjects(monitoringClasses[0]);

            if (monitoringObjects.Count > 0)
            {
                string patternTag = null;

                foreach (MonitoringObject mo in monitoringObjects)
                {
                    ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                    desc.HasChildren = true;
                    desc.IsBindable = false;
                    desc.DisplayName = mo.Path;
                    desc.PathPart = PathPart + @"\" + mo.Path;
                    _items.Add(desc);
                }
            }
        }


        private List<IGenericDataItemDescription> SetRootFolders()
        {
            _items.Clear();

            // Get Root Views 1
            ReadOnlyCollection<MonitoringFolder> GVFolders = _mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='System.Views.ViewFolder.Root'"));

            MonitoringHierarchyNode<MonitoringFolder> gvmhn = _mg.GetMonitoringFolderHierarchy(GVFolders[0]);
            setViews(gvmhn,false);

            // Get Root Views 2; Unix view is here...
            ReadOnlyCollection<MonitoringFolder> parentFolders = _mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='Microsoft.SystemCenter.Monitoring.ViewFolder.Root'"));
            MonitoringHierarchyNode<MonitoringFolder> rootmhn = _mg.GetMonitoringFolderHierarchy(parentFolders[0]);
            setViews(rootmhn, false);

            // Get Folders
            setFolders(rootmhn);

            setRootAttributes();
            return _items;
        }

        private bool setViews(MonitoringHierarchyNode<MonitoringFolder> mhn, bool queryOnly)
        {
            ManagementPackElementCollection<MonitoringView> folderViews = mhn.Item.GetItems<MonitoringView>();
            List<MonitoringView> folderViewsList = SortMV(folderViews);
            bool ret = false;
            foreach (MonitoringView v in folderViewsList)
            {
                if ((v.TypeID.Id == AlertViewId) || (v.TypeID.Id == StateViewId) || (v.TypeID.Id == PerfViewId) || (v.TypeID.Id == DashboardViewId))
                {
                    ret = true;
                    if (!queryOnly)
                    {
                        ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                        bool hasChildren = true;
                        bool isBindable = false;
                        string typeID = "";
                        string displayName = "";
                        if (v.TypeID.Id == AlertViewId)
                        {
                            typeID = "alertView";
                            displayName = "(A) " + v.DisplayName;
                        }
                        else if (v.TypeID.Id == StateViewId)
                        {
                            typeID = "stateView";
                            displayName = "(S) " + v.DisplayName;
                        }
                        else if (v.TypeID.Id == PerfViewId)
                        {
                            // format:
                            // typeID(perfView)/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList(with a ; to split rules)
                            typeID = "perfView" + setViewDescription(v);
                            displayName = "(P) " + v.DisplayName;
                        }
                        else if (v.TypeID.Id == DashboardViewId)
                        {
                            // format:
                            // typeID(dashboardView)/classCriteria/viewListCriteria
                            typeID = "dashboardView" + setViewDescriptionDashboard(v);
                            displayName = "(D) " + v.DisplayName;
                        }

                        desc.HasChildren = hasChildren;
                        desc.IsBindable = isBindable;

                        if (String.IsNullOrEmpty(v.DisplayName))
                            desc.DisplayName = "NoneName2";
                        else
                            desc.DisplayName = displayName;
                        desc.Description = typeID;
                        desc.PathPart = PathPart + @"\" + v.Name;

                        _items.Add(desc);
                        //LogUtility.LogMessage("ViewDescription: " + setViewDescription(v));
                    } // end if (!queryOnly)
                }
            }
            return ret;
        }

        // v2.5
        private List<IGenericDataItemDescription> setViews(string viewCriteria)
        {
            MonitoringViewCriteria mvCriteria = new MonitoringViewCriteria(viewCriteria);
            ReadOnlyCollection<MonitoringView> mvs = _mg.GetMonitoringViews(mvCriteria);

            if (mvs.Count == 0)
                return null;

            List<MonitoringView> viewList = SortMV(mvs);
            
            foreach (MonitoringView v in viewList)
            {
                if ((v.TypeID.Id == AlertViewId) || (v.TypeID.Id == StateViewId) || (v.TypeID.Id == PerfViewId) || (v.TypeID.Id == DashboardViewId))
                {
                    ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                    bool hasChildren = true;
                    bool isBindable = false;
                    string typeID = "";
                    string displayName = "";
                    if (v.TypeID.Id == AlertViewId)
                    {
                        typeID = "alertView";
                        displayName = "(A) " + v.DisplayName;
                    }
                    else if (v.TypeID.Id == StateViewId)
                    {
                        typeID = "stateView";
                        displayName = "(S) " + v.DisplayName;
                    }
                    else if (v.TypeID.Id == PerfViewId)
                    {
                        // format:
                        // perfView/classCriteria/objectName/counterName/instanceName/targetGroup/ruleList
                        typeID = "perfView" + setViewDescription(v);
                        displayName = "(P) " + v.DisplayName;
                    }
                    else if (v.TypeID.Id == DashboardViewId)
                    {
                        // format:
                        // dashboardView/classCriteria/viewListCriteria
                        typeID = "dashboardView" + setViewDescriptionDashboard(v);
                        displayName = "(D) " + v.DisplayName;
                    }

                    desc.HasChildren = hasChildren;
                    desc.IsBindable = isBindable;
                    if (String.IsNullOrEmpty(v.DisplayName))
                        desc.DisplayName = "NoName";
                    else
                        desc.DisplayName = displayName;
                    desc.Description = typeID;
                    desc.PathPart = PathPart + @"\" + v.Name;

                    _items.Add(desc);
                }
            }
            return _items.OrderBy(x => x.DisplayName).ToList();
        }

   
        // v2.5
        // format:
        // dashboardView/classCriteria/viewListCriteria
        private string setViewDescriptionDashboard(MonitoringView v)
        {
            try
            {
                string target = v.Target.ToString();
                string[] Identifier = target.Split(@"=".ToCharArray());
                string ViewName = Identifier[Identifier.Count() - 1];

                string classCriteria = "Id='" + ViewName + "'";

                string viewListCriteria = "";

                var configuration = v.Configuration;
                string keyword1 = "<PanelConfiguration ";
                string keyword2 = "</PanelConfiguration>";

                string spliter = @"\";
                if (configuration.Contains(keyword1) && configuration.Contains(keyword2))
                {
                    var config = XDocument.Parse(configuration);
                    foreach (XElement item in config.Descendants())
                    {
                        if (item.Name.ToString() == "Cell")
                        {
                            string viewName = item.Attribute("ViewID").Value;
                            if (viewName.Contains(@"!"))
                                viewName = viewName.Split(@"!".ToCharArray())[1];
                            if (!String.IsNullOrEmpty(viewName))
                            {
                                if (String.IsNullOrEmpty(viewListCriteria))
                                    viewListCriteria = "Name ='" + viewName + "'";
                                else
                                    viewListCriteria = viewListCriteria + " or Name='" + viewName + "'";
                            }
                        }
                    }
                }
                return spliter + classCriteria + spliter + viewListCriteria;
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("setViewDescriptionDashboard: " + ex.Message);
                return null;
            }
        }
        
        // v2.5
        // format:
        // perfView/classID/objectName/counterName/instanceName/targetGroup/ruleList(with a ; to split rules)
        private string setViewDescription(MonitoringView v)
        {
            string target = v.Target.ToSafeString();
            string[] Identifier = target.Split(@"=".ToCharArray());

            string classCriteria =  Identifier[Identifier.Count() - 1].ToSafeString();
            string objectName = "";
            string counterName = "";
            string instanceName = "";
            string targetGroup = "";
            string ruleList = "";

            try
            {
                var configString = v.Configuration;
                var doc = XDocument.Parse("<Configuration>" + configString + "</Configuration>");

                foreach (XElement item in doc.Descendants())
                {
                    if (item.Name.ToString() == "Criteria")
                    {
                        foreach (XElement subitem in item.Elements())
                        {
                            string att = subitem.Name.ToString();
                            switch (att)
                            {
                                case "RuleList":
                                    foreach (XElement subsubItem in subitem.Elements("Rule"))
                                    {
                                        string id = subsubItem.Value;
                                        if (id.Contains("$MPElement[Name"))
                                        {
                                            string[] idSpliter = id.Split(@"=".ToCharArray());
                                            id = idSpliter[1].Replace("'", "").Replace("]$", "");
                                            id = GetMonitoringRuleId(id);
                                        }

                                        if (String.IsNullOrEmpty(ruleList))
                                            ruleList = id;
                                        else
                                            ruleList = ruleList + ";" + id;
                                    }
                                    break;
                                case "Object":
                                    objectName = subitem.Value;
                                    break;
                                case "Counter":
                                    counterName = subitem.Value;
                                    break;
                                case "Instance":
                                    instanceName = subitem.Value;
                                    break;
                            }
                        }
                    }
                    else if (item.Name.ToString() == "Target")
                        targetGroup = item.Value;
                    else if (item.Name.ToString() == "Presentation") // not used for Perf View
                    { }
                } // Root/end foreach

                string spliter = @"\";

                return spliter + classCriteria + spliter + objectName + spliter + counterName + spliter + instanceName + spliter + targetGroup + spliter + ruleList;
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("setViewDescription: " + ex.Message);
                return null;
            }
        }

        private string GetMonitoringRuleId(string MonitoringRuleName)
        {
            MonitoringRuleCriteria mRuleCriteria = new MonitoringRuleCriteria("Name = '" + MonitoringRuleName + "'");
            ReadOnlyCollection<MonitoringRule> mRules = _mg.GetMonitoringRules(mRuleCriteria);
            if (mRules.Count > 0)
                return mRules[0].Id.ToString();
            else
                return "";
        }

        private void setFolders(MonitoringHierarchyNode<MonitoringFolder> mhn)
        {
            ReadOnlyCollection<MonitoringHierarchyNode<MonitoringFolder>> monitoringFolders = mhn.ChildNodes;
            List<MonitoringHierarchyNode<MonitoringFolder>> monitoringFoldersList = SortMHN(monitoringFolders);
            foreach (MonitoringHierarchyNode<MonitoringFolder> mf in monitoringFoldersList)
            {
                if (mf.Item.Name != "System.Views.ViewFolder.Root")
                {
                    ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                    if (mf.ChildNodes.Count > 0 || setViews(mf, true))
                        desc.HasChildren = true;
                    else
                        desc.HasChildren = false;

                    desc.IsBindable = false;
                    desc.DisplayName = mf.Item.DisplayName;
                    desc.Description = "Folder";
                    desc.PathPart = PathPart + @"\" + mf.Item.Name;

                    _items.Add(desc);

                }

            } // end for
        }

        private void setRootAttributes()
        {
            ScomDasDataItemDescription desc6 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc6.IsBindable = true;
            desc6.HasChildren = false;
            desc6.DisplayName = "IsConnected";
            desc6.Description = "IsConnected";
            desc6.PathPart = PathPart + @"\Summary|" + desc6.DisplayName;

            ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc.IsBindable = true;
            desc.HasChildren = false;
            desc.DisplayName = "NumAlerts";
            desc.Description = "NumAlerts";
            desc.PathPart = PathPart + @"\Summary|" + desc.DisplayName;

            ScomDasDataItemDescription desc1 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc1.IsBindable = true;
            desc1.HasChildren = false;
            desc1.DisplayName = "NumManagedComputers";
            desc1.Description = "NumManagedComputers";
            desc1.PathPart = PathPart + @"\Summary|" + desc1.DisplayName;

            ScomDasDataItemDescription desc2 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc2.IsBindable = true;
            desc2.HasChildren = false;
            desc2.DisplayName = "NumManagementServers";
            desc2.Description = "NumManagementServers";
            desc2.PathPart = PathPart + @"\Summary|" + desc2.DisplayName;

            ScomDasDataItemDescription desc3 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc3.IsBindable = true;
            desc3.HasChildren = false;
            desc3.DisplayName = "NumPendingActions";
            desc3.Description = "NumPendingActions";
            desc3.PathPart = PathPart + @"\Summary|" + desc3.DisplayName;

            ScomDasDataItemDescription desc4 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc4.IsBindable = true;
            desc4.HasChildren = false;
            desc4.DisplayName = "NumImportedMPs";
            desc4.Description = "NumImportedMPs";
            desc4.PathPart = PathPart + @"\Summary|" + desc4.DisplayName;

            ScomDasDataItemDescription desc5 = new ScomDasDataItemDescription(this, _mg, _dataSource);
            desc5.IsBindable = true;
            desc5.HasChildren = false;
            desc5.DisplayName = "MGroupName";
            desc5.Description = "MGroupName";
            desc5.PathPart = PathPart + @"\Summary|" + desc5.DisplayName;

            _items.Add(desc6);
            _items.Add(desc);
            _items.Add(desc1);
            _items.Add(desc2);
            _items.Add(desc3);
            _items.Add(desc4);
            _items.Add(desc5);

        }

        // v2.5
        private List<MonitoringView> SortMV(ManagementPackElementCollection<MonitoringView> mv)
        {
            return mv.OrderBy(x => x.DisplayName).ToList();
        }
        // v2.5
        private List<MonitoringView> SortMV(ReadOnlyCollection<MonitoringView> mv)
        {
            return mv.OrderBy(x => x.DisplayName).ToList();
        }


        private List<MonitoringHierarchyNode<MonitoringFolder>> SortMHN(ReadOnlyCollection<MonitoringHierarchyNode<MonitoringFolder>> mf)
        {
            return mf.OrderBy(x => x.Item.DisplayName).ToList();
        }
        private string ViewIdentifier(string str)
        {
            string[] Identifier = str.Split(@"=".ToCharArray());
            return Identifier[1];
        }

        private void SetRootViews()
        {
            string RootView="";
            for (int i = 0; i < 18; i++)
            {
                switch (i)
                {
                   
                    case 0:
                        RootView = "Alerts List by Alert Name"; 
                        break;
                    case 1:
                        RootView = "Alerts List by Object";
                        break;
                    case 2:
                        RootView = "Alerts List by RepeatCount";
                        break;
                    case 3:
                        RootView = "Alerts List by Severity";
                        break;
                    case 4:
                        RootView = "Alerts List by TimeRaised";
                        break;
                    case 5:
                        RootView = "Windows Computer States List";
                        break;
                    case 6:
                        RootView = "UNIX & Linux Server States List";
                        break;
                    case 7:
                        RootView = "Distriubuted Application States List";
                        break;
                    case 8:
                        RootView = "Logical Disk States List";
                        break;
                    case 9:
                        RootView = "*Management Group Name";
                        break;
                    case 10:
                        RootView = "*Management Group Version";
                        break;
                    case 11:
                        RootView = "# of Imported Management Packs";
                        break;
                    case 12:
                        RootView = "# of Alerts";
                        break;
                    case 13:
                        RootView = "# of Agent Managed Computers";
                        break;
                    case 14:
                        RootView = "# of Pending Actions";
                        break;
                    case 15:
                        RootView = "# of Management Servers";
                        break;
                    case 16:
                        RootView = "# of Remotely Managed Computers";
                        break;
                    case 17:
                        RootView = "# of Remotely Managed Devices";
                        break;
                }
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(this, _mg, _dataSource);
                desc.DisplayName = RootView;
                desc.HasChildren = false;
                desc.IsBindable = true;
                desc.PathPart = PathPart + @"\" + RootView;
                _items.Add(desc);
            }
        }


        /// <summary>
        /// Gets the full path of this item relative to its parent data item context
        /// </summary>
        /// <returns></returns>
        internal string GetFullPath()
        {
            string path = PathPart;
            IGenericDataItemDescription parent = Parent;

            while (parent != null)
            {
                if (string.IsNullOrEmpty(parent.PathPart) == false)
                {
                    path = parent.PathPart + path;
                }

                parent = parent.Parent;
            }

            return path;
        }


        #region IGenericDataItemDescription Members


        public bool HasAttributes
        {
            get;
            set;
        }

        #endregion



    }

    public class CompareStrings : IComparer<string>
    {
        public int Compare(string s1, string s2)
        {
            return string.Compare(s1, s2, true);
        }

        public int Compare2(KeyValuePair<string, string> a, KeyValuePair<string, string> b)
        {
            //return string.Compare(a.Value, b.Value, true);
            return a.Value.CompareTo(b.Value);
        }
    }




}
