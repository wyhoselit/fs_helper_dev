using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScomDasGenericClient
{
    public enum SortBy
    {
        AlertName, Object, RepeatCount, Severity, TimeRaised
    }

    public enum viewTypeRoot
    {
        AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        WindowsComputerStatesList, UNIXLinuxServerStatesList, DistriubutedApplicationStatesList, LogicalDiskStatesList,
        ManagementGroupName, ManagementGroupVersion,
        NumOfImportedManagementPacks, NumOfAlerts, NumOfAgentManagedComputers, NumOfPendingActions, NumOfManagementServers, NumOfRemotelyManagedComputers, NumOfRemotelyManagedDevices
    }
    public enum viewTypeWin
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        ClusterSharedVolumesHealthAlertsList, DiskHealthAlertsList, NetworkAdapterHealthAlertsList, OperatingSystemHealthAlertsList,
        ClusterSharedVolumesHealthStatesList, DiskHealthStatesList, NetworkAdapterHealthStatesList, OperatingSystemHealthStatesList,
        WindowsServerStatesList
    }
    public enum viewTypeWinSrv
    {
        InMaintenanceMode, HealthState, IsAvailable, MonitoringAlertsList,
        MonitoringStatesList, MonitoringPropertiesListHorizontal, MonitoringPropertiesListVertical, AvailabilityLastModifiedTime
    }
    public enum viewTypeAD
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        DCStatesList
    }
    public enum viewTypeDns
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        dns2008ServerState, dns2008ForwarderState, dns2008ZoneState,
        DomainHealthStatesList, ServerStatesList
    }
    public enum viewTypeIIS
    {
        CategoryName, ApplicationPoolStatesList, FTPServerStatesList, FTPSiteStatesList,
        IISServerRoleStatesList, NNTPServerStatesList, NNTPVirtualServerStatesList,
        SMTPServerStatesList, SMTPVirtualServerStatesList, WebServerStatesList, WebSiteStatesList,
        AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount
    }
    public enum viewTypeSQL
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        AgentStatesList, AgentJobStatesList, AnalysisServicesStatesList,
        DatabaseEngineStatesList, DatabaseStatesList, DistributorStatesList, IntegrationServiceStatesList,
        PublicationStatesList, PublisherStatesList, ReportingServicesStates, SubscriptionStatesList
    }
    public enum viewTypeHyperV
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        ServerRoleStatesList, VirtualMachineStatesList, VirtualNetworkStatesList
    }
    public enum viewTypeOpsMgr
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        ActiveAlertsListForMantSrv, AgentHealthStatesList
    }
    public enum viewTypeNTServiceAndProcess
    {
        CategoryName, ProcessStatesList, WindowsServiceStatesList
    }
    public enum viewTypeSynthetic
    {
        CategoryName, OLEDBDataSourceState, TCPPortChecksState
    }
    public enum viewTypeWebApp
    {
        CategoryName, WebApplicationsStatesList,
    }
    public enum viewTypeDistriubutedApp
    {
        CategoryName, DistriubutedApplicationStatesList
    }
    public enum viewTypeLinux
    {
        CategoryName, UnixLinuxServerStatesList
    }
    public enum viewTypeNetworkDevice
    {
        CategoryName, NetworkDeviceStatesList
    }
    public enum viewTypeWinCluster
    {
        CategoryName, ClusterServiceStatesList,
        AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount, AlertsListbySeverity, AlertsListbyTimeRaised,ClusterStateList,
        NetworkAlertsListbyAlertName, NetworkAlertsListbyObject, NetworkAlertsListbyRepeatCount, NetworkAlertsListbySeverity, NetworkAlertsListbyTimeRaised, ClusterNetworkStatesList,
        NodeAlertsListbyAlertName, NodeAlertsListbyObject, NodeAlertsListbyRepeatCount, NodeAlertsListbySeverity, NodeAlertsListbyTimeRaised, ClusterNodeStatesList,
        ResourceAlertsListbyAlertName, ResourceAlertsListbyObject, ResourceAlertsListbyRepeatCount, ResourceAlertsListbySeverity, ResourceAlertsListbyTimeRaised, Windows2008ResourceGroupStates
        
    }
    public enum viewTypeACS
    {
        CategoryName, CollectorStatesList, ForwarderStatesList
    }
    public enum viewTypeDataWarehouse
    {
        CategoryName, AlertsListbyTimeRaised, AlertsListbySeverity, AlertsListbyAlertName, AlertsListbyObject, AlertsListbyRepeatCount,
        CollectionServerStatesList
    }
    public enum PerformanceCounterValue
    {
        CounterName, Description, LastSampledValue, ObjectFullName, TimeAdded, TimeSampled
    }
}