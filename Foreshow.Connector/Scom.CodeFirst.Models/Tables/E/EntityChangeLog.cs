namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EntityChangeLog")]
    public partial class EntityChangeLog
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EntityChangeLog()
        {
            RelatedEntityChangeLogs = new HashSet<RelatedEntityChangeLog>();
        }

        public long EntityChangeLogId { get; set; }

        public byte ChangeType { get; set; }

        public Guid EntityId { get; set; }

        public Guid EntityTypeId { get; set; }

        public Guid? RelatedEntityId { get; set; }

        public long? EntityTransactionLogId { get; set; }

        public DateTime LastModified { get; set; }

        public bool SubscriptionSpecific { get; set; }

        public Guid? RelationshipId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity1 { get; set; }

        public virtual EntityTransactionLog EntityTransactionLog { get; set; }

        public virtual MT_Application_Log MT_Application_Log { get; set; }

        public virtual MT_Computer_Log MT_Computer_Log { get; set; }

        public virtual MT_Connector_Log MT_Connector_Log { get; set; }

        public virtual MT_Dell_Base_HardwareGroup_Log MT_Dell_Base_HardwareGroup_Log { get; set; }

        public virtual MT_Dell_CMC_NetworkDevice_Log MT_Dell_CMC_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_CMC_Node_Log MT_Dell_CMC_Node_Log { get; set; }

        public virtual MT_Dell_Discovery_Sink_Log MT_Dell_Discovery_Sink_Log { get; set; }

        public virtual MT_Dell_DRAC5_NetworkDevice_Log MT_Dell_DRAC5_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_DRAC5_Node_Log MT_Dell_DRAC5_Node_Log { get; set; }

        public virtual MT_Dell_DRACMC_NetworkDevice_Log MT_Dell_DRACMC_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_DRACMC_Node_Log MT_Dell_DRACMC_Node_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_DMSInstallBase_Log MT_Dell_FeatureManagement_DMSInstallBase_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerIB_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerIB_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerOOB_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerOOB_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CBC_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CBC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CMC_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CMC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_DRAC_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_DRAC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_Log MT_Dell_FeatureManagement_MonitoringFeature_Installed_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerIB_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerIB_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerOOB_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerOOB_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CBC_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CBC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CMC_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CMC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_DRAC_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_DRAC_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_Log MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Log MT_Dell_FeatureManagement_MonitoringFeature_Log { get; set; }

        public virtual MT_Dell_FeatureManagement_SelectedHostMgmtServer_Log MT_Dell_FeatureManagement_SelectedHostMgmtServer_Log { get; set; }

        public virtual MT_Dell_iDRAC6Modular_NetworkDevice_Log MT_Dell_iDRAC6Modular_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_iDRAC6Modular_Node_Log MT_Dell_iDRAC6Modular_Node_Log { get; set; }

        public virtual MT_Dell_iDRAC6Monolithic_NetworkDevice_Log MT_Dell_iDRAC6Monolithic_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_iDRAC6Monolithic_Node_Log MT_Dell_iDRAC6Monolithic_Node_Log { get; set; }

        public virtual MT_Dell_iDRAC7Modular_NetworkDevice_Log MT_Dell_iDRAC7Modular_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_iDRAC7Modular_Node_Log MT_Dell_iDRAC7Modular_Node_Log { get; set; }

        public virtual MT_Dell_iDRAC7Monolithic_NetworkDevice_Log MT_Dell_iDRAC7Monolithic_NetworkDevice_Log { get; set; }

        public virtual MT_Dell_iDRAC7Monolithic_Node_Log MT_Dell_iDRAC7Monolithic_Node_Log { get; set; }

        public virtual MT_Dell_LicenseConfigurationDiscovery_Sink_Log MT_Dell_LicenseConfigurationDiscovery_Sink_Log { get; set; }

        public virtual MT_Dell_Management_HelperUtility_Log MT_Dell_Management_HelperUtility_Log { get; set; }

        public virtual MT_Dell_ModularChassis_ChassisRemoteAccessGroup_Log MT_Dell_ModularChassis_ChassisRemoteAccessGroup_Log { get; set; }

        public virtual MT_Dell_ModularChassis_CMC_Log MT_Dell_ModularChassis_CMC_Log { get; set; }

        public virtual MT_Dell_ModularChassis_CMCFreeSlotObj_Log MT_Dell_ModularChassis_CMCFreeSlotObj_Log { get; set; }

        public virtual MT_Dell_ModularChassis_CMCGroup_Log MT_Dell_ModularChassis_CMCGroup_Log { get; set; }

        public virtual MT_Dell_ModularChassis_CMCSlot_Log MT_Dell_ModularChassis_CMCSlot_Log { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMC_Log MT_Dell_ModularChassis_DRACMC_Log { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCFreeSlotObj_Log MT_Dell_ModularChassis_DRACMCFreeSlotObj_Log { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCGroup_Log MT_Dell_ModularChassis_DRACMCGroup_Log { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCSlot_Log MT_Dell_ModularChassis_DRACMCSlot_Log { get; set; }

        public virtual MT_Dell_ModularChassis_Sink_Log MT_Dell_ModularChassis_Sink_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_DiscoverySink_Log MT_Dell_RemoteAccess_DiscoverySink_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_DRAC5_Log MT_Dell_RemoteAccess_DRAC5_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_DRAC5Group_Log MT_Dell_RemoteAccess_DRAC5Group_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC6Modular_Log MT_Dell_RemoteAccess_iDRAC6Modular_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC6Monolithic_Log MT_Dell_RemoteAccess_iDRAC6Monolithic_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7_Log MT_Dell_RemoteAccess_iDRAC7_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7Modular_Log MT_Dell_RemoteAccess_iDRAC7Modular_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7Monolithic_Log MT_Dell_RemoteAccess_iDRAC7Monolithic_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRACModularGroup_Log MT_Dell_RemoteAccess_iDRACModularGroup_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRACMonolithicGroup_Log MT_Dell_RemoteAccess_iDRACMonolithicGroup_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_RAC_Log MT_Dell_RemoteAccess_RAC_Log { get; set; }

        public virtual MT_Dell_RemoteAccess_RACGroup_Log MT_Dell_RemoteAccess_RACGroup_Log { get; set; }

        public virtual MT_Dell_Server_BatterySensor_Log MT_Dell_Server_BatterySensor_Log { get; set; }

        public virtual MT_Dell_Server_BatterySensorGroup_Log MT_Dell_Server_BatterySensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_BIOS_Log MT_Dell_Server_BIOS_Log { get; set; }

        public virtual MT_Dell_Server_CurrentSensor_Log MT_Dell_Server_CurrentSensor_Log { get; set; }

        public virtual MT_Dell_Server_CurrentSensorGroup_Log MT_Dell_Server_CurrentSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_FanSensor_Log MT_Dell_Server_FanSensor_Log { get; set; }

        public virtual MT_Dell_Server_FanSensorGroup_Log MT_Dell_Server_FanSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_iDrac_NetworkInterfaceUnit_Log MT_Dell_Server_iDrac_NetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_Server_iDRAC_Log MT_Dell_Server_iDRAC_Log { get; set; }

        public virtual MT_Dell_Server_IntrusionSensor_Log MT_Dell_Server_IntrusionSensor_Log { get; set; }

        public virtual MT_Dell_Server_IntrusionSensorGroup_Log MT_Dell_Server_IntrusionSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_Memory_Log MT_Dell_Server_Memory_Log { get; set; }

        public virtual MT_Dell_Server_MemoryUnit_Log MT_Dell_Server_MemoryUnit_Log { get; set; }

        public virtual MT_Dell_Server_ModularBlade_WithOS_Log MT_Dell_Server_ModularBlade_WithOS_Log { get; set; }

        public virtual MT_Dell_Server_ModularBlade_Log MT_Dell_Server_ModularBlade_Log { get; set; }

        public virtual MT_Dell_Server_ModularSystemGroup_Log MT_Dell_Server_ModularSystemGroup_Log { get; set; }

        public virtual MT_Dell_Server_MonolithicServer_WithOS_Log MT_Dell_Server_MonolithicServer_WithOS_Log { get; set; }

        public virtual MT_Dell_Server_MonolithicServer_Log MT_Dell_Server_MonolithicServer_Log { get; set; }

        public virtual MT_Dell_Server_MonolithicServerGroup_Log MT_Dell_Server_MonolithicServerGroup_Log { get; set; }

        public virtual MT_Dell_Server_NetworkInterfaceUnit_Log MT_Dell_Server_NetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_Server_NICGroup_Log MT_Dell_Server_NICGroup_Log { get; set; }

        public virtual MT_Dell_Server_PowerSupplies_Log MT_Dell_Server_PowerSupplies_Log { get; set; }

        public virtual MT_Dell_Server_Processors_Log MT_Dell_Server_Processors_Log { get; set; }

        public virtual MT_Dell_Server_ProcUnit_Log MT_Dell_Server_ProcUnit_Log { get; set; }

        public virtual MT_Dell_Server_PSUnit_Log MT_Dell_Server_PSUnit_Log { get; set; }

        public virtual MT_Dell_Server_Sensors_Log MT_Dell_Server_Sensors_Log { get; set; }

        public virtual MT_Dell_Server_ServerGroup_Log MT_Dell_Server_ServerGroup_Log { get; set; }

        public virtual MT_Dell_Server_SMASHDevice_Log MT_Dell_Server_SMASHDevice_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Battery_Log MT_Dell_Server_Storage_Controller_Battery_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_BatteryGroup_Log MT_Dell_Server_Storage_Controller_BatteryGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Connector_Log MT_Dell_Server_Storage_Controller_Connector_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_DirectAttachedPhysicalDisk_Log MT_Dell_Server_Storage_Controller_DirectAttachedPhysicalDisk_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_EMM_Log MT_Dell_Server_Storage_Controller_Enclosure_EMM_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_ExternalPhysicalDiskGroup_Log MT_Dell_Server_Storage_Controller_Enclosure_ExternalPhysicalDiskGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_FanSensor_Log MT_Dell_Server_Storage_Controller_Enclosure_FanSensor_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_FanSensorGroup_Log MT_Dell_Server_Storage_Controller_Enclosure_FanSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_InternalPhysicalDiskGroup_Log MT_Dell_Server_Storage_Controller_Enclosure_InternalPhysicalDiskGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_PowerSupply_Log MT_Dell_Server_Storage_Controller_Enclosure_PowerSupply_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_PowerSupplyGroup_Log MT_Dell_Server_Storage_Controller_Enclosure_PowerSupplyGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_Sensor_Log MT_Dell_Server_Storage_Controller_Enclosure_Sensor_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_TempSensor_Log MT_Dell_Server_Storage_Controller_Enclosure_TempSensor_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_TempSensorGroup_Log MT_Dell_Server_Storage_Controller_Enclosure_TempSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_Log MT_Dell_Server_Storage_Controller_Enclosure_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_ExternalPhysicalDisk_Log MT_Dell_Server_Storage_Controller_ExternalPhysicalDisk_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_InternalPhysicalDisk_Log MT_Dell_Server_Storage_Controller_InternalPhysicalDisk_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Sensor_Log MT_Dell_Server_Storage_Controller_Sensor_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_VirtualDisk_Log MT_Dell_Server_Storage_Controller_VirtualDisk_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_VirtualDiskGroup_Log MT_Dell_Server_Storage_Controller_VirtualDiskGroup_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Log MT_Dell_Server_Storage_Controller_Log { get; set; }

        public virtual MT_Dell_Server_Storage_Log MT_Dell_Server_Storage_Log { get; set; }

        public virtual MT_Dell_Server_TemperatureSensor_Log MT_Dell_Server_TemperatureSensor_Log { get; set; }

        public virtual MT_Dell_Server_TemperatureSensorGroup_Log MT_Dell_Server_TemperatureSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_UnManagedServer_Log MT_Dell_Server_UnManagedServer_Log { get; set; }

        public virtual MT_Dell_Server_UnManagedServerGroup_Log MT_Dell_Server_UnManagedServerGroup_Log { get; set; }

        public virtual MT_Dell_Server_VoltageSensor_Log MT_Dell_Server_VoltageSensor_Log { get; set; }

        public virtual MT_Dell_Server_VoltageSensorGroup_Log MT_Dell_Server_VoltageSensorGroup_Log { get; set; }

        public virtual MT_Dell_Server_Log MT_Dell_Server_Log { get; set; }

        public virtual MT_Dell_WindowsServer_BasicNetworkInterfaceUnit_Log MT_Dell_WindowsServer_BasicNetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_BIOS_Log MT_Dell_WindowsServer_BIOS_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ConnectorPhysicalDisk_Log MT_Dell_WindowsServer_ConnectorPhysicalDisk_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ConnectorPhysicalDiskGroup_Log MT_Dell_WindowsServer_ConnectorPhysicalDiskGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerConnector_Log MT_Dell_WindowsServer_ControllerConnector_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerEnclosure_Log MT_Dell_WindowsServer_ControllerEnclosure_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerSensors_Log MT_Dell_WindowsServer_ControllerSensors_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerVirtualDisk_Log MT_Dell_WindowsServer_ControllerVirtualDisk_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerVirtualDiskGroup_Log MT_Dell_WindowsServer_ControllerVirtualDiskGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_MemoryUnit_Log MT_Dell_WindowsServer_Detailed_MemoryUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_ProcUnit_Log MT_Dell_WindowsServer_Detailed_ProcUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_PSUnit_Log MT_Dell_WindowsServer_Detailed_PSUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosureEMM_Log MT_Dell_WindowsServer_EnclosureEMM_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePhysicalDisk_Log MT_Dell_WindowsServer_EnclosurePhysicalDisk_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePhysicalDiskGroup_Log MT_Dell_WindowsServer_EnclosurePhysicalDiskGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePowerSupply_Log MT_Dell_WindowsServer_EnclosurePowerSupply_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePowerSupplyGroup_Log MT_Dell_WindowsServer_EnclosurePowerSupplyGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosureSensors_Log MT_Dell_WindowsServer_EnclosureSensors_Log { get; set; }

        public virtual MT_Dell_WindowsServer_EnrichedNetworkInterfaceUnit_Log MT_Dell_WindowsServer_EnrichedNetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_LifeCycleController_Log MT_Dell_WindowsServer_LifeCycleController_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Memory_Log MT_Dell_WindowsServer_Memory_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ModularBlade_Log MT_Dell_WindowsServer_ModularBlade_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ModularSystemGroup_Log MT_Dell_WindowsServer_ModularSystemGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_MonolithicServer_Log MT_Dell_WindowsServer_MonolithicServer_Log { get; set; }

        public virtual MT_Dell_WindowsServer_MonolithicServerGroup_Log MT_Dell_WindowsServer_MonolithicServerGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_NICGroup_ExtOMSA_Log MT_Dell_WindowsServer_NICGroup_ExtOMSA_Log { get; set; }

        public virtual MT_Dell_WindowsServer_NICGroup_Log MT_Dell_WindowsServer_NICGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_NICPhyGroup_Log MT_Dell_WindowsServer_NICPhyGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_NICTeamGroup_Log MT_Dell_WindowsServer_NICTeamGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_OMServices_Log MT_Dell_WindowsServer_OMServices_Log { get; set; }

        public virtual MT_Dell_WindowsServer_PowerSupply_Log MT_Dell_WindowsServer_PowerSupply_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Processors_Log MT_Dell_WindowsServer_Processors_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Sensors_Log MT_Dell_WindowsServer_Sensors_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Server_Log MT_Dell_WindowsServer_Server_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ServerGroup_Log MT_Dell_WindowsServer_ServerGroup_Log { get; set; }

        public virtual MT_Dell_WindowsServer_ServerHardwareHealthWatcher_Log MT_Dell_WindowsServer_ServerHardwareHealthWatcher_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Sink_Log MT_Dell_WindowsServer_Sink_Log { get; set; }

        public virtual MT_Dell_WindowsServer_Storage_Log MT_Dell_WindowsServer_Storage_Log { get; set; }

        public virtual MT_Dell_WindowsServer_StorageController_Log MT_Dell_WindowsServer_StorageController_Log { get; set; }

        public virtual MT_Dell_WindowsServer_TeamedBasicNetworkInterfaceUnit_Log MT_Dell_WindowsServer_TeamedBasicNetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_TeamedEnrichedNetworkInterfaceUnit_Log MT_Dell_WindowsServer_TeamedEnrichedNetworkInterfaceUnit_Log { get; set; }

        public virtual MT_Dell_WindowsServer_UnManagedServer_Log MT_Dell_WindowsServer_UnManagedServer_Log { get; set; }

        public virtual MT_Dell_WindowsServer_UnManagedServerGroup_Log MT_Dell_WindowsServer_UnManagedServerGroup_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_AVAILABILITY_Log MT_eXcSoftware_nonWindows_nonWindowsObject_AVAILABILITY_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CONFIGURATION_Log MT_eXcSoftware_nonWindows_nonWindowsObject_CONFIGURATION_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CPU_Log MT_eXcSoftware_nonWindows_nonWindowsObject_CPU_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CUSTOM_DATA_Log MT_eXcSoftware_nonWindows_nonWindowsObject_CUSTOM_DATA_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_DISK_Log MT_eXcSoftware_nonWindows_nonWindowsObject_DISK_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_FAN_Log MT_eXcSoftware_nonWindows_nonWindowsObject_FAN_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_MEMORY_Log MT_eXcSoftware_nonWindows_nonWindowsObject_MEMORY_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_NETWORK_Log MT_eXcSoftware_nonWindows_nonWindowsObject_NETWORK_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_POWER_Log MT_eXcSoftware_nonWindows_nonWindowsObject_POWER_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_PROCESS_Log MT_eXcSoftware_nonWindows_nonWindowsObject_PROCESS_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_SECURITY_Log MT_eXcSoftware_nonWindows_nonWindowsObject_SECURITY_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_STATUS_METRICS_Log MT_eXcSoftware_nonWindows_nonWindowsObject_STATUS_METRICS_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_Log MT_eXcSoftware_nonWindows_nonWindowsObject_Log { get; set; }

        public virtual MT_eXcSoftware_nonWindows_WindowsProxyComputer_Log MT_eXcSoftware_nonWindows_WindowsProxyComputer_Log { get; set; }

        public virtual MT_GroomingConfiguration_Log MT_GroomingConfiguration_Log { get; set; }

        public virtual MT_HealthService_Log MT_HealthService_Log { get; set; }

        public virtual MT_MapperType_Log MT_MapperType_Log { get; set; }

        public virtual MT_Microsoft_AD_Group_Log MT_Microsoft_AD_Group_Log { get; set; }

        public virtual MT_Microsoft_AD_Printer_Log MT_Microsoft_AD_Printer_Log { get; set; }

        public virtual MT_Microsoft_AD_User_Log MT_Microsoft_AD_User_Log { get; set; }

        public virtual MT_Microsoft_AD_UserBase_Log MT_Microsoft_AD_UserBase_Log { get; set; }

        public virtual MT_Microsoft_Linux_Computer_Log MT_Microsoft_Linux_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_ComputerGroup_Log MT_Microsoft_Linux_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_Computer_Log MT_Microsoft_Linux_RedHat_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_ComputerGroup_Log MT_Microsoft_Linux_RedHat_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_InstanceGroup_Log MT_Microsoft_Linux_RedHat_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_Computer_Log MT_Microsoft_Linux_RHEL_6_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_ComputerGroup_Log MT_Microsoft_Linux_RHEL_6_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_DiskPartition_Log MT_Microsoft_Linux_RHEL_6_DiskPartition_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_LogicalDisk_Log MT_Microsoft_Linux_RHEL_6_LogicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_NetworkAdapter_Log MT_Microsoft_Linux_RHEL_6_NetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_OperatingSystem_Log MT_Microsoft_Linux_RHEL_6_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_PhysicalDisk_Log MT_Microsoft_Linux_RHEL_6_PhysicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_Processor_Log MT_Microsoft_Linux_RHEL_6_Processor_Log { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_SupportedAgent_Log MT_Microsoft_Linux_RHEL_6_SupportedAgent_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_Computer_Log MT_Microsoft_Linux_Universal_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_ComputerGroup_Log MT_Microsoft_Linux_Universal_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_DiskPartition_Log MT_Microsoft_Linux_Universal_DiskPartition_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_InstanceGroup_Log MT_Microsoft_Linux_Universal_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_LogicalDisk_Log MT_Microsoft_Linux_Universal_LogicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_NetworkAdapter_Log MT_Microsoft_Linux_Universal_NetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_OperatingSystem_Log MT_Microsoft_Linux_Universal_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_PhysicalDisk_Log MT_Microsoft_Linux_Universal_PhysicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Linux_Universal_Processor_Log MT_Microsoft_Linux_Universal_Processor_Log { get; set; }

        public virtual MT_Microsoft_Linux_UniversalD_1_Computer_Log MT_Microsoft_Linux_UniversalD_1_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_UniversalD_1_SupportedAgent_Log MT_Microsoft_Linux_UniversalD_1_SupportedAgent_Log { get; set; }

        public virtual MT_Microsoft_Linux_UniversalR_1_Computer_Log MT_Microsoft_Linux_UniversalR_1_Computer_Log { get; set; }

        public virtual MT_Microsoft_Linux_UniversalR_1_SupportedAgent_Log MT_Microsoft_Linux_UniversalR_1_SupportedAgent_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Agent_Log MT_Microsoft_SQLServer_2008_Agent_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_AgentJob_Log MT_Microsoft_SQLServer_2008_AgentJob_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_AnalysisServices_Log MT_Microsoft_SQLServer_2008_AnalysisServices_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ComputerGroup_Log MT_Microsoft_SQLServer_2008_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Database_Log MT_Microsoft_SQLServer_2008_Database_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBEngine_Log MT_Microsoft_SQLServer_2008_DBEngine_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBFile_Log MT_Microsoft_SQLServer_2008_DBFile_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBFileGroup_Log MT_Microsoft_SQLServer_2008_DBFileGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBLogFile_Log MT_Microsoft_SQLServer_2008_DBLogFile_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Distributor_Log MT_Microsoft_SQLServer_2008_Distributor_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_InstanceGroup_Log MT_Microsoft_SQLServer_2008_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_IntegrationServices_Log MT_Microsoft_SQLServer_2008_IntegrationServices_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Publication_Log MT_Microsoft_SQLServer_2008_Publication_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Publisher_Log MT_Microsoft_SQLServer_2008_Publisher_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ReplicationComputerGroup_Log MT_Microsoft_SQLServer_2008_ReplicationComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ReportingServices_Log MT_Microsoft_SQLServer_2008_ReportingServices_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Seed_Log MT_Microsoft_SQLServer_2008_Seed_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Subscriber_Log MT_Microsoft_SQLServer_2008_Subscriber_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Subscription_Log MT_Microsoft_SQLServer_2008_Subscription_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_2008R2_InstanceGroup_Log MT_Microsoft_SQLServer_2008R2_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_ComponentsGroup_Log MT_Microsoft_SQLServer_ComponentsGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_ComputerGroup_Log MT_Microsoft_SQLServer_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_Database_Log MT_Microsoft_SQLServer_Database_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_DBEngine_Log MT_Microsoft_SQLServer_DBEngine_Log { get; set; }

        public virtual MT_Microsoft_SQLServer_InstanceGroup_Log MT_Microsoft_SQLServer_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ACS_Collector_Log MT_Microsoft_SystemCenter_ACS_Collector_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ACS_Forwarder_Log MT_Microsoft_SystemCenter_ACS_Forwarder_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePool_Log MT_Microsoft_SystemCenter_ADAssignmentResourcePool_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatcher_Log MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatchersGroup_Log MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Agent_ManagementServer_Log MT_Microsoft_SystemCenter_Agent_ManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Agent_Log MT_Microsoft_SystemCenter_Agent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentConfiguration_Log MT_Microsoft_SystemCenter_AgentConfiguration_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentlessExceptionMonitoring_Group_Log MT_Microsoft_SystemCenter_AgentlessExceptionMonitoring_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentlessManagedComputerGroup_Log MT_Microsoft_SystemCenter_AgentlessManagedComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManagedComputerGroup_Log MT_Microsoft_SystemCenter_AgentManagedComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManagedGroup_Log MT_Microsoft_SystemCenter_AgentManagedGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManager_Log MT_Microsoft_SystemCenter_AgentManager_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentVersions_Log MT_Microsoft_SystemCenter_AgentVersions_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentWatcher_Log MT_Microsoft_SystemCenter_AgentWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentWatchersGroup_Log MT_Microsoft_SystemCenter_AgentWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AlertNotificationSubscriptionServer_Log MT_Microsoft_SystemCenter_AlertNotificationSubscriptionServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllComputersGroup_Log MT_Microsoft_SystemCenter_AllComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllManagementServersPool_Log MT_Microsoft_SystemCenter_AllManagementServersPool_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllOperationsManagerObjectsGroup_Log MT_Microsoft_SystemCenter_AllOperationsManagerObjectsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ActivatedApmAgent_Log MT_Microsoft_SystemCenter_Apm_ActivatedApmAgent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertAppFailureAspectRule_Group_Log MT_Microsoft_SystemCenter_Apm_AlertAppFailureAspectRule_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertConnectivityAspectRule_Group_Log MT_Microsoft_SystemCenter_Apm_AlertConnectivityAspectRule_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertPerformanceAspectRule_Group_Log MT_Microsoft_SystemCenter_Apm_AlertPerformanceAspectRule_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertSecurityAspectRule_Group_Log MT_Microsoft_SystemCenter_Apm_AlertSecurityAspectRule_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ApmAgent_Log MT_Microsoft_SystemCenter_Apm_ApmAgent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AvgRequestTimeMonitor_Group_Log MT_Microsoft_SystemCenter_Apm_AvgRequestTimeMonitor_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmAgent_Log MT_Microsoft_SystemCenter_Apm_CsmAgent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent_Log MT_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance_Log MT_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebPageTransaction_Log MT_Microsoft_SystemCenter_Apm_CsmWebPageTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebPageTransactionRole_Log MT_Microsoft_SystemCenter_Apm_CsmWebPageTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_DataTransferService_Log MT_Microsoft_SystemCenter_Apm_DataTransferService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ExceptionRateMonitor_Group_Log MT_Microsoft_SystemCenter_Apm_ExceptionRateMonitor_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication_Log MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFWebServiceApplicationComponent_Log MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFWebServiceApplicationComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_MvcTransaction_Log MT_Microsoft_SystemCenter_Apm_MvcTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceComponent_Log MT_Microsoft_SystemCenter_Apm_NTServiceComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceEndpoint_Log MT_Microsoft_SystemCenter_Apm_NTServiceEndpoint_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransaction_Log MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransactionRole_Log MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceInstance_Log MT_Microsoft_SystemCenter_Apm_NTServiceInstance_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransaction_Log MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransactionRole_Log MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_PerformanceRateMonitor_Group_Log MT_Microsoft_SystemCenter_Apm_PerformanceRateMonitor_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransaction_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMethodTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationMethodTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransaction_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransaction_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransaction_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWebServiceTransaction_Log MT_Microsoft_SystemCenter_Apm_WcfApplicationWebServiceTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationComponent_Log MT_Microsoft_SystemCenter_Apm_WebApplicationComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationInstance_Log MT_Microsoft_SystemCenter_Apm_WebApplicationInstance_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationMvcTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebApplicationMvcTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebFunctionTransaction_Log MT_Microsoft_SystemCenter_Apm_WebFunctionTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebFunctionTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebFunctionTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebMethodTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebMethodTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebPageTransaction_Log MT_Microsoft_SystemCenter_Apm_WebPageTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebPageTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebPageTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceApplicationComponent_Log MT_Microsoft_SystemCenter_Apm_WebServiceApplicationComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceFunctionTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebServiceFunctionTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceMethodTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebServiceMethodTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceMvcTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebServiceMvcTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServicePageTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebServicePageTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceTransaction_Log MT_Microsoft_SystemCenter_Apm_WebServiceTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceWcfTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebServiceWcfTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebWcfTransaction_Log MT_Microsoft_SystemCenter_Apm_WebWcfTransaction_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebWcfTransactionRole_Log MT_Microsoft_SystemCenter_Apm_WebWcfTransactionRole_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationComponentsGroup_Log MT_Microsoft_SystemCenter_ApplicationComponentsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_ApplicationComponentGroup_Log MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_ApplicationComponentGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent_Log MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_NTServiceComponent_Log MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_NTServiceComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebApplicationComponent_Log MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebApplicationComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebServiceComponent_Log MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebServiceComponent_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_AuditCollectionService_Group_Log MT_Microsoft_SystemCenter_AuditCollectionService_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_BusinessService_Log MT_Microsoft_SystemCenter_BusinessService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_CrashListener_Log MT_Microsoft_SystemCenter_CM_AEM_CrashListener_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_Machine_Log MT_Microsoft_SystemCenter_CM_AEM_Machine_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_SystemBucket_Log MT_Microsoft_SystemCenter_CM_AEM_SystemBucket_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_User_Log MT_Microsoft_SystemCenter_CM_AEM_User_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_ClientMonitoringGroup_Log MT_Microsoft_SystemCenter_CM_ClientMonitoringGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_SQM_SQMListener_Log MT_Microsoft_SystemCenter_CM_SQM_SQMListener_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServer_Log MT_Microsoft_SystemCenter_CollectionManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerComputersGroup_Log MT_Microsoft_SystemCenter_CollectionManagementServerComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerWatcher_Log MT_Microsoft_SystemCenter_CollectionManagementServerWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerWatchersGroup_Log MT_Microsoft_SystemCenter_CollectionManagementServerWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataBaseComponentsGroup_Log MT_Microsoft_SystemCenter_DataBaseComponentsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataBaseGroup_Log MT_Microsoft_SystemCenter_DataBaseGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_AppMonitoring_Log MT_Microsoft_SystemCenter_DataWarehouse_AppMonitoring_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_DataSet_Log MT_Microsoft_SystemCenter_DataWarehouse_DataSet_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_StandardDataSet_Log MT_Microsoft_SystemCenter_DataWarehouse_StandardDataSet_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_Log MT_Microsoft_SystemCenter_DataWarehouse_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseConnectorServer_Log MT_Microsoft_SystemCenter_DataWarehouseConnectorServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseSynchronizationServer_Log MT_Microsoft_SystemCenter_DataWarehouseSynchronizationServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseSynchronizationService_Log MT_Microsoft_SystemCenter_DataWarehouseSynchronizationService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServer_Log MT_Microsoft_SystemCenter_GatewayManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerComputersGroup_Log MT_Microsoft_SystemCenter_GatewayManagementServerComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerWatcher_Log MT_Microsoft_SystemCenter_GatewayManagementServerWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerWatchersGroup_Log MT_Microsoft_SystemCenter_GatewayManagementServerWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayServerGroup_Log MT_Microsoft_SystemCenter_GatewayServerGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServicesGroup_Log MT_Microsoft_SystemCenter_HealthServicesGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServiceWatcher_Log MT_Microsoft_SystemCenter_HealthServiceWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServiceWatchersGroup_Log MT_Microsoft_SystemCenter_HealthServiceWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Infrastructure_Group_Log MT_Microsoft_SystemCenter_Infrastructure_Group_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_License_Enterprise_Log MT_Microsoft_SystemCenter_License_Enterprise_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_License_Standard_Log MT_Microsoft_SystemCenter_License_Standard_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputer_Log MT_Microsoft_SystemCenter_ManagedComputer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerClient_Log MT_Microsoft_SystemCenter_ManagedComputerClient_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerClientHealthServiceWatcherGroup_Log MT_Microsoft_SystemCenter_ManagedComputerClientHealthServiceWatcherGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerServer_Log MT_Microsoft_SystemCenter_ManagedComputerServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementConfigurationService_Log MT_Microsoft_SystemCenter_ManagementConfigurationService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementConfigurationServiceGroup_Log MT_Microsoft_SystemCenter_ManagementConfigurationServiceGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementDataAccessService_Log MT_Microsoft_SystemCenter_ManagementDataAccessService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementDataAccessServiceGroup_Log MT_Microsoft_SystemCenter_ManagementDataAccessServiceGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementGroup_Log MT_Microsoft_SystemCenter_ManagementGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServer_Log MT_Microsoft_SystemCenter_ManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServerComputersGroup_Log MT_Microsoft_SystemCenter_ManagementServerComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServersGroup_Log MT_Microsoft_SystemCenter_ManagementServersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServerWatcher_Log MT_Microsoft_SystemCenter_ManagementServerWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementService_Log MT_Microsoft_SystemCenter_ManagementService_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceCapabilities_Log MT_Microsoft_SystemCenter_ManagementServiceCapabilities_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServicePoolWatcher_Log MT_Microsoft_SystemCenter_ManagementServicePoolWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServicePoolWatchersGroup_Log MT_Microsoft_SystemCenter_ManagementServicePoolWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceRuntimePool_Log MT_Microsoft_SystemCenter_ManagementServiceRuntimePool_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceRuntimePoolCapabilities_Log MT_Microsoft_SystemCenter_ManagementServiceRuntimePoolCapabilities_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDevice_Log MT_Microsoft_SystemCenter_NetworkDevice_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDeviceGroup_Log MT_Microsoft_SystemCenter_NetworkDeviceGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDevicesGroup_Log MT_Microsoft_SystemCenter_NetworkDevicesGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationServer_Log MT_Microsoft_SystemCenter_NotificationServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationsResourcePool_Log MT_Microsoft_SystemCenter_NotificationsResourcePool_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationSubscriptionServer_Log MT_Microsoft_SystemCenter_NotificationSubscriptionServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer_Log MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_SMASHDevice_Log MT_Microsoft_SystemCenter_OOB_SMASHDevice_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_WSManDevice_Log MT_Microsoft_SystemCenter_OOB_WSManDevice_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDB_AppMonitoring_Log MT_Microsoft_SystemCenter_OpsMgrDB_AppMonitoring_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDBWatcher_Log MT_Microsoft_SystemCenter_OpsMgrDBWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDBWatchersGroup_Log MT_Microsoft_SystemCenter_OpsMgrDBWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDWWatcher_Log MT_Microsoft_SystemCenter_OpsMgrDWWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDWWatchersGroup_Log MT_Microsoft_SystemCenter_OpsMgrDWWatchersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_OtherComponentsGroup_Log MT_Microsoft_SystemCenter_OtherComponentsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_PhysicalObjectsGroup_Log MT_Microsoft_SystemCenter_PhysicalObjectsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_ReportConsoleWatcher_Log MT_Microsoft_SystemCenter_ReportConsoleWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_RootManagementServer_Log MT_Microsoft_SystemCenter_RootManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_RootManagementServerComputersGroup_Log MT_Microsoft_SystemCenter_RootManagementServerComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Service_ComputersGroup_Log MT_Microsoft_SystemCenter_Service_ComputersGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Site_Log MT_Microsoft_SystemCenter_Site_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_SiteManagementServer_Log MT_Microsoft_SystemCenter_SiteManagementServer_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_SiteManagementServerWatcher_Log MT_Microsoft_SystemCenter_SiteManagementServerWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_StorageDevicesGroup_Log MT_Microsoft_SystemCenter_StorageDevicesGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_TieredManagementGroup_Log MT_Microsoft_SystemCenter_TieredManagementGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_UnixProcess_Log MT_Microsoft_SystemCenter_UnixProcess_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_UserActionManager_Log MT_Microsoft_SystemCenter_UserActionManager_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata_Log MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_CubeExtension_Log MT_Microsoft_SystemCenter_Warehouse_CubeExtension_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Dimension_ProcessingInterval_Log MT_Microsoft_SystemCenter_Warehouse_Dimension_ProcessingInterval_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Dimension_Log MT_Microsoft_SystemCenter_Warehouse_Dimension_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_SystemCenterCube_Log MT_Microsoft_SystemCenter_Warehouse_SystemCenterCube_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplication_WebURLWatchersComputerGroup_Log MT_Microsoft_SystemCenter_WebApplication_WebURLWatchersComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_NoAlerts_SingleUrlTest_Log MT_Microsoft_SystemCenter_WebApplicationSolutions_NoAlerts_SingleUrlTest_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_SingleUrlTest_Log MT_Microsoft_SystemCenter_WebApplicationSolutions_SingleUrlTest_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGroupByLocation_Log MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGroupByLocation_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGrouperByLocation_Log MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGrouperByLocation_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationTest_NoAlerts_WebTest_Log MT_Microsoft_SystemCenter_WebApplicationTest_NoAlerts_WebTest_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationTest_WebTest_Log MT_Microsoft_SystemCenter_WebApplicationTest_WebTest_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebConsoleWatcher_Log MT_Microsoft_SystemCenter_WebConsoleWatcher_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebsiteComponentsGroup_Log MT_Microsoft_SystemCenter_WebsiteComponentsGroup_Log { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebUserInterfaces_Group_Log MT_Microsoft_SystemCenter_WebUserInterfaces_Group_Log { get; set; }

        public virtual MT_Microsoft_Unix_Computer_Log MT_Microsoft_Unix_Computer_Log { get; set; }

        public virtual MT_Microsoft_Unix_ComputerGroup_Log MT_Microsoft_Unix_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Unix_ComputerNetworkAdapter_Log MT_Microsoft_Unix_ComputerNetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Unix_CredentialRef_Log MT_Microsoft_Unix_CredentialRef_Log { get; set; }

        public virtual MT_Microsoft_Unix_HeartbeatProvider_Log MT_Microsoft_Unix_HeartbeatProvider_Log { get; set; }

        public virtual MT_Microsoft_Windows_Client_BusinessCriticalClient_ComputerGroup_Log MT_Microsoft_Windows_Client_BusinessCriticalClient_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Client_Computer_Log MT_Microsoft_Windows_Client_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Client_ComputerGroup_Log MT_Microsoft_Windows_Client_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Client_InstanceGroup_Log MT_Microsoft_Windows_Client_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Client_OperatingSystem_Log MT_Microsoft_Windows_Client_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_Service_ForVirtualServer_Log MT_Microsoft_Windows_Cluster_Service_ForVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_Service_Log MT_Microsoft_Windows_Cluster_Service_Log { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_VirtualServer_Log MT_Microsoft_Windows_Cluster_VirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_Log MT_Microsoft_Windows_Cluster_Log { get; set; }

        public virtual MT_Microsoft_Windows_ComputerNetworkAdapter_Log MT_Microsoft_Windows_ComputerNetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ComputerGroup_Log MT_Microsoft_Windows_InternetInformationServices_2000_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_FTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_FTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_FTPSite_Log MT_Microsoft_Windows_InternetInformationServices_2000_FTPSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_NNTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_NNTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_NNTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_NNTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ServerRole_Log MT_Microsoft_Windows_InternetInformationServices_2000_ServerRole_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ServerRoleGroup_Log MT_Microsoft_Windows_InternetInformationServices_2000_ServerRoleGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_SMTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_SMTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_SMTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_SMTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_WebServer_Log MT_Microsoft_Windows_InternetInformationServices_2000_WebServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_WebSite_Log MT_Microsoft_Windows_InternetInformationServices_2000_WebSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ApplicationPool_Log MT_Microsoft_Windows_InternetInformationServices_2003_ApplicationPool_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebServiceEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebServiceEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ComputerGroup_Log MT_Microsoft_Windows_InternetInformationServices_2003_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_FTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_FTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_FTPSite_Log MT_Microsoft_Windows_InternetInformationServices_2003_FTPSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_NNTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_NNTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_NNTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_NNTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ServerRole_Log MT_Microsoft_Windows_InternetInformationServices_2003_ServerRole_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ServerRoleGroup_Log MT_Microsoft_Windows_InternetInformationServices_2003_ServerRoleGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_SMTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_SMTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_SMTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_SMTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_WebServer_Log MT_Microsoft_Windows_InternetInformationServices_2003_WebServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_WebSite_Log MT_Microsoft_Windows_InternetInformationServices_2003_WebSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ApplicationPool_Log MT_Microsoft_Windows_InternetInformationServices_2008_ApplicationPool_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ComputerGroup_Log MT_Microsoft_Windows_InternetInformationServices_2008_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_FTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2008_FTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_FTPSite_Log MT_Microsoft_Windows_InternetInformationServices_2008_FTPSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPSite_Log MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPServer_Log MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ServerRole_Log MT_Microsoft_Windows_InternetInformationServices_2008_ServerRole_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ServerRoleGroup_Log MT_Microsoft_Windows_InternetInformationServices_2008_ServerRoleGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_WebServer_Log MT_Microsoft_Windows_InternetInformationServices_2008_WebServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_WebSite_Log MT_Microsoft_Windows_InternetInformationServices_2008_WebSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ApplicationPool_Log MT_Microsoft_Windows_InternetInformationServices_6_2_ApplicationPool_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint_Log MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ComputerGroup_Log MT_Microsoft_Windows_InternetInformationServices_6_2_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_FTPServer_Log MT_Microsoft_Windows_InternetInformationServices_6_2_FTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_FTPSite_Log MT_Microsoft_Windows_InternetInformationServices_6_2_FTPSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPServer_Log MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPVirtualServer_Log MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPVirtualServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRole_Log MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRole_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRoleGroup_Log MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRoleGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_WebServer_Log MT_Microsoft_Windows_InternetInformationServices_6_2_WebServer_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_WebSite_Log MT_Microsoft_Windows_InternetInformationServices_6_2_WebSite_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_ComputerGroup_Log MT_Microsoft_Windows_InternetInformationServices_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_InstanceGroup_Log MT_Microsoft_Windows_InternetInformationServices_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_ServerRoleGroup_Log MT_Microsoft_Windows_InternetInformationServices_ServerRoleGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_OperatingSystem_Log MT_Microsoft_Windows_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_Computer_Log MT_Microsoft_Windows_Server_2003_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_ComputerGroup_Log MT_Microsoft_Windows_Server_2003_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_DiskPartition_Log MT_Microsoft_Windows_Server_2003_DiskPartition_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_LogicalDisk_Log MT_Microsoft_Windows_Server_2003_LogicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_NetworkAdapter_Log MT_Microsoft_Windows_Server_2003_NetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_OperatingSystem_Log MT_Microsoft_Windows_Server_2003_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_PhysicalDisk_Log MT_Microsoft_Windows_Server_2003_PhysicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_Processor_Log MT_Microsoft_Windows_Server_2003_Processor_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Computer_Log MT_Microsoft_Windows_Server_2008_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_Computer_Log MT_Microsoft_Windows_Server_2008_Core_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_Core_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_Core_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_DiskPartition_Log MT_Microsoft_Windows_Server_2008_DiskPartition_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_Computer_Log MT_Microsoft_Windows_Server_2008_Full_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_Full_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_Full_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_LogicalDisk_Log MT_Microsoft_Windows_Server_2008_LogicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_NetworkAdapter_Log MT_Microsoft_Windows_Server_2008_NetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_PhysicalDisk_Log MT_Microsoft_Windows_Server_2008_PhysicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Processor_Log MT_Microsoft_Windows_Server_2008_Processor_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Computer_Log MT_Microsoft_Windows_Server_2008_R2_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_R2_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_Computer_Log MT_Microsoft_Windows_Server_2008_R2_Core_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_R2_Core_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_R2_Core_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_Computer_Log MT_Microsoft_Windows_Server_2008_R2_Full_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_ComputerGroup_Log MT_Microsoft_Windows_Server_2008_R2_Full_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_R2_Full_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_OperatingSystem_Log MT_Microsoft_Windows_Server_2008_R2_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Computer_Log MT_Microsoft_Windows_Server_6_2_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_ComputerGroup_Log MT_Microsoft_Windows_Server_6_2_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_Computer_Log MT_Microsoft_Windows_Server_6_2_Core_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_ComputerGroup_Log MT_Microsoft_Windows_Server_6_2_Core_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_OperatingSystem_Log MT_Microsoft_Windows_Server_6_2_Core_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_DiskPartition_Log MT_Microsoft_Windows_Server_6_2_DiskPartition_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_Computer_Log MT_Microsoft_Windows_Server_6_2_Full_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_ComputerGroup_Log MT_Microsoft_Windows_Server_6_2_Full_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_OperatingSystem_Log MT_Microsoft_Windows_Server_6_2_Full_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_LogicalDisk_Log MT_Microsoft_Windows_Server_6_2_LogicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_NetworkAdapter_Log MT_Microsoft_Windows_Server_6_2_NetworkAdapter_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_OperatingSystem_Log MT_Microsoft_Windows_Server_6_2_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_PhysicalDisk_Log MT_Microsoft_Windows_Server_6_2_PhysicalDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Processor_Log MT_Microsoft_Windows_Server_6_2_Processor_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk_Log MT_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_Cluster_Log MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_Cluster_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_ClusterSharedVolume_Log MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_ClusterSharedVolume_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_Computer_Log MT_Microsoft_Windows_Server_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_ComputerGroup_Log MT_Microsoft_Windows_Server_ComputerGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_DC_Computer_Log MT_Microsoft_Windows_Server_DC_Computer_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_InstanceGroup_Log MT_Microsoft_Windows_Server_InstanceGroup_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_InstanceGroupOnly_Log MT_Microsoft_Windows_Server_InstanceGroupOnly_Log { get; set; }

        public virtual MT_Microsoft_Windows_Server_OperatingSystem_Log MT_Microsoft_Windows_Server_OperatingSystem_Log { get; set; }

        public virtual MT_Microsoft_Windows_SoftwareUpdate_Log MT_Microsoft_Windows_SoftwareUpdate_Log { get; set; }

        public virtual MT_MonitorOverride_Log MT_MonitorOverride_Log { get; set; }

        public virtual MT_nonWindows_nonWindowsObject_MySQL_Log MT_nonWindows_nonWindowsObject_MySQL_Log { get; set; }

        public virtual MT_QMX_MySQL_Group_Log MT_QMX_MySQL_Group_Log { get; set; }

        public virtual MT_System_Announcement_Config_Log MT_System_Announcement_Config_Log { get; set; }

        public virtual MT_System_Announcement_Item_Log MT_System_Announcement_Item_Log { get; set; }

        public virtual MT_System_Build_Log MT_System_Build_Log { get; set; }

        public virtual MT_System_Domain_User_Log MT_System_Domain_User_Log { get; set; }

        public virtual MT_System_Environment_Log MT_System_Environment_Log { get; set; }

        public virtual MT_System_ExtensionType_Log MT_System_ExtensionType_Log { get; set; }

        public virtual MT_System_GenericNetworkAdapter_Log MT_System_GenericNetworkAdapter_Log { get; set; }

        public virtual MT_System_GeoLocation_Log MT_System_GeoLocation_Log { get; set; }

        public virtual MT_System_NetworkManagement_3COM_CB9000_Fault_Card_Log MT_System_NetworkManagement_3COM_CB9000_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_3Com_Node_Log MT_System_NetworkManagement_3Com_Node_Log { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Fault_Fan_Log MT_System_NetworkManagement_A3Com_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Fault_PowerSupply_Log MT_System_NetworkManagement_A3Com_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Performance_Memory_Log MT_System_NetworkManagement_A3Com_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Performance_Processor_Log MT_System_NetworkManagement_A3Com_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_Card_Log MT_System_NetworkManagement_Accelar_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_Fan_Log MT_System_NetworkManagement_Accelar_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_PowerSupply_Log MT_System_NetworkManagement_Accelar_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Chassis_Log MT_System_NetworkManagement_Accelar_Performance_Chassis_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Memory_Log MT_System_NetworkManagement_Accelar_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Processor_Log MT_System_NetworkManagement_Accelar_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_Fan_Log MT_System_NetworkManagement_AcmeEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_AcmeEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_AcmeEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_AcmeEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Fault_Card_Log MT_System_NetworkManagement_Acmepacket_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Performance_Memory_Log MT_System_NetworkManagement_Acmepacket_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Performance_Processor_Log MT_System_NetworkManagement_Acmepacket_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Fault_Port_Log MT_System_NetworkManagement_Adtran_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Performance_Memory_Log MT_System_NetworkManagement_Adtran_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Performance_Processor_Log MT_System_NetworkManagement_Adtran_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AdvaEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_AdvaEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_AdvancedNetworkAdapterGroup_Log MT_System_NetworkManagement_AdvancedNetworkAdapterGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_AflEnvMon_Fault_Fan_Log MT_System_NetworkManagement_AflEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AflEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_AflEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_AI_Fault_Card_Log MT_System_NetworkManagement_AI_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_AIHub_Fault_Port_Log MT_System_NetworkManagement_AIHub_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_Fan_Log MT_System_NetworkManagement_Alaxala_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_PowerSupply_Log MT_System_NetworkManagement_Alaxala_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Alaxala_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Performance_Memory_Log MT_System_NetworkManagement_Alaxala_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Performance_Processor_Log MT_System_NetworkManagement_Alaxala_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Card_Redundancy_Fault_Card_Log MT_System_NetworkManagement_AlcatelOmni_Card_Redundancy_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_Card_Log MT_System_NetworkManagement_AlcatelOmni_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_Fan_Log MT_System_NetworkManagement_AlcatelOmni_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_PowerSupply_Log MT_System_NetworkManagement_AlcatelOmni_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_TemperatureSensor_Log MT_System_NetworkManagement_AlcatelOmni_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Performance_Memory_Log MT_System_NetworkManagement_AlcatelOmni_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Performance_Processor_Log MT_System_NetworkManagement_AlcatelOmni_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmniModule_Performance_Processor_Log MT_System_NetworkManagement_AlcatelOmniModule_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmniswitch_Fault_Fan_Log MT_System_NetworkManagement_AlcatelOmniswitch_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelTimex_Fault_Card_Log MT_System_NetworkManagement_AlcatelTimex_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelTimex_Fault_Port_Log MT_System_NetworkManagement_AlcatelTimex_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesyn_Performance_Processor_Log MT_System_NetworkManagement_AlliedTelesyn_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_Fan_Log MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AllNetworkConnection_Group_Log MT_System_NetworkManagement_AllNetworkConnection_Group_Log { get; set; }

        public virtual MT_System_NetworkManagement_AllNetworkMonitoring_Group_Log MT_System_NetworkManagement_AllNetworkMonitoring_Group_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlteonEnv_Fault_Fan_Log MT_System_NetworkManagement_AlteonEnv_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlteonEnv_Fault_TemperatureSensor_Log MT_System_NetworkManagement_AlteonEnv_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AlteonRsc_Performance_Processor_Log MT_System_NetworkManagement_AlteonRsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ApplicationService_Log MT_System_NetworkManagement_ApplicationService_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Fault_Card_Log MT_System_NetworkManagement_ArrowPoint_368_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Performance_Memory_Log MT_System_NetworkManagement_ArrowPoint_368_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Performance_Processor_Log MT_System_NetworkManagement_ArrowPoint_368_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Fault_Card_Log MT_System_NetworkManagement_ArrowPoint_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Performance_Memory_Log MT_System_NetworkManagement_ArrowPoint_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Performance_Processor_Log MT_System_NetworkManagement_ArrowPoint_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Aruba_Performance_Memory_Log MT_System_NetworkManagement_Aruba_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Aruba_Performance_Processor_Log MT_System_NetworkManagement_Aruba_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Fault_Card_Log MT_System_NetworkManagement_ArubaController_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Performance_Memory_Log MT_System_NetworkManagement_ArubaController_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Performance_Processor_Log MT_System_NetworkManagement_ArubaController_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArubaSysExt_Fault_Fan_Log MT_System_NetworkManagement_ArubaSysExt_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_ArubaSysExt_Fault_PowerSupply_Log MT_System_NetworkManagement_ArubaSysExt_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_ASeriesRouter_Performance_Memory_Log MT_System_NetworkManagement_ASeriesRouter_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_ASeriesRouter_Performance_Processor_Log MT_System_NetworkManagement_ASeriesRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AvayaEnvMon_Fault_Fan_Log MT_System_NetworkManagement_AvayaEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_AvayaEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_AvayaEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_AvayaHost_Performance_Processor_Log MT_System_NetworkManagement_AvayaHost_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_AvayaVPNetEnvMon_Performance_Memory_Log MT_System_NetworkManagement_AvayaVPNetEnvMon_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_Fan_Log MT_System_NetworkManagement_Blade8124_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_Port_Log MT_System_NetworkManagement_Blade8124_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_PowerSupply_Log MT_System_NetworkManagement_Blade8124_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Blade8124_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Performance_Memory_Log MT_System_NetworkManagement_Blade8124_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Performance_Processor_Log MT_System_NetworkManagement_Blade8124_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_Fan_Log MT_System_NetworkManagement_Blade8264_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_Port_Log MT_System_NetworkManagement_Blade8264_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_PowerSupply_Log MT_System_NetworkManagement_Blade8264_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Blade8264_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Performance_Memory_Log MT_System_NetworkManagement_Blade8264_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Performance_Processor_Log MT_System_NetworkManagement_Blade8264_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_Fan_Log MT_System_NetworkManagement_BladecenterEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_BladecenterEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_BladecenterEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_BladecenterEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_Fan_Log MT_System_NetworkManagement_BluecoatEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_BluecoatEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_BluecoatEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_BluecoatEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Fault_Disk_Log MT_System_NetworkManagement_BluecoatRsc_Fault_Disk_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Performance_Memory_Log MT_System_NetworkManagement_BluecoatRsc_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Performance_Processor_Log MT_System_NetworkManagement_BluecoatRsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Bridge_Log MT_System_NetworkManagement_Bridge_Log { get; set; }

        public virtual MT_System_NetworkManagement_Broadcom_Fault_Interface_Log MT_System_NetworkManagement_Broadcom_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Brocade_Fault_Port_Log MT_System_NetworkManagement_Brocade_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_Fan_Log MT_System_NetworkManagement_BrocadeEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_BrocadeEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_BrocadeEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileCPU_Performance_Processor_Log MT_System_NetworkManagement_ByteMobileCPU_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileCPUIO_Performance_Processor_Log MT_System_NetworkManagement_ByteMobileCPUIO_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileRAM_Performance_Memory_Log MT_System_NetworkManagement_ByteMobileRAM_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileSWAP_Performance_Memory_Log MT_System_NetworkManagement_ByteMobileSWAP_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_C100_Fault_Card_Log MT_System_NetworkManagement_C100_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_C100_Fault_Fan_Log MT_System_NetworkManagement_C100_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cable_Log MT_System_NetworkManagement_Cable_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port_Log MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_CabletronEnvMon_Fault_Fan_Log MT_System_NetworkManagement_CabletronEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CabletronEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_CabletronEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CallServer_Log MT_System_NetworkManagement_CallServer_Log { get; set; }

        public virtual MT_System_NetworkManagement_Card_Log MT_System_NetworkManagement_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CardRedundancyGroup_Log MT_System_NetworkManagement_CardRedundancyGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_Chassis_Log MT_System_NetworkManagement_Chassis_Log { get; set; }

        public virtual MT_System_NetworkManagement_Ciena_Fault_Card_Log MT_System_NetworkManagement_Ciena_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_Fan_Log MT_System_NetworkManagement_Ciena5305_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_PowerSupply_Log MT_System_NetworkManagement_Ciena5305_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Ciena5305_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaEnvMon_Fault_Fan_Log MT_System_NetworkManagement_CienaEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_CienaEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_Fan_Log MT_System_NetworkManagement_CienaLEOSChassis_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_PowerSupply_Log MT_System_NetworkManagement_CienaLEOSChassis_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CienaLEOSChassis_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Performance_Memory_Log MT_System_NetworkManagement_CienaLEOSChassis_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Performance_Processor_Log MT_System_NetworkManagement_CienaLEOSChassis_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Fault_HSRPEndpoint_Log MT_System_NetworkManagement_Cisco_Fault_HSRPEndpoint_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Internal_Fault_PowerSupply_Log MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Internal_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply_Log MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Node_Log MT_System_NetworkManagement_Cisco_Node_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Performance_Memory_Log MT_System_NetworkManagement_Cisco_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Performance_Processor_Log MT_System_NetworkManagement_Cisco_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_Fan_Log MT_System_NetworkManagement_Cisco2955_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_PowerSupply_Log MT_System_NetworkManagement_Cisco2955_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Cisco2955_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_VoltageSensor_Log MT_System_NetworkManagement_Cisco2955_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoASR_Fault_Fan_Log MT_System_NetworkManagement_CiscoASR_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoBPX_Fault_Port_Log MT_System_NetworkManagement_CiscoBPX_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnchancedMemPool_Performance_Memory_Log MT_System_NetworkManagement_CiscoEnchancedMemPool_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_Card_Log MT_System_NetworkManagement_CiscoEntityFRU_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_Fan_Log MT_System_NetworkManagement_CiscoEntityFRU_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoEntityFRU_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoEntityFRU_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoEntityFRU_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_Fan_Log MT_System_NetworkManagement_CiscoEntitySensor_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoEntitySensor_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoEntitySensor_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoEntitySensor_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_Fan_Log MT_System_NetworkManagement_CiscoEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoGSR_Fault_Interface_Log MT_System_NetworkManagement_CiscoGSR_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoIKE_Fault_Interface_Log MT_System_NetworkManagement_CiscoIKE_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoIPSec_Fault_Interface_Log MT_System_NetworkManagement_CiscoIPSec_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_0_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoLS1010_0_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_1_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoLS1010_1_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_Card_Log MT_System_NetworkManagement_CiscoLS1010_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_Fan_Log MT_System_NetworkManagement_CiscoLS1010_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoLS1010_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoLS1010_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Inlet_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoLS1010_Inlet_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Fault_Card_Log MT_System_NetworkManagement_CiscoNexus_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Performance_Memory_Log MT_System_NetworkManagement_CiscoNexus_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Performance_Processor_Log MT_System_NetworkManagement_CiscoNexus_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoONS_Fault_Fan_Log MT_System_NetworkManagement_CiscoONS_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoONS_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoONS_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoRF_Fault_Card_Log MT_System_NetworkManagement_CiscoRF_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoRouter_Performance_Interface_Log MT_System_NetworkManagement_CiscoRouter_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface_Log MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_1_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoStack_1_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_2_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoStack_2_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_3_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoStack_3_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Card_Log MT_System_NetworkManagement_CiscoStack_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Chassis_Log MT_System_NetworkManagement_CiscoStack_Fault_Chassis_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Fan_Log MT_System_NetworkManagement_CiscoStack_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoStack_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Performance_Chassis_Log MT_System_NetworkManagement_CiscoStack_Performance_Chassis_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSystem_Performance_Memory_Log MT_System_NetworkManagement_CiscoSystem_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSystem_Performance_Processor_Log MT_System_NetworkManagement_CiscoSystem_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Card_Log MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Fan_Log MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Card_Log MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Fan_Log MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Card_Log MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Fan_Log MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_4_Fault_Card_Log MT_System_NetworkManagement_CiscoVPN3000_4_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Board_3v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Board_3v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Board_5v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Board_5v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cage_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Cage_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Performance_Processor_Log MT_System_NetworkManagement_CiscoVPN3000_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps1_3v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Ps1_3v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps1_5v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Ps1_5v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps2_3v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Ps2_3v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps2_5v_Fault_VoltageSensor_Log MT_System_NetworkManagement_CiscoVPN3000_Ps2_5v_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_1_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoWLAN4402_1_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_2_Fault_PowerSupply_Log MT_System_NetworkManagement_CiscoWLAN4402_2_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CiscoWLAN4402_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Performance_Memory_Log MT_System_NetworkManagement_CiscoWLAN4402_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Performance_Processor_Log MT_System_NetworkManagement_CiscoWLAN4402_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Citrix_Performance_Memory_Log MT_System_NetworkManagement_Citrix_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Citrix_Performance_Processor_Log MT_System_NetworkManagement_Citrix_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CN5305_Performance_Memory_Log MT_System_NetworkManagement_CN5305_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CN5305_Performance_Processor_Log MT_System_NetworkManagement_CN5305_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CN5305Fan_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CN5305Fan_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CN5305PS_Fault_TemperatureSensor_Log MT_System_NetworkManagement_CN5305PS_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_Card_Log MT_System_NetworkManagement_CNT_Ultranet_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_Fan_Log MT_System_NetworkManagement_CNT_Ultranet_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_PowerSupply_Log MT_System_NetworkManagement_CNT_Ultranet_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Global_Performance_Memory_Log MT_System_NetworkManagement_CNT_Ultranet_Global_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Local_Performance_Memory_Log MT_System_NetworkManagement_CNT_Ultranet_Local_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Performance_Processor_Log MT_System_NetworkManagement_CNT_Ultranet_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface_Log MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Fault_Card_Log MT_System_NetworkManagement_Cosine_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Performance_Memory_Log MT_System_NetworkManagement_Cosine_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Performance_Processor_Log MT_System_NetworkManagement_Cosine_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_VIf_Fault_Interface_Log MT_System_NetworkManagement_Cosine_VIf_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_CriticalNetworkAdapterGroup_Log MT_System_NetworkManagement_CriticalNetworkAdapterGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_Card_Log MT_System_NetworkManagement_Crossbeam_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_Fan_Log MT_System_NetworkManagement_Crossbeam_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_PowerSupply_Log MT_System_NetworkManagement_Crossbeam_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Performance_Memory_Log MT_System_NetworkManagement_Crossbeam_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Performance_Processor_Log MT_System_NetworkManagement_Crossbeam_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Default_Fault_Card_Log MT_System_NetworkManagement_Default_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_Fan_Log MT_System_NetworkManagement_DellEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_DellEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_DellEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon3248_Fault_PowerSupply_Log MT_System_NetworkManagement_DellEnvMon3248_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon3248OID3_Fault_PowerSupply_Log MT_System_NetworkManagement_DellEnvMon3248OID3_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_Fan_Log MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Digi_Performance_Processor_Log MT_System_NetworkManagement_Digi_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Disk_Log MT_System_NetworkManagement_Disk_Log { get; set; }

        public virtual MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface_Log MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_DLinkEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_DLinkEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_dot3_Ethernet_Performance_Port_Log MT_System_NetworkManagement_dot3_Ethernet_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_DuplicateIP_Log MT_System_NetworkManagement_DuplicateIP_Log { get; set; }

        public virtual MT_System_NetworkManagement_DuplicateIPv6_Log MT_System_NetworkManagement_DuplicateIPv6_Log { get; set; }

        public virtual MT_System_NetworkManagement_ECI_DSL_Fault_Port_Log MT_System_NetworkManagement_ECI_DSL_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_ECI_Fault_Fan_Log MT_System_NetworkManagement_ECI_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_ECI_Fault_TemperatureSensor_Log MT_System_NetworkManagement_ECI_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ECI_NI_Fault_Port_Log MT_System_NetworkManagement_ECI_NI_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_Fan_Log MT_System_NetworkManagement_EdgeCore3528_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_PowerSupply_Log MT_System_NetworkManagement_EdgeCore3528_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_TemperatureSensor_Log MT_System_NetworkManagement_EdgeCore3528_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Performance_Memory_Log MT_System_NetworkManagement_EdgeCore3528_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Performance_Processor_Log MT_System_NetworkManagement_EdgeCore3528_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Empire_Performance_Processor_Log MT_System_NetworkManagement_Empire_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_Card_Log MT_System_NetworkManagement_EntityState_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_Fan_Log MT_System_NetworkManagement_EntityState_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_PowerSupply_Log MT_System_NetworkManagement_EntityState_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_TemperatureSensor_Log MT_System_NetworkManagement_EntityState_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_VoltageSensor_Log MT_System_NetworkManagement_EntityState_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExpandRsc_Performance_Processor_Log MT_System_NetworkManagement_ExpandRsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_Card_Log MT_System_NetworkManagement_ExtremeAlpine_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_Fan_Log MT_System_NetworkManagement_ExtremeAlpine_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_PowerSupply_Log MT_System_NetworkManagement_ExtremeAlpine_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_TemperatureSensor_Log MT_System_NetworkManagement_ExtremeAlpine_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_VoltageSensor_Log MT_System_NetworkManagement_ExtremeAlpine_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_Fan_Log MT_System_NetworkManagement_F5LBEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_F5LBEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_F5LBEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_F5Rsc_Performance_Memory_Log MT_System_NetworkManagement_F5Rsc_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_F5Rsc_Performance_Processor_Log MT_System_NetworkManagement_F5Rsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fan_Log MT_System_NetworkManagement_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_FDDI_Fault_Interface_Log MT_System_NetworkManagement_FDDI_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Card_Log MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Port_Log MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_Fault_Card_Log MT_System_NetworkManagement_FibreChannelMGMT_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port_Log MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_FibroLanEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_FibroLanEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_FileSystem_Log MT_System_NetworkManagement_FileSystem_Log { get; set; }

        public virtual MT_System_NetworkManagement_Firewall_Log MT_System_NetworkManagement_Firewall_Log { get; set; }

        public virtual MT_System_NetworkManagement_FnSystem_Performance_Memory_Log MT_System_NetworkManagement_FnSystem_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_FnSystem_Performance_Processor_Log MT_System_NetworkManagement_FnSystem_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_Fault_Card_Log MT_System_NetworkManagement_Force10_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_Fan_Log MT_System_NetworkManagement_Force10_SSeries_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_PowerSupply_Log MT_System_NetworkManagement_Force10_SSeries_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Force10_SSeries_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Performance_Memory_Log MT_System_NetworkManagement_Force10_SSeries_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Performance_Processor_Log MT_System_NetworkManagement_Force10_SSeries_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_Card_Log MT_System_NetworkManagement_Force10CSeries_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_Fan_Log MT_System_NetworkManagement_Force10CSeries_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_PowerSupply_Log MT_System_NetworkManagement_Force10CSeries_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Performance_Memory_Log MT_System_NetworkManagement_Force10CSeries_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Performance_Processor_Log MT_System_NetworkManagement_Force10CSeries_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10EnvMon_Fault_Fan_Log MT_System_NetworkManagement_Force10EnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10EnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_Force10EnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10ESeries_Fault_Card_Log MT_System_NetworkManagement_Force10ESeries_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10Rsc_Performance_Memory_Log MT_System_NetworkManagement_Force10Rsc_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Force10Rsc_Performance_Processor_Log MT_System_NetworkManagement_Force10Rsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fore_Performance_Processor_Log MT_System_NetworkManagement_Fore_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ForeATM_Fault_Card_Log MT_System_NetworkManagement_ForeATM_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ForeATM_Fault_Port_Log MT_System_NetworkManagement_ForeATM_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_ForeATMEnv_Fault_PowerSupply_Log MT_System_NetworkManagement_ForeATMEnv_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_ForeATMEnv_Fault_TemperatureSensor_Log MT_System_NetworkManagement_ForeATMEnv_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fortigate_Performance_Memory_Log MT_System_NetworkManagement_Fortigate_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fortigate_Performance_Processor_Log MT_System_NetworkManagement_Fortigate_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fortimail_Performance_Memory_Log MT_System_NetworkManagement_Fortimail_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Fortimail_Performance_Processor_Log MT_System_NetworkManagement_Fortimail_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_1MinUtil_Performance_Processor_Log MT_System_NetworkManagement_Foundry_1MinUtil_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Fault_Card_Log MT_System_NetworkManagement_Foundry_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Performance_Memory_Log MT_System_NetworkManagement_Foundry_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Performance_Processor_Log MT_System_NetworkManagement_Foundry_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_Fan_Log MT_System_NetworkManagement_FoundryEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_FoundryEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_FoundryEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_FoundryRouter_Performance_Processor_Log MT_System_NetworkManagement_FoundryRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_FujitsuSRS_Fault_PowerSupply_Log MT_System_NetworkManagement_FujitsuSRS_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_FujitsuSRS_Fault_TemperatureSensor_Log MT_System_NetworkManagement_FujitsuSRS_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_GDC_Fault_Card_Log MT_System_NetworkManagement_GDC_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_GNACable_Log MT_System_NetworkManagement_GNACable_Log { get; set; }

        public virtual MT_System_NetworkManagement_HeartbeatProvider_Log MT_System_NetworkManagement_HeartbeatProvider_Log { get; set; }

        public virtual MT_System_NetworkManagement_Host_Log MT_System_NetworkManagement_Host_Log { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Fault_Disk_Log MT_System_NetworkManagement_HostResources_Fault_Disk_Log { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_FileSystem_Log MT_System_NetworkManagement_HostResources_Performance_FileSystem_Log { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_Memory_Log MT_System_NetworkManagement_HostResources_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_Processor_Log MT_System_NetworkManagement_HostResources_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HPOnboardAdmin_Fault_Fan_Log MT_System_NetworkManagement_HPOnboardAdmin_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HPOnboardAdmin_Fault_PowerSupply_Log MT_System_NetworkManagement_HPOnboardAdmin_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_Fan_Log MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HSRPEndpoint_Log MT_System_NetworkManagement_HSRPEndpoint_Log { get; set; }

        public virtual MT_System_NetworkManagement_HSRPGroup_Log MT_System_NetworkManagement_HSRPGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_Huawei_Fault_Card_Log MT_System_NetworkManagement_Huawei_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Memory_Log MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Processor_Log MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_Fan_Log MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiCX380_Fault_Card_Log MT_System_NetworkManagement_HuaweiCX380_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_Card_Log MT_System_NetworkManagement_HuaweiEntity_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_Fan_Log MT_System_NetworkManagement_HuaweiEntity_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_PowerSupply_Log MT_System_NetworkManagement_HuaweiEntity_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_TemperatureSensor_Log MT_System_NetworkManagement_HuaweiEntity_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEnvComm_Fault_Fan_Log MT_System_NetworkManagement_HuaweiEnvComm_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Fault_Card_Log MT_System_NetworkManagement_HuaweiMA56XX_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port_Log MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Performance_Memory_Log MT_System_NetworkManagement_HuaweiMA56XX_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Performance_Processor_Log MT_System_NetworkManagement_HuaweiMA56XX_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouter_Performance_Memory_Log MT_System_NetworkManagement_HuaweiRouter_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouter_Performance_Processor_Log MT_System_NetworkManagement_HuaweiRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitch_Performance_Memory_Log MT_System_NetworkManagement_HuaweiSwitch_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitch_Performance_Processor_Log MT_System_NetworkManagement_HuaweiSwitch_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_Fan_Log MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Hub_Log MT_System_NetworkManagement_Hub_Log { get; set; }

        public virtual MT_System_NetworkManagement_ICMP_IP_Log MT_System_NetworkManagement_ICMP_IP_Log { get; set; }

        public virtual MT_System_NetworkManagement_IcmpOnlyGroup_Log MT_System_NetworkManagement_IcmpOnlyGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_ICMPv6_IPv6_Log MT_System_NetworkManagement_ICMPv6_IPv6_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Base_NetworkAdapter_Log MT_System_NetworkManagement_ifMIB_Base_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Cisco_NetworkAdapter_Log MT_System_NetworkManagement_ifMIB_Cisco_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_CiscoRouter_Performance_Interface_Log MT_System_NetworkManagement_ifMIB_CiscoRouter_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_CiscoRouterEthernet_Performance_Interface_Log MT_System_NetworkManagement_ifMIB_CiscoRouterEthernet_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_dot3Ethernet_Performance_Port_Log MT_System_NetworkManagement_ifMIB_dot3Ethernet_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_etherStat_Performance_Port_Log MT_System_NetworkManagement_ifMIB_etherStat_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_MIB2SNMP_Performance_Interface_Log MT_System_NetworkManagement_ifMIB_MIB2SNMP_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_NetworkAdapter_Log MT_System_NetworkManagement_ifMIB_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Performance_NetworkAdapter_Log MT_System_NetworkManagement_ifMIB_Performance_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_Interface_Log MT_System_NetworkManagement_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_IOSXR_Performance_Memory_Log MT_System_NetworkManagement_IOSXR_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_IP_Log MT_System_NetworkManagement_IP_Log { get; set; }

        public virtual MT_System_NetworkManagement_IPNetwork_Log MT_System_NetworkManagement_IPNetwork_Log { get; set; }

        public virtual MT_System_NetworkManagement_IPv6_Log MT_System_NetworkManagement_IPv6_Log { get; set; }

        public virtual MT_System_NetworkManagement_IPv6Network_Log MT_System_NetworkManagement_IPv6Network_Log { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_Fault_Card_Log MT_System_NetworkManagement_Juniper_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface_Log MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_Redundancy_Fault_Card_Log MT_System_NetworkManagement_Juniper_Redundancy_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_Fan_Log MT_System_NetworkManagement_JuniperEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_JuniperEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_JuniperEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_JuniperRouter_Performance_Memory_Log MT_System_NetworkManagement_JuniperRouter_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_JuniperRouter_Performance_Processor_Log MT_System_NetworkManagement_JuniperRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_KENTROX_AAC2_Fault_Card_Log MT_System_NetworkManagement_KENTROX_AAC2_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port_Log MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_LAPD_Fault_Interface_Log MT_System_NetworkManagement_LAPD_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_LAPD_L1active_Fault_Interface_Log MT_System_NetworkManagement_LAPD_L1active_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Larscom_DS1_Fault_Interface_Log MT_System_NetworkManagement_Larscom_DS1_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Larscom_DS3_Fault_Interface_Log MT_System_NetworkManagement_Larscom_DS3_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_LeosBlade_Fault_Card_Log MT_System_NetworkManagement_LeosBlade_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_LineCardTellabs_Fault_Card_Log MT_System_NetworkManagement_LineCardTellabs_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_LoadBalancer_Log MT_System_NetworkManagement_LoadBalancer_Log { get; set; }

        public virtual MT_System_NetworkManagement_LucentLannet_Fault_Port_Log MT_System_NetworkManagement_LucentLannet_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_LucentP550_Fault_Port_Log MT_System_NetworkManagement_LucentP550_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_LucentRouter_Performance_Processor_Log MT_System_NetworkManagement_LucentRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Fault_Card_Log MT_System_NetworkManagement_MaxTNT_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Fault_PowerSupply_Log MT_System_NetworkManagement_MaxTNT_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Performance_Memory_Log MT_System_NetworkManagement_MaxTNT_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_McdataEnvMon_Fault_Fan_Log MT_System_NetworkManagement_McdataEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_McdataEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_McdataEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_MediaGateway_Log MT_System_NetworkManagement_MediaGateway_Log { get; set; }

        public virtual MT_System_NetworkManagement_Memory_Log MT_System_NetworkManagement_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_MgmtAgent_Log MT_System_NetworkManagement_MgmtAgent_Log { get; set; }

        public virtual MT_System_NetworkManagement_MgmtService_Log MT_System_NetworkManagement_MgmtService_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Base_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_Base_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Cisco_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_Cisco_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoEthernet_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_CiscoEthernet_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoRouter_Performance_Interface_Log MT_System_NetworkManagement_MIB2_CiscoRouter_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoRouterEthernet_Performance_Interface_Log MT_System_NetworkManagement_MIB2_CiscoRouterEthernet_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_dot3_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_dot3_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_dot3Ethernet_Performance_Port_Log MT_System_NetworkManagement_MIB2_dot3Ethernet_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_etherStat_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_etherStat_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_etherStat_Performance_Port_Log MT_System_NetworkManagement_MIB2_etherStat_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Fault_SNMPAgent_Log MT_System_NetworkManagement_MIB2_Fault_SNMPAgent_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouter_Performance_Interface_Log MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouter_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface_Log MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_dot3Ethernet_Performance_Port_Log MT_System_NetworkManagement_MIB2_ifMIB_dot3Ethernet_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_etherStat_Performance_Port_Log MT_System_NetworkManagement_MIB2_ifMIB_etherStat_Performance_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_MIB2SNMP_Performance_Interface_Log MT_System_NetworkManagement_MIB2_ifMIB_MIB2SNMP_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_Performance_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_ifMIB_Performance_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_MIB2SNMP_Performance_Interface_Log MT_System_NetworkManagement_MIB2_MIB2SNMP_Performance_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Performance_NetworkAdapter_Log MT_System_NetworkManagement_MIB2_Performance_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2Common_Fault_NetworkAdapter_Log MT_System_NetworkManagement_MIB2Common_Fault_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MIB2SNMP_NetworkAdapter_Log MT_System_NetworkManagement_MIB2SNMP_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_MonitoredAdapters_Group_Log MT_System_NetworkManagement_MonitoredAdapters_Group_Log { get; set; }

        public virtual MT_System_NetworkManagement_Mrv_Fault_Card_Log MT_System_NetworkManagement_Mrv_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_MrvEnvMon_Fault_Fan_Log MT_System_NetworkManagement_MrvEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_MrvEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_MrvEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_MSFC_Log MT_System_NetworkManagement_MSFC_Log { get; set; }

        public virtual MT_System_NetworkManagement_Nec_CX_Fault_Card_Log MT_System_NetworkManagement_Nec_CX_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_NecEnvMon_Fault_Fan_Log MT_System_NetworkManagement_NecEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_NecEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_NecEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Fault_Disk_Log MT_System_NetworkManagement_Netapp_Fault_Disk_Log { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Performance_FileSystem_Log MT_System_NetworkManagement_Netapp_Performance_FileSystem_Log { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Performance_Processor_Log MT_System_NetworkManagement_Netapp_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_Fault_Interface_Log MT_System_NetworkManagement_NetScreen_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface_Log MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface_Log MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_Fan_Log MT_System_NetworkManagement_NetscreenEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_NetscreenEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_NetscreenEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetScreenLoopBack_Fault_Interface_Log MT_System_NetworkManagement_NetScreenLoopBack_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenRsc_Performance_Processor_Log MT_System_NetworkManagement_NetscreenRsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenRscISG1000_Performance_Memory_Log MT_System_NetworkManagement_NetscreenRscISG1000_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetScreenTunnel_Fault_Interface_Log MT_System_NetworkManagement_NetScreenTunnel_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetworkAdapter_Log MT_System_NetworkManagement_NetworkAdapter_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetworkConnection_Log MT_System_NetworkManagement_NetworkConnection_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetworkDiscoveryServer_Log MT_System_NetworkManagement_NetworkDiscoveryServer_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetworkMonitoring_Group_Log MT_System_NetworkManagement_NetworkMonitoring_Group_Log { get; set; }

        public virtual MT_System_NetworkManagement_NetworkService_Log MT_System_NetworkManagement_NetworkService_Log { get; set; }

        public virtual MT_System_NetworkManagement_Node_Log MT_System_NetworkManagement_Node_Log { get; set; }

        public virtual MT_System_NetworkManagement_Nokia_Fault_Card_Log MT_System_NetworkManagement_Nokia_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_Fan_Log MT_System_NetworkManagement_NokiaEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_NokiaEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_NokiaEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_NokiaRsc_Performance_Processor_Log MT_System_NetworkManagement_NokiaRsc_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Nortel_CVX_Fault_Card_Log MT_System_NetworkManagement_Nortel_CVX_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Nortel_SSG5000_Fault_Card_Log MT_System_NetworkManagement_Nortel_SSG5000_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_Fan_Log MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_Fan_Log MT_System_NetworkManagement_NortelEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_NortelEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_NortelEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Old_Juniper_Fault_Card_Log MT_System_NetworkManagement_Old_Juniper_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_OldCiscoChassis_Fault_Card_Log MT_System_NetworkManagement_OldCiscoChassis_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_1_Fault_PowerSupply_Log MT_System_NetworkManagement_ONS15501_1_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_2_Fault_PowerSupply_Log MT_System_NetworkManagement_ONS15501_2_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_Fault_TemperatureSensor_Log MT_System_NetworkManagement_ONS15501_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_Fan_Log MT_System_NetworkManagement_Overture_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_PowerSupply_Log MT_System_NetworkManagement_Overture_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Overture_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_VoltageSensor_Log MT_System_NetworkManagement_Overture_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Performance_Memory_Log MT_System_NetworkManagement_Overture_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Performance_Processor_Log MT_System_NetworkManagement_Overture_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_PendingNetworkDevice_Log MT_System_NetworkManagement_PendingNetworkDevice_Log { get; set; }

        public virtual MT_System_NetworkManagement_Port_Log MT_System_NetworkManagement_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_PowerSupply_Log MT_System_NetworkManagement_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Prim_IPSI_Fault_Card_Log MT_System_NetworkManagement_Prim_IPSI_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Probe_Log MT_System_NetworkManagement_Probe_Log { get; set; }

        public virtual MT_System_NetworkManagement_ProbeSCE2000_Performance_Processor_Log MT_System_NetworkManagement_ProbeSCE2000_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Processor_Log MT_System_NetworkManagement_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_ProtocolEndpointRedundancyGroup_Log MT_System_NetworkManagement_ProtocolEndpointRedundancyGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_Rack_Log MT_System_NetworkManagement_Rack_Log { get; set; }

        public virtual MT_System_NetworkManagement_Radware_Performance_Memory_Log MT_System_NetworkManagement_Radware_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Radware_Performance_Processor_Log MT_System_NetworkManagement_Radware_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBack_Performance_Memory_Log MT_System_NetworkManagement_RedBack_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBack_Performance_Processor_Log MT_System_NetworkManagement_RedBack_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_Fan_Log MT_System_NetworkManagement_RedBackEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_RedBackEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_RedBackEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_VoltageSensor_Log MT_System_NetworkManagement_RedBackEnvMon_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_Fan_Log MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_PowerSupply_Log MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_RedundancyGroup_Log MT_System_NetworkManagement_RedundancyGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_RelayDevice_Log MT_System_NetworkManagement_RelayDevice_Log { get; set; }

        public virtual MT_System_NetworkManagement_RelayNetworkAdapterGroup_Log MT_System_NetworkManagement_RelayNetworkAdapterGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_RiverbedRouter_Performance_Processor_Log MT_System_NetworkManagement_RiverbedRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_RiverbedSteelhead_Performance_Processor_Log MT_System_NetworkManagement_RiverbedSteelhead_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Riverstone_Fault_Card_Log MT_System_NetworkManagement_Riverstone_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneEnvMon_Fault_Fan_Log MT_System_NetworkManagement_RiverstoneEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_RiverstoneEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneSwitch_Performance_Processor_Log MT_System_NetworkManagement_RiverstoneSwitch_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Router_Log MT_System_NetworkManagement_Router_Log { get; set; }

        public virtual MT_System_NetworkManagement_RSFC_Log MT_System_NetworkManagement_RSFC_Log { get; set; }

        public virtual MT_System_NetworkManagement_RSM_Log MT_System_NetworkManagement_RSM_Log { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Fault_PowerSupply_Log MT_System_NetworkManagement_Rugged_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Rugged_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Performance_Memory_Log MT_System_NetworkManagement_Rugged_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Performance_Processor_Log MT_System_NetworkManagement_Rugged_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Sec_IPSI_Fault_Card_Log MT_System_NetworkManagement_Sec_IPSI_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_SNMPAgent_Log MT_System_NetworkManagement_SNMPAgent_Log { get; set; }

        public virtual MT_System_NetworkManagement_SNMPCommunity_Log MT_System_NetworkManagement_SNMPCommunity_Log { get; set; }

        public virtual MT_System_NetworkManagement_SNMPOnlyGroup_Log MT_System_NetworkManagement_SNMPOnlyGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_SonicWall_Performance_Processor_Log MT_System_NetworkManagement_SonicWall_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Fault_Card_Log MT_System_NetworkManagement_Starent_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Fault_Fan_Log MT_System_NetworkManagement_Starent_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Performance_Processor_Log MT_System_NetworkManagement_Starent_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Startek_Fault_Card_Log MT_System_NetworkManagement_Startek_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Switch_Log MT_System_NetworkManagement_Switch_Log { get; set; }

        public virtual MT_System_NetworkManagement_SwitchCardTellabs_Fault_Card_Log MT_System_NetworkManagement_SwitchCardTellabs_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_SYMBOL_Fault_Interface_Log MT_System_NetworkManagement_SYMBOL_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics3000_Fault_Port_Log MT_System_NetworkManagement_SynOptics3000_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics3000TokenRing_Fault_Port_Log MT_System_NetworkManagement_SynOptics3000TokenRing_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics5000_Fault_Port_Log MT_System_NetworkManagement_SynOptics5000_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port_Log MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_SynOpticsLS_Fault_Port_Log MT_System_NetworkManagement_SynOpticsLS_Fault_Port_Log { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_Fan_Log MT_System_NetworkManagement_TasmanEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_TasmanEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_TasmanEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_1_Fault_Fan_Log MT_System_NetworkManagement_Tellabs_1_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_2_Fault_Fan_Log MT_System_NetworkManagement_Tellabs_2_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_3_Fault_Fan_Log MT_System_NetworkManagement_Tellabs_3_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_A_Fault_PowerSupply_Log MT_System_NetworkManagement_Tellabs_A_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_B_Fault_PowerSupply_Log MT_System_NetworkManagement_Tellabs_B_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_Card_Log MT_System_NetworkManagement_Tellabs_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Tellabs_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_VoltageSensor_Log MT_System_NetworkManagement_Tellabs_Fault_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Performance_Memory_Log MT_System_NetworkManagement_Tellabs_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Performance_Processor_Log MT_System_NetworkManagement_Tellabs_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_TemperatureSensor_Log MT_System_NetworkManagement_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_TerminalServer_Log MT_System_NetworkManagement_TerminalServer_Log { get; set; }

        public virtual MT_System_NetworkManagement_Topspin_Fault_Card_Log MT_System_NetworkManagement_Topspin_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_Fan_Log MT_System_NetworkManagement_TopspinEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_TopspinEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_TopspinEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_TopspinInterfaceETH_Fault_Interface_Log MT_System_NetworkManagement_TopspinInterfaceETH_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface_Log MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Transmission_DS1_Fault_Interface_Log MT_System_NetworkManagement_Transmission_DS1_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Transmission_DS3_Fault_Interface_Log MT_System_NetworkManagement_Transmission_DS3_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_TrunkCable_Log MT_System_NetworkManagement_TrunkCable_Log { get; set; }

        public virtual MT_System_NetworkManagement_Tut_ExpressoGS_Fault_Card_Log MT_System_NetworkManagement_Tut_ExpressoGS_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_TutEnvMon_Fault_Fan_Log MT_System_NetworkManagement_TutEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_TutEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_TutEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_UCD_Real_Performance_Memory_Log MT_System_NetworkManagement_UCD_Real_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_UCD_SNMP_Performance_Memory_Log MT_System_NetworkManagement_UCD_SNMP_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_UCD_SNMP_Performance_Processor_Log MT_System_NetworkManagement_UCD_SNMP_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_UCD_Swap_Performance_Memory_Log MT_System_NetworkManagement_UCD_Swap_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_FIOA_Fault_Card_Log MT_System_NetworkManagement_Unisphere_FIOA_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_Old_Fault_Card_Log MT_System_NetworkManagement_Unisphere_Old_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_SRP_Redundancy_Fault_Card_Log MT_System_NetworkManagement_Unisphere_SRP_Redundancy_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_Fan_Log MT_System_NetworkManagement_UnisphereEnvMon_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_UnisphereEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_TemperatureSensor_Log MT_System_NetworkManagement_UnisphereEnvMon_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereRouter_Performance_Memory_Log MT_System_NetworkManagement_UnisphereRouter_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereRouter_Performance_Processor_Log MT_System_NetworkManagement_UnisphereRouter_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_UserNetworkAdapterGroup_Log MT_System_NetworkManagement_UserNetworkAdapterGroup_Log { get; set; }

        public virtual MT_System_NetworkManagement_VLAN_Log MT_System_NetworkManagement_VLAN_Log { get; set; }

        public virtual MT_System_NetworkManagement_VoltageSensor_Log MT_System_NetworkManagement_VoltageSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Voltaire_Performance_Memory_Log MT_System_NetworkManagement_Voltaire_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_VRAgent_Log MT_System_NetworkManagement_VRAgent_Log { get; set; }

        public virtual MT_System_NetworkManagement_VRInterface_Log MT_System_NetworkManagement_VRInterface_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Fault_Fan_Log MT_System_NetworkManagement_Wellfleet_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Fault_TemperatureSensor_Log MT_System_NetworkManagement_Wellfleet_Fault_TemperatureSensor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Performance_Memory_Log MT_System_NetworkManagement_Wellfleet_Performance_Memory_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Performance_Processor_Log MT_System_NetworkManagement_Wellfleet_Performance_Processor_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet1_Fault_PowerSupply_Log MT_System_NetworkManagement_Wellfleet1_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet2_Fault_PowerSupply_Log MT_System_NetworkManagement_Wellfleet2_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet3_Fault_PowerSupply_Log MT_System_NetworkManagement_Wellfleet3_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet4_Fault_PowerSupply_Log MT_System_NetworkManagement_Wellfleet4_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_WellfleetRouter_Fault_Interface_Log MT_System_NetworkManagement_WellfleetRouter_Fault_Interface_Log { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami100_Fault_Fan_Log MT_System_NetworkManagement_WesternMultiplexTsunami100_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami100Fan2_Fault_Fan_Log MT_System_NetworkManagement_WesternMultiplexTsunami100Fan2_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480_Fault_Fan_Log MT_System_NetworkManagement_WesternMultiplexTsunami480_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480Fan2_Fault_Fan_Log MT_System_NetworkManagement_WesternMultiplexTsunami480Fan2_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480Fan3_Fault_Fan_Log MT_System_NetworkManagement_WesternMultiplexTsunami480Fan3_Fault_Fan_Log { get; set; }

        public virtual MT_System_NetworkManagement_Widebank_Fault_Card_Log MT_System_NetworkManagement_Widebank_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_WidebankDS3_Fault_Card_Log MT_System_NetworkManagement_WidebankDS3_Fault_Card_Log { get; set; }

        public virtual MT_System_NetworkManagement_WidebankEnvMon_Fault_PowerSupply_Log MT_System_NetworkManagement_WidebankEnvMon_Fault_PowerSupply_Log { get; set; }

        public virtual MT_System_NetworkManagement_XylanOmni_Fault_Card_Log MT_System_NetworkManagement_XylanOmni_Fault_Card_Log { get; set; }

        public virtual MT_System_OperatingSystem_Mobile_Log MT_System_OperatingSystem_Mobile_Log { get; set; }

        public virtual MT_System_SoftwareItem_Log MT_System_SoftwareItem_Log { get; set; }

        public virtual MT_System_SoftwareUpdate_Log MT_System_SoftwareUpdate_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Collector_Group_Log MT_Veeam_Virt_Extensions_VMware_Collector_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Collector_Log MT_Veeam_Virt_Extensions_VMware_Collector_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_CollectorAndHealthService_Group_Log MT_Veeam_Virt_Extensions_VMware_CollectorAndHealthService_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_CollectorServers_Group_Log MT_Veeam_Virt_Extensions_VMware_CollectorServers_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMCollector_Group_Log MT_Veeam_Virt_Extensions_VMware_EMCollector_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMCollector_Log MT_Veeam_Virt_Extensions_VMware_EMCollector_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMMonitoringGroup_Log MT_Veeam_Virt_Extensions_VMware_EMMonitoringGroup_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMServer_Group_Log MT_Veeam_Virt_Extensions_VMware_EMServer_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMServer_Log MT_Veeam_Virt_Extensions_VMware_EMServer_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMTarget_Log MT_Veeam_Virt_Extensions_VMware_EMTarget_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Topology_Group_Log MT_Veeam_Virt_Extensions_VMware_Topology_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Topology_Log MT_Veeam_Virt_Extensions_VMware_Topology_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenter_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC2_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenter_VC2_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC4_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenter_VC4_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC5_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenter_VC5_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_Log MT_Veeam_Virt_Extensions_VMware_vCenter_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Log MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Log MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Group_Log MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Log MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VIAPILink_Log MT_Veeam_Virt_Extensions_VMware_VIAPILink_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMCCR_Group_Log MT_Veeam_Virt_Extensions_VMware_VMCCR_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMCCR_Log MT_Veeam_Virt_Extensions_VMware_VMCCR_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Group_Log MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Log MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Group_Log MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_SIOCSDRS_Log MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_SIOCSDRS_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Log MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Group_Log MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Log MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Group_Log MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Log MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Group_Log MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Log MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT_Log MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_Group_Log MT_Veeam_Virt_Extensions_VMware_VMGUEST_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template_Log MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_Log MT_Veeam_Virt_Extensions_VMware_VMGUEST_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestContainer_Log MT_Veeam_Virt_Extensions_VMware_VMGuestContainer_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestContainerLSChild_Log MT_Veeam_Virt_Extensions_VMware_VMGuestContainerLSChild_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestRunsAgent_Group_Log MT_Veeam_Virt_Extensions_VMware_VMGuestRunsAgent_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_DATASTORECONTAINER_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_DATASTORECONTAINER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_DISKCONTAINER_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_DISKCONTAINER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_Group_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_MaintenanceModeTarget_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_MaintenanceModeTarget_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_NETCONTAINER_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_NETCONTAINER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_Syslog_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_Syslog_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_FAN_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_FAN_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_MEMORY_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_MEMORY_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_POWER_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_POWER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_PROCESSORS_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_PROCESSORS_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_SENSOR_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_SENSOR_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_STORAGE_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_STORAGE_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_TEMPERATURE_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_TEMPERATURE_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_Log MT_Veeam_Virt_Extensions_VMware_VMHOST_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTDATASTORE_Container_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTDATASTORE_Container_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTNET_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTNET_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Group_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Log MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Group_Log MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Log MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMPOOL_Group_Log MT_Veeam_Virt_Extensions_VMware_VMPOOL_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMPOOL_Log MT_Veeam_Virt_Extensions_VMware_VMPOOL_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMVAPP_Group_Log MT_Veeam_Virt_Extensions_VMware_VMVAPP_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMVAPP_Log MT_Veeam_Virt_Extensions_VMware_VMVAPP_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Group_Log MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Group_Log { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Log MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Log { get; set; }

        public virtual MT_WatsonBucket_Log MT_WatsonBucket_Log { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelatedEntityChangeLog> RelatedEntityChangeLogs { get; set; }
    }
}
