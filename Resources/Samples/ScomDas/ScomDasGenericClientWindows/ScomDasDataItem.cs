
using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Shapes;
using System.Text.RegularExpressions;

using System.Collections;
using System.Dynamic;
using System.Collections.Generic;
using System.Diagnostics;

using GenericBinding;
using GenericBinding.Interfaces;

using System.Xml.Linq;
using System.Xml;
using System.ComponentModel;
using System.Linq;
using System.Collections.ObjectModel;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Administration;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using Microsoft.EnterpriseManagement.ConnectorFramework;



namespace ScomDasGenericClient
{
    /// <summary>
    /// The data item used in the actual data binding. Implements an IGenericDataItem interface. Monitors a running process and reports changes in a specified property.
    /// </summary>
    internal class ScomDasDataItem : IGenericDataItem
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="itemID">ID of this item</param>
        /// <param name="dataSource">The data source that owns us</param>
        public ScomDasDataItem(string itemID, ManagementGroup mg, ScomDasGenericClient dasGenericClient)
        {
            _Mg = mg;
            _fullPath = itemID;
            _DasGenericClient = dasGenericClient;

            Quality = Quality.GOOD;


        }

        private Dictionary<string, string> GetColsForStateView(MonitoringClass mClass, Dictionary<string, string> colDict)
        {
            if (colDict.Count == 0)
            {
                colDict.Add("Icon", "Icon");
                //colDict.Add(mClass.Name, "State");
                colDict.Add("State", "State");
                colDict.Add("InMaintenanceMode", "Maintenance Mode");
                colDict.Add("Name", "Name");
                colDict.Add("Path", "Path");
                colDict.Add("DisplayName", "Display Name");
            }
            ReadOnlyCollection<MonitoringObject> mObjects = _Mg.GetMonitoringObjects(mClass);

            foreach (MonitoringObject mObject in mObjects)
            {
                foreach (MonitoringObject relatedObject in mObject.GetRelatedMonitoringObjects())
                {
                    string amClassName = relatedObject.GetLeastDerivedNonAbstractMonitoringClass().Name;
                    string amClassDisplayName = relatedObject.GetLeastDerivedNonAbstractMonitoringClass().DisplayName;
                    string x;
                    if (colDict.TryGetValue(amClassName, out x))
                        colDict[amClassName] = amClassDisplayName;
                    else //if (colDict.Count == 0)
                        colDict.Add(amClassName, amClassDisplayName);
                }
            }
            return colDict;
        }
        private void UpdateProperties() // for displaying Alert list column header only
        {
            object[] val = null;
            List<dynamic> alertList = new List<dynamic>();
            dynamic obj = new ExpandoObject();
            ((IDictionary<string, object>)obj).Add("Icon", "Icon");
            ((IDictionary<string, object>)obj).Add("Severity", "Severity");
            ((IDictionary<string, object>)obj).Add("Maintenance Mode", "Maintenance Mode");
            ((IDictionary<string, object>)obj).Add("Name", "Name");
            ((IDictionary<string, object>)obj).Add("Resolution State", "Resolution State");
            ((IDictionary<string, object>)obj).Add("Created", "Created");
            ((IDictionary<string, object>)obj).Add("Age", "Age");
            ((IDictionary<string, object>)obj).Add("Detail", "Detail");

            alertList.Add((dynamic)obj);
            val = alertList.ToArray();
            UpdateData((object)val);

        }
        private void UpdateProperties(MonitoringClass mClass, MonitoringObjectGenericCriteria moGenericCriteria, Dictionary<string, string> displayDict, bool noRelated)
        {
            object[] val = null;
            List<dynamic> stateList = new List<dynamic>();
            ReadOnlyCollection<MonitoringObject> mObjects = null;

            //If you use MonitoringObjectGenericCriteria, you don't have to provide a montoringclass and can query across all objects as long as you're querying on a generic property which in this case you are.
            // MonitoringObjectCriteria cannot be applied to an abstract class

            if ((moGenericCriteria != null) && (!mClass.Abstract))
            {
                mObjects = _Mg.GetMonitoringObjects(moGenericCriteria, mClass);
            }
            else
            {
                mObjects = _Mg.GetMonitoringObjects(mClass);
            }

            if (mObjects.Count == 0 || (mObjects == null))
            {
                val = GetStatesObjectForNoState("");
                UpdateData((object)val);
                return;
            }

            try
            {

                dynamic row = new ExpandoObject();
                var column = (IDictionary<string, object>)row; // implements the interface for the ExpandoObject

                foreach (var pa in displayDict)
                {
                    column.Add(displayDict[pa.Key], displayDict[pa.Key]);
                } // end foreach in displayDict

                // Display MonitoringState Hierarchy
                # region State Hierarchy
                MonitoringHierarchyNode<MonitoringState> state = mObjects[0].GetMonitoringStateHierarchy();

                if (state.TotalChildNodeCount > 0)
                {
                    foreach (MonitoringHierarchyNode<MonitoringState> child in state.ChildNodes)
                    {
                        column.Add(child.Item.MonitorDisplayName, child.Item.MonitorDisplayName);
                    }
                }
                column.Add("HealthExplorer", "HealthExplorer");
                column.Add("AlertView", "AlertView");
                column.Add("DiagramView", "DiagramView");

                #endregion

                stateList.Add((dynamic)row);

                val = stateList.ToArray();

                UpdateData((object)val);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateStateView mClass: " + ex.Message + Environment.NewLine
                       + "StackTrace: " + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }
        }
        private void UpdateStateView(string viewName, bool isproperty, bool isCount, string StateCondition, bool pathRemoveDomain, bool nameRemoveDomain, bool displayNameRemoveDomain)
        {
            string mvCriteriaString = "Name = '" + viewName + "'";
            string stateCriteria = "";  // ***
            string parsedString = "";
            string stateTargetGroup = "";  //***
            Dictionary<string, string> colDict = new Dictionary<string, string>();
            MonitoringClassCriteria mClassCriteria = null;
            ReadOnlyCollection<MonitoringClass> mClasses = null;

            try
            {
                MonitoringViewCriteria mvCriteria = new MonitoringViewCriteria(mvCriteriaString);
                ReadOnlyCollection<MonitoringView> mVs = _Mg.GetMonitoringViews(mvCriteria);

                if (mVs.Count == 0)
                {
                    UpdateData((object)-1);
                    return;
                }

                MonitoringView mv = mVs[0];
                string mvTarget = mv.Target.ToString();
                string[] Identifier = mvTarget.Split(@"=".ToCharArray());
                mClassCriteria = new MonitoringClassCriteria("Id='" + Identifier[Identifier.Count() - 1] + "'");
                mClasses = _Mg.GetMonitoringClasses(mClassCriteria);

                if (mClasses.Count == 0)
                {
                    UpdateData((object)-1);
                    return;
                }

                var configString = mv.Configuration;
                var doc = XDocument.Parse("<Configuration>" + configString + "</Configuration>");


                # region ConfigurationParsing

                foreach (XElement item in doc.Descendants())
                {
                    if (item.Name.ToString() == "Criteria")
                    {
                        foreach (XElement subitem in item.Elements())
                        {
                            string att = subitem.Name.ToString();
                            switch (att)
                            {
                                case "SeverityList":
                                    foreach (XElement subsubItem in subitem.Elements("Severity"))
                                    {
                                        if (String.IsNullOrEmpty(parsedString))
                                            parsedString = "HealthState ='" + convertSeverityState(subsubItem.Value) + "'";
                                        else
                                            parsedString = parsedString + " or HealthState ='" + convertSeverityState(subsubItem.Value) + "'";
                                    }
                                    break;
                                case "PropertyCriteria":
                                    foreach (XElement subsubItem in subitem.Elements())
                                    {
                                        if (String.IsNullOrEmpty(parsedString))
                                            parsedString = subsubItem.Element("PropertyName").Value + "='" + subsubItem.Element("Value").Value + "'";
                                        else
                                            parsedString = parsedString + " or " + subsubItem.Element("PropertyName").Value + "='" + subsubItem.Element("Value").Value + "'";
                                    }
                                    break;
                                case "InMaintenanceMode":
                                    parsedString = "InMaintenanceMode " + convertMMode(subitem.Value);
                                    break;
                            }
                            if (!string.IsNullOrEmpty(parsedString))
                            {
                                if (string.IsNullOrEmpty(stateCriteria))
                                    stateCriteria = parsedString;
                                else
                                    stateCriteria = stateCriteria + " AND " + parsedString;
                            }
                        } //end for
                    }
                    else if (item.Name.ToString() == "Target")
                    {
                        stateTargetGroup = item.Value;
                    }
                    else if (item.Name.ToString() == "Presentation")
                    {
                        string colName = "";
                        string colId = "";
                        //string colSortOrder = "";
                        //string colIsSortable = "";
                        //string colSorted = "";
                        //string colGrouped = "";
                        //string colWidth = "";
                        //string colSortIndex = "";
                        //string colIndex = "";

                        foreach (XElement columnItem in item.Elements("ColumnInfo"))
                        {
                            if (columnItem.Attribute("Visible").Value == "true")
                            {
                                colName = columnItem.Element("Name").Value.ToString();
                                colId = columnItem.Element("Id").Value.ToString();
                                // colSortOrder = columnItem.Attribute("SortOrder").Value.ToString();
                                // colIsSortable = columnItem.Attribute("IsSortable").Value.ToString();
                                // colSorted = columnItem.Attribute("Sorted").Value.ToString();
                                // colGrouped = columnItem.Attribute("Grouped").Value.ToString();
                                //  colWidth = columnItem.Attribute("Width").Value.ToString();
                                // colSortIndex = columnItem.Attribute("SortIndex").Value.ToString();
                                // colIndex = columnItem.Attribute("Index ").Value.ToString();

                                // hexadecimal value 0x20 needs to be handled in order to add above columns

                                if (colDict.Count == 0)
                                    colDict.Add("Icon", "Icon");



                                colDict.Add(colId, colName);
                            }
                        }
                    }
                } // end for

                #endregion
            }


            catch (ServerDisconnectedException dx)
            {
                LogUtility.LogMessage("UpdateStateView Error: " + dx.Message + Environment.NewLine + "stateCriteria: " + stateCriteria);
                _Mg.Reconnect();
                UpdateStateView(viewName, isproperty, isCount, StateCondition, pathRemoveDomain, nameRemoveDomain, displayNameRemoveDomain);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateStateView Error: " + ex.Message + Environment.NewLine
                       + "stateCriteria: " + stateCriteria);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
                return;
            }

                MonitoringObjectGenericCriteria moGenericCriteria = null;
                if (!string.IsNullOrEmpty(stateCriteria))
                    moGenericCriteria = new MonitoringObjectGenericCriteria(stateCriteria);

                Dictionary<string, string> colToDisplay = GetColsForStateView(mClasses[0], colDict); // get the whole columns
                if (isproperty)
                    UpdateProperties(mClasses[0], moGenericCriteria, colToDisplay, false);
                else
                {
                    if (!string.IsNullOrEmpty(stateTargetGroup))
                    {
                        UpdateStateViewForGroup(stateTargetGroup, mClasses[0], colToDisplay, isCount, StateCondition, pathRemoveDomain, nameRemoveDomain, displayNameRemoveDomain);
                    }
                    else
                    {
                        bool noRelated = (mClasses[0].Name == "System.Entity");
                        UpdateStateView(mClasses[0], moGenericCriteria, colToDisplay, noRelated, isCount, StateCondition, pathRemoveDomain, nameRemoveDomain, displayNameRemoveDomain);
                    }
                }

        }
        private void UpdateStateView(MonitoringClass mClass, MonitoringObjectGenericCriteria moGenericCriteria, Dictionary<string, string> displayDict, bool noRelated, bool isCount, string StateCondition, bool pathRemoveDomain, bool nameRemoveDomain, bool displayNameRemoveDomain)
        {
            object[] val = null;
            List<dynamic> stateList = new List<dynamic>();
            ReadOnlyCollection<MonitoringObject> mObjects = null;

            //If you use MonitoringObjectGenericCriteria, you don't have to provide a montoringclass and can query across all objects as long as you're querying on a generic property which in this case you are.
            // MonitoringObjectCriteria cannot be applied to an abstract class

            if ((moGenericCriteria != null) && (!mClass.Abstract))
            {
                mObjects = _Mg.GetMonitoringObjects(moGenericCriteria, mClass);
            }
            else
            {
                mObjects = _Mg.GetMonitoringObjects(mClass);
            }

            if (mObjects.Count == 0 || (mObjects == null))
            {
                val = GetStatesObjectForNoState("");
                UpdateData((object)val);
                return;
            }

           try
         {
                Dictionary<string, string> valueDict = new Dictionary<string, string>(displayDict);

                List<MonitoringObject> mObjectsLists = mObjects.OrderByDescending(x => x.HealthState).ThenByDescending(x => x.IsAvailable).ToList();

                int takes = 0;
                int maxrec = Convert.ToInt32(this._DasGenericClient.TopN);
                if (mObjectsLists.Count < maxrec)
                    takes = mObjectsLists.Count;
                else
                    takes = maxrec;

                mObjectsLists = mObjectsLists.Take(takes).ToList();

                int HealthStateCount = 0;
                int WarningStateCount = 0;
                int CriticalStateCount = 0;
                int GrayStateCount = 0;
                int NotMonitorCount = 0;
                int MaintenceCount = 0;
                int IconNum = 0;

                

                foreach (MonitoringObject mObject in mObjectsLists)
                {
                    foreach (string key in valueDict.Keys.ToList())
                        valueDict[key] = "";

                    dynamic row = new ExpandoObject();
                    var column = (IDictionary<string, object>)row; // implements the interface for the ExpandoObject

                    ReadOnlyCollection<MonitoringClassProperty> mcProperties = mObject.GetMonitoringProperties();
                    List<MonitoringClassProperty> mcPropertiesList = mcProperties.ToList();

                    //bool pathRemoveDomain, bool nameRemoveDomain, bool displayNameRemoveDomain
                    string orgString = "";

                    foreach (var pa in displayDict)
                    {
                        switch (pa.Key)
                        {
                            case "Icon":
                                int HealthStateCountTemp = convertHealthState(mObject.HealthState);
                                if (mObject.InMaintenanceMode)
                                { 
                                    MaintenceCount++;
                                    IconNum = 4; //Maintenance
                                }
                                else
                                {
                                    if (!mObject.IsAvailable)
                                    {
                                        if (HealthStateCountTemp == 4)
                                        {
                                            NotMonitorCount++;
                                            IconNum = 5; //Not Monitor
                                        }
                                        else
                                        {
                                            GrayStateCount++;
                                            //IconNum = HealthStateCountTemp;
                                            IconNum = 0; //Gray
                                        }

                                    }
                                    else
                                    {
                                        switch (HealthStateCountTemp)
                                        {
                                            case 1:
                                                CriticalStateCount++;
                                                break;
                                            case 2:
                                                WarningStateCount++;
                                                break;
                                            case 3:
                                                HealthStateCount++;
                                                break;
                                        }
                                        IconNum = HealthStateCountTemp;
                                    }
                                }

                                valueDict["Icon"] = IconNum.ToSafeString();
                                break;

                            case "State":
                                valueDict["State"] = mObject.HealthState.ToSafeString();
                                break;
                            case "InMaintenanceMode":
                                valueDict["InMaintenanceMode"] = convertInMaintenanceMode(mObject.InMaintenanceMode, false).ToSafeString();
                                break;
                            case "Name":
                                orgString = convertor.ToSafeString(mObject.Name);
                                if (nameRemoveDomain)
                                {
                                    string[] spliter = orgString.Split('.');
                                    if (spliter.Length != 0)
                                        orgString = spliter[0];
                                }
                                valueDict["Name"] = orgString;
                                break;
                            case "Path":
                                orgString = convertor.ToSafeString(mObject.Path);
                                if (pathRemoveDomain)
                                {
                                    string[] spliter = orgString.Split('.');
                                    if (spliter.Length != 0)
                                        orgString = spliter[0];
                                }
                                valueDict["Path"] = orgString;
                                break;
                            case "DisplayName":
                                orgString = convertor.ToSafeString(mObject.DisplayName);
                                if (displayNameRemoveDomain)
                                {
                                    string[] spliter = orgString.Split('.');
                                    if (spliter.Length != 0)
                                        orgString = spliter[0];
                                }
                                valueDict["DisplayName"] = orgString;
                                break;
                            default:
                                if (pa.Key == mClass.Name)
                                    valueDict[mClass.Name] = convertor.ToSafeString(mObject.HealthState);
                                else
                                {
                                    int index = mcPropertiesList.FindIndex(f => f.Name == pa.Key);
                                    if (index >= 0)
                                    {
                                        object objAdded = mObject.GetMonitoringPropertyValue(mcPropertiesList[index]);
                                        valueDict[pa.Key] = convertor.ToSafeString(objAdded);
                                    }
                                    else 
                                    {
                                        continue;
                                       //string strcriteria = "Name ='" +pa.Key.ToString()  +"'";
                                       //LogUtility.LogMessage("pa.Key: " + strcriteria);
                                       //MonitoringClassCriteria criteria = new MonitoringClassCriteria(strcriteria);
                                       //ReadOnlyCollection<MonitoringClass> mcs = _Mg.GetMonitoringClasses(criteria);
                                       //if (mcs.Count == 0)
                                       //  valueDict[pa.Key] = "";
                                       //else if (!noRelated) // for Related Monitoring Object, be replaced by State Hierarchy (see #region State Hierarchy)
                                       //{
                                           //mObject.GetRelatedMonitoringObjects(mcs[0])
                                           // foreach (MonitoringObject relatedObject in mObject.GetRelatedMonitoringObjects())
                                          //  {
                                             //   string amClassName = relatedObject.GetLeastDerivedNonAbstractMonitoringClass().Name;
                                              //  string amClassDisplayName = relatedObject.GetLeastDerivedNonAbstractMonitoringClass().DisplayName;
                                              //  string x;
                                              //  if (displayDict.TryGetValue(amClassName, out x))
                                              //  {
                                              //      valueDict[pa.Key] = convertor.ToSafeString(relatedObject.HealthState);
                                             //   }
                                            //}   
                                       //}
                                    }
                                }
                                break; // default break;
                        } //switch
                     //  if (!column.ContainsKey(displayDict[pa.Key]))
                            column.Add(displayDict[pa.Key].ToSafeString(), valueDict[pa.Key].ToSafeString());
                    } // end foreach in displayDict

                    // Display MonitoringState Hierarchy
                    # region State Hierarchy
                    MonitoringHierarchyNode<MonitoringState> state = mObject.GetMonitoringStateHierarchy();

                    if (state.TotalChildNodeCount > 0)
                    {
                        foreach (MonitoringHierarchyNode<MonitoringState> child in state.ChildNodes)
                        {
                            //column.Add(child.Item.MonitorDisplayName, convertHealthState(child.Item.HealthState).ToSafeString());
                            if (child.Item.MonitorDisplayName.Contains("MOM")) // we don't use
                                continue;

                            column.Add(child.Item.MonitorDisplayName, convertHealthState(child.Item.HealthState).ToSafeString());               
                        }
                    }

                    ManagementGroupAdministration mga = _Mg.GetAdministration();
                    string s = mga.Settings.GetDefaultValue(Settings.NotificationServer.WebAddresses.WebConsole);

                    string sHealthExplorer = s.Replace("default.aspx", "") + "ResultViews/ViewTypeHealthExplorer.aspx?targetId=" + mObject.Id.ToSafeString();
                    column.Add("HealthExplorer", sHealthExplorer);

                    string sAlertView = s + "?DisplayMode=Pivot&ViewType=AlertView&PmoID=" + mObject.Id.ToSafeString();
                    column.Add("AlertView", sAlertView);

                    string sDiagramView = s + "?DisplayMode=Pivot&ViewType=DiagramView&PmoID=" + mObject.Id.ToSafeString();
                    column.Add("DiagramView", sDiagramView);

                    string sIsAvailable = convertInMaintenanceMode(mObject.IsAvailable, true).ToString();
                    column.Add("IsAvailable", sIsAvailable);

                    string sIsManaged = convertInMaintenanceMode(mObject.IsManaged,true).ToString();
                    column.Add("IsManaged", sIsManaged);

                    string sAgentIsUnavailable = "0";
                    if (!mObject.IsAvailable && !mObject.InMaintenanceMode)
                        sAgentIsUnavailable = "1";

                    column.Add("AgentIsUnavailable", sAgentIsUnavailable);

                    #endregion
                    stateList.Add((dynamic)row);

                } // end foreach for MonitoringObject

                //List<dynamic> newstateList = stateList.OrderByDescending(x => x.AgentIsUnavailable).ThenByDescending(x => x.Icon).ToList();
                List<dynamic> newstateList = stateList.OrderBy(x => x.Icon).ToList();

                if (isCount)
                {
                    string strVal = "";
                    if (StateCondition == "")
                        strVal = newstateList.Count.ToSafeString();
                    else
                    {
                        switch (StateCondition)
                        {
                            case "StateHealthy":
                                strVal = HealthStateCount.ToSafeString();
                                break;
                            case "StateWarning":
                                strVal = WarningStateCount.ToSafeString();
                                break;
                            case "StateCritical":
                                strVal = CriticalStateCount.ToSafeString();
                                break;
                            case "StateGray":
                                strVal = GrayStateCount.ToSafeString();
                                break;
                            case "StateNotMonitor":
                                strVal = NotMonitorCount.ToSafeString();
                                break;
                            case "StateMaintenance":
                                strVal = MaintenceCount.ToSafeString();
                                break;
                        }

                    }
                    UpdateData((object)strVal);
                }
                else
                {
                    if (newstateList.Count > 0)
                        val = newstateList.ToArray();
                    else
                        val = GetStatesObjectForNoState("");

                    UpdateData((object)val);
                }

         }
           catch (Exception ex)
           {
               LogUtility.LogMessage("UpdateStateView mClass: " + ex.Message + Environment.NewLine
                      + "StackTrace: " + ex.StackTrace);
               FireLogEvent(ex);
               GenericResult gr = new GenericResult(ex);
               GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
               UpdateData((object)null);
           }
        }
        private void UpdateStateView(MonitoringObjectGroup moGroup, MonitoringClass mClass, Dictionary<string, string> displayDict, bool isCount, string StateCondition, bool pathRemoveDomain, bool nameRemoveDomain, bool displayNameRemoveDomain)
        {
            object[] val = null;
            List<dynamic> stateList = new List<dynamic>();
            ReadOnlyCollection<MonitoringObject> mObjects = moGroup.GetRelatedMonitoringObjects(mClass);

            if (mObjects.Count == 0 || (mObjects == null))
            {
                val = GetStatesObjectForNoState("");
                UpdateData((object)val);
                return;
            }

            try
            {
                Dictionary<string, string> valueDict = new Dictionary<string, string>(displayDict);

                List<MonitoringObject> mObjectsLists = mObjects.OrderByDescending(x => x.HealthState).ThenByDescending(x => x.IsAvailable).ToList();

                int takes = 0;
                int maxrec = Convert.ToInt32(this._DasGenericClient.TopN);
                if (mObjectsLists.Count < maxrec)
                    takes = mObjectsLists.Count;
                else
                    takes = maxrec;

                mObjectsLists = mObjectsLists.Take(takes).ToList();

                int HealthStateCount = 0;
                int WarningStateCount = 0;
                int CriticalStateCount = 0;
                int GrayStateCount = 0;
                int NotMonitorCount = 0;
                int MaintenceCount = 0;
                int IconNum = 0;

                int HealthStateCountTemp = 0;
        
                
                foreach (MonitoringObject mObject in mObjectsLists)
                {
                    foreach (string key in valueDict.Keys.ToList())
                        valueDict[key] = "";

                    dynamic row = new ExpandoObject();
                    var column = (IDictionary<string, object>)row; // implements the interface for the ExpandoObject

                    ReadOnlyCollection<MonitoringClassProperty> mcProperties = mObject.GetMonitoringProperties();
                    List<MonitoringClassProperty> mcPropertiesList = mcProperties.ToList();

                    foreach (var pa in displayDict)
                    {
                        HealthStateCountTemp = convertHealthState(mObject.HealthState);
                        switch (pa.Key)
                        {
                            case "Icon":
                                if (mObject.InMaintenanceMode)
                                { 
                                    MaintenceCount++;
                                    IconNum = 4;
                                }
                                else
                                {
                                    if (!mObject.IsAvailable)
                                    {
                                        if (HealthStateCountTemp == 4)
                                        {
                                            NotMonitorCount++;
                                            IconNum = 5;
                                        }
                                        else
                                        {
                                            GrayStateCount++;
                                            IconNum = 0;
                                        }

                                    }
                                    else
                                    {
                                        switch (HealthStateCountTemp)
                                        {
                                            case 1:
                                                CriticalStateCount++;
                                                break;
                                            case 2:
                                                WarningStateCount++;
                                                break;
                                            case 3:
                                                HealthStateCount++;
                                                break;
                                        }
                                    }
                                    IconNum = HealthStateCountTemp;
                                }

                                valueDict["Icon"] = IconNum.ToSafeString();
                                break;
                            case "InMaintenanceMode":
                                valueDict["InMaintenanceMode"] = convertInMaintenanceMode(mObject.InMaintenanceMode, false).ToSafeString();
                                break;
                            case "Name":
                                valueDict["Name"] = convertor.ToSafeString(mObject.Name);
                                break;
                            case "Path":
                                valueDict["Path"] = convertor.ToSafeString(mObject.Path);
                                break;
                            case "DisplayName":
                                valueDict["DisplayName"] = convertor.ToSafeString(mObject.DisplayName);
                                break;
                            default:
                                if (pa.Key == mClass.Name)
                                    valueDict[mClass.Name] = convertor.ToSafeString(mObject.HealthState);
                                else
                                {
                                    int index = mcPropertiesList.FindIndex(f => f.Name == pa.Key);
                                    if (index >= 0)
                                    {
                                        object objAdded = mObject.GetMonitoringPropertyValue(mcPropertiesList[index]);
                                        valueDict[pa.Key] = convertor.ToSafeString(objAdded);
                                    }
                                    else
                                        continue;
                                }
                                break;
                        }
                        column.Add(displayDict[pa.Key].ToSafeString(), valueDict[pa.Key].ToSafeString());
                    }  // end foreach in displayDict

                    // Display MonitoringState Hierarchy
                    # region State Hierarchy
                    MonitoringHierarchyNode<MonitoringState> state = mObject.GetMonitoringStateHierarchy();

                    if (state.TotalChildNodeCount > 0)
                    {
                        foreach (MonitoringHierarchyNode<MonitoringState> child in state.ChildNodes)
                        {
                            //column.Add(child.Item.MonitorDisplayName, convertHealthState(child.Item.HealthState).ToSafeString());
                            if (child.Item.MonitorDisplayName.Contains("MOM")) // we don't use
                                continue;

                            column.Add(child.Item.MonitorDisplayName, convertHealthState(child.Item.HealthState).ToSafeString());
                        }
                    }

                    ManagementGroupAdministration mga = _Mg.GetAdministration();
                    string s = mga.Settings.GetDefaultValue(Settings.NotificationServer.WebAddresses.WebConsole);

                    string sHealthExplorer = s.Replace("default.aspx", "") + "ResultViews/ViewTypeHealthExplorer.aspx?targetId=" + mObject.Id.ToSafeString();
                    column.Add("HealthExplorer", sHealthExplorer);

                    string sAlertView = s + "?DisplayMode=Pivot&ViewType=AlertView&PmoID=" + mObject.Id.ToSafeString();
                    column.Add("AlertView", sAlertView);

                    string sDiagramView = s + "?DisplayMode=Pivot&ViewType=DiagramView&PmoID=" + mObject.Id.ToSafeString();
                    column.Add("DiagramView", sDiagramView);

                    string sIsAvailable = convertInMaintenanceMode(mObject.IsAvailable,true).ToString();
                    column.Add("IsAvailable", sIsAvailable);

                    string sIsManaged = convertInMaintenanceMode(mObject.IsManaged, true).ToString();
                    column.Add("IsManaged", sIsManaged);

                    string sAgentIsUnavailable = "0";
                    if (!mObject.IsAvailable && !mObject.InMaintenanceMode)
                        sAgentIsUnavailable = "1";

                    column.Add("AgentIsUnavailable", sAgentIsUnavailable);

                    #endregion
                    stateList.Add((dynamic)row);

                }  // end foreach for MonitoringObject

                //List<dynamic> newstateList = stateList.OrderByDescending(x => x.AgentIsUnavailable).ThenBy(x => x.Icon).ToList();
                List<dynamic> newstateList = stateList.OrderBy(x => x.Icon).ToList();

                if (isCount)
                {
                    string strVal = "";
                    if (StateCondition == "")
                        strVal = newstateList.Count.ToSafeString();
                    else
                    {
                        switch (StateCondition)
                        {
                            case "StateHealthy":
                                strVal = HealthStateCount.ToSafeString();
                                break;
                            case "StateWarning":
                                strVal = WarningStateCount.ToSafeString();
                                break;
                            case "StateCritical":
                                strVal = CriticalStateCount.ToSafeString();
                                break;
                            case "StateGray":
                                strVal = GrayStateCount.ToSafeString();
                                break;
                            case "StateNotMonitor":
                                strVal = NotMonitorCount.ToSafeString();
                                break;
                            case "StateMaintenance":
                                strVal = MaintenceCount.ToSafeString();
                                break;
                        }

                    }
                    UpdateData((object)strVal);
                }
                else
                {
                    if (newstateList.Count > 0)
                        val = newstateList.ToArray();
                    else
                        val = GetStatesObjectForNoState("");

                    UpdateData((object)val);
                }
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateStateView moGroup: " + ex.Message + Environment.NewLine
                       + "StackTrace: " + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }

        }
        private void UpdateStateViewForGroup(string stateTargetGroup, MonitoringClass mClass, Dictionary<string, string> columnDict, bool isCount, string StateCondition, bool pathRemoveDomain, bool nameRemoveDomain, bool displayNameRemoveDomain)
        {
            bool stateTargetGroupIsName = true; // is not Guid
            if (stateTargetGroup.Contains("$MPElement[Name"))
            {
                string[] idSpliter = stateTargetGroup.Split(@"=".ToCharArray());
                stateTargetGroup = idSpliter[1].Replace("\"", "").Replace("]$", "");
            }
            else
                stateTargetGroupIsName = false; // is Guid

            bool foundGroup = false;
            ReadOnlyCollection<MonitoringObjectGroup> groups = _Mg.GetRootMonitoringObjectGroups();
            foreach (MonitoringObjectGroup group in groups)
            {
                if (stateTargetGroupIsName)
                {
                    if (group.FullName == stateTargetGroup)
                    {
                        foundGroup = true;
                        UpdateStateView(group, mClass, columnDict, isCount, StateCondition, pathRemoveDomain, nameRemoveDomain, displayNameRemoveDomain);
                    }
                }
                else if (group.Id.ToString() == stateTargetGroup)
                {
                    foundGroup = true;
                    UpdateStateView(group, mClass, columnDict, isCount, StateCondition, pathRemoveDomain, nameRemoveDomain, displayNameRemoveDomain);
                }
            }
            if (!foundGroup)
                UpdateData((object)-1);
        }

        public static dynamic ToDynamic(this object value)
        {
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(value.GetType()))
                expando.Add(property.Name, property.GetValue(value));
            return expando as ExpandoObject;
        } 
        
        private object[] GetStatesObjectForNoState(string columnInfo)
        {
            string[] columns = null;

            if ((string.IsNullOrEmpty(columnInfo)) || (!columnInfo.Contains("\\")))
            {
                //State|Maintenance Mode|Name|Path
                //Name|Id|SortOrder|Sortable|Sorted|Grouped|Width|SortIndex|Index
                string strRestpart = "|Id|Ascending|true|true|true|100|0|0";
                columns = new string[] { 
                    "State" + strRestpart,
                    "Maintenance Mode"+ strRestpart,
                    "Name"+ strRestpart,
                    "Path"+ strRestpart};
            }
            else
                columns = columnInfo.Split(@"\".ToCharArray());

            ArrayList ar = new ArrayList();
            object obj = new ExpandoObject();

            for (int i = 0; i < columns.Count(); i++)
            {
                string[] column = columns[i].Split(@"|".ToCharArray());
                // we need colName only; empty value for NoState
                ((IDictionary<string, object>)obj).Add(column[0], "");
            }
            ar.Add((dynamic)obj);
            return ar.ToArray();
        }

        private void UpdateAlertView(string viewName, bool isProperty, bool isCount)
        {
            try
            {
                string mvCriteriaString = "Name = '" + viewName + "'";


                MonitoringViewCriteria mvCriteria = new MonitoringViewCriteria(mvCriteriaString);
                ReadOnlyCollection<MonitoringView> mVs = _Mg.GetMonitoringViews(mvCriteria);

                if (mVs.Count > 0)
                {
                    MonitoringView mv = mVs[0];
                    string mvTarget = mv.Target.ToString();

                    string[] Identifier = mvTarget.Split(@"=".ToCharArray());
                    MonitoringClassCriteria mClassCriteria = new MonitoringClassCriteria("Id='" + Identifier[Identifier.Count() - 1] + "'");

                    ReadOnlyCollection<MonitoringClass> mClasses = _Mg.GetMonitoringClasses(mClassCriteria);
                    if (mClasses.Count > 0)
                    {
                        var configString = mv.Configuration;


                        var doc = XDocument.Parse("<Configuration>" + configString + "</Configuration>");

                        string alertCriteria = "";  // ***
                        string parsedString = "";
                        string alertTargetGroup = "";  //***
                        string columnInfo = "";        // ***
                        Dictionary<string, string> colDict = new Dictionary<string, string>();
                        # region ConfigurationParsing

                        foreach (XElement item in doc.Descendants())
                        {
                            if (item.Name.ToString() == "Criteria")
                            {
                                foreach (XElement subitem in item.Elements())
                                {
                                    string att = subitem.Name.ToString();
                                    switch (att)
                                    {
                                        case "SeverityList":
                                            parsedString = AlertViewCriteriaParser(att, subitem.Elements("Severity"));
                                            break;
                                        case "PriorityList":
                                            parsedString = AlertViewCriteriaParser(att, subitem.Elements("Priority"));
                                            break;
                                        case "SourceList":
                                            parsedString = AlertViewCriteriaParser(att, subitem.Elements("Source"));
                                            break;
                                        case "ResolutionState":
                                            parsedString = AlertViewCriteriaParser(att, subitem.Elements());
                                            break;
                                        case "Name":
                                            parsedString = "Name LIKE '" + subitem.Value + "'";
                                            break;
                                        case "Description":
                                            parsedString = "Description LIKE '" + subitem.Value + "'";
                                            break;
                                        case "TimeCreated":
                                            parsedString = AlertViewCriteriaParserForTimeRange(att, subitem.Elements());
                                            break;
                                        case "AssignedTo":
                                            parsedString = "Owner = '" + subitem.Value + "'";
                                            break;
                                        case "TicketId":
                                            parsedString = "TicketId = '" + subitem.Value + "'";
                                            break;
                                        case "InstanceName":
                                            parsedString = "MonitoringObjectFullName LIKE '" + subitem.Value + "'";
                                            break;
                                        case "LastModifiedBy":
                                            parsedString = "LastModifiedBy = '" + subitem.Value + "'";
                                            break;
                                        case "LastModifiedTime":
                                            parsedString = AlertViewCriteriaParserForTimeRange(att, subitem.Elements());
                                            break;
                                        case "ResolutionStateLastModifiedTime":
                                            parsedString = AlertViewCriteriaParserForTimeRange(att, subitem.Elements());
                                            break;
                                        case "TimeResolved":
                                            parsedString = AlertViewCriteriaParserForTimeRange(att, subitem.Elements());
                                            break;
                                        case "ResolvedBy":
                                            parsedString = "ResolvedBy = '" + subitem.Value + "'";
                                            break;
                                        case "TimeAdded":
                                            parsedString = AlertViewCriteriaParserForTimeRange(att, subitem.Elements());
                                            break;
                                        case "Site":
                                            parsedString = "SiteName = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField1":
                                            parsedString = "CustomField1 LIKE '" + subitem.Value + "'";
                                            break;
                                        case "CustomField2":
                                            parsedString = "CustomField2 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField3":
                                            parsedString = "CustomField3 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField4":
                                            parsedString = "CustomField4 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField5":
                                            parsedString = "CustomField5 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField6":
                                            parsedString = "CustomField6 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField7":
                                            parsedString = "CustomField7 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField8":
                                            parsedString = "CustomField8 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField9":
                                            parsedString = "CustomField9 = '" + subitem.Value + "'";
                                            break;
                                        case "CustomField10":
                                            parsedString = "CustomField10 = '" + subitem.Value + "'";
                                            break;
                                    }
                                    if (!string.IsNullOrEmpty(parsedString))
                                    {
                                        if (string.IsNullOrEmpty(alertCriteria))
                                            alertCriteria = parsedString;
                                        else
                                            alertCriteria = alertCriteria + " AND " + parsedString;
                                    }
                                } //end for
                            }
                            else if (item.Name.ToString() == "Target")
                            {
                                alertTargetGroup = item.Value;
                            }
                            else if (item.Name.ToString() == "Presentation")
                            {
                                string colName = "";
                                string colId = "";
                                //string colSortOrder = "";
                                //string colIsSortable = "";
                                //string colSorted = "";
                                //string colGrouped = "";
                                //string colWidth = "";
                                //string colSortIndex = "";
                                //string colIndex = "";

                                foreach (XElement columnItem in item.Elements("ColumnInfo"))
                                {
                                    if (columnItem.Attribute("Visible").Value == "true")
                                    {
                                        colName = columnItem.Element("Name").Value.ToString();
                                        colId = columnItem.Element("Id").Value.ToString();
                                        // colSortOrder = columnItem.Attribute("SortOrder").Value.ToString();
                                        // colIsSortable = columnItem.Attribute("IsSortable").Value.ToString();
                                        // colSorted = columnItem.Attribute("Sorted").Value.ToString();
                                        // colGrouped = columnItem.Attribute("Grouped").Value.ToString();
                                        //  colWidth = columnItem.Attribute("Width").Value.ToString();
                                        // colSortIndex = columnItem.Attribute("SortIndex").Value.ToString();
                                        // colIndex = columnItem.Attribute("Index ").Value.ToString();

                                        // hexadecimal value 0x20 needs to be handled in order to add above columns

                                        colDict.Add(colId, colName);

                                        if (String.IsNullOrEmpty(columnInfo))
                                            columnInfo = colName + "|" + colId;
                                        else
                                            columnInfo = columnInfo + "\\" +
                                                colName + "|" + colId;
                                    }
                                }
                            }
                        } // end for

                        #endregion

                        MonitoringAlertCriteria mAlertCriteria = null;
                        if (!String.IsNullOrEmpty(parsedString))
                        {
                            mAlertCriteria = new MonitoringAlertCriteria(alertCriteria);
                        }


                        if (isProperty)
                            UpdateProperties();
                        else
                        {

                            if (!string.IsNullOrEmpty(alertTargetGroup))
                            {
                                UpdateAlertViewForGroup(alertTargetGroup, mClasses[0], mAlertCriteria, colDict, isCount);
                            }
                            else
                            {
                                bool noRelated = (mClasses[0].Name == "System.Entity");
                                UpdateAlertView(mClasses[0], mAlertCriteria, colDict, noRelated, isCount);
                            }
                        }
                    }
                    else //mClasses.Count = 0
                    {
                        UpdateData((object)-1);
                    }
                }
                else // mVs.Count = 0
                {
                    UpdateData((object)-1);
                }
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateAlertView Error: " + ex.Message);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }
        }
        private void UpdateAlertView(MonitoringClass mClass, MonitoringAlertCriteria mAlertCriteria, Dictionary<string, string> displayDict, bool noRelated, bool isCount)
        {
            try
            {

                object[] val = null;
                ReadOnlyCollection<PartialMonitoringObject> pmObjects = _Mg.GetPartialMonitoringObjects(mClass);
                List<string> aList = new List<string>();
                List<dynamic> alertList = new List<dynamic>(); 
                int intNmaxAlerts = Convert.ToInt16(this._DasGenericClient.NAlerts);
                if (intNmaxAlerts == 0)
                    intNmaxAlerts = int.MaxValue;
                int intNAlerts = 0;

                ManagementGroupAdministration mga = _Mg.GetAdministration();
                string s = mga.Settings.GetDefaultValue(Settings.NotificationServer.WebAddresses.WebConsole);
                string sAlert = s.Replace("default.aspx", "") + "/InternalPages/AlertPropertyPage.aspx?AlertId=";

                if (pmObjects.Count == 0 || (pmObjects == null))
                {
                    val = GetAlertsObjectForNoAlert("");
                    UpdateData((object)val);
                    return;
                }

                Dictionary<string, string> valueDict = new Dictionary<string, string>(displayDict);
                List<PartialMonitoringObject> pmObjectsLists = pmObjects.OrderByDescending(x => x.HealthState).ToList();

                foreach (PartialMonitoringObject pmObject in pmObjectsLists)
                {
                    MonitoringAlertReader mAlertReader = null;
                    if (mAlertCriteria == null)
                        mAlertReader = pmObject.GetMonitoringAlertReader(Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);
                    else
                        mAlertReader = pmObject.GetMonitoringAlertReader(mAlertCriteria, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);

                    MonitoringAlert mAlert = null;
                    while (mAlertReader.Read())
                    {
                        mAlert = mAlertReader.GetMonitoringAlert();

                        //if (intNAlerts < intNmaxAlerts)
                        if (!aList.Contains(mAlert.Id.ToSafeString()) && (intNAlerts < intNmaxAlerts))
                        {
                            intNAlerts++;
                            int d = (DateTime.UtcNow - mAlert.TimeAdded).Days;
                            int h = (DateTime.UtcNow - mAlert.TimeAdded).Hours;
                            int m = (DateTime.UtcNow - mAlert.TimeAdded).Minutes;
                                
                                dynamic obj = new ExpandoObject();
                            ((IDictionary<string, object>)obj).Add("Icon", convertSeverity(mAlert.Severity));
                            ((IDictionary<string, object>)obj).Add("Severity", mAlert.Severity.ToSafeString());
                            ((IDictionary<string, object>)obj).Add("Maintenance Mode", convertInMaintenanceMode(mAlert.MonitoringObjectInMaintenanceMode,false));
                            ((IDictionary<string, object>)obj).Add("Name", mAlert.Name.ToSafeString());
                            ((IDictionary<string, object>)obj).Add("Resolution State", convertResolution(mAlert.ResolutionState.ToSafeString()));
                            ((IDictionary<string, object>)obj).Add("Created", mAlert.TimeRaised.ToLocalTime().ToSafeString());
                            string Age = d.ToString() + " days, " + h.ToString() + " hours," + m.ToString() + " mins";
                            ((IDictionary<string, object>)obj).Add("Age", Age);
                            ((IDictionary<string, object>)obj).Add("Detail", sAlert + mAlert.Id.ToSafeString());

                            

                            alertList.Add((dynamic)obj);
                            aList.Add(mAlert.Id.ToSafeString());
                        }
                    } //end while

                    if (!noRelated) // for class = System.Entity only
                    {
                        ReadOnlyCollection<PartialMonitoringObject> relatedPmObjects = pmObject.GetRelatedPartialMonitoringObjects(mClass);
                        MonitoringAlert relatedmAlert = null;
                        foreach (PartialMonitoringObject relatedPmObject in relatedPmObjects)
                        {
                            MonitoringAlertReader relatedMaReader = null;
                            if (mAlertCriteria == null)
                                relatedMaReader = relatedPmObject.GetMonitoringAlertReader(mAlertCriteria, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);
                            else
                                relatedMaReader = relatedPmObject.GetMonitoringAlertReader(Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);

                            while (relatedMaReader.Read())
                            {
                                relatedmAlert = relatedMaReader.GetMonitoringAlert();
                                if (!aList.Contains(relatedmAlert.Id.ToSafeString()) && (intNAlerts < intNmaxAlerts))
                                {
                                    intNAlerts++;
                                    int rd = (DateTime.UtcNow - relatedmAlert.TimeAdded).Days;
                                    int rh = (DateTime.UtcNow - relatedmAlert.TimeAdded).Hours;
                                    int rm = (DateTime.UtcNow - relatedmAlert.TimeAdded).Minutes;                        
                                       
                                        dynamic obj = new ExpandoObject();
                                    ((IDictionary<string, object>)obj).Add("Icon", convertSeverity(relatedmAlert.Severity));
                                    ((IDictionary<string, object>)obj).Add("Severity", relatedmAlert.Severity.ToSafeString());
                                    ((IDictionary<string, object>)obj).Add("Maintenance Mode", convertInMaintenanceMode(relatedmAlert.MonitoringObjectInMaintenanceMode,false));
                                    ((IDictionary<string, object>)obj).Add("Name", relatedmAlert.Name.ToSafeString());
                                    ((IDictionary<string, object>)obj).Add("Resolution State", convertResolution(relatedmAlert.ResolutionState.ToSafeString()));
                                    ((IDictionary<string, object>)obj).Add("Created", relatedmAlert.TimeRaised.ToLocalTime().ToSafeString());
                                    string Age = rd.ToString() + " days, " + rh.ToString() + " hours," + rm.ToString() + " mins";
                                    ((IDictionary<string, object>)obj).Add("Age", Age);
                                    ((IDictionary<string, object>)obj).Add("Detail", sAlert + relatedmAlert.Id.ToSafeString());

                                    alertList.Add((dynamic)obj);
                                    aList.Add(relatedmAlert.Id.ToSafeString());
                                }
                            } // end while for relatedOBject
                        } // end foreach for PartialMonitoringObject
                    } // noRelated
                } // end foreach for 


                if (isCount)
                {
                    string strVal = alertList.Count.ToSafeString();
                    UpdateData((object)strVal);
                }
                else
                {
                    val = alertList.OrderByDescending(x => x.Icon).ToArray();

                    if (val != null)
                        UpdateData((object)val);
                    else
                        UpdateData((object)-1);
                }
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("Message: " + ex.Message + Environment.NewLine + "StackTrace: " + ex.StackTrace);
            }
        }
        private void UpdateAlertView(MonitoringObjectGroup moGroup, MonitoringClass mClass, MonitoringAlertCriteria mAlertCriteria, Dictionary<string, string> colDict, bool isCount)
        {

            MonitoringAlertReader maReader = null;
            if (mAlertCriteria == null)
                maReader = moGroup.GetMonitoringAlertReader(mClass, Microsoft.EnterpriseManagement.Common.TraversalDepth.OneLevel);
            else
                maReader = moGroup.GetMonitoringAlertReader(mAlertCriteria, mClass, Microsoft.EnterpriseManagement.Common.TraversalDepth.OneLevel);

            List<dynamic> alertList = new List<dynamic>();
            int intNmaxAlerts = Convert.ToInt16(this._DasGenericClient.NAlerts);
            if (intNmaxAlerts == 0)
                intNmaxAlerts = int.MaxValue;
            int intNAlerts = 0;

            ManagementGroupAdministration mga = _Mg.GetAdministration();
            string s = mga.Settings.GetDefaultValue(Settings.NotificationServer.WebAddresses.WebConsole);
            string sAlert = s.Replace("default.aspx", "") + "/InternalPages/AlertPropertyPage.aspx?AlertId=";

            object[] val = null;
            MonitoringAlert mAlert;
            while (maReader.Read())
            {
                mAlert = maReader.GetMonitoringAlert();
                if (!alertList.Contains(mAlert.Id.ToString()) && (intNAlerts < intNmaxAlerts))
                {
                    intNAlerts++;
                    int d = (DateTime.UtcNow - mAlert.TimeResolutionStateLastModified).Days;
                    int h = (DateTime.UtcNow - mAlert.TimeResolutionStateLastModified).Hours;
                    int m = (DateTime.UtcNow - mAlert.TimeResolutionStateLastModified).Minutes;

                    dynamic obj = new ExpandoObject();
                    ((IDictionary<string, object>)obj).Add("Icon", convertSeverity(mAlert.Severity));
                    ((IDictionary<string, object>)obj).Add("Severity", mAlert.Severity.ToSafeString());
                    ((IDictionary<string, object>)obj).Add("Maintenance Mode", convertInMaintenanceMode(mAlert.MonitoringObjectInMaintenanceMode,false).ToSafeString());
                    ((IDictionary<string, object>)obj).Add("Name", mAlert.Name);
                    ((IDictionary<string, object>)obj).Add("Resolution State", convertResolution(mAlert.ResolutionState.ToSafeString()));
                    ((IDictionary<string, object>)obj).Add("Created", mAlert.TimeRaised.ToLocalTime().ToString());
                    string Age = d.ToString() + " days, " + h.ToString() + " hours," + m.ToString() + " mins";
                    ((IDictionary<string, object>)obj).Add("Age", Age);
                    ((IDictionary<string, object>)obj).Add("Detail", sAlert + mAlert.Id.ToSafeString());
                    alertList.Add((dynamic)obj);
                }
            }

            maReader.Dispose();

            if (isCount)
            {
                string strVal = alertList.Count.ToSafeString();
                UpdateData((object)strVal);
            }
            else
            {
                if (alertList.Count > 0)
                    val = alertList.OrderByDescending(x => x.Icon).ToArray();
                else
                    val = GetAlertsObjectForNoAlert("");

                if (val != null)
                    UpdateData((object)val);
                else
                    UpdateData((object)-1);
            }
        }
        private void UpdateAlertViewForGroup(string alertTargetGroup, MonitoringClass mClass, MonitoringAlertCriteria mAlertCriteria, Dictionary<string, string> colDict, bool isCount)
        {
            bool alertTargetGroupIsName = true; // is not Guid
            if (alertTargetGroup.Contains("$MPElement[Name"))
            {
                string[] idSpliter = alertTargetGroup.Split(@"=".ToCharArray());
                alertTargetGroup = idSpliter[1].Replace("\"", "").Replace("]$", "");

            }
            else
                alertTargetGroupIsName = false; // is Guid

            bool foundGroup = false;
            ReadOnlyCollection<MonitoringObjectGroup> groups = _Mg.GetRootMonitoringObjectGroups();
            foreach (MonitoringObjectGroup group in groups)
            {
                if (alertTargetGroupIsName)
                {
                    if (group.FullName == alertTargetGroup)
                    {
                        foundGroup = true;
                        UpdateAlertView(group, mClass, mAlertCriteria, colDict, isCount);
                    }
                }
                else if (group.Id.ToString() == alertTargetGroup)
                {
                    foundGroup = true;
                    UpdateAlertView(group, mClass, mAlertCriteria, colDict, isCount);
                }
            }
            if (!foundGroup)
                UpdateData((object)-1);
        }
        private object[] GetAlertsObjectForNoAlert(string columnInfo)
        {
            string[] columns = null;


            if ((string.IsNullOrEmpty(columnInfo)) || (!columnInfo.Contains("\\")))
            {
                //Name|Id|SortOrder|Sortable|Sorted|Grouped|Width|SortIndex|Index
                string strRestpart = "|Id|Ascending|true|true|true|100|0|0";
                columns = new string[] { 
                    "Icon" + strRestpart,
                    "Sevenity"+ strRestpart,
                    "Source"+ strRestpart,
                    "Maintenance Mode"+ strRestpart,
                    "Name"+ strRestpart,
                    "Resolution State"+ strRestpart,
                    "Created"+ strRestpart,
                    "Age"+ strRestpart };
            }
            else
                columns = columnInfo.Split(@"\".ToCharArray());

            ArrayList ar = new ArrayList();
            object obj = new ExpandoObject();

            for (int i = 0; i < columns.Length - 1; i++)
            {
                string[] column = columns[i].Split(@"|".ToCharArray());
                // we need colName only; empty value for NoAlert 
                ((IDictionary<string, object>)obj).Add(column[0], "");
            }
            ar.Add((dynamic)obj);
            return ar.ToArray();
        }

        private string StateViewCriteriaParser(string property, IEnumerable<XElement> subItems)
        {
            string ret = "";
            switch (property)
            {
                case "SeverityList":
                    foreach (XElement subItem in subItems)
                    {
                        if (String.IsNullOrEmpty(ret))
                            ret = "Severity ='" + convertSeverityState(subItem.Value) + "'";
                        else
                            ret = ret + " or Severity ='" + convertSeverityState(subItem.Value) + "'";
                    }
                    break;
                case "SourceList": // whether IsMonitorAlert needs to be specified or not
                    foreach (XElement subItem in subItems)
                    {
                        string id = subItem.Element("Id").Value;
                        if (id.Contains("$MPElement[Name"))
                        {
                            string[] idSpliter = id.Split(@"=".ToCharArray());
                            id = idSpliter[1].Replace("\"", "").Replace("]$", ""); ///////////////// needs to handle; Rule Name needs to be converted to Rule ID////
                        }

                        if (String.IsNullOrEmpty(ret))
                            ret = "MonitoringRuleId ='" + id + "'";
                        else
                            ret = ret + " or MonitoringRuleId ='" + id + "'";
                    }
                    break;
            }

            return ret;
        }
        private string AlertViewCriteriaParser(string property, IEnumerable<XElement> subItems)
        {
            string ret = "";
            switch (property)
            {
                case "SeverityList":
                    foreach (XElement subItem in subItems)
                    {
                        if (String.IsNullOrEmpty(ret))
                            ret = "Severity ='" + convertSeverity(subItem.Value) + "'";
                        else
                            ret = ret + " or Severity ='" + convertSeverity(subItem.Value) + "'";
                    }
                    break;
                case "PriorityList":
                    foreach (XElement subItem in subItems)
                    {
                        if (string.IsNullOrEmpty(ret))
                            ret = "Priority ='" + subItem.Value + "'";
                        else
                            ret = ret + " or Priority ='" + subItem.Value + "'";
                    }
                    break;
                case "SourceList": // whether IsMonitorAlert needs to be specified or not
                    foreach (XElement subItem in subItems)
                    {
                        string id = subItem.Element("Id").Value;
                        if (id.Contains("$MPElement[Name"))
                        {
                            string[] idSpliter = id.Split(@"=".ToCharArray());
                            id = idSpliter[1].Replace("\"", "").Replace("]$", ""); ///////////////// needs to handle; Rule Name needs to be converted to Rule ID////
                        }

                        if (String.IsNullOrEmpty(ret))
                            ret = "MonitoringRuleId ='" + id + "'";
                        else
                            ret = ret + " or MonitoringRuleId ='" + id + "'";
                    }
                    break;
                case "ResolutionState":
                    foreach (XElement subItem in subItems)
                    {
                        if (subItem.Name == "State") // condition 1
                        {
                            if (string.IsNullOrEmpty(ret))
                                ret = "ResolutionState ='" + subItem.Value + "'";
                            else
                                ret = ret + " or ResolutionState ='" + subItem.Value + "'";
                        }
                        else if (subItem.Name == "StateRange") // condition 2
                        {
                            string attributeValue = subItem.Attribute("Operator").Value;
                            string strOperator = "";
                            switch (attributeValue)
                            {
                                case "NotEquals":
                                    strOperator = "!=";
                                    break;
                                case "Equals":
                                    strOperator = "=";
                                    break;
                                case "LessThan":
                                    strOperator = "<";
                                    break;
                                case "AtMost":
                                    strOperator = ">=";
                                    break;
                                case "GreaterThan":
                                    strOperator = ">";
                                    break;
                                case "AtLeast":
                                    strOperator = "<=";
                                    break;
                            }
                            ret = "ResolutionState " + strOperator + " '" + subItem.Value + "'";
                        }
                    }
                    break;
            }

            return ret;
        }
        private string AlertViewCriteriaParserForTimeRange(string property, IEnumerable<XElement> subItems)
        {
            string ret = "";
            string strProperty = "";
            switch (property)
            {
                case "TimeCreated":
                    strProperty = "TimeRaised";
                    break;
                case "LastModifiedTime":
                    strProperty = "LastModified";
                    break;
                case "ResolutionStateLastModifiedTime":
                    strProperty = "TimeResolutionStateLastModified";
                    break;
                case "TimeResolved":
                    strProperty = "TimeResolved";
                    break;
                case "TimeAdded":
                    strProperty = "TimeAdded";
                    break;
            }

            foreach (XElement subItem in subItems)
            {
                if (subItem.Name == "Range") // condition 1
                {
                    foreach (XElement rangeItem in subItem.Elements())
                    {
                        if (rangeItem.Name == "After")
                        {
                            if (String.IsNullOrEmpty(ret))
                                ret = strProperty + " >='" + rangeItem.Value + "'";
                            else
                                ret = ret + " AND " + strProperty + " >='" + rangeItem.Value + "'";
                        }
                        else if (rangeItem.Name == "Before")
                        {
                            if (String.IsNullOrEmpty(ret))
                                ret = strProperty + " <='" + rangeItem.Value + "'";
                            else
                                ret = ret + " AND " + strProperty + " <='" + rangeItem.Value + "'";
                        }
                    }
                }
                else if (subItem.Name == "WithinLast") // condition 2
                {
                    string attributeValue = subItem.Attribute("Unit").Value;
                    double withinLastValue = Convert.ToDouble(subItem.Value);
                    withinLastValue = 0 - withinLastValue;
                    string timeCriteria = "";
                    switch (attributeValue)
                    {
                        case "Day":
                            timeCriteria = DateTime.Now.AddDays(withinLastValue).ToUniversalTime().ToString("G");
                            break;
                        case "Hour":
                            timeCriteria = DateTime.Now.AddHours(withinLastValue).ToUniversalTime().ToString("G");
                            break;
                        case "Minute":
                            timeCriteria = DateTime.Now.AddMinutes(withinLastValue).ToUniversalTime().ToString("G");
                            break;
                        case "Second":
                            timeCriteria = DateTime.Now.AddSeconds(withinLastValue).ToUniversalTime().ToString("G");
                            break;
                    }
                    ret = strProperty + " >='" + timeCriteria + "'";
                }
            }

            return ret;
        }

        // v2.5
        private void UpdateSplitedValue(string str, bool replace)
        {
            string[] splitedValues = str.Split(@"|".ToCharArray());
            //string val = splitedValues[splitedValues.Length - 1]; ==> 2.6.0829.01
            string val = "";

            for (int i = 1; i < splitedValues.Length; i++)
            {
                if (i == splitedValues.Length - 1)
                    val = splitedValues[splitedValues.Length - i] + val;
                else
                    val = "|" + splitedValues[splitedValues.Length - i] + val;
            }

            if (replace)
                val = val.Replace("/", "\\"); // for ViewPath only
            if (String.IsNullOrEmpty(val))
                UpdateData((object)-1);
            else
                UpdateData((object)val);
        }
        private void UpdatePerformance(string instanceName, string counterName, string objectName, string pathName, string toGetWhat)
        {
            string instanceCriteria = "";
            if (instanceName != "Value")
                instanceCriteria = " AND InstanceName ='" + instanceName + "'";

            string criteriaString = "MonitoringObjectPath= '" + pathName + "' AND ObjectName= '" + objectName + "' AND CounterName='" + counterName + "'" + instanceCriteria;  
            MonitoringPerformanceDataCriteria mpdCriteria = new MonitoringPerformanceDataCriteria(criteriaString);

            try
            {
                if (_Mg == null)
                    _DasGenericClient.GetConnection(_DasGenericClient.ComputerName);
                else if (!_Mg.IsConnected)
                    _Mg.Reconnect();

                object val = null;
 
                ReadOnlyCollection<MonitoringPerformanceData> mpDataAll = this._Mg.GetMonitoringPerformanceData(mpdCriteria);
                if (mpDataAll.Count == 0)
                    UpdateData((object)-1);
                else
                {
                    ReadOnlyCollection<MonitoringPerformanceDataValue> mpdvs = mpDataAll[0].GetValues(DateTime.UtcNow.AddHours(-1), DateTime.UtcNow);
                    int cnt = mpdvs.Count;
                    if (cnt == 0)
                        UpdateData((object)-1);
                    else
                    {
                        switch (toGetWhat)
                        {
                            case "TimeAdded":
                                //Dictionary<string, MonitoringPerformanceDataValue> dictionary = mpdvs.ToDictionary(p => p.SampleValue.ToString());
                                //ArrayList ar = new ArrayList();
                                //ar.AddRange(dictionary);
                                val = mpdvs[cnt - 1].TimeAdded.ToLocalTime().ToString();
                                //valueAL = mpdvs.Select(pkg => pkg.SampleValue).ToArray().Select(x => x.ToString()).ToArray();
                                //val = ar.ToArray();
                                break;
                            case "TimeSampled":
                                val = mpdvs[cnt - 1].TimeSampled.ToLocalTime().ToString();
                                break;
                            default:
                                val = mpdvs[cnt - 1].SampleValue.ToString();
                                break;
                        }
                        if (val != null)
                            UpdateData((object)val);
                        else
                            UpdateData((object)-1);
                    }
                }
            }
            catch (ServerDisconnectedException dx)
            {
                LogUtility.LogMessage("UpdatePerformance: " + dx.Message);
                _Mg.Reconnect();
                UpdatePerformance(instanceName, counterName, objectName, pathName, toGetWhat);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdatePerformance: " + ex.Message);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }

        }

        private void UpdateTopN(string objName, string counterName, string viewName, bool ascending, bool removeDomain, string formater, bool integerOnly, string maxmin)
        {
            try
            {
                if (_Mg == null)
                    _DasGenericClient.GetConnection(_DasGenericClient.ComputerName);
                else if (!_Mg.IsConnected)
                    _Mg.Reconnect();

                MonitoringViewCriteria viewCriteria = new MonitoringViewCriteria("Name = '" + viewName + "'");
                ReadOnlyCollection<MonitoringView> views = _Mg.GetMonitoringViews(viewCriteria);

                if (views.Count != 1)
                {
                    UpdateData((object)-1);
                    LogUtility.LogMessage("UpdateTopN: Failed to retrieve the specified view: " + viewName);
                    return;
                }

                string targetGroupName = "";

                MonitoringView v = views[0];
                string mvTarget = v.Target.ToString();
                string[] Identifier = mvTarget.Split(@"=".ToCharArray());
                string strClass = Identifier[Identifier.Count() - 1];
                string ruleList = "";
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
                            }
                        }
                    }
                    else if (item.Name.ToString() == "Target")
                        targetGroupName = item.Value;
                } // Root/end foreach

                    ruleList = GetRuleList(ruleList);

                string strPerfCriteria = GetPerfCriteriaString(objName, counterName, "", ruleList);
                MonitoringPerformanceDataReader mpdataReader = GetMoPerfDataReader(targetGroupName, strPerfCriteria, strClass);

                object[] val = null;
   
                List<dynamic> topNList = new List<dynamic>();
                while (mpdataReader.Read())
                {
                        MonitoringPerformanceData mpdata = mpdataReader.GetMonitoringPerformanceData();
                        dynamic obj = new ExpandoObject();

                        if (removeDomain)
                        {
                            string[] pathcollection = mpdata.MonitoringObjectPath.ToSafeString().Split('.');
                            if (pathcollection.Length !=0)
                                ((IDictionary<string, object>)obj).Add("Path", pathcollection[0]); // just keep host name
                            else
                                ((IDictionary<string, object>)obj).Add("Path", mpdata.MonitoringObjectPath.ToSafeString());
                        }
                        else
                            ((IDictionary<string, object>)obj).Add("Path", mpdata.MonitoringObjectPath.ToSafeString());
                        
                        ((IDictionary<string, object>)obj).Add("Object", mpdata.ObjectName.ToSafeString());
                        ((IDictionary<string, object>)obj).Add("Counter", mpdata.CounterName.ToSafeString());
                        if (string.IsNullOrEmpty(mpdata.InstanceName))
                            ((IDictionary<string, object>)obj).Add("Instance", "");
                        else
                            ((IDictionary<string, object>)obj).Add("Instance", mpdata.InstanceName.ToSafeString());

                        ReadOnlyCollection<MonitoringPerformanceDataValue> mpdvs = mpdata.GetValues(DateTime.UtcNow.AddHours(-1), DateTime.UtcNow);
                        int cnt = mpdvs.Count;
                        if (cnt != 0)
                        {
                            if (mpdvs[cnt - 1].SampleValue.HasValue)
                            {
                                double? dValue = -1;
                                dValue = mpdvs[cnt - 1].SampleValue.Value;
                                if (dValue != null)
                                {
                                    if (integerOnly)
                                        dValue = Math.Truncate(dValue.Value);

                                    if (!string.IsNullOrEmpty(formater))

                                        dValue = Convert.ToDouble(String.Format(formater, dValue));
                                }
        

                                ((IDictionary<string, object>)obj).Add("Value", dValue);
                                topNList.Add((dynamic)obj);

                            }
                        }
                } 
                 int takes = 0;
                 int maxrec = Convert.ToInt32(this._DasGenericClient.TopN);
                 if (topNList.Count < maxrec)
                     takes = topNList.Count;
                 else
                     takes = maxrec;

               if (ascending)
                   val = topNList.OrderBy(x => x.Value).ThenBy(x => x.Path).ToArray().Take(takes).ToArray();
               else
                   val = topNList.OrderByDescending(x => x.Value).ThenByDescending(x => x.Path).ToArray().Take(takes).ToArray();

               if (String.IsNullOrEmpty(maxmin))
               {

                   if (val != null)
                       UpdateData((object)val);
                   else
                   {
                       UpdateData((object)-1);
                       LogUtility.LogMessage("UpdateTopN: val = null, counterString: " + strPerfCriteria);
                   }
               }
               else
               {
                   double? dValue2 = -1;
                   if (maxmin == "avg" && val != null)
                       dValue2 = topNList.Average(x => Convert.ToInt32(x.Value));
                   else if (maxmin == "max" && val != null)
                       dValue2 = topNList.Max(x => x.Value);
                   else if (maxmin == "min" && val != null)
                       dValue2 = topNList.Min(x => x.Value);

                   if (dValue2 != -1)
                   {
                       if (integerOnly)
                           dValue2 = Math.Truncate(dValue2.Value);
                           //dValue2 = Math.Truncate(dValue2.Value);

                       if (!string.IsNullOrEmpty(formater))
                           if (dValue2 !=null)
                            dValue2 = Convert.ToDouble(String.Format(formater,dValue2));
                       UpdateData((object)dValue2);
                   }
                   else
                   {
                       UpdateData((object)-1);
                       LogUtility.LogMessage("UpdateTopNMaxMin: val = null, counterString: " + strPerfCriteria);
                   }

               }
                
            }
            catch (ServerDisconnectedException dx)
            {
                LogUtility.LogMessage("UpdateTopN Error: " + dx.Message);
                _Mg.Reconnect();
                UpdateTopN(objName, counterName, viewName, ascending, removeDomain, formater, integerOnly, maxmin);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateTopN: " + " Source: "+  ex.Source + " Message: " +ex.Message);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }

        }

        private string GetRuleList(string p)
        {
            if (string.IsNullOrEmpty(p))
                return p;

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

        private string GetMonitoringRuleId(string MonitoringRuleName)
        {
            MonitoringRuleCriteria mRuleCriteria = new MonitoringRuleCriteria("Name = '" + MonitoringRuleName + "'");
            ReadOnlyCollection<MonitoringRule> mRules = _Mg.GetMonitoringRules(mRuleCriteria);
            if (mRules.Count > 0)
                return mRules[0].Id.ToString();
            else
                return "";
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
                        mpdataReader = _Mg.GetMonitoringPerformanceDataReader(perfCriteria, mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive);
                    else
                    { mpdataReader = _Mg.GetMonitoringPerformanceDataReader(mclass, Microsoft.EnterpriseManagement.Common.TraversalDepth.Recursive); }
                }
                else
                {
                    if (perfCriteria != null)
                        mpdataReader = _Mg.GetMonitoringPerformanceDataReader(perfCriteria);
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
            ReadOnlyCollection<MonitoringObjectGroup> groups = _Mg.GetRootMonitoringObjectGroups();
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
        private MonitoringClass GetClass(string id)
        {
            try
            {
                ReadOnlyCollection<MonitoringClass> mClasses =  _Mg.GetMonitoringClasses(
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
        private string GetPerfCriteriaString(string objName, string counterName, string instanceName, string ruleList)
        {
            string strPerfCriteria = "";
            Regex pattern = new Regex(@"^\%|\%$");
            if (objName != "")
            {
                string equation1 = " = ";
                if (pattern.IsMatch(objName))
                    equation1 = " LIKE ";

                strPerfCriteria = "ObjectName" + equation1 + "'" + objName + "'";
            }
            if (counterName != "")
            {
                string equation2 = " = ";
                //if (counterName.Contains("%"))
                if (pattern.IsMatch(counterName))
                    equation2 = " LIKE ";
                if (String.IsNullOrEmpty(strPerfCriteria))
                    strPerfCriteria = "CounterName" + equation2 + "'" + counterName + "'";
                else
                    strPerfCriteria = strPerfCriteria + " AND CounterName" + equation2 + "'" + counterName + "'";
            }

            if (instanceName != "")
            {
                string equation3 = " = ";
                //if (instanceName.Contains("%"))
                if (pattern.IsMatch(instanceName))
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


        // ================================================


        private object getPropertyValuesForSolo(string className, MonitoringObject mo) // for specific states only
        {
            try
            {
                ArrayList list = new ArrayList();
                ReadOnlyCollection<MonitoringClassProperty> monitoringClassProperties = mo.GetMonitoringProperties();
                if (monitoringClassProperties.Count == 0)
                    return -1;

                string returnString = "";
                foreach (MonitoringClassProperty property in monitoringClassProperties)
                {

                    object propertyObj = mo.GetMonitoringPropertyValue(property);
                    if (propertyObj == null)
                        propertyObj = "";

                    returnString = returnString + property.Name + ":  " + propertyObj.ToString() + Environment.NewLine;
                }

                return returnString;
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getPropertyValuesForSolo: StackTrace :" + ex.Message + Environment.NewLine + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }
        }

        private object getStatesPersonalized(string className)
        {
            try
            {
                MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");

                ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
                if (monitoringClasses.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(monitoringClasses[0]);
                if (monitoringObjects.Count == 0)
                    return -1;

                System.Collections.Generic.List<MonitoringObject> ObjectsList = monitoringObjects.OrderByDescending(x => x.HealthState).ToList();

                if (ObjectsList.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringClassProperty> monitoringProperties = null;
                ArrayList list = new ArrayList();
                foreach (MonitoringObject mo in ObjectsList)
                {
                    if (monitoringProperties == null)
                        monitoringProperties = mo.GetMonitoringProperties();

                    object obj = new ExpandoObject();
                    foreach (MonitoringClassProperty classProperty in monitoringProperties)
                    {
                        ((IDictionary<string, object>)obj).Add(classProperty.Name, mo.GetMonitoringPropertyValue(classProperty));
                    }
                    list.Add((dynamic)obj);
                }
                return list.ToArray();
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getStates: StackTrace :" + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }

        }
        private object getStates(string className)
        {
            try
            {
               
                MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");

                ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
                if (monitoringClasses.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(monitoringClasses[0]);
                if (monitoringObjects.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringClassProperty> monitoringClassProperties = null;
                System.Collections.Generic.List<MonitoringObject> ObjectsList = monitoringObjects.OrderByDescending(x => x.HealthState).ToList();
                ArrayList list = new ArrayList();
                foreach (MonitoringObject mo in ObjectsList)
                {
                    if (monitoringClassProperties == null)
                        monitoringClassProperties = mo.GetMonitoringProperties();

                    object obj = new ExpandoObject();
                    ((IDictionary<string, object>)obj).Add("HealthState", mo.HealthState.ToString());
                    ((IDictionary<string, object>)obj).Add("StateNo", convertHealthState(mo.HealthState));
                    ((IDictionary<string, object>)obj).Add("InMaintenanceMode", mo.InMaintenanceMode.ToString());
                   ((IDictionary<string, object>)obj).Add("InMaNo", convertInMaintenanceMode(mo.InMaintenanceMode,false));
                    ((IDictionary<string, object>)obj).Add("Name", mo.Name);
                    ((IDictionary<string, object>)obj).Add("Path", mo.Path);
                    if (!string.IsNullOrEmpty(mo.StateLastModified.ToString()))
                        ((IDictionary<string, object>)obj).Add("StateLastModified", mo.StateLastModified.Value.ToLocalTime().ToString());

                    foreach( MonitoringClassProperty mcp in monitoringClassProperties)
                    {
                        try
                        {
                            string strAdded = mcp.Name;
                            object objAdded = mo.GetMonitoringPropertyValue(mcp);
                            if (!((IDictionary<string, object>)obj).ContainsKey(strAdded))
                            {
                                ((IDictionary<string, object>)obj).Add(strAdded, objAdded);
                                
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }

                    list.Add((dynamic)obj);
                }
                return list.ToArray();
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getStates: " + ex.Message + "  ==>  " + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }

        }
        private object getStates(string className, string serverName)
        {
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");

            ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
            if (monitoringClasses.Count > 0)
            {
                MonitoringObjectGenericCriteria ObjCriteria = new MonitoringObjectGenericCriteria("Name = '" + serverName + "'");
                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(ObjCriteria, monitoringClasses[0]);
                if (monitoringObjects.Count > 0)
                {
                    System.Collections.Generic.List<MonitoringObject> ObjectsList = monitoringObjects.OrderByDescending(x => x.HealthState).ToList();
                    ArrayList list = new ArrayList();
                    foreach (MonitoringObject mo in ObjectsList)
                    {
                        object obj = new ExpandoObject();
                        ((IDictionary<string, object>)obj).Add("HealthState", mo.HealthState.ToString());
                        ((IDictionary<string, object>)obj).Add("HealthStateNo", convertHealthState(mo.HealthState));
                        ((IDictionary<string, object>)obj).Add("InMaintenanceMode", mo.InMaintenanceMode.ToString());
                        ((IDictionary<string, object>)obj).Add("InMaintenanceModeNo", convertInMaintenanceMode(mo.InMaintenanceMode,false));
                        ((IDictionary<string, object>)obj).Add("Name", mo.DisplayName);
                        ((IDictionary<string, object>)obj).Add("FullName", mo.FullName);
                        ((IDictionary<string, object>)obj).Add("Path", mo.Path);
                        if (!string.IsNullOrEmpty(mo.StateLastModified.ToString()))
                            ((IDictionary<string, object>)obj).Add("StateLastModified", mo.StateLastModified.Value.ToLocalTime().ToString());

                        list.Add((dynamic)obj);
                    }
                    return list.ToArray();
                }
                else
                {
                    return -1;
                }
            } //end if
            else
                return -1;
        }
        private object getStates(string className, string serverName, bool showProperties)
        {
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");

            ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
            if (monitoringClasses.Count > 0)
            {
                MonitoringObjectGenericCriteria ObjCriteria = new MonitoringObjectGenericCriteria("Name = '" + serverName + "'");
                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(ObjCriteria, monitoringClasses[0]);
                if (monitoringObjects.Count > 0)
                {
                    System.Collections.Generic.List<MonitoringObject> ObjectsList = monitoringObjects.OrderByDescending(x => x.HealthState).ToList();
                    ArrayList list = new ArrayList();
                    foreach (MonitoringObject mo in ObjectsList)
                    {
                        object obj = new ExpandoObject();
                        ((IDictionary<string, object>)obj).Add("HealthState", mo.HealthState.ToString());
                        ((IDictionary<string, object>)obj).Add("HealthStateNo", convertHealthState(mo.HealthState));
                        ((IDictionary<string, object>)obj).Add("InMaintenanceMode", mo.InMaintenanceMode.ToString());
                        ((IDictionary<string, object>)obj).Add("InMaintenanceModeNo", convertInMaintenanceMode(mo.InMaintenanceMode,false));
                        ((IDictionary<string, object>)obj).Add("Name", mo.DisplayName);
                        ((IDictionary<string, object>)obj).Add("FullName", mo.FullName);
                        ((IDictionary<string, object>)obj).Add("Path", mo.Path);
                        if (!string.IsNullOrEmpty(mo.StateLastModified.ToString()))
                            ((IDictionary<string, object>)obj).Add("StateLastModified", mo.StateLastModified.Value.ToLocalTime().ToString());

                        if (showProperties)
                            ((IDictionary<string, object>)obj).Add("PropertiesList", getPropertyValuesForSolo(className, mo));

                        list.Add((dynamic)obj);
                    }
                    return list.ToArray();
                }
                else
                {
                    return -1;
                }
            } //end if
            else
                return -1;
        }

        private object getStatesForSolo(string className, string serverName, viewTypeWinSrv viewType)
        {
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
            if (monitoringClasses.Count > 0)
            {
                MonitoringObjectGenericCriteria ObjCriteria = new MonitoringObjectGenericCriteria("Name = '" + serverName + "'");
                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(ObjCriteria, monitoringClasses[0]);
                if (monitoringObjects.Count > 0)
                {
                      MonitoringObject mo = monitoringObjects[0];
  
                        object obj = null;
                        switch (viewType)
                        {
                            case viewTypeWinSrv.AvailabilityLastModifiedTime:
                                obj = mo.AvailabilityLastModified.Value.ToLocalTime().ToString();
                                break;
                            case viewTypeWinSrv.HealthState:
                                obj = mo.HealthState.ToString();
                                break;
                            case viewTypeWinSrv.InMaintenanceMode:
                                obj = mo.InMaintenanceMode.ToString();
                                break;
                            case viewTypeWinSrv.IsAvailable:
                                obj = mo.IsAvailable.ToString();
                                break;
                    }
                        return obj;
                }
                else
                {
                    return -1;
                }
            } //end if
            else
                return -1;
        }


        // Ref
        private object getAlertsByClassID(string classID, SortBy sortBy)
        {
            try
            {
                MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Id='" + classID + "'");
                ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);

                if (monitoringClasses.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringAlert> alerts = this._Mg.GetMonitoringAlerts(new MonitoringAlertCriteria("ResolutionState='0'"), monitoringClasses[0]);

                if (alerts.Count == 0)
                    return -1;

                System.Collections.Generic.List<MonitoringAlert> MonitoringAlertList = null;
                object[] retObject = getAlertsObject(alerts, MonitoringAlertList, sortBy);
                return retObject;
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getAlerts: StackTrace :" + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }

        }

        private List<MonitoringAlert> AlertSort(ReadOnlyCollection<MonitoringAlert> alerts, SortBy sortBy)
        {
            List<MonitoringAlert> MonitoringAlertList = null;
            switch (sortBy)
            {
                case SortBy.AlertName:
                    MonitoringAlertList = alerts.OrderBy(x => x.Name).ToList();
                    break;
                case SortBy.Object:
                    MonitoringAlertList = alerts.OrderBy(x => x.MonitoringObjectDisplayName).ToList();
                    break;
                case SortBy.RepeatCount:
                    MonitoringAlertList = alerts.OrderByDescending(x => x.RepeatCount).ToList();
                    break;
                case SortBy.TimeRaised:
                    MonitoringAlertList = alerts.OrderByDescending(x => x.TimeRaised).ToList();
                    break;
                default:
                    MonitoringAlertList = alerts.OrderByDescending(x => x.Severity).ToList();
                    break;
            }
            return MonitoringAlertList;
        }

        // Ref
        private object[] getAlertsObject(ReadOnlyCollection<MonitoringAlert> alerts, List<MonitoringAlert> MonitoringAlertList, SortBy sortBy)
        {
            MonitoringAlertList = AlertSort(alerts, sortBy);

            ArrayList ar = new ArrayList();
            foreach (MonitoringAlert alert in MonitoringAlertList)
            {
                dynamic obj2 = new ExpandoObject();
                object obj = new ExpandoObject();
                ((IDictionary<string, object>)obj).Add("Name", alert.Name);
                ((IDictionary<string, object>)obj).Add("Severity", alert.Severity.ToString());
                ((IDictionary<string, object>)obj).Add("SeverityNo", convertSeverity(alert.Severity));
                ((IDictionary<string, object>)obj).Add("MonitoringObjectDisplayName", alert.MonitoringObjectDisplayName);
                ((IDictionary<string, object>)obj).Add("TimeAdded", alert.TimeAdded.ToLocalTime().ToString());
                ((IDictionary<string, object>)obj).Add("TimeRaised", alert.TimeRaised.ToLocalTime().ToString());
                ((IDictionary<string, object>)obj).Add("RepeatCount", alert.RepeatCount.ToString());
                ((IDictionary<string, object>)obj).Add("ResolutionState", alert.ResolutionState.ToString());

                obj2.Name = alert.Name;
                obj2.Severity = alert.Severity.ToString();
                obj2.SeverityNo = convertSeverity(alert.Severity);
                obj2.MonitoringObjectDisplayName = alert.MonitoringObjectDisplayName;
                obj2.TimeAdded = alert.TimeAdded.ToLocalTime().ToString();
                obj2.TimeRaised = alert.TimeRaised.ToLocalTime().ToString();
                obj2.RepeatCount = alert.RepeatCount.ToString();
                obj2.ResolutionState = alert.ResolutionState.ToString();

                //ar.Add((dynamic)obj);
                ar.Add((dynamic)obj2);

            }
            return ar.ToArray();
        }
        private object[] getAlertsObjectForReader(ReadOnlyCollection<MonitoringAlert> alerts, List<MonitoringAlert> MonitoringAlertList, SortBy sortBy)
        {
            MonitoringAlertList = AlertSort(alerts, sortBy);

            ArrayList ar = new ArrayList();
            foreach (MonitoringAlert alert in MonitoringAlertList)
            {
                dynamic obj2 = new ExpandoObject();
                object obj = new ExpandoObject();
                ((IDictionary<string, object>)obj).Add("Name", alert.Name);
                ((IDictionary<string, object>)obj).Add("Severity", alert.Severity.ToString());
                ((IDictionary<string, object>)obj).Add("SeverityNo", convertSeverity(alert.Severity));
                ((IDictionary<string, object>)obj).Add("MonitoringObjectDisplayName", alert.MonitoringObjectDisplayName);
                ((IDictionary<string, object>)obj).Add("TimeAdded", alert.TimeAdded.ToLocalTime().ToString());
                ((IDictionary<string, object>)obj).Add("TimeRaised", alert.TimeRaised.ToLocalTime().ToString());
                ((IDictionary<string, object>)obj).Add("RepeatCount", alert.RepeatCount.ToString());
                ((IDictionary<string, object>)obj).Add("ResolutionState", alert.ResolutionState.ToString());

                obj2.Name = alert.Name;
                obj2.Severity = alert.Severity.ToString();
                obj2.SeverityNo = convertSeverity(alert.Severity);
                obj2.MonitoringObjectDisplayName = alert.MonitoringObjectDisplayName;
                obj2.TimeAdded = alert.TimeAdded.ToLocalTime().ToString();
                obj2.TimeRaised = alert.TimeRaised.ToLocalTime().ToString();
                obj2.RepeatCount = alert.RepeatCount.ToString();
                obj2.ResolutionState = alert.ResolutionState.ToString();

                //ar.Add((dynamic)obj);
                ar.Add((dynamic)obj2);

            }
            return ar.ToArray();
        }
  

        private object getAlerts(string className, SortBy sortBy)
        {
            try
            {
                MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name='" + className + "'");
                ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);

                if (monitoringClasses.Count == 0)
                    return -1;

                ReadOnlyCollection<MonitoringAlert> alerts = this._Mg.GetMonitoringAlerts(new MonitoringAlertCriteria("ResolutionState='0'"), monitoringClasses[0]);

                if (alerts.Count == 0)
                    return -1;

                System.Collections.Generic.List<MonitoringAlert> MonitoringAlertList = null;
                object[] retObject = getAlertsObject(alerts, MonitoringAlertList, sortBy);
                return retObject;
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getAlerts: StackTrace :" + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }

        }
        private object getAlerts(string className, string serverName, SortBy sortBy)
        {
            try
            {
                MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");
                ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
                if (monitoringClasses.Count == 0)
                    return -1;

                MonitoringObjectGenericCriteria ObjCriteria = new MonitoringObjectGenericCriteria("Name = '" + serverName + "'");
                ReadOnlyCollection<MonitoringObject> monitoringObjects = this._Mg.GetMonitoringObjects(ObjCriteria, monitoringClasses[0]);
                if (monitoringObjects.Count == 0)
                    return -1;
                
                ReadOnlyCollection<MonitoringAlert> alerts = monitoringObjects[0].GetMonitoringAlerts(new MonitoringAlertCriteria("ResolutionState='0'"));
                if (alerts.Count == 0)
                    return -1;

                ArrayList ar = new ArrayList();
                List<MonitoringAlert> monitoringAlertList = AlertSort(alerts, sortBy);
                foreach (MonitoringAlert alert in monitoringAlertList)
                {
                    dynamic obj = new ExpandoObject();
                    obj.Name = alert.Name;
                    obj.Severity = alert.Severity.ToString();
                    obj.SeverityNo = convertSeverity(alert.Severity);
                    obj.MonitoringObjectDisplayName = alert.MonitoringObjectDisplayName;
                    obj.TimeAdded = alert.TimeAdded.ToLocalTime().ToString();
                    obj.TimeRaised = alert.TimeRaised.ToLocalTime().ToString();
                    obj.RepeatCount = alert.RepeatCount.ToString();
                    obj.ResolutionState = alert.ResolutionState.ToString();
                    ar.Add((dynamic)obj);
                }
                return ar.ToArray();
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("getAlerts2: " + ex.Message + "   " + ex.StackTrace);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                return null;
            }

        }
        private object getAlertsForGroup(string className, string groupDisplayName, SortBy sortBy)
        {
            ReadOnlyCollection<MonitoringObjectGroup> groups = this._Mg.GetRootMonitoringObjectGroups();
            if (groups.Count == 0)
                return -1;
            MonitoringClassCriteria classCriteria = new MonitoringClassCriteria("Name = '" + className + "'");
            ReadOnlyCollection<MonitoringClass> monitoringClasses = this._Mg.GetMonitoringClasses(classCriteria);
            if (monitoringClasses.Count == 0)
                return -1;
            object ret = -1;
            ArrayList ar = new ArrayList();
            foreach (MonitoringObjectGroup mog in groups)
            {
                if (mog.DisplayName == groupDisplayName)
                {
                    ReadOnlyCollection<MonitoringObject> mos = mog.GetRelatedMonitoringObjects();

                    foreach (MonitoringObject mo in mos)
                    {
                        ReadOnlyCollection<MonitoringAlert> alerts = mo.GetMonitoringAlerts(new MonitoringAlertCriteria("ResolutionState='0'"), monitoringClasses[0]);
                        if (alerts.Count == 0)
                            continue;
                        List<MonitoringAlert> monitoringAlertList = AlertSort(alerts, sortBy);
                        foreach (MonitoringAlert alert in monitoringAlertList)
                        {
                            dynamic obj = new ExpandoObject();
                            obj.Name = alert.Name;
                            obj.Severity = alert.Severity.ToString();
                            obj.SeverityNo = convertSeverity(alert.Severity);
                            obj.MonitoringObjectDisplayName = alert.MonitoringObjectDisplayName;
                            obj.TimeAdded = alert.TimeAdded.ToLocalTime().ToString();
                            obj.TimeRaised = alert.TimeRaised.ToLocalTime().ToString();
                            obj.RepeatCount = alert.RepeatCount.ToString();
                            obj.ResolutionState = alert.ResolutionState.ToString();
                            ar.Add((dynamic)obj);
                        }
                    }
                }
            }
            ret= ar.ToArray();
            return ret;
        }

        static int Compare2(KeyValuePair<string, string> a, KeyValuePair<string, string> b)
        {
            return a.Value.CompareTo(b.Value);
        }

        private string convertResolution(string resNum)
        {
            string ret = "New";
            if (resNum == "255")
                ret = "Closed";
            return ret;
        }
        private object convertInMaintenanceMode(bool InMaintenanceMode, bool returnNum)
        {
            if (returnNum)
            {
                if (InMaintenanceMode)
                    return 0;
                else
                    return 1;
            }
            else
            {
                if (InMaintenanceMode)
                    return "Yes";
                else
                    return "No";
            }
        }
        private string convertMMode(string tf)
        {
            string ret = "";
            if (tf == "false")
            {
                ret = "!=1";
            }
            else if (tf == "true")
            {
                ret = "=1";
            }
            return ret;
        }
        /// <summary>
        /// Gray: none ==> 0		
		/// Critical: 0 ==> 1
		///	Warning: 1 ==> 2
		///	Success/Health: 2 ==> 3
		///	Maintenance: 3 ==> 4
		///	Mot Monitor: 4 ==> 5
        /// </summary>
        /// <param name="healthState"></param>
        /// <returns></returns>
        private int convertHealthState(HealthState healthState)
        {
            int ret = 0;
            switch (healthState)
            {
                case HealthState.Error:
                    ret = 1;
                    break;
                case HealthState.Warning:
                    ret = 2;
                    break;
                case HealthState.Success:
                    ret = 3;
                    break;
                case HealthState.Uninitialized:
                    ret = 4;
                    break;
            }
            return ret;
        }
        private string convertState(HealthState hs)
        {
            string ret;
            switch (hs)
            {
                case HealthState.Error:
                    ret = "Critical";
                    break;
                case HealthState.Warning:
                    ret = "Warning";
                    break;
                case HealthState.Success:
                    ret = "Healthy";
                    break;
                default:
                    ret = "Not monitored";
                    break;
            }
            return ret;
        }
        private object convertSeverity(ManagementPackAlertSeverity managementPackAlertSeverity)
        {
            
            int ret = 0;
           switch(managementPackAlertSeverity)
           {
               case ManagementPackAlertSeverity.Error:
                   ret= 2;
                   break;
               case ManagementPackAlertSeverity.Warning:
                   ret = 1;
                   break;
               case ManagementPackAlertSeverity.MatchMonitorHealth:
                   ret = 3;
                   break;
               case ManagementPackAlertSeverity.Information:
                   ret = 0;
                   break;
           }
           return ret;
        }
        private string convertSeverity(string beconverted)
        {
            string ret = "";
            switch (beconverted)
            {
                case "Success":
                    ret = "0";
                    break;
                case "Warning":
                    ret = "1";
                    break;
                case "Error":
                    ret = "2";
                    break;
            }
            return ret;
        }
        private string convertSeverityState(string beconverted)
        {
            string ret = "";
            switch (beconverted)
            {
                case "Unknown":
                    ret = "0";
                    break;
                case "Green":
                    ret = "1";
                    break;
                case "Yellow":
                    ret = "2";
                    break;
                case "Red":
                    ret = "3";
                    break;
            }
            return ret;
        }

        #region Propereties

        ManagementGroup _Mg = null;

         string[] pathSpliter = null;
     
        /// <summary>
        /// Property chnaged handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;


        /// <summary>
        /// The 'value' of the property we monitor
        /// </summary>
        protected object _value = "Root";

        /// <summary>
        /// Our full path that defines us in the tree
        /// </summary>
        string _fullPath = "";


        /// <summary>
        /// Our parent data source
        /// </summary>
        ScomDasGenericClient _DasGenericClient = null;

        /// <summary>
        /// The unique identifier of this data item
        /// </summary>
        public string FullPath
        {
            get
            {
                return _fullPath;
            }
            set
            {
                _fullPath = value;
            }
        }

        /// <summary>
        /// The name of the item
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// A description of the item
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Extra information related to this object. Vendor specific, for vendor use only
        /// </summary>
        public object Tag { get; set; }

        /// <summary>
        /// The Type for the item
        /// </summary>
        public Type ItemType { get; set; }

        /// <summary>
        /// The name of the object that is to serve as the data context
        /// </summary>
        public string DataContextObject { get; set; }

        /// <summary>
        /// The value of this data item. this is the property binding is bound to
        /// </summary>
        public virtual object Value
        {
            get
            {
                return _value;
            }
            set // set value should ONLY be called on a write in a two way binding!
            {

                try
                {
                    if (_value == value)
                        return;

                    _value = value;

                    UpdateDataItemSource();

                    // notify our binding that we have a property change
                    this.FirePropertyChanged();

                }
                catch (Exception ex)
                {
                    _value = null;

                    // the exception must be thrown, else TextBoxes will not detect
                    // a failed write, and will not display themselves in error
                    throw (ex);
                }


            }
        }


        /// <summary>
        /// The last known time that the data items value was updated in UTC time
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// Returns the quality of this data item
        /// </summary>
        public Quality Quality { get; set; }

        /// <summary>
        /// If true this data item will fire property changed events even if the data is bad quality
        /// If false, the data item will fire null for bad quality data
        /// The default for this property is always false. 		
        /// </summary>
        public bool AllowBadData { get; set; }



        /// <summary>
        /// Used as an host ID for remote data sources
        /// </summary>
        public string ServerHandle { get; set; }

        #endregion


        /// <summary>
        /// Returns the value of a property given the property Name
        /// </summary>
        public object GetValue(string propertyName)
        {
            if (propertyName == "Value") // do not translate				 
                return _value;

            return null;
        }


        /// <summary>
        /// Fires a property chnaged event. Uses a dispatcher in case we are hosted by a windows service and
        /// there is no UI thread
        /// </summary>
        protected void FirePropertyChanged()
        {
            if (this.PropertyChanged == null)
                return;

            PropertyChangedEventArgs args = new PropertyChangedEventArgs("Value");

            foreach (PropertyChangedEventHandler handler in this.PropertyChanged.GetInvocationList())
            {
                if (handler.Target is DispatcherObject)
                {
                    ((DispatcherObject)handler.Target).Dispatcher.BeginInvoke(handler, this, args);
                }
                else
                {
                    handler(this, args);
                }
            }

        }


        /// <summary>
        /// Only used with relative paths
        /// </summary>
        protected virtual void UpdateDataItemSource() { }

        public virtual void UpdateData()
        {
            string instance = "";

            Regex instancePattern = new Regex(@"Instance\|");
            MatchCollection matchCollection = instancePattern.Matches(_fullPath);
            int matchesFound = matchCollection.Count;

            if (matchesFound > 0)
            {
                instance = _fullPath.Substring(matchCollection[0].Index + matchCollection[0].Length);
                string newfullPath = _fullPath.Replace(instance, "");
                pathSpliter = newfullPath.Split(@"\".ToCharArray());
            }
            else
            {
                pathSpliter = _fullPath.Split(@"\".ToCharArray());
            }

            Regex summaryPattern = new Regex(@"Summary\|");
            Regex topNPattern = new Regex(@"TopN\|");
            Regex timePattern = new Regex(@"TimeAdded\||TimeSampled");
            Regex instanceOthersPattern = new Regex(@"PathName\||ObjectName\||CounterName\||InstanceName\||PerfCounterName\||RuleDisplayName\||RuleDescription\|");
            Regex viewNamePattern = new Regex(@"ViewName\|");
            Regex viewPathPattern = new Regex(@"ViewPath\|");

            Regex StateViewPattern = new Regex(@"StateView");

            string maxmin = "";
            string ck = pathSpliter[pathSpliter.Length - 1];
            bool ascending = false;
            bool removeDomain = false;


            //if (instancePattern.IsMatch(ck))
            if (matchesFound > 0)
            {
                //instanceSpliter = ck.Split(@"|".ToCharArray());
                //instance = instanceSpliter[instanceSpliter.Length - 1];
                UpdatePerformance(instance, pathSpliter[pathSpliter.Length - 2], pathSpliter[pathSpliter.Length - 3], pathSpliter[pathSpliter.Length - 4], "");
            }
             else if (topNPattern.IsMatch(_fullPath))
            {
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|A
                // ascending sort
                // or
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|M
                // The Maximum value of TopN
                 //or 
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|L
                // The Least value of TopN
                // or
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|C
                // The central  value of TopN
                //or 
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time
                // or |V={0:0000.00} String.Format() Format Controls 
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|V=
                // or \P ==>  for displaying "pathname" JUST keep host name, cut the domain name out
                // Microsoft.SystemCenter.Monitoring.ViewFolder.Root\View_33f985791aa0439b8608603fe7921b63\TopN|Processor\% Processor Time|P


                //LogUtility.LogMessage("topNPattern.IsMatch:" + _fullPath);

                 string strCounter = pathSpliter[pathSpliter.Length - 1];
                 Regex topNascending = new Regex(@"\|A");
                 if (topNascending.IsMatch(strCounter))
                 {
                     ascending = true;
                     strCounter = strCounter.Replace(@"|A","");
                 }

                 Regex maxTopN = new Regex(@"\|M");
                 Regex minTopN = new Regex(@"\|L");
                 Regex avgTopN = new Regex(@"\|C");

                 if (maxTopN.IsMatch(strCounter))
                 {
                     maxmin = "max";
                     strCounter = strCounter.Replace(@"|M", "");
                 }
                 else if (minTopN.IsMatch(strCounter))
                 {
                     maxmin = "min";
                     strCounter = strCounter.Replace(@"|L", "");
                 }
                 else if (avgTopN.IsMatch(strCounter))
                 {
                     maxmin = "avg";
                     strCounter = strCounter.Replace(@"|C", "");
                 }


                 Regex topNremoveDomain = new Regex(@"\|P");
                 if (topNremoveDomain.IsMatch(strCounter))
                 {
                     removeDomain = true;
                     strCounter = strCounter.Replace(@"|P", "");
                 }

                 Regex integer = new Regex(@"\|I");
                 bool integerOnly = false;
                 if (integer.IsMatch(strCounter))
                 {
                     integerOnly = true;
                     strCounter = strCounter.Replace(@"|I", "");
                 }

                 string strObject = pathSpliter[pathSpliter.Length - 2].Replace(@"TopN\|", "");
                 string strView = pathSpliter[pathSpliter.Length - 3];
                string[] ObjectSpliter = strObject.Split(@"|".ToCharArray());
                strObject = ObjectSpliter[ObjectSpliter.Length - 1];


                Regex topNformat = new Regex(@"\|V=");
                string [] FormaterSpliter;
                string strFormater="";
                if (topNformat.IsMatch(strCounter))
                {
                    FormaterSpliter = strCounter.Split(@"\|V=".ToCharArray());
                    strFormater = FormaterSpliter[FormaterSpliter.Length - 1];
                    strCounter = FormaterSpliter[0];
                }


                UpdateTopN(strObject, strCounter, strView, ascending, removeDomain, strFormater, integerOnly, maxmin);
            }
            else if (summaryPattern.IsMatch(ck))
            {
                UpdateSummaryValue(ck);
            }
            else if (timePattern.IsMatch(ck))
            {
                string[] timeSpliter = ck.Split(@"|".ToCharArray());
                UpdatePerformance("Value", pathSpliter[pathSpliter.Length - 2], pathSpliter[pathSpliter.Length - 3], pathSpliter[pathSpliter.Length - 4], timeSpliter[0]);
            }
            else if (instanceOthersPattern.IsMatch(ck))
            {
                UpdateSplitedValue(ck, false);
            }
            else if (viewNamePattern.IsMatch(ck))
            {
                UpdateSplitedValue(ck, false);
            }
            else if (viewPathPattern.IsMatch(ck))
            {
                UpdateSplitedValue(ck, true);
            }
            else if (ck == "AlertView")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];

                UpdateAlertView(viewname, false, false);
            }
            //else if (ck == "StateView")
            else if (StateViewPattern.IsMatch(ck))
            {
                bool _pathRemoveDomain = false;
                bool _nameRemoveDomain = false;
                bool _displayNameRemoveDomain = false; 
                
                Regex pathRemoveDomain = new Regex(@"\|P");
                if (pathRemoveDomain.IsMatch(ck))
                    _pathRemoveDomain = true;

                Regex nameRemoveDomain = new Regex(@"\|N");
                if (nameRemoveDomain.IsMatch(ck))
                    _nameRemoveDomain = true;

                Regex displayNameRemoveDomain = new Regex(@"\|D");
                if (displayNameRemoveDomain.IsMatch(ck))
                    _displayNameRemoveDomain = true;

                string viewname = pathSpliter[pathSpliter.Length - 2];
                //LogUtility.LogMessage("StateView.IsMatch:" +viewname);

                UpdateStateView(viewname, false, false, "", _pathRemoveDomain, _nameRemoveDomain, _displayNameRemoveDomain);
            }
            else if (ck == "AlertCount")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];
                UpdateAlertView(viewname, false, true);
            }
            else if (ck == "StateCount")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];
                UpdateStateView(viewname, false, true, "", false, false, false);
            }
            else if (ck == "AlertProperties")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];
                UpdateAlertView(viewname, true, false); // this edition doesn't provide column customization for Alert List, only for State List
            }
            else if (ck == "StateProperties")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];
                UpdateStateView(viewname, true, false, "", false, false, false);
            }
            else if (ck == "StateHealthy" || ck == "StateWarning" || ck == "StateCritical" || ck == "StateGray" || ck == "StateNotMonitor" || ck == "StateMaintenance")
            {
                string viewname = pathSpliter[pathSpliter.Length - 2];
                UpdateStateView(viewname, false, true, ck, false, false, false);
            }
            else // the rest
            {
                LogUtility.LogMessage("ck ==" + ck);
                UpdateData((object)-1);
            }
        }



        private void UpdateSummaryValue(string ck)
        {
            try
            {
                string[] summarySpliter = ck.Split(@"|".ToCharArray());
                string summary = summarySpliter[summarySpliter.Length - 1];
                object val = null;

                ManagementGroupAdministrationSummary info = this._Mg.GetAdministration().GetSummary();

                switch (summary)
                {
                    case "NumAlerts":
                        val = this._Mg.GetMonitoringAlertsCount(new MonitoringAlertCriteria("ResolutionState='0'"));
                        break;
                    case "NumManagedComputers":
                        val = info.AgentManagedComputerCount;
                        break;
                    case "NumManagementServers":
                        val = info.ManagementServerCount;
                        break;
                    case "NumPendingActions":
                        val = info.AgentPendingActionCount;
                        break;
                    case "NumImportedMPs":
                        val = this._Mg.GetManagementPacks().Count();
                        break;
                    case "MGroupName":
                        val = this._Mg.Name;
                        break;
                    case "IsConnected":
                        val = this._Mg.IsConnected.ToSafeString();
                        break; 
                }

                if (val != null)
                    UpdateData((object)val);
                else
                    UpdateData((object)-1);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("UpdateSummaryValue: " + ex.Message);
                FireLogEvent(ex);
                GenericResult gr = new GenericResult(ex);
                GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
                UpdateData((object)null);
            }
        }

        /// <summary>
        /// Called to increment or update system values for polled data, setting the value property should 
        /// not be used as it is reserved for writing to data.
        /// </summary>
        public virtual void UpdateData(object newValue)
        {

            UpdateTime = DateTime.UtcNow;

            if (_value == newValue)
            {
                Quality = Quality.BAD;
                return;
            }

            Quality = Quality.GOOD;
            _value = newValue;

            // notify our binding that we have a property change
            this.FirePropertyChanged();
        }

        /// <summary>
        /// For relative addressing, called to notify the data itedm of the full path it should be using
        /// </summary>
        /// <param name="newFullPath"></param>
        public virtual GenericResult RefreshConnection(string newFullPath) { return GenericResult.OK; }


        /// <summary>
        /// Logs an event
        /// </summary>
        /// <param name="result"></param>
        protected virtual void FireLogEvent(GenericResult result)
        {
            GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, result);
        }

        /// <summary>
        /// Logs an event
        /// </summary>
        /// <param name="ex"></param>
        protected virtual void FireLogEvent(Exception ex)
        {
            GenericResult error = new GenericResult(ex);
            FireLogEvent(error);
        }


    }

    public static class convertor
    {
        public static string ToSafeString(this object obj)
        {
            return (obj ?? string.Empty).ToString();
            
        }
    }






}
