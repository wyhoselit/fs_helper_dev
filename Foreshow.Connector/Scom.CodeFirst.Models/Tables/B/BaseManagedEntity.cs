namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BaseManagedEntity")]
    public partial class BaseManagedEntity
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BaseManagedEntity()
        {
            Alerts = new HashSet<Alert>();
            AlertSubscriptionStates = new HashSet<AlertSubscriptionState>();
            AvailabilityHistories = new HashSet<AvailabilityHistory>();
            Connectors = new HashSet<Connector>();
            CredentialHealthServices = new HashSet<CredentialHealthService>();
            EntityChangeLogs = new HashSet<EntityChangeLog>();
            EntityChangeLogs1 = new HashSet<EntityChangeLog>();
            EntityPublicKeys = new HashSet<EntityPublicKey>();
            InstanceOverrides = new HashSet<InstanceOverride>();
            MaintenanceModeHistories = new HashSet<MaintenanceModeHistory>();
            PendingSdkDataSources = new HashSet<PendingSdkDataSource>();
            PerformanceSignatures = new HashSet<PerformanceSignature>();
            PerformanceSources = new HashSet<PerformanceSource>();
            RecursiveMemberships = new HashSet<RecursiveMembership>();
            RecursiveMemberships1 = new HashSet<RecursiveMembership>();
            Relationships = new HashSet<Relationship>();
            Relationships1 = new HashSet<Relationship>();
            SecureStorageSecureReferences = new HashSet<SecureStorageSecureReference>();
            States = new HashSet<State>();
            TypedManagedEntities = new HashSet<TypedManagedEntity>();
            UserRoleGroupTypes = new HashSet<UserRoleGroupType>();
            WindowsWorkflowTaskJobStatus = new HashSet<WindowsWorkflowTaskJobStatu>();
        }

        public Guid BaseManagedEntityId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BaseManagedEntityInternalId { get; set; }

        public Guid BaseManagedTypeId { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Path { get; set; }

        public string Name { get; set; }

        [Required]
        public string DisplayName { get; set; }

        public Guid? TopLevelHostEntityId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime LastModified { get; set; }

        public DateTime OverrideTimestamp { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime TimeAdded { get; set; }

        public Guid? LastModifiedBy { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Alert> Alerts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AlertSubscriptionState> AlertSubscriptionStates { get; set; }

        public virtual Availability Availability { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AvailabilityHistory> AvailabilityHistories { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Connector> Connectors { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CredentialHealthService> CredentialHealthServices { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EntityChangeLog> EntityChangeLogs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EntityChangeLog> EntityChangeLogs1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EntityPublicKey> EntityPublicKeys { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<InstanceOverride> InstanceOverrides { get; set; }

        public virtual MaintenanceMode MaintenanceMode { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MaintenanceModeHistory> MaintenanceModeHistories { get; set; }

        public virtual MT_Application MT_Application { get; set; }

        public virtual MT_Computer MT_Computer { get; set; }

        public virtual MT_Connector MT_Connector { get; set; }

        public virtual MT_Dell_Base_HardwareGroup MT_Dell_Base_HardwareGroup { get; set; }

        public virtual MT_Dell_CMC_NetworkDevice MT_Dell_CMC_NetworkDevice { get; set; }

        public virtual MT_Dell_CMC_Node MT_Dell_CMC_Node { get; set; }

        public virtual MT_Dell_Discovery_Sink MT_Dell_Discovery_Sink { get; set; }

        public virtual MT_Dell_DRAC5_NetworkDevice MT_Dell_DRAC5_NetworkDevice { get; set; }

        public virtual MT_Dell_DRAC5_Node MT_Dell_DRAC5_Node { get; set; }

        public virtual MT_Dell_DRACMC_NetworkDevice MT_Dell_DRACMC_NetworkDevice { get; set; }

        public virtual MT_Dell_DRACMC_Node MT_Dell_DRACMC_Node { get; set; }

        public virtual MT_Dell_FeatureManagement_DMSInstallBase MT_Dell_FeatureManagement_DMSInstallBase { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerIB MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerIB { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerOOB MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature_ServerOOB { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature MT_Dell_FeatureManagement_MonitoringFeature_Installed_ComplexFeature { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CBC MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CBC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CMC MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_CMC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_DRAC MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature_DRAC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature MT_Dell_FeatureManagement_MonitoringFeature_Installed_SimpleFeature { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_Installed MT_Dell_FeatureManagement_MonitoringFeature_Installed { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerIB MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerIB { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerOOB MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature_ServerOOB { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_ComplexFeature { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CBC MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CBC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CMC MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_CMC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_DRAC MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature_DRAC { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled_SimpleFeature { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled MT_Dell_FeatureManagement_MonitoringFeature_NotInstalled { get; set; }

        public virtual MT_Dell_FeatureManagement_MonitoringFeature MT_Dell_FeatureManagement_MonitoringFeature { get; set; }

        public virtual MT_Dell_FeatureManagement_SelectedHostMgmtServer MT_Dell_FeatureManagement_SelectedHostMgmtServer { get; set; }

        public virtual MT_Dell_iDRAC6Modular_NetworkDevice MT_Dell_iDRAC6Modular_NetworkDevice { get; set; }

        public virtual MT_Dell_iDRAC6Modular_Node MT_Dell_iDRAC6Modular_Node { get; set; }

        public virtual MT_Dell_iDRAC6Monolithic_NetworkDevice MT_Dell_iDRAC6Monolithic_NetworkDevice { get; set; }

        public virtual MT_Dell_iDRAC6Monolithic_Node MT_Dell_iDRAC6Monolithic_Node { get; set; }

        public virtual MT_Dell_iDRAC7Modular_NetworkDevice MT_Dell_iDRAC7Modular_NetworkDevice { get; set; }

        public virtual MT_Dell_iDRAC7Modular_Node MT_Dell_iDRAC7Modular_Node { get; set; }

        public virtual MT_Dell_iDRAC7Monolithic_NetworkDevice MT_Dell_iDRAC7Monolithic_NetworkDevice { get; set; }

        public virtual MT_Dell_iDRAC7Monolithic_Node MT_Dell_iDRAC7Monolithic_Node { get; set; }

        public virtual MT_Dell_LicenseConfigurationDiscovery_Sink MT_Dell_LicenseConfigurationDiscovery_Sink { get; set; }

        public virtual MT_Dell_Management_HelperUtility MT_Dell_Management_HelperUtility { get; set; }

        public virtual MT_Dell_ModularChassis_ChassisRemoteAccessGroup MT_Dell_ModularChassis_ChassisRemoteAccessGroup { get; set; }

        public virtual MT_Dell_ModularChassis_CMC MT_Dell_ModularChassis_CMC { get; set; }

        public virtual MT_Dell_ModularChassis_CMCFreeSlotObj MT_Dell_ModularChassis_CMCFreeSlotObj { get; set; }

        public virtual MT_Dell_ModularChassis_CMCGroup MT_Dell_ModularChassis_CMCGroup { get; set; }

        public virtual MT_Dell_ModularChassis_CMCSlot MT_Dell_ModularChassis_CMCSlot { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMC MT_Dell_ModularChassis_DRACMC { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCFreeSlotObj MT_Dell_ModularChassis_DRACMCFreeSlotObj { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCGroup MT_Dell_ModularChassis_DRACMCGroup { get; set; }

        public virtual MT_Dell_ModularChassis_DRACMCSlot MT_Dell_ModularChassis_DRACMCSlot { get; set; }

        public virtual MT_Dell_ModularChassis_Sink MT_Dell_ModularChassis_Sink { get; set; }

        public virtual MT_Dell_RemoteAccess_DiscoverySink MT_Dell_RemoteAccess_DiscoverySink { get; set; }

        public virtual MT_Dell_RemoteAccess_DRAC5 MT_Dell_RemoteAccess_DRAC5 { get; set; }

        public virtual MT_Dell_RemoteAccess_DRAC5Group MT_Dell_RemoteAccess_DRAC5Group { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC6Modular MT_Dell_RemoteAccess_iDRAC6Modular { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC6Monolithic MT_Dell_RemoteAccess_iDRAC6Monolithic { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7 MT_Dell_RemoteAccess_iDRAC7 { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7Modular MT_Dell_RemoteAccess_iDRAC7Modular { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRAC7Monolithic MT_Dell_RemoteAccess_iDRAC7Monolithic { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRACModularGroup MT_Dell_RemoteAccess_iDRACModularGroup { get; set; }

        public virtual MT_Dell_RemoteAccess_iDRACMonolithicGroup MT_Dell_RemoteAccess_iDRACMonolithicGroup { get; set; }

        public virtual MT_Dell_RemoteAccess_RAC MT_Dell_RemoteAccess_RAC { get; set; }

        public virtual MT_Dell_RemoteAccess_RACGroup MT_Dell_RemoteAccess_RACGroup { get; set; }

        public virtual MT_Dell_Server_BatterySensor MT_Dell_Server_BatterySensor { get; set; }

        public virtual MT_Dell_Server_BatterySensorGroup MT_Dell_Server_BatterySensorGroup { get; set; }

        public virtual MT_Dell_Server_BIOS MT_Dell_Server_BIOS { get; set; }

        public virtual MT_Dell_Server_CurrentSensor MT_Dell_Server_CurrentSensor { get; set; }

        public virtual MT_Dell_Server_CurrentSensorGroup MT_Dell_Server_CurrentSensorGroup { get; set; }

        public virtual MT_Dell_Server_FanSensor MT_Dell_Server_FanSensor { get; set; }

        public virtual MT_Dell_Server_FanSensorGroup MT_Dell_Server_FanSensorGroup { get; set; }

        public virtual MT_Dell_Server_iDrac_NetworkInterfaceUnit MT_Dell_Server_iDrac_NetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_Server_iDRAC MT_Dell_Server_iDRAC { get; set; }

        public virtual MT_Dell_Server_IntrusionSensor MT_Dell_Server_IntrusionSensor { get; set; }

        public virtual MT_Dell_Server_IntrusionSensorGroup MT_Dell_Server_IntrusionSensorGroup { get; set; }

        public virtual MT_Dell_Server_Memory MT_Dell_Server_Memory { get; set; }

        public virtual MT_Dell_Server_MemoryUnit MT_Dell_Server_MemoryUnit { get; set; }

        public virtual MT_Dell_Server_ModularBlade_WithOS MT_Dell_Server_ModularBlade_WithOS { get; set; }

        public virtual MT_Dell_Server_ModularBlade MT_Dell_Server_ModularBlade { get; set; }

        public virtual MT_Dell_Server_ModularSystemGroup MT_Dell_Server_ModularSystemGroup { get; set; }

        public virtual MT_Dell_Server_MonolithicServer_WithOS MT_Dell_Server_MonolithicServer_WithOS { get; set; }

        public virtual MT_Dell_Server_MonolithicServer MT_Dell_Server_MonolithicServer { get; set; }

        public virtual MT_Dell_Server_MonolithicServerGroup MT_Dell_Server_MonolithicServerGroup { get; set; }

        public virtual MT_Dell_Server_NetworkInterfaceUnit MT_Dell_Server_NetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_Server_NICGroup MT_Dell_Server_NICGroup { get; set; }

        public virtual MT_Dell_Server_PowerSupplies MT_Dell_Server_PowerSupplies { get; set; }

        public virtual MT_Dell_Server_Processors MT_Dell_Server_Processors { get; set; }

        public virtual MT_Dell_Server_ProcUnit MT_Dell_Server_ProcUnit { get; set; }

        public virtual MT_Dell_Server_PSUnit MT_Dell_Server_PSUnit { get; set; }

        public virtual MT_Dell_Server_Sensors MT_Dell_Server_Sensors { get; set; }

        public virtual MT_Dell_Server_ServerGroup MT_Dell_Server_ServerGroup { get; set; }

        public virtual MT_Dell_Server_SMASHDevice MT_Dell_Server_SMASHDevice { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Battery MT_Dell_Server_Storage_Controller_Battery { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_BatteryGroup MT_Dell_Server_Storage_Controller_BatteryGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Connector MT_Dell_Server_Storage_Controller_Connector { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_DirectAttachedPhysicalDisk MT_Dell_Server_Storage_Controller_DirectAttachedPhysicalDisk { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_EMM MT_Dell_Server_Storage_Controller_Enclosure_EMM { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_ExternalPhysicalDiskGroup MT_Dell_Server_Storage_Controller_Enclosure_ExternalPhysicalDiskGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_FanSensor MT_Dell_Server_Storage_Controller_Enclosure_FanSensor { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_FanSensorGroup MT_Dell_Server_Storage_Controller_Enclosure_FanSensorGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_InternalPhysicalDiskGroup MT_Dell_Server_Storage_Controller_Enclosure_InternalPhysicalDiskGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_PowerSupply MT_Dell_Server_Storage_Controller_Enclosure_PowerSupply { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_PowerSupplyGroup MT_Dell_Server_Storage_Controller_Enclosure_PowerSupplyGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_Sensor MT_Dell_Server_Storage_Controller_Enclosure_Sensor { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_TempSensor MT_Dell_Server_Storage_Controller_Enclosure_TempSensor { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure_TempSensorGroup MT_Dell_Server_Storage_Controller_Enclosure_TempSensorGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Enclosure MT_Dell_Server_Storage_Controller_Enclosure { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_ExternalPhysicalDisk MT_Dell_Server_Storage_Controller_ExternalPhysicalDisk { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_InternalPhysicalDisk MT_Dell_Server_Storage_Controller_InternalPhysicalDisk { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_Sensor MT_Dell_Server_Storage_Controller_Sensor { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_VirtualDisk MT_Dell_Server_Storage_Controller_VirtualDisk { get; set; }

        public virtual MT_Dell_Server_Storage_Controller_VirtualDiskGroup MT_Dell_Server_Storage_Controller_VirtualDiskGroup { get; set; }

        public virtual MT_Dell_Server_Storage_Controller MT_Dell_Server_Storage_Controller { get; set; }

        public virtual MT_Dell_Server_Storage MT_Dell_Server_Storage { get; set; }

        public virtual MT_Dell_Server_TemperatureSensor MT_Dell_Server_TemperatureSensor { get; set; }

        public virtual MT_Dell_Server_TemperatureSensorGroup MT_Dell_Server_TemperatureSensorGroup { get; set; }

        public virtual MT_Dell_Server_UnManagedServer MT_Dell_Server_UnManagedServer { get; set; }

        public virtual MT_Dell_Server_UnManagedServerGroup MT_Dell_Server_UnManagedServerGroup { get; set; }

        public virtual MT_Dell_Server_VoltageSensor MT_Dell_Server_VoltageSensor { get; set; }

        public virtual MT_Dell_Server_VoltageSensorGroup MT_Dell_Server_VoltageSensorGroup { get; set; }

        public virtual MT_Dell_Server MT_Dell_Server { get; set; }

        public virtual MT_Dell_WindowsServer_BasicNetworkInterfaceUnit MT_Dell_WindowsServer_BasicNetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_WindowsServer_BIOS MT_Dell_WindowsServer_BIOS { get; set; }

        public virtual MT_Dell_WindowsServer_ConnectorPhysicalDisk MT_Dell_WindowsServer_ConnectorPhysicalDisk { get; set; }

        public virtual MT_Dell_WindowsServer_ConnectorPhysicalDiskGroup MT_Dell_WindowsServer_ConnectorPhysicalDiskGroup { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerConnector MT_Dell_WindowsServer_ControllerConnector { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerEnclosure MT_Dell_WindowsServer_ControllerEnclosure { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerSensors MT_Dell_WindowsServer_ControllerSensors { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerVirtualDisk MT_Dell_WindowsServer_ControllerVirtualDisk { get; set; }

        public virtual MT_Dell_WindowsServer_ControllerVirtualDiskGroup MT_Dell_WindowsServer_ControllerVirtualDiskGroup { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_MemoryUnit MT_Dell_WindowsServer_Detailed_MemoryUnit { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_ProcUnit MT_Dell_WindowsServer_Detailed_ProcUnit { get; set; }

        public virtual MT_Dell_WindowsServer_Detailed_PSUnit MT_Dell_WindowsServer_Detailed_PSUnit { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosureEMM MT_Dell_WindowsServer_EnclosureEMM { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePhysicalDisk MT_Dell_WindowsServer_EnclosurePhysicalDisk { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePhysicalDiskGroup MT_Dell_WindowsServer_EnclosurePhysicalDiskGroup { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePowerSupply MT_Dell_WindowsServer_EnclosurePowerSupply { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosurePowerSupplyGroup MT_Dell_WindowsServer_EnclosurePowerSupplyGroup { get; set; }

        public virtual MT_Dell_WindowsServer_EnclosureSensors MT_Dell_WindowsServer_EnclosureSensors { get; set; }

        public virtual MT_Dell_WindowsServer_EnrichedNetworkInterfaceUnit MT_Dell_WindowsServer_EnrichedNetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_WindowsServer_LifeCycleController MT_Dell_WindowsServer_LifeCycleController { get; set; }

        public virtual MT_Dell_WindowsServer_Memory MT_Dell_WindowsServer_Memory { get; set; }

        public virtual MT_Dell_WindowsServer_ModularBlade MT_Dell_WindowsServer_ModularBlade { get; set; }

        public virtual MT_Dell_WindowsServer_ModularSystemGroup MT_Dell_WindowsServer_ModularSystemGroup { get; set; }

        public virtual MT_Dell_WindowsServer_MonolithicServer MT_Dell_WindowsServer_MonolithicServer { get; set; }

        public virtual MT_Dell_WindowsServer_MonolithicServerGroup MT_Dell_WindowsServer_MonolithicServerGroup { get; set; }

        public virtual MT_Dell_WindowsServer_NICGroup_ExtOMSA MT_Dell_WindowsServer_NICGroup_ExtOMSA { get; set; }

        public virtual MT_Dell_WindowsServer_NICGroup MT_Dell_WindowsServer_NICGroup { get; set; }

        public virtual MT_Dell_WindowsServer_NICPhyGroup MT_Dell_WindowsServer_NICPhyGroup { get; set; }

        public virtual MT_Dell_WindowsServer_NICTeamGroup MT_Dell_WindowsServer_NICTeamGroup { get; set; }

        public virtual MT_Dell_WindowsServer_OMServices MT_Dell_WindowsServer_OMServices { get; set; }

        public virtual MT_Dell_WindowsServer_PowerSupply MT_Dell_WindowsServer_PowerSupply { get; set; }

        public virtual MT_Dell_WindowsServer_Processors MT_Dell_WindowsServer_Processors { get; set; }

        public virtual MT_Dell_WindowsServer_Sensors MT_Dell_WindowsServer_Sensors { get; set; }

        public virtual MT_Dell_WindowsServer_Server MT_Dell_WindowsServer_Server { get; set; }

        public virtual MT_Dell_WindowsServer_ServerGroup MT_Dell_WindowsServer_ServerGroup { get; set; }

        public virtual MT_Dell_WindowsServer_ServerHardwareHealthWatcher MT_Dell_WindowsServer_ServerHardwareHealthWatcher { get; set; }

        public virtual MT_Dell_WindowsServer_Sink MT_Dell_WindowsServer_Sink { get; set; }

        public virtual MT_Dell_WindowsServer_Storage MT_Dell_WindowsServer_Storage { get; set; }

        public virtual MT_Dell_WindowsServer_StorageController MT_Dell_WindowsServer_StorageController { get; set; }

        public virtual MT_Dell_WindowsServer_TeamedBasicNetworkInterfaceUnit MT_Dell_WindowsServer_TeamedBasicNetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_WindowsServer_TeamedEnrichedNetworkInterfaceUnit MT_Dell_WindowsServer_TeamedEnrichedNetworkInterfaceUnit { get; set; }

        public virtual MT_Dell_WindowsServer_UnManagedServer MT_Dell_WindowsServer_UnManagedServer { get; set; }

        public virtual MT_Dell_WindowsServer_UnManagedServerGroup MT_Dell_WindowsServer_UnManagedServerGroup { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_AVAILABILITY MT_eXcSoftware_nonWindows_nonWindowsObject_AVAILABILITY { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CONFIGURATION MT_eXcSoftware_nonWindows_nonWindowsObject_CONFIGURATION { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CPU MT_eXcSoftware_nonWindows_nonWindowsObject_CPU { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_CUSTOM_DATA MT_eXcSoftware_nonWindows_nonWindowsObject_CUSTOM_DATA { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_DISK MT_eXcSoftware_nonWindows_nonWindowsObject_DISK { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_FAN MT_eXcSoftware_nonWindows_nonWindowsObject_FAN { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_MEMORY MT_eXcSoftware_nonWindows_nonWindowsObject_MEMORY { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_NETWORK MT_eXcSoftware_nonWindows_nonWindowsObject_NETWORK { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_POWER MT_eXcSoftware_nonWindows_nonWindowsObject_POWER { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_PROCESS MT_eXcSoftware_nonWindows_nonWindowsObject_PROCESS { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_SECURITY MT_eXcSoftware_nonWindows_nonWindowsObject_SECURITY { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject_STATUS_METRICS MT_eXcSoftware_nonWindows_nonWindowsObject_STATUS_METRICS { get; set; }

        public virtual MT_eXcSoftware_nonWindows_nonWindowsObject MT_eXcSoftware_nonWindows_nonWindowsObject { get; set; }

        public virtual MT_eXcSoftware_nonWindows_WindowsProxyComputer MT_eXcSoftware_nonWindows_WindowsProxyComputer { get; set; }

        public virtual MT_GroomingConfiguration MT_GroomingConfiguration { get; set; }

        public virtual MT_HealthService MT_HealthService { get; set; }

        public virtual MT_MapperType MT_MapperType { get; set; }

        public virtual MT_Microsoft_AD_Group MT_Microsoft_AD_Group { get; set; }

        public virtual MT_Microsoft_AD_Printer MT_Microsoft_AD_Printer { get; set; }

        public virtual MT_Microsoft_AD_User MT_Microsoft_AD_User { get; set; }

        public virtual MT_Microsoft_AD_UserBase MT_Microsoft_AD_UserBase { get; set; }

        public virtual MT_Microsoft_Linux_Computer MT_Microsoft_Linux_Computer { get; set; }

        public virtual MT_Microsoft_Linux_ComputerGroup MT_Microsoft_Linux_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_Computer MT_Microsoft_Linux_RedHat_Computer { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_ComputerGroup MT_Microsoft_Linux_RedHat_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Linux_RedHat_InstanceGroup MT_Microsoft_Linux_RedHat_InstanceGroup { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_Computer MT_Microsoft_Linux_RHEL_6_Computer { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_ComputerGroup MT_Microsoft_Linux_RHEL_6_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_DiskPartition MT_Microsoft_Linux_RHEL_6_DiskPartition { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_LogicalDisk MT_Microsoft_Linux_RHEL_6_LogicalDisk { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_NetworkAdapter MT_Microsoft_Linux_RHEL_6_NetworkAdapter { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_OperatingSystem MT_Microsoft_Linux_RHEL_6_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_PhysicalDisk MT_Microsoft_Linux_RHEL_6_PhysicalDisk { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_Processor MT_Microsoft_Linux_RHEL_6_Processor { get; set; }

        public virtual MT_Microsoft_Linux_RHEL_6_SupportedAgent MT_Microsoft_Linux_RHEL_6_SupportedAgent { get; set; }

        public virtual MT_Microsoft_Linux_Universal_Computer MT_Microsoft_Linux_Universal_Computer { get; set; }

        public virtual MT_Microsoft_Linux_Universal_ComputerGroup MT_Microsoft_Linux_Universal_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Linux_Universal_DiskPartition MT_Microsoft_Linux_Universal_DiskPartition { get; set; }

        public virtual MT_Microsoft_Linux_Universal_InstanceGroup MT_Microsoft_Linux_Universal_InstanceGroup { get; set; }

        public virtual MT_Microsoft_Linux_Universal_LogicalDisk MT_Microsoft_Linux_Universal_LogicalDisk { get; set; }

        public virtual MT_Microsoft_Linux_Universal_NetworkAdapter MT_Microsoft_Linux_Universal_NetworkAdapter { get; set; }

        public virtual MT_Microsoft_Linux_Universal_OperatingSystem MT_Microsoft_Linux_Universal_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Linux_Universal_PhysicalDisk MT_Microsoft_Linux_Universal_PhysicalDisk { get; set; }

        public virtual MT_Microsoft_Linux_Universal_Processor MT_Microsoft_Linux_Universal_Processor { get; set; }

        public virtual MT_Microsoft_Linux_UniversalD_1_Computer MT_Microsoft_Linux_UniversalD_1_Computer { get; set; }

        public virtual MT_Microsoft_Linux_UniversalD_1_SupportedAgent MT_Microsoft_Linux_UniversalD_1_SupportedAgent { get; set; }

        public virtual MT_Microsoft_Linux_UniversalR_1_Computer MT_Microsoft_Linux_UniversalR_1_Computer { get; set; }

        public virtual MT_Microsoft_Linux_UniversalR_1_SupportedAgent MT_Microsoft_Linux_UniversalR_1_SupportedAgent { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Agent MT_Microsoft_SQLServer_2008_Agent { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_AgentJob MT_Microsoft_SQLServer_2008_AgentJob { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_AnalysisServices MT_Microsoft_SQLServer_2008_AnalysisServices { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ComputerGroup MT_Microsoft_SQLServer_2008_ComputerGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Database MT_Microsoft_SQLServer_2008_Database { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBEngine MT_Microsoft_SQLServer_2008_DBEngine { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBFile MT_Microsoft_SQLServer_2008_DBFile { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBFileGroup MT_Microsoft_SQLServer_2008_DBFileGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_DBLogFile MT_Microsoft_SQLServer_2008_DBLogFile { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Distributor MT_Microsoft_SQLServer_2008_Distributor { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_InstanceGroup MT_Microsoft_SQLServer_2008_InstanceGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_IntegrationServices MT_Microsoft_SQLServer_2008_IntegrationServices { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Publication MT_Microsoft_SQLServer_2008_Publication { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Publisher MT_Microsoft_SQLServer_2008_Publisher { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ReplicationComputerGroup MT_Microsoft_SQLServer_2008_ReplicationComputerGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_ReportingServices MT_Microsoft_SQLServer_2008_ReportingServices { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Seed MT_Microsoft_SQLServer_2008_Seed { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Subscriber MT_Microsoft_SQLServer_2008_Subscriber { get; set; }

        public virtual MT_Microsoft_SQLServer_2008_Subscription MT_Microsoft_SQLServer_2008_Subscription { get; set; }

        public virtual MT_Microsoft_SQLServer_2008R2_InstanceGroup MT_Microsoft_SQLServer_2008R2_InstanceGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_ComponentsGroup MT_Microsoft_SQLServer_ComponentsGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_ComputerGroup MT_Microsoft_SQLServer_ComputerGroup { get; set; }

        public virtual MT_Microsoft_SQLServer_Database MT_Microsoft_SQLServer_Database { get; set; }

        public virtual MT_Microsoft_SQLServer_DBEngine MT_Microsoft_SQLServer_DBEngine { get; set; }

        public virtual MT_Microsoft_SQLServer_InstanceGroup MT_Microsoft_SQLServer_InstanceGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ACS_Collector MT_Microsoft_SystemCenter_ACS_Collector { get; set; }

        public virtual MT_Microsoft_SystemCenter_ACS_Forwarder MT_Microsoft_SystemCenter_ACS_Forwarder { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePool MT_Microsoft_SystemCenter_ADAssignmentResourcePool { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatcher MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatchersGroup MT_Microsoft_SystemCenter_ADAssignmentResourcePoolWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_Agent_ManagementServer MT_Microsoft_SystemCenter_Agent_ManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_Agent MT_Microsoft_SystemCenter_Agent { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentConfiguration MT_Microsoft_SystemCenter_AgentConfiguration { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentlessExceptionMonitoring_Group MT_Microsoft_SystemCenter_AgentlessExceptionMonitoring_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentlessManagedComputerGroup MT_Microsoft_SystemCenter_AgentlessManagedComputerGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManagedComputerGroup MT_Microsoft_SystemCenter_AgentManagedComputerGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManagedGroup MT_Microsoft_SystemCenter_AgentManagedGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentManager MT_Microsoft_SystemCenter_AgentManager { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentVersions MT_Microsoft_SystemCenter_AgentVersions { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentWatcher MT_Microsoft_SystemCenter_AgentWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_AgentWatchersGroup MT_Microsoft_SystemCenter_AgentWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_AlertNotificationSubscriptionServer MT_Microsoft_SystemCenter_AlertNotificationSubscriptionServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllComputersGroup MT_Microsoft_SystemCenter_AllComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllManagementServersPool MT_Microsoft_SystemCenter_AllManagementServersPool { get; set; }

        public virtual MT_Microsoft_SystemCenter_AllOperationsManagerObjectsGroup MT_Microsoft_SystemCenter_AllOperationsManagerObjectsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ActivatedApmAgent MT_Microsoft_SystemCenter_Apm_ActivatedApmAgent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertAppFailureAspectRule_Group MT_Microsoft_SystemCenter_Apm_AlertAppFailureAspectRule_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertConnectivityAspectRule_Group MT_Microsoft_SystemCenter_Apm_AlertConnectivityAspectRule_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertPerformanceAspectRule_Group MT_Microsoft_SystemCenter_Apm_AlertPerformanceAspectRule_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AlertSecurityAspectRule_Group MT_Microsoft_SystemCenter_Apm_AlertSecurityAspectRule_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ApmAgent MT_Microsoft_SystemCenter_Apm_ApmAgent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_AvgRequestTimeMonitor_Group MT_Microsoft_SystemCenter_Apm_AvgRequestTimeMonitor_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmAgent MT_Microsoft_SystemCenter_Apm_CsmAgent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent MT_Microsoft_SystemCenter_Apm_CsmWebApplicationComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance MT_Microsoft_SystemCenter_Apm_CsmWebApplicationInstance { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebPageTransaction MT_Microsoft_SystemCenter_Apm_CsmWebPageTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_CsmWebPageTransactionRole MT_Microsoft_SystemCenter_Apm_CsmWebPageTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_DataTransferService MT_Microsoft_SystemCenter_Apm_DataTransferService { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_ExceptionRateMonitor_Group MT_Microsoft_SystemCenter_Apm_ExceptionRateMonitor_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFServiceApplication { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFWebServiceApplicationComponent MT_Microsoft_SystemCenter_Apm_IIS_2008_WCFWebServiceApplicationComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_MvcTransaction MT_Microsoft_SystemCenter_Apm_MvcTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceComponent MT_Microsoft_SystemCenter_Apm_NTServiceComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceEndpoint MT_Microsoft_SystemCenter_Apm_NTServiceEndpoint { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransaction MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransactionRole MT_Microsoft_SystemCenter_Apm_NTServiceFunctionTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceInstance MT_Microsoft_SystemCenter_Apm_NTServiceInstance { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransaction MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransactionRole MT_Microsoft_SystemCenter_Apm_NTServiceWcfTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_PerformanceRateMonitor_Group MT_Microsoft_SystemCenter_Apm_PerformanceRateMonitor_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransaction MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransactionRole MT_Microsoft_SystemCenter_Apm_WcfApplicationFunctionTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMethodTransactionRole MT_Microsoft_SystemCenter_Apm_WcfApplicationMethodTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransaction MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransactionRole MT_Microsoft_SystemCenter_Apm_WcfApplicationMvcTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransaction MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransactionRole MT_Microsoft_SystemCenter_Apm_WcfApplicationPageTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransaction MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransactionRole MT_Microsoft_SystemCenter_Apm_WcfApplicationWcfTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WcfApplicationWebServiceTransaction MT_Microsoft_SystemCenter_Apm_WcfApplicationWebServiceTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationComponent MT_Microsoft_SystemCenter_Apm_WebApplicationComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationInstance MT_Microsoft_SystemCenter_Apm_WebApplicationInstance { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebApplicationMvcTransactionRole MT_Microsoft_SystemCenter_Apm_WebApplicationMvcTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebFunctionTransaction MT_Microsoft_SystemCenter_Apm_WebFunctionTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebFunctionTransactionRole MT_Microsoft_SystemCenter_Apm_WebFunctionTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebMethodTransactionRole MT_Microsoft_SystemCenter_Apm_WebMethodTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebPageTransaction MT_Microsoft_SystemCenter_Apm_WebPageTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebPageTransactionRole MT_Microsoft_SystemCenter_Apm_WebPageTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceApplicationComponent MT_Microsoft_SystemCenter_Apm_WebServiceApplicationComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceFunctionTransactionRole MT_Microsoft_SystemCenter_Apm_WebServiceFunctionTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceMethodTransactionRole MT_Microsoft_SystemCenter_Apm_WebServiceMethodTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceMvcTransactionRole MT_Microsoft_SystemCenter_Apm_WebServiceMvcTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServicePageTransactionRole MT_Microsoft_SystemCenter_Apm_WebServicePageTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceTransaction MT_Microsoft_SystemCenter_Apm_WebServiceTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebServiceWcfTransactionRole MT_Microsoft_SystemCenter_Apm_WebServiceWcfTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebWcfTransaction MT_Microsoft_SystemCenter_Apm_WebWcfTransaction { get; set; }

        public virtual MT_Microsoft_SystemCenter_Apm_WebWcfTransactionRole MT_Microsoft_SystemCenter_Apm_WebWcfTransactionRole { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationComponentsGroup MT_Microsoft_SystemCenter_ApplicationComponentsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_ApplicationComponentGroup MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_ApplicationComponentGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_IIS_2008_WCFWebServiceComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_NTServiceComponent MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_NTServiceComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebApplicationComponent MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebApplicationComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebServiceComponent MT_Microsoft_SystemCenter_ApplicationMonitoring_Net_WebServiceComponent { get; set; }

        public virtual MT_Microsoft_SystemCenter_AuditCollectionService_Group MT_Microsoft_SystemCenter_AuditCollectionService_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_BusinessService MT_Microsoft_SystemCenter_BusinessService { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_CrashListener MT_Microsoft_SystemCenter_CM_AEM_CrashListener { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_Machine MT_Microsoft_SystemCenter_CM_AEM_Machine { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_SystemBucket MT_Microsoft_SystemCenter_CM_AEM_SystemBucket { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_AEM_User MT_Microsoft_SystemCenter_CM_AEM_User { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_ClientMonitoringGroup MT_Microsoft_SystemCenter_CM_ClientMonitoringGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_CM_SQM_SQMListener MT_Microsoft_SystemCenter_CM_SQM_SQMListener { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServer MT_Microsoft_SystemCenter_CollectionManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerComputersGroup MT_Microsoft_SystemCenter_CollectionManagementServerComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerWatcher MT_Microsoft_SystemCenter_CollectionManagementServerWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_CollectionManagementServerWatchersGroup MT_Microsoft_SystemCenter_CollectionManagementServerWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataBaseComponentsGroup MT_Microsoft_SystemCenter_DataBaseComponentsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataBaseGroup MT_Microsoft_SystemCenter_DataBaseGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_AppMonitoring MT_Microsoft_SystemCenter_DataWarehouse_AppMonitoring { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_DataSet MT_Microsoft_SystemCenter_DataWarehouse_DataSet { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse_StandardDataSet MT_Microsoft_SystemCenter_DataWarehouse_StandardDataSet { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouse MT_Microsoft_SystemCenter_DataWarehouse { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseConnectorServer MT_Microsoft_SystemCenter_DataWarehouseConnectorServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseSynchronizationServer MT_Microsoft_SystemCenter_DataWarehouseSynchronizationServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_DataWarehouseSynchronizationService MT_Microsoft_SystemCenter_DataWarehouseSynchronizationService { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServer MT_Microsoft_SystemCenter_GatewayManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerComputersGroup MT_Microsoft_SystemCenter_GatewayManagementServerComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerWatcher MT_Microsoft_SystemCenter_GatewayManagementServerWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayManagementServerWatchersGroup MT_Microsoft_SystemCenter_GatewayManagementServerWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_GatewayServerGroup MT_Microsoft_SystemCenter_GatewayServerGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServicesGroup MT_Microsoft_SystemCenter_HealthServicesGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServiceWatcher MT_Microsoft_SystemCenter_HealthServiceWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_HealthServiceWatchersGroup MT_Microsoft_SystemCenter_HealthServiceWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_Infrastructure_Group MT_Microsoft_SystemCenter_Infrastructure_Group { get; set; }

        public virtual MT_Microsoft_SystemCenter_License_Enterprise MT_Microsoft_SystemCenter_License_Enterprise { get; set; }

        public virtual MT_Microsoft_SystemCenter_License_Standard MT_Microsoft_SystemCenter_License_Standard { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputer MT_Microsoft_SystemCenter_ManagedComputer { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerClient MT_Microsoft_SystemCenter_ManagedComputerClient { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerClientHealthServiceWatcherGroup MT_Microsoft_SystemCenter_ManagedComputerClientHealthServiceWatcherGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagedComputerServer MT_Microsoft_SystemCenter_ManagedComputerServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementConfigurationService MT_Microsoft_SystemCenter_ManagementConfigurationService { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementConfigurationServiceGroup MT_Microsoft_SystemCenter_ManagementConfigurationServiceGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementDataAccessService MT_Microsoft_SystemCenter_ManagementDataAccessService { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementDataAccessServiceGroup MT_Microsoft_SystemCenter_ManagementDataAccessServiceGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementGroup MT_Microsoft_SystemCenter_ManagementGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServer MT_Microsoft_SystemCenter_ManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServerComputersGroup MT_Microsoft_SystemCenter_ManagementServerComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServersGroup MT_Microsoft_SystemCenter_ManagementServersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServerWatcher MT_Microsoft_SystemCenter_ManagementServerWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementService MT_Microsoft_SystemCenter_ManagementService { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceCapabilities MT_Microsoft_SystemCenter_ManagementServiceCapabilities { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServicePoolWatcher MT_Microsoft_SystemCenter_ManagementServicePoolWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServicePoolWatchersGroup MT_Microsoft_SystemCenter_ManagementServicePoolWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceRuntimePool MT_Microsoft_SystemCenter_ManagementServiceRuntimePool { get; set; }

        public virtual MT_Microsoft_SystemCenter_ManagementServiceRuntimePoolCapabilities MT_Microsoft_SystemCenter_ManagementServiceRuntimePoolCapabilities { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDevice MT_Microsoft_SystemCenter_NetworkDevice { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDeviceGroup MT_Microsoft_SystemCenter_NetworkDeviceGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_NetworkDevicesGroup MT_Microsoft_SystemCenter_NetworkDevicesGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationServer MT_Microsoft_SystemCenter_NotificationServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationsResourcePool MT_Microsoft_SystemCenter_NotificationsResourcePool { get; set; }

        public virtual MT_Microsoft_SystemCenter_NotificationSubscriptionServer MT_Microsoft_SystemCenter_NotificationSubscriptionServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_SMASHDevice MT_Microsoft_SystemCenter_OOB_SMASHDevice { get; set; }

        public virtual MT_Microsoft_SystemCenter_OOB_WSManDevice MT_Microsoft_SystemCenter_OOB_WSManDevice { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDB_AppMonitoring MT_Microsoft_SystemCenter_OpsMgrDB_AppMonitoring { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDBWatcher MT_Microsoft_SystemCenter_OpsMgrDBWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDBWatchersGroup MT_Microsoft_SystemCenter_OpsMgrDBWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDWWatcher MT_Microsoft_SystemCenter_OpsMgrDWWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_OpsMgrDWWatchersGroup MT_Microsoft_SystemCenter_OpsMgrDWWatchersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_OtherComponentsGroup MT_Microsoft_SystemCenter_OtherComponentsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_PhysicalObjectsGroup MT_Microsoft_SystemCenter_PhysicalObjectsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_ReportConsoleWatcher MT_Microsoft_SystemCenter_ReportConsoleWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_RootManagementServer MT_Microsoft_SystemCenter_RootManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_RootManagementServerComputersGroup MT_Microsoft_SystemCenter_RootManagementServerComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_Service_ComputersGroup MT_Microsoft_SystemCenter_Service_ComputersGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_Site MT_Microsoft_SystemCenter_Site { get; set; }

        public virtual MT_Microsoft_SystemCenter_SiteManagementServer MT_Microsoft_SystemCenter_SiteManagementServer { get; set; }

        public virtual MT_Microsoft_SystemCenter_SiteManagementServerWatcher MT_Microsoft_SystemCenter_SiteManagementServerWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_StorageDevicesGroup MT_Microsoft_SystemCenter_StorageDevicesGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_TieredManagementGroup MT_Microsoft_SystemCenter_TieredManagementGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_UnixProcess MT_Microsoft_SystemCenter_UnixProcess { get; set; }

        public virtual MT_Microsoft_SystemCenter_UserActionManager MT_Microsoft_SystemCenter_UserActionManager { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata MT_Microsoft_SystemCenter_Warehouse_Cube_CubeMetadata { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_CubeExtension MT_Microsoft_SystemCenter_Warehouse_CubeExtension { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Dimension_ProcessingInterval MT_Microsoft_SystemCenter_Warehouse_Dimension_ProcessingInterval { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_Dimension MT_Microsoft_SystemCenter_Warehouse_Dimension { get; set; }

        public virtual MT_Microsoft_SystemCenter_Warehouse_SystemCenterCube MT_Microsoft_SystemCenter_Warehouse_SystemCenterCube { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplication_WebURLWatchersComputerGroup MT_Microsoft_SystemCenter_WebApplication_WebURLWatchersComputerGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_NoAlerts_SingleUrlTest MT_Microsoft_SystemCenter_WebApplicationSolutions_NoAlerts_SingleUrlTest { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_SingleUrlTest MT_Microsoft_SystemCenter_WebApplicationSolutions_SingleUrlTest { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGroupByLocation MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGroupByLocation { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGrouperByLocation MT_Microsoft_SystemCenter_WebApplicationSolutions_WebTestGrouperByLocation { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationTest_NoAlerts_WebTest MT_Microsoft_SystemCenter_WebApplicationTest_NoAlerts_WebTest { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebApplicationTest_WebTest MT_Microsoft_SystemCenter_WebApplicationTest_WebTest { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebConsoleWatcher MT_Microsoft_SystemCenter_WebConsoleWatcher { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebsiteComponentsGroup MT_Microsoft_SystemCenter_WebsiteComponentsGroup { get; set; }

        public virtual MT_Microsoft_SystemCenter_WebUserInterfaces_Group MT_Microsoft_SystemCenter_WebUserInterfaces_Group { get; set; }

        public virtual MT_Microsoft_Unix_Computer MT_Microsoft_Unix_Computer { get; set; }

        public virtual MT_Microsoft_Unix_ComputerGroup MT_Microsoft_Unix_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Unix_ComputerNetworkAdapter MT_Microsoft_Unix_ComputerNetworkAdapter { get; set; }

        public virtual MT_Microsoft_Unix_CredentialRef MT_Microsoft_Unix_CredentialRef { get; set; }

        public virtual MT_Microsoft_Unix_HeartbeatProvider MT_Microsoft_Unix_HeartbeatProvider { get; set; }

        public virtual MT_Microsoft_Windows_Client_BusinessCriticalClient_ComputerGroup MT_Microsoft_Windows_Client_BusinessCriticalClient_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Client_Computer MT_Microsoft_Windows_Client_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Client_ComputerGroup MT_Microsoft_Windows_Client_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Client_InstanceGroup MT_Microsoft_Windows_Client_InstanceGroup { get; set; }

        public virtual MT_Microsoft_Windows_Client_OperatingSystem MT_Microsoft_Windows_Client_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_Service_ForVirtualServer MT_Microsoft_Windows_Cluster_Service_ForVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_Service MT_Microsoft_Windows_Cluster_Service { get; set; }

        public virtual MT_Microsoft_Windows_Cluster_VirtualServer MT_Microsoft_Windows_Cluster_VirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_Cluster MT_Microsoft_Windows_Cluster { get; set; }

        public virtual MT_Microsoft_Windows_ComputerNetworkAdapter MT_Microsoft_Windows_ComputerNetworkAdapter { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ComputerGroup MT_Microsoft_Windows_InternetInformationServices_2000_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_FTPServer MT_Microsoft_Windows_InternetInformationServices_2000_FTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_FTPSite MT_Microsoft_Windows_InternetInformationServices_2000_FTPSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_NNTPServer MT_Microsoft_Windows_InternetInformationServices_2000_NNTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_NNTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_2000_NNTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ServerRole MT_Microsoft_Windows_InternetInformationServices_2000_ServerRole { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_ServerRoleGroup MT_Microsoft_Windows_InternetInformationServices_2000_ServerRoleGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_SMTPServer MT_Microsoft_Windows_InternetInformationServices_2000_SMTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_SMTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_2000_SMTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_WebServer MT_Microsoft_Windows_InternetInformationServices_2000_WebServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2000_WebSite MT_Microsoft_Windows_InternetInformationServices_2000_WebSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ApplicationPool MT_Microsoft_Windows_InternetInformationServices_2003_ApplicationPool { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebApplicationEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebServiceEndpoint MT_Microsoft_Windows_InternetInformationServices_2003_AspNetWebServiceEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ComputerGroup MT_Microsoft_Windows_InternetInformationServices_2003_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_FTPServer MT_Microsoft_Windows_InternetInformationServices_2003_FTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_FTPSite MT_Microsoft_Windows_InternetInformationServices_2003_FTPSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_NNTPServer MT_Microsoft_Windows_InternetInformationServices_2003_NNTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_NNTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_2003_NNTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ServerRole MT_Microsoft_Windows_InternetInformationServices_2003_ServerRole { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_ServerRoleGroup MT_Microsoft_Windows_InternetInformationServices_2003_ServerRoleGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_SMTPServer MT_Microsoft_Windows_InternetInformationServices_2003_SMTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_SMTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_2003_SMTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_WebServer MT_Microsoft_Windows_InternetInformationServices_2003_WebServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2003_WebSite MT_Microsoft_Windows_InternetInformationServices_2003_WebSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ApplicationPool MT_Microsoft_Windows_InternetInformationServices_2008_ApplicationPool { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebApplicationEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint MT_Microsoft_Windows_InternetInformationServices_2008_AspNetWebServiceEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ComputerGroup MT_Microsoft_Windows_InternetInformationServices_2008_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_FTPServer MT_Microsoft_Windows_InternetInformationServices_2008_FTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_FTPSite MT_Microsoft_Windows_InternetInformationServices_2008_FTPSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPServer MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPSite MT_Microsoft_Windows_InternetInformationServices_2008_LegacyFTPSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPServer MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_2008_LegacySMTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ServerRole MT_Microsoft_Windows_InternetInformationServices_2008_ServerRole { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_ServerRoleGroup MT_Microsoft_Windows_InternetInformationServices_2008_ServerRoleGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_WebServer MT_Microsoft_Windows_InternetInformationServices_2008_WebServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_2008_WebSite MT_Microsoft_Windows_InternetInformationServices_2008_WebSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ApplicationPool MT_Microsoft_Windows_InternetInformationServices_6_2_ApplicationPool { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebApplicationEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint MT_Microsoft_Windows_InternetInformationServices_6_2_AspNetWebServiceEndpoint { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ComputerGroup MT_Microsoft_Windows_InternetInformationServices_6_2_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_FTPServer MT_Microsoft_Windows_InternetInformationServices_6_2_FTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_FTPSite MT_Microsoft_Windows_InternetInformationServices_6_2_FTPSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPServer MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPVirtualServer MT_Microsoft_Windows_InternetInformationServices_6_2_LegacySMTPVirtualServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRole MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRole { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRoleGroup MT_Microsoft_Windows_InternetInformationServices_6_2_ServerRoleGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_WebServer MT_Microsoft_Windows_InternetInformationServices_6_2_WebServer { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_6_2_WebSite MT_Microsoft_Windows_InternetInformationServices_6_2_WebSite { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_ComputerGroup MT_Microsoft_Windows_InternetInformationServices_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_InstanceGroup MT_Microsoft_Windows_InternetInformationServices_InstanceGroup { get; set; }

        public virtual MT_Microsoft_Windows_InternetInformationServices_ServerRoleGroup MT_Microsoft_Windows_InternetInformationServices_ServerRoleGroup { get; set; }

        public virtual MT_Microsoft_Windows_OperatingSystem MT_Microsoft_Windows_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_Computer MT_Microsoft_Windows_Server_2003_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_ComputerGroup MT_Microsoft_Windows_Server_2003_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_DiskPartition MT_Microsoft_Windows_Server_2003_DiskPartition { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_LogicalDisk MT_Microsoft_Windows_Server_2003_LogicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_NetworkAdapter MT_Microsoft_Windows_Server_2003_NetworkAdapter { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_OperatingSystem MT_Microsoft_Windows_Server_2003_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_PhysicalDisk MT_Microsoft_Windows_Server_2003_PhysicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_2003_Processor MT_Microsoft_Windows_Server_2003_Processor { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Computer MT_Microsoft_Windows_Server_2008_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_ComputerGroup MT_Microsoft_Windows_Server_2008_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_Computer MT_Microsoft_Windows_Server_2008_Core_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_ComputerGroup MT_Microsoft_Windows_Server_2008_Core_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Core_OperatingSystem MT_Microsoft_Windows_Server_2008_Core_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_DiskPartition MT_Microsoft_Windows_Server_2008_DiskPartition { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_Computer MT_Microsoft_Windows_Server_2008_Full_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_ComputerGroup MT_Microsoft_Windows_Server_2008_Full_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Full_OperatingSystem MT_Microsoft_Windows_Server_2008_Full_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_LogicalDisk MT_Microsoft_Windows_Server_2008_LogicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_NetworkAdapter MT_Microsoft_Windows_Server_2008_NetworkAdapter { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_OperatingSystem MT_Microsoft_Windows_Server_2008_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_PhysicalDisk MT_Microsoft_Windows_Server_2008_PhysicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_Processor MT_Microsoft_Windows_Server_2008_Processor { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Computer MT_Microsoft_Windows_Server_2008_R2_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_ComputerGroup MT_Microsoft_Windows_Server_2008_R2_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_Computer MT_Microsoft_Windows_Server_2008_R2_Core_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_ComputerGroup MT_Microsoft_Windows_Server_2008_R2_Core_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Core_OperatingSystem MT_Microsoft_Windows_Server_2008_R2_Core_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_Computer MT_Microsoft_Windows_Server_2008_R2_Full_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_ComputerGroup MT_Microsoft_Windows_Server_2008_R2_Full_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_Full_OperatingSystem MT_Microsoft_Windows_Server_2008_R2_Full_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_2008_R2_OperatingSystem MT_Microsoft_Windows_Server_2008_R2_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Computer MT_Microsoft_Windows_Server_6_2_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_ComputerGroup MT_Microsoft_Windows_Server_6_2_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_Computer MT_Microsoft_Windows_Server_6_2_Core_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_ComputerGroup MT_Microsoft_Windows_Server_6_2_Core_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Core_OperatingSystem MT_Microsoft_Windows_Server_6_2_Core_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_DiskPartition MT_Microsoft_Windows_Server_6_2_DiskPartition { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_Computer MT_Microsoft_Windows_Server_6_2_Full_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_ComputerGroup MT_Microsoft_Windows_Server_6_2_Full_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Full_OperatingSystem MT_Microsoft_Windows_Server_6_2_Full_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_LogicalDisk MT_Microsoft_Windows_Server_6_2_LogicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_NetworkAdapter MT_Microsoft_Windows_Server_6_2_NetworkAdapter { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_OperatingSystem MT_Microsoft_Windows_Server_6_2_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_PhysicalDisk MT_Microsoft_Windows_Server_6_2_PhysicalDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_6_2_Processor MT_Microsoft_Windows_Server_6_2_Processor { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk MT_Microsoft_Windows_Server_ClusterDisksMonitoring_ClusterDisk { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_Cluster MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_Cluster { get; set; }

        public virtual MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_ClusterSharedVolume MT_Microsoft_Windows_Server_ClusterSharedVolumeMonitoring_ClusterSharedVolume { get; set; }

        public virtual MT_Microsoft_Windows_Server_Computer MT_Microsoft_Windows_Server_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_ComputerGroup MT_Microsoft_Windows_Server_ComputerGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_DC_Computer MT_Microsoft_Windows_Server_DC_Computer { get; set; }

        public virtual MT_Microsoft_Windows_Server_InstanceGroup MT_Microsoft_Windows_Server_InstanceGroup { get; set; }

        public virtual MT_Microsoft_Windows_Server_InstanceGroupOnly MT_Microsoft_Windows_Server_InstanceGroupOnly { get; set; }

        public virtual MT_Microsoft_Windows_Server_OperatingSystem MT_Microsoft_Windows_Server_OperatingSystem { get; set; }

        public virtual MT_Microsoft_Windows_SoftwareUpdate MT_Microsoft_Windows_SoftwareUpdate { get; set; }

        public virtual MT_MonitorOverride MT_MonitorOverride { get; set; }

        public virtual MT_nonWindows_nonWindowsObject_MySQL MT_nonWindows_nonWindowsObject_MySQL { get; set; }

        public virtual MT_QMX_MySQL_Group MT_QMX_MySQL_Group { get; set; }

        public virtual MT_System_Announcement_Config MT_System_Announcement_Config { get; set; }

        public virtual MT_System_Announcement_Item MT_System_Announcement_Item { get; set; }

        public virtual MT_System_Build MT_System_Build { get; set; }

        public virtual MT_System_Domain_User MT_System_Domain_User { get; set; }

        public virtual MT_System_Environment MT_System_Environment { get; set; }

        public virtual MT_System_ExtensionType MT_System_ExtensionType { get; set; }

        public virtual MT_System_GenericNetworkAdapter MT_System_GenericNetworkAdapter { get; set; }

        public virtual MT_System_GeoLocation MT_System_GeoLocation { get; set; }

        public virtual MT_System_NetworkManagement_3COM_CB9000_Fault_Card MT_System_NetworkManagement_3COM_CB9000_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_3Com_Node MT_System_NetworkManagement_3Com_Node { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Fault_Fan MT_System_NetworkManagement_A3Com_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Fault_PowerSupply MT_System_NetworkManagement_A3Com_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Performance_Memory MT_System_NetworkManagement_A3Com_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_A3Com_Performance_Processor MT_System_NetworkManagement_A3Com_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_Card MT_System_NetworkManagement_Accelar_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_Fan MT_System_NetworkManagement_Accelar_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Fault_PowerSupply MT_System_NetworkManagement_Accelar_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Chassis MT_System_NetworkManagement_Accelar_Performance_Chassis { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Memory MT_System_NetworkManagement_Accelar_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Accelar_Performance_Processor MT_System_NetworkManagement_Accelar_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_Fan MT_System_NetworkManagement_AcmeEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_PowerSupply MT_System_NetworkManagement_AcmeEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_AcmeEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_AcmeEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_AcmeEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Fault_Card MT_System_NetworkManagement_Acmepacket_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Performance_Memory MT_System_NetworkManagement_Acmepacket_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Acmepacket_Performance_Processor MT_System_NetworkManagement_Acmepacket_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Fault_Port MT_System_NetworkManagement_Adtran_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Performance_Memory MT_System_NetworkManagement_Adtran_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Adtran_Performance_Processor MT_System_NetworkManagement_Adtran_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AdvaEnvMon_Fault_PowerSupply MT_System_NetworkManagement_AdvaEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_AdvancedNetworkAdapterGroup MT_System_NetworkManagement_AdvancedNetworkAdapterGroup { get; set; }

        public virtual MT_System_NetworkManagement_AflEnvMon_Fault_Fan MT_System_NetworkManagement_AflEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AflEnvMon_Fault_PowerSupply MT_System_NetworkManagement_AflEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_AI_Fault_Card MT_System_NetworkManagement_AI_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_AIHub_Fault_Port MT_System_NetworkManagement_AIHub_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_Fan MT_System_NetworkManagement_Alaxala_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_PowerSupply MT_System_NetworkManagement_Alaxala_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Fault_TemperatureSensor MT_System_NetworkManagement_Alaxala_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Performance_Memory MT_System_NetworkManagement_Alaxala_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Alaxala_Performance_Processor MT_System_NetworkManagement_Alaxala_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Card_Redundancy_Fault_Card MT_System_NetworkManagement_AlcatelOmni_Card_Redundancy_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_Card MT_System_NetworkManagement_AlcatelOmni_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_Fan MT_System_NetworkManagement_AlcatelOmni_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_PowerSupply MT_System_NetworkManagement_AlcatelOmni_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Fault_TemperatureSensor MT_System_NetworkManagement_AlcatelOmni_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Performance_Memory MT_System_NetworkManagement_AlcatelOmni_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmni_Performance_Processor MT_System_NetworkManagement_AlcatelOmni_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmniModule_Performance_Processor MT_System_NetworkManagement_AlcatelOmniModule_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelOmniswitch_Fault_Fan MT_System_NetworkManagement_AlcatelOmniswitch_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelTimex_Fault_Card MT_System_NetworkManagement_AlcatelTimex_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_AlcatelTimex_Fault_Port MT_System_NetworkManagement_AlcatelTimex_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesyn_Performance_Processor MT_System_NetworkManagement_AlliedTelesyn_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_Fan MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_AlliedTelesynEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_AllNetworkConnection_Group MT_System_NetworkManagement_AllNetworkConnection_Group { get; set; }

        public virtual MT_System_NetworkManagement_AllNetworkMonitoring_Group MT_System_NetworkManagement_AllNetworkMonitoring_Group { get; set; }

        public virtual MT_System_NetworkManagement_AlteonEnv_Fault_Fan MT_System_NetworkManagement_AlteonEnv_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AlteonEnv_Fault_TemperatureSensor MT_System_NetworkManagement_AlteonEnv_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_AlteonRsc_Performance_Processor MT_System_NetworkManagement_AlteonRsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ApplicationService MT_System_NetworkManagement_ApplicationService { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Fault_Card MT_System_NetworkManagement_ArrowPoint_368_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Performance_Memory MT_System_NetworkManagement_ArrowPoint_368_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_368_Performance_Processor MT_System_NetworkManagement_ArrowPoint_368_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Fault_Card MT_System_NetworkManagement_ArrowPoint_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Performance_Memory MT_System_NetworkManagement_ArrowPoint_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_ArrowPoint_Performance_Processor MT_System_NetworkManagement_ArrowPoint_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Aruba_Performance_Memory MT_System_NetworkManagement_Aruba_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Aruba_Performance_Processor MT_System_NetworkManagement_Aruba_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Fault_Card MT_System_NetworkManagement_ArubaController_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Performance_Memory MT_System_NetworkManagement_ArubaController_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_ArubaController_Performance_Processor MT_System_NetworkManagement_ArubaController_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ArubaSysExt_Fault_Fan MT_System_NetworkManagement_ArubaSysExt_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_ArubaSysExt_Fault_PowerSupply MT_System_NetworkManagement_ArubaSysExt_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_ASeriesRouter_Performance_Memory MT_System_NetworkManagement_ASeriesRouter_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_ASeriesRouter_Performance_Processor MT_System_NetworkManagement_ASeriesRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AvayaEnvMon_Fault_Fan MT_System_NetworkManagement_AvayaEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_AvayaEnvMon_Fault_PowerSupply MT_System_NetworkManagement_AvayaEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_AvayaHost_Performance_Processor MT_System_NetworkManagement_AvayaHost_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_AvayaVPNetEnvMon_Performance_Memory MT_System_NetworkManagement_AvayaVPNetEnvMon_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_Fan MT_System_NetworkManagement_Blade8124_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_Port MT_System_NetworkManagement_Blade8124_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_PowerSupply MT_System_NetworkManagement_Blade8124_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Fault_TemperatureSensor MT_System_NetworkManagement_Blade8124_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Performance_Memory MT_System_NetworkManagement_Blade8124_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Blade8124_Performance_Processor MT_System_NetworkManagement_Blade8124_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_Fan MT_System_NetworkManagement_Blade8264_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_Port MT_System_NetworkManagement_Blade8264_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_PowerSupply MT_System_NetworkManagement_Blade8264_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Fault_TemperatureSensor MT_System_NetworkManagement_Blade8264_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Performance_Memory MT_System_NetworkManagement_Blade8264_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Blade8264_Performance_Processor MT_System_NetworkManagement_Blade8264_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_Fan MT_System_NetworkManagement_BladecenterEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_PowerSupply MT_System_NetworkManagement_BladecenterEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_BladecenterEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_BladecenterEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_BladecenterEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_Fan MT_System_NetworkManagement_BluecoatEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_PowerSupply MT_System_NetworkManagement_BluecoatEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_BluecoatEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_BluecoatEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Fault_Disk MT_System_NetworkManagement_BluecoatRsc_Fault_Disk { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Performance_Memory MT_System_NetworkManagement_BluecoatRsc_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_BluecoatRsc_Performance_Processor MT_System_NetworkManagement_BluecoatRsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Bridge MT_System_NetworkManagement_Bridge { get; set; }

        public virtual MT_System_NetworkManagement_Broadcom_Fault_Interface MT_System_NetworkManagement_Broadcom_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Brocade_Fault_Port MT_System_NetworkManagement_Brocade_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_Fan MT_System_NetworkManagement_BrocadeEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_PowerSupply MT_System_NetworkManagement_BrocadeEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_BrocadeEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_BrocadeEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileCPU_Performance_Processor MT_System_NetworkManagement_ByteMobileCPU_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileCPUIO_Performance_Processor MT_System_NetworkManagement_ByteMobileCPUIO_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileRAM_Performance_Memory MT_System_NetworkManagement_ByteMobileRAM_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_ByteMobileSWAP_Performance_Memory MT_System_NetworkManagement_ByteMobileSWAP_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_C100_Fault_Card MT_System_NetworkManagement_C100_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_C100_Fault_Fan MT_System_NetworkManagement_C100_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Cable MT_System_NetworkManagement_Cable { get; set; }

        public virtual MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port MT_System_NetworkManagement_Cabletron_MMAC_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_CabletronEnvMon_Fault_Fan MT_System_NetworkManagement_CabletronEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CabletronEnvMon_Fault_PowerSupply MT_System_NetworkManagement_CabletronEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CallServer MT_System_NetworkManagement_CallServer { get; set; }

        public virtual MT_System_NetworkManagement_Card MT_System_NetworkManagement_Card { get; set; }

        public virtual MT_System_NetworkManagement_CardRedundancyGroup MT_System_NetworkManagement_CardRedundancyGroup { get; set; }

        public virtual MT_System_NetworkManagement_Chassis MT_System_NetworkManagement_Chassis { get; set; }

        public virtual MT_System_NetworkManagement_Ciena_Fault_Card MT_System_NetworkManagement_Ciena_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_Fan MT_System_NetworkManagement_Ciena5305_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_PowerSupply MT_System_NetworkManagement_Ciena5305_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Ciena5305_Fault_TemperatureSensor MT_System_NetworkManagement_Ciena5305_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CienaEnvMon_Fault_Fan MT_System_NetworkManagement_CienaEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CienaEnvMon_Fault_PowerSupply MT_System_NetworkManagement_CienaEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_Fan MT_System_NetworkManagement_CienaLEOSChassis_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_PowerSupply MT_System_NetworkManagement_CienaLEOSChassis_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Fault_TemperatureSensor MT_System_NetworkManagement_CienaLEOSChassis_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Performance_Memory MT_System_NetworkManagement_CienaLEOSChassis_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CienaLEOSChassis_Performance_Processor MT_System_NetworkManagement_CienaLEOSChassis_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Fault_HSRPEndpoint MT_System_NetworkManagement_Cisco_Fault_HSRPEndpoint { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Internal_Fault_PowerSupply MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Internal_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply MT_System_NetworkManagement_Cisco_GrandJunctionEnvMon_Redundant_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Node MT_System_NetworkManagement_Cisco_Node { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Performance_Memory MT_System_NetworkManagement_Cisco_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Cisco_Performance_Processor MT_System_NetworkManagement_Cisco_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_Fan MT_System_NetworkManagement_Cisco2955_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_PowerSupply MT_System_NetworkManagement_Cisco2955_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_TemperatureSensor MT_System_NetworkManagement_Cisco2955_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Cisco2955_Fault_VoltageSensor MT_System_NetworkManagement_Cisco2955_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoASR_Fault_Fan MT_System_NetworkManagement_CiscoASR_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoBPX_Fault_Port MT_System_NetworkManagement_CiscoBPX_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnchancedMemPool_Performance_Memory MT_System_NetworkManagement_CiscoEnchancedMemPool_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_Card MT_System_NetworkManagement_CiscoEntityFRU_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_Fan MT_System_NetworkManagement_CiscoEntityFRU_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_PowerSupply MT_System_NetworkManagement_CiscoEntityFRU_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoEntityFRU_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntityFRU_Fault_VoltageSensor MT_System_NetworkManagement_CiscoEntityFRU_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_Fan MT_System_NetworkManagement_CiscoEntitySensor_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_PowerSupply MT_System_NetworkManagement_CiscoEntitySensor_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoEntitySensor_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEntitySensor_Fault_VoltageSensor MT_System_NetworkManagement_CiscoEntitySensor_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_Fan MT_System_NetworkManagement_CiscoEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_PowerSupply MT_System_NetworkManagement_CiscoEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_CiscoEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoGSR_Fault_Interface MT_System_NetworkManagement_CiscoGSR_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CiscoIKE_Fault_Interface MT_System_NetworkManagement_CiscoIKE_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CiscoIPSec_Fault_Interface MT_System_NetworkManagement_CiscoIPSec_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_0_Fault_PowerSupply MT_System_NetworkManagement_CiscoLS1010_0_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_1_Fault_PowerSupply MT_System_NetworkManagement_CiscoLS1010_1_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_Card MT_System_NetworkManagement_CiscoLS1010_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_Fan MT_System_NetworkManagement_CiscoLS1010_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoLS1010_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Fault_VoltageSensor MT_System_NetworkManagement_CiscoLS1010_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoLS1010_Inlet_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoLS1010_Inlet_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Fault_Card MT_System_NetworkManagement_CiscoNexus_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Performance_Memory MT_System_NetworkManagement_CiscoNexus_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CiscoNexus_Performance_Processor MT_System_NetworkManagement_CiscoNexus_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoONS_Fault_Fan MT_System_NetworkManagement_CiscoONS_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoONS_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoONS_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoRF_Fault_Card MT_System_NetworkManagement_CiscoRF_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoRouter_Performance_Interface MT_System_NetworkManagement_CiscoRouter_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface MT_System_NetworkManagement_CiscoSRP_Sub_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_1_Fault_PowerSupply MT_System_NetworkManagement_CiscoStack_1_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_2_Fault_PowerSupply MT_System_NetworkManagement_CiscoStack_2_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_3_Fault_PowerSupply MT_System_NetworkManagement_CiscoStack_3_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Card MT_System_NetworkManagement_CiscoStack_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Chassis MT_System_NetworkManagement_CiscoStack_Fault_Chassis { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_Fan MT_System_NetworkManagement_CiscoStack_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoStack_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoStack_Performance_Chassis MT_System_NetworkManagement_CiscoStack_Performance_Chassis { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSystem_Performance_Memory MT_System_NetworkManagement_CiscoSystem_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CiscoSystem_Performance_Processor MT_System_NetworkManagement_CiscoSystem_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Card MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Fan MT_System_NetworkManagement_CiscoVPN3000_1_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Card MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Fan MT_System_NetworkManagement_CiscoVPN3000_2_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Card MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Fan MT_System_NetworkManagement_CiscoVPN3000_3_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_4_Fault_Card MT_System_NetworkManagement_CiscoVPN3000_4_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Board_3v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Board_3v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Board_5v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Board_5v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cage_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoVPN3000_Cage_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Cpu_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Performance_Processor MT_System_NetworkManagement_CiscoVPN3000_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps1_3v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Ps1_3v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps1_5v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Ps1_5v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps2_3v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Ps2_3v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoVPN3000_Ps2_5v_Fault_VoltageSensor MT_System_NetworkManagement_CiscoVPN3000_Ps2_5v_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_1_Fault_PowerSupply MT_System_NetworkManagement_CiscoWLAN4402_1_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_2_Fault_PowerSupply MT_System_NetworkManagement_CiscoWLAN4402_2_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Fault_TemperatureSensor MT_System_NetworkManagement_CiscoWLAN4402_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Performance_Memory MT_System_NetworkManagement_CiscoWLAN4402_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CiscoWLAN4402_Performance_Processor MT_System_NetworkManagement_CiscoWLAN4402_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Citrix_Performance_Memory MT_System_NetworkManagement_Citrix_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Citrix_Performance_Processor MT_System_NetworkManagement_Citrix_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_CN5305_Performance_Memory MT_System_NetworkManagement_CN5305_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CN5305_Performance_Processor MT_System_NetworkManagement_CN5305_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_CN5305Fan_Fault_TemperatureSensor MT_System_NetworkManagement_CN5305Fan_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CN5305PS_Fault_TemperatureSensor MT_System_NetworkManagement_CN5305PS_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_Card MT_System_NetworkManagement_CNT_Ultranet_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_Fan MT_System_NetworkManagement_CNT_Ultranet_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Fault_PowerSupply MT_System_NetworkManagement_CNT_Ultranet_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Global_Performance_Memory MT_System_NetworkManagement_CNT_Ultranet_Global_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Local_Performance_Memory MT_System_NetworkManagement_CNT_Ultranet_Local_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_CNT_Ultranet_Performance_Processor MT_System_NetworkManagement_CNT_Ultranet_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface MT_System_NetworkManagement_Cosine_EthSubIf_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Fault_Card MT_System_NetworkManagement_Cosine_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Performance_Memory MT_System_NetworkManagement_Cosine_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_Performance_Processor MT_System_NetworkManagement_Cosine_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Cosine_VIf_Fault_Interface MT_System_NetworkManagement_Cosine_VIf_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_CriticalNetworkAdapterGroup MT_System_NetworkManagement_CriticalNetworkAdapterGroup { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_Card MT_System_NetworkManagement_Crossbeam_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_Fan MT_System_NetworkManagement_Crossbeam_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Fault_PowerSupply MT_System_NetworkManagement_Crossbeam_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Performance_Memory MT_System_NetworkManagement_Crossbeam_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Crossbeam_Performance_Processor MT_System_NetworkManagement_Crossbeam_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Default_Fault_Card MT_System_NetworkManagement_Default_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_Fan MT_System_NetworkManagement_DellEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_PowerSupply MT_System_NetworkManagement_DellEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_DellEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon3248_Fault_PowerSupply MT_System_NetworkManagement_DellEnvMon3248_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_DellEnvMon3248OID3_Fault_PowerSupply MT_System_NetworkManagement_DellEnvMon3248OID3_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_Fan MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_PowerSupply MT_System_NetworkManagement_DellPowerConnect3009EnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Digi_Performance_Processor MT_System_NetworkManagement_Digi_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Disk MT_System_NetworkManagement_Disk { get; set; }

        public virtual MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface MT_System_NetworkManagement_DLCI_MIB2_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_DLinkEnvMon_Fault_PowerSupply MT_System_NetworkManagement_DLinkEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_dot3_Ethernet_Performance_Port MT_System_NetworkManagement_dot3_Ethernet_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_DuplicateIP MT_System_NetworkManagement_DuplicateIP { get; set; }

        public virtual MT_System_NetworkManagement_DuplicateIPv6 MT_System_NetworkManagement_DuplicateIPv6 { get; set; }

        public virtual MT_System_NetworkManagement_ECI_DSL_Fault_Port MT_System_NetworkManagement_ECI_DSL_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_ECI_Fault_Fan MT_System_NetworkManagement_ECI_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_ECI_Fault_TemperatureSensor MT_System_NetworkManagement_ECI_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_ECI_NI_Fault_Port MT_System_NetworkManagement_ECI_NI_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_Fan MT_System_NetworkManagement_EdgeCore3528_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_PowerSupply MT_System_NetworkManagement_EdgeCore3528_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Fault_TemperatureSensor MT_System_NetworkManagement_EdgeCore3528_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Performance_Memory MT_System_NetworkManagement_EdgeCore3528_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_EdgeCore3528_Performance_Processor MT_System_NetworkManagement_EdgeCore3528_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Empire_Performance_Processor MT_System_NetworkManagement_Empire_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_Card MT_System_NetworkManagement_EntityState_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_Fan MT_System_NetworkManagement_EntityState_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_PowerSupply MT_System_NetworkManagement_EntityState_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_TemperatureSensor MT_System_NetworkManagement_EntityState_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_EntityState_Fault_VoltageSensor MT_System_NetworkManagement_EntityState_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_ExpandRsc_Performance_Processor MT_System_NetworkManagement_ExpandRsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_Card MT_System_NetworkManagement_ExtremeAlpine_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_Fan MT_System_NetworkManagement_ExtremeAlpine_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_PowerSupply MT_System_NetworkManagement_ExtremeAlpine_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_TemperatureSensor MT_System_NetworkManagement_ExtremeAlpine_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_ExtremeAlpine_Fault_VoltageSensor MT_System_NetworkManagement_ExtremeAlpine_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_Fan MT_System_NetworkManagement_F5LBEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_PowerSupply MT_System_NetworkManagement_F5LBEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_F5LBEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_F5LBEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_F5Rsc_Performance_Memory MT_System_NetworkManagement_F5Rsc_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_F5Rsc_Performance_Processor MT_System_NetworkManagement_F5Rsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Fan MT_System_NetworkManagement_Fan { get; set; }

        public virtual MT_System_NetworkManagement_FDDI_Fault_Interface MT_System_NetworkManagement_FDDI_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Card MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Port MT_System_NetworkManagement_FibreChannelMGMT_8888_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_Fault_Card MT_System_NetworkManagement_FibreChannelMGMT_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port MT_System_NetworkManagement_FibreChannelMGMT_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_FibroLanEnvMon_Fault_PowerSupply MT_System_NetworkManagement_FibroLanEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_FileSystem MT_System_NetworkManagement_FileSystem { get; set; }

        public virtual MT_System_NetworkManagement_Firewall MT_System_NetworkManagement_Firewall { get; set; }

        public virtual MT_System_NetworkManagement_FnSystem_Performance_Memory MT_System_NetworkManagement_FnSystem_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_FnSystem_Performance_Processor MT_System_NetworkManagement_FnSystem_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Force10_Fault_Card MT_System_NetworkManagement_Force10_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_Fan MT_System_NetworkManagement_Force10_SSeries_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_PowerSupply MT_System_NetworkManagement_Force10_SSeries_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Fault_TemperatureSensor MT_System_NetworkManagement_Force10_SSeries_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Performance_Memory MT_System_NetworkManagement_Force10_SSeries_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Force10_SSeries_Performance_Processor MT_System_NetworkManagement_Force10_SSeries_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_Card MT_System_NetworkManagement_Force10CSeries_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_Fan MT_System_NetworkManagement_Force10CSeries_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Fault_PowerSupply MT_System_NetworkManagement_Force10CSeries_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Performance_Memory MT_System_NetworkManagement_Force10CSeries_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Force10CSeries_Performance_Processor MT_System_NetworkManagement_Force10CSeries_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Force10EnvMon_Fault_Fan MT_System_NetworkManagement_Force10EnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Force10EnvMon_Fault_PowerSupply MT_System_NetworkManagement_Force10EnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Force10ESeries_Fault_Card MT_System_NetworkManagement_Force10ESeries_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Force10Rsc_Performance_Memory MT_System_NetworkManagement_Force10Rsc_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Force10Rsc_Performance_Processor MT_System_NetworkManagement_Force10Rsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Fore_Performance_Processor MT_System_NetworkManagement_Fore_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ForeATM_Fault_Card MT_System_NetworkManagement_ForeATM_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ForeATM_Fault_Port MT_System_NetworkManagement_ForeATM_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_ForeATMEnv_Fault_PowerSupply MT_System_NetworkManagement_ForeATMEnv_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_ForeATMEnv_Fault_TemperatureSensor MT_System_NetworkManagement_ForeATMEnv_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Fortigate_Performance_Memory MT_System_NetworkManagement_Fortigate_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Fortigate_Performance_Processor MT_System_NetworkManagement_Fortigate_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Fortimail_Performance_Memory MT_System_NetworkManagement_Fortimail_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Fortimail_Performance_Processor MT_System_NetworkManagement_Fortimail_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_1MinUtil_Performance_Processor MT_System_NetworkManagement_Foundry_1MinUtil_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Fault_Card MT_System_NetworkManagement_Foundry_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Performance_Memory MT_System_NetworkManagement_Foundry_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Foundry_Performance_Processor MT_System_NetworkManagement_Foundry_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_Fan MT_System_NetworkManagement_FoundryEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_PowerSupply MT_System_NetworkManagement_FoundryEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_FoundryEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_FoundryEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_FoundryRouter_Performance_Processor MT_System_NetworkManagement_FoundryRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_FujitsuSRS_Fault_PowerSupply MT_System_NetworkManagement_FujitsuSRS_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_FujitsuSRS_Fault_TemperatureSensor MT_System_NetworkManagement_FujitsuSRS_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_GDC_Fault_Card MT_System_NetworkManagement_GDC_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_GNACable MT_System_NetworkManagement_GNACable { get; set; }

        public virtual MT_System_NetworkManagement_HeartbeatProvider MT_System_NetworkManagement_HeartbeatProvider { get; set; }

        public virtual MT_System_NetworkManagement_Host MT_System_NetworkManagement_Host { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Fault_Disk MT_System_NetworkManagement_HostResources_Fault_Disk { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_FileSystem MT_System_NetworkManagement_HostResources_Performance_FileSystem { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_Memory MT_System_NetworkManagement_HostResources_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_HostResources_Performance_Processor MT_System_NetworkManagement_HostResources_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_HPOnboardAdmin_Fault_Fan MT_System_NetworkManagement_HPOnboardAdmin_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HPOnboardAdmin_Fault_PowerSupply MT_System_NetworkManagement_HPOnboardAdmin_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_Fan MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_PowerSupply MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_HPProCurveJ4SeriesEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_HSRPEndpoint MT_System_NetworkManagement_HSRPEndpoint { get; set; }

        public virtual MT_System_NetworkManagement_HSRPGroup MT_System_NetworkManagement_HSRPGroup { get; set; }

        public virtual MT_System_NetworkManagement_Huawei_Fault_Card MT_System_NetworkManagement_Huawei_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Memory MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Processor MT_System_NetworkManagement_HuaweiAseriesRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_Fan MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_PowerSupply MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_HuaweiAseriesRouterEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiCX380_Fault_Card MT_System_NetworkManagement_HuaweiCX380_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_Card MT_System_NetworkManagement_HuaweiEntity_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_Fan MT_System_NetworkManagement_HuaweiEntity_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_PowerSupply MT_System_NetworkManagement_HuaweiEntity_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEntity_Fault_TemperatureSensor MT_System_NetworkManagement_HuaweiEntity_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiEnvComm_Fault_Fan MT_System_NetworkManagement_HuaweiEnvComm_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Fault_Card MT_System_NetworkManagement_HuaweiMA56XX_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port MT_System_NetworkManagement_HuaweiMA56XX_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Performance_Memory MT_System_NetworkManagement_HuaweiMA56XX_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiMA56XX_Performance_Processor MT_System_NetworkManagement_HuaweiMA56XX_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouter_Performance_Memory MT_System_NetworkManagement_HuaweiRouter_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouter_Performance_Processor MT_System_NetworkManagement_HuaweiRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_HuaweiRouterEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitch_Performance_Memory MT_System_NetworkManagement_HuaweiSwitch_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitch_Performance_Processor MT_System_NetworkManagement_HuaweiSwitch_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_Fan MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_PowerSupply MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_HuaweiSwitchEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Hub MT_System_NetworkManagement_Hub { get; set; }

        public virtual MT_System_NetworkManagement_ICMP_IP MT_System_NetworkManagement_ICMP_IP { get; set; }

        public virtual MT_System_NetworkManagement_IcmpOnlyGroup MT_System_NetworkManagement_IcmpOnlyGroup { get; set; }

        public virtual MT_System_NetworkManagement_ICMPv6_IPv6 MT_System_NetworkManagement_ICMPv6_IPv6 { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Base_NetworkAdapter MT_System_NetworkManagement_ifMIB_Base_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Cisco_NetworkAdapter MT_System_NetworkManagement_ifMIB_Cisco_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_CiscoRouter_Performance_Interface MT_System_NetworkManagement_ifMIB_CiscoRouter_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_CiscoRouterEthernet_Performance_Interface MT_System_NetworkManagement_ifMIB_CiscoRouterEthernet_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_dot3Ethernet_Performance_Port MT_System_NetworkManagement_ifMIB_dot3Ethernet_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_etherStat_Performance_Port MT_System_NetworkManagement_ifMIB_etherStat_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_MIB2SNMP_Performance_Interface MT_System_NetworkManagement_ifMIB_MIB2SNMP_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_NetworkAdapter MT_System_NetworkManagement_ifMIB_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_ifMIB_Performance_NetworkAdapter MT_System_NetworkManagement_ifMIB_Performance_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_Interface MT_System_NetworkManagement_Interface { get; set; }

        public virtual MT_System_NetworkManagement_IOSXR_Performance_Memory MT_System_NetworkManagement_IOSXR_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_IP MT_System_NetworkManagement_IP { get; set; }

        public virtual MT_System_NetworkManagement_IPNetwork MT_System_NetworkManagement_IPNetwork { get; set; }

        public virtual MT_System_NetworkManagement_IPv6 MT_System_NetworkManagement_IPv6 { get; set; }

        public virtual MT_System_NetworkManagement_IPv6Network MT_System_NetworkManagement_IPv6Network { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_Fault_Card MT_System_NetworkManagement_Juniper_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface MT_System_NetworkManagement_Juniper_MPLS_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Juniper_Redundancy_Fault_Card MT_System_NetworkManagement_Juniper_Redundancy_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_Fan MT_System_NetworkManagement_JuniperEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_PowerSupply MT_System_NetworkManagement_JuniperEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_JuniperEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_JuniperEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_JuniperRouter_Performance_Memory MT_System_NetworkManagement_JuniperRouter_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_JuniperRouter_Performance_Processor MT_System_NetworkManagement_JuniperRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_KENTROX_AAC2_Fault_Card MT_System_NetworkManagement_KENTROX_AAC2_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port MT_System_NetworkManagement_KENTROX_AAC2_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_LAPD_Fault_Interface MT_System_NetworkManagement_LAPD_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_LAPD_L1active_Fault_Interface MT_System_NetworkManagement_LAPD_L1active_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Larscom_DS1_Fault_Interface MT_System_NetworkManagement_Larscom_DS1_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Larscom_DS3_Fault_Interface MT_System_NetworkManagement_Larscom_DS3_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_LeosBlade_Fault_Card MT_System_NetworkManagement_LeosBlade_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_LineCardTellabs_Fault_Card MT_System_NetworkManagement_LineCardTellabs_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_LoadBalancer MT_System_NetworkManagement_LoadBalancer { get; set; }

        public virtual MT_System_NetworkManagement_LucentLannet_Fault_Port MT_System_NetworkManagement_LucentLannet_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_LucentP550_Fault_Port MT_System_NetworkManagement_LucentP550_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_LucentRouter_Performance_Processor MT_System_NetworkManagement_LucentRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Fault_Card MT_System_NetworkManagement_MaxTNT_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Fault_PowerSupply MT_System_NetworkManagement_MaxTNT_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_MaxTNT_Performance_Memory MT_System_NetworkManagement_MaxTNT_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_McdataEnvMon_Fault_Fan MT_System_NetworkManagement_McdataEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_McdataEnvMon_Fault_PowerSupply MT_System_NetworkManagement_McdataEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_MediaGateway MT_System_NetworkManagement_MediaGateway { get; set; }

        public virtual MT_System_NetworkManagement_Memory MT_System_NetworkManagement_Memory { get; set; }

        public virtual MT_System_NetworkManagement_MgmtAgent MT_System_NetworkManagement_MgmtAgent { get; set; }

        public virtual MT_System_NetworkManagement_MgmtService MT_System_NetworkManagement_MgmtService { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Base_NetworkAdapter MT_System_NetworkManagement_MIB2_Base_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Cisco_NetworkAdapter MT_System_NetworkManagement_MIB2_Cisco_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoEthernet_NetworkAdapter MT_System_NetworkManagement_MIB2_CiscoEthernet_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoRouter_Performance_Interface MT_System_NetworkManagement_MIB2_CiscoRouter_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_CiscoRouterEthernet_Performance_Interface MT_System_NetworkManagement_MIB2_CiscoRouterEthernet_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_dot3_NetworkAdapter MT_System_NetworkManagement_MIB2_dot3_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_dot3Ethernet_Performance_Port MT_System_NetworkManagement_MIB2_dot3Ethernet_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_etherStat_NetworkAdapter MT_System_NetworkManagement_MIB2_etherStat_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_etherStat_Performance_Port MT_System_NetworkManagement_MIB2_etherStat_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Fault_SNMPAgent MT_System_NetworkManagement_MIB2_Fault_SNMPAgent { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouter_Performance_Interface MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouter_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface MT_System_NetworkManagement_MIB2_ifMIB_CiscoRouterEthernet_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_dot3Ethernet_Performance_Port MT_System_NetworkManagement_MIB2_ifMIB_dot3Ethernet_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_etherStat_Performance_Port MT_System_NetworkManagement_MIB2_ifMIB_etherStat_Performance_Port { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_MIB2SNMP_Performance_Interface MT_System_NetworkManagement_MIB2_ifMIB_MIB2SNMP_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_ifMIB_Performance_NetworkAdapter MT_System_NetworkManagement_MIB2_ifMIB_Performance_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_MIB2SNMP_Performance_Interface MT_System_NetworkManagement_MIB2_MIB2SNMP_Performance_Interface { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_NetworkAdapter MT_System_NetworkManagement_MIB2_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2_Performance_NetworkAdapter MT_System_NetworkManagement_MIB2_Performance_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2Common_Fault_NetworkAdapter MT_System_NetworkManagement_MIB2Common_Fault_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MIB2SNMP_NetworkAdapter MT_System_NetworkManagement_MIB2SNMP_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_MonitoredAdapters_Group MT_System_NetworkManagement_MonitoredAdapters_Group { get; set; }

        public virtual MT_System_NetworkManagement_Mrv_Fault_Card MT_System_NetworkManagement_Mrv_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_MrvEnvMon_Fault_Fan MT_System_NetworkManagement_MrvEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_MrvEnvMon_Fault_PowerSupply MT_System_NetworkManagement_MrvEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_MSFC MT_System_NetworkManagement_MSFC { get; set; }

        public virtual MT_System_NetworkManagement_Nec_CX_Fault_Card MT_System_NetworkManagement_Nec_CX_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_NecEnvMon_Fault_Fan MT_System_NetworkManagement_NecEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_NecEnvMon_Fault_PowerSupply MT_System_NetworkManagement_NecEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Fault_Disk MT_System_NetworkManagement_Netapp_Fault_Disk { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Performance_FileSystem MT_System_NetworkManagement_Netapp_Performance_FileSystem { get; set; }

        public virtual MT_System_NetworkManagement_Netapp_Performance_Processor MT_System_NetworkManagement_Netapp_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_Fault_Interface MT_System_NetworkManagement_NetScreen_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface MT_System_NetworkManagement_NetScreen_NSRP_Active_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface MT_System_NetworkManagement_NetScreen_NSRP_Inactive_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_Fan MT_System_NetworkManagement_NetscreenEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_PowerSupply MT_System_NetworkManagement_NetscreenEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_NetscreenEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_NetScreenLoopBack_Fault_Interface MT_System_NetworkManagement_NetScreenLoopBack_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenRsc_Performance_Processor MT_System_NetworkManagement_NetscreenRsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_NetscreenRscISG1000_Performance_Memory MT_System_NetworkManagement_NetscreenRscISG1000_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_NetScreenTunnel_Fault_Interface MT_System_NetworkManagement_NetScreenTunnel_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_NetworkAdapter MT_System_NetworkManagement_NetworkAdapter { get; set; }

        public virtual MT_System_NetworkManagement_NetworkConnection MT_System_NetworkManagement_NetworkConnection { get; set; }

        public virtual MT_System_NetworkManagement_NetworkDiscoveryServer MT_System_NetworkManagement_NetworkDiscoveryServer { get; set; }

        public virtual MT_System_NetworkManagement_NetworkMonitoring_Group MT_System_NetworkManagement_NetworkMonitoring_Group { get; set; }

        public virtual MT_System_NetworkManagement_NetworkService MT_System_NetworkManagement_NetworkService { get; set; }

        public virtual MT_System_NetworkManagement_Node MT_System_NetworkManagement_Node { get; set; }

        public virtual MT_System_NetworkManagement_Nokia_Fault_Card MT_System_NetworkManagement_Nokia_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_Fan MT_System_NetworkManagement_NokiaEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_PowerSupply MT_System_NetworkManagement_NokiaEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_NokiaEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_NokiaEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_NokiaRsc_Performance_Processor MT_System_NetworkManagement_NokiaRsc_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Nortel_CVX_Fault_Card MT_System_NetworkManagement_Nortel_CVX_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Nortel_SSG5000_Fault_Card MT_System_NetworkManagement_Nortel_SSG5000_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_Fan MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_PowerSupply MT_System_NetworkManagement_NortelBayStackEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_Fan MT_System_NetworkManagement_NortelEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_PowerSupply MT_System_NetworkManagement_NortelEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_NortelEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_NortelEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Old_Juniper_Fault_Card MT_System_NetworkManagement_Old_Juniper_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_OldCiscoChassis_Fault_Card MT_System_NetworkManagement_OldCiscoChassis_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_1_Fault_PowerSupply MT_System_NetworkManagement_ONS15501_1_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_2_Fault_PowerSupply MT_System_NetworkManagement_ONS15501_2_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_ONS15501_Fault_TemperatureSensor MT_System_NetworkManagement_ONS15501_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_Fan MT_System_NetworkManagement_Overture_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_PowerSupply MT_System_NetworkManagement_Overture_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_TemperatureSensor MT_System_NetworkManagement_Overture_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Fault_VoltageSensor MT_System_NetworkManagement_Overture_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Performance_Memory MT_System_NetworkManagement_Overture_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Overture_Performance_Processor MT_System_NetworkManagement_Overture_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_PendingNetworkDevice MT_System_NetworkManagement_PendingNetworkDevice { get; set; }

        public virtual MT_System_NetworkManagement_Port MT_System_NetworkManagement_Port { get; set; }

        public virtual MT_System_NetworkManagement_PowerSupply MT_System_NetworkManagement_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Prim_IPSI_Fault_Card MT_System_NetworkManagement_Prim_IPSI_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Probe MT_System_NetworkManagement_Probe { get; set; }

        public virtual MT_System_NetworkManagement_ProbeSCE2000_Performance_Processor MT_System_NetworkManagement_ProbeSCE2000_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Processor MT_System_NetworkManagement_Processor { get; set; }

        public virtual MT_System_NetworkManagement_ProtocolEndpointRedundancyGroup MT_System_NetworkManagement_ProtocolEndpointRedundancyGroup { get; set; }

        public virtual MT_System_NetworkManagement_Rack MT_System_NetworkManagement_Rack { get; set; }

        public virtual MT_System_NetworkManagement_Radware_Performance_Memory MT_System_NetworkManagement_Radware_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Radware_Performance_Processor MT_System_NetworkManagement_Radware_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_RedBack_Performance_Memory MT_System_NetworkManagement_RedBack_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_RedBack_Performance_Processor MT_System_NetworkManagement_RedBack_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_Fan MT_System_NetworkManagement_RedBackEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_PowerSupply MT_System_NetworkManagement_RedBackEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_RedBackEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMon_Fault_VoltageSensor MT_System_NetworkManagement_RedBackEnvMon_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_Fan MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_PowerSupply MT_System_NetworkManagement_RedBackEnvMonAOSSE800_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_RedundancyGroup MT_System_NetworkManagement_RedundancyGroup { get; set; }

        public virtual MT_System_NetworkManagement_RelayDevice MT_System_NetworkManagement_RelayDevice { get; set; }

        public virtual MT_System_NetworkManagement_RelayNetworkAdapterGroup MT_System_NetworkManagement_RelayNetworkAdapterGroup { get; set; }

        public virtual MT_System_NetworkManagement_RiverbedRouter_Performance_Processor MT_System_NetworkManagement_RiverbedRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_RiverbedSteelhead_Performance_Processor MT_System_NetworkManagement_RiverbedSteelhead_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Riverstone_Fault_Card MT_System_NetworkManagement_Riverstone_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneEnvMon_Fault_Fan MT_System_NetworkManagement_RiverstoneEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneEnvMon_Fault_PowerSupply MT_System_NetworkManagement_RiverstoneEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_RiverstoneSwitch_Performance_Processor MT_System_NetworkManagement_RiverstoneSwitch_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Router MT_System_NetworkManagement_Router { get; set; }

        public virtual MT_System_NetworkManagement_RSFC MT_System_NetworkManagement_RSFC { get; set; }

        public virtual MT_System_NetworkManagement_RSM MT_System_NetworkManagement_RSM { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Fault_PowerSupply MT_System_NetworkManagement_Rugged_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Fault_TemperatureSensor MT_System_NetworkManagement_Rugged_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Performance_Memory MT_System_NetworkManagement_Rugged_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Rugged_Performance_Processor MT_System_NetworkManagement_Rugged_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Sec_IPSI_Fault_Card MT_System_NetworkManagement_Sec_IPSI_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_SNMPAgent MT_System_NetworkManagement_SNMPAgent { get; set; }

        public virtual MT_System_NetworkManagement_SNMPCommunity MT_System_NetworkManagement_SNMPCommunity { get; set; }

        public virtual MT_System_NetworkManagement_SNMPOnlyGroup MT_System_NetworkManagement_SNMPOnlyGroup { get; set; }

        public virtual MT_System_NetworkManagement_SonicWall_Performance_Processor MT_System_NetworkManagement_SonicWall_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Fault_Card MT_System_NetworkManagement_Starent_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Fault_Fan MT_System_NetworkManagement_Starent_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Starent_Performance_Processor MT_System_NetworkManagement_Starent_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Startek_Fault_Card MT_System_NetworkManagement_Startek_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Switch MT_System_NetworkManagement_Switch { get; set; }

        public virtual MT_System_NetworkManagement_SwitchCardTellabs_Fault_Card MT_System_NetworkManagement_SwitchCardTellabs_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_SYMBOL_Fault_Interface MT_System_NetworkManagement_SYMBOL_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics3000_Fault_Port MT_System_NetworkManagement_SynOptics3000_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics3000TokenRing_Fault_Port MT_System_NetworkManagement_SynOptics3000TokenRing_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics5000_Fault_Port MT_System_NetworkManagement_SynOptics5000_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port MT_System_NetworkManagement_SynOptics5000TokenRing_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_SynOpticsLS_Fault_Port MT_System_NetworkManagement_SynOpticsLS_Fault_Port { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_Fan MT_System_NetworkManagement_TasmanEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_PowerSupply MT_System_NetworkManagement_TasmanEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_TasmanEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_TasmanEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_1_Fault_Fan MT_System_NetworkManagement_Tellabs_1_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_2_Fault_Fan MT_System_NetworkManagement_Tellabs_2_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_3_Fault_Fan MT_System_NetworkManagement_Tellabs_3_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_A_Fault_PowerSupply MT_System_NetworkManagement_Tellabs_A_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_B_Fault_PowerSupply MT_System_NetworkManagement_Tellabs_B_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_Card MT_System_NetworkManagement_Tellabs_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_TemperatureSensor MT_System_NetworkManagement_Tellabs_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Fault_VoltageSensor MT_System_NetworkManagement_Tellabs_Fault_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Performance_Memory MT_System_NetworkManagement_Tellabs_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Tellabs_Performance_Processor MT_System_NetworkManagement_Tellabs_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_TemperatureSensor MT_System_NetworkManagement_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_TerminalServer MT_System_NetworkManagement_TerminalServer { get; set; }

        public virtual MT_System_NetworkManagement_Topspin_Fault_Card MT_System_NetworkManagement_Topspin_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_Fan MT_System_NetworkManagement_TopspinEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_PowerSupply MT_System_NetworkManagement_TopspinEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_TopspinEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_TopspinEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_TopspinInterfaceETH_Fault_Interface MT_System_NetworkManagement_TopspinInterfaceETH_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface MT_System_NetworkManagement_TopspinInterfaceIB_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Transmission_DS1_Fault_Interface MT_System_NetworkManagement_Transmission_DS1_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_Transmission_DS3_Fault_Interface MT_System_NetworkManagement_Transmission_DS3_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_TrunkCable MT_System_NetworkManagement_TrunkCable { get; set; }

        public virtual MT_System_NetworkManagement_Tut_ExpressoGS_Fault_Card MT_System_NetworkManagement_Tut_ExpressoGS_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_TutEnvMon_Fault_Fan MT_System_NetworkManagement_TutEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_TutEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_TutEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_UCD_Real_Performance_Memory MT_System_NetworkManagement_UCD_Real_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_UCD_SNMP_Performance_Memory MT_System_NetworkManagement_UCD_SNMP_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_UCD_SNMP_Performance_Processor MT_System_NetworkManagement_UCD_SNMP_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_UCD_Swap_Performance_Memory MT_System_NetworkManagement_UCD_Swap_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_FIOA_Fault_Card MT_System_NetworkManagement_Unisphere_FIOA_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_Old_Fault_Card MT_System_NetworkManagement_Unisphere_Old_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_Unisphere_SRP_Redundancy_Fault_Card MT_System_NetworkManagement_Unisphere_SRP_Redundancy_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_Fan MT_System_NetworkManagement_UnisphereEnvMon_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_PowerSupply MT_System_NetworkManagement_UnisphereEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereEnvMon_Fault_TemperatureSensor MT_System_NetworkManagement_UnisphereEnvMon_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereRouter_Performance_Memory MT_System_NetworkManagement_UnisphereRouter_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_UnisphereRouter_Performance_Processor MT_System_NetworkManagement_UnisphereRouter_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_UserNetworkAdapterGroup MT_System_NetworkManagement_UserNetworkAdapterGroup { get; set; }

        public virtual MT_System_NetworkManagement_VLAN MT_System_NetworkManagement_VLAN { get; set; }

        public virtual MT_System_NetworkManagement_VoltageSensor MT_System_NetworkManagement_VoltageSensor { get; set; }

        public virtual MT_System_NetworkManagement_Voltaire_Performance_Memory MT_System_NetworkManagement_Voltaire_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_VRAgent MT_System_NetworkManagement_VRAgent { get; set; }

        public virtual MT_System_NetworkManagement_VRInterface MT_System_NetworkManagement_VRInterface { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Fault_Fan MT_System_NetworkManagement_Wellfleet_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Fault_TemperatureSensor MT_System_NetworkManagement_Wellfleet_Fault_TemperatureSensor { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Performance_Memory MT_System_NetworkManagement_Wellfleet_Performance_Memory { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet_Performance_Processor MT_System_NetworkManagement_Wellfleet_Performance_Processor { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet1_Fault_PowerSupply MT_System_NetworkManagement_Wellfleet1_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet2_Fault_PowerSupply MT_System_NetworkManagement_Wellfleet2_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet3_Fault_PowerSupply MT_System_NetworkManagement_Wellfleet3_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_Wellfleet4_Fault_PowerSupply MT_System_NetworkManagement_Wellfleet4_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_WellfleetRouter_Fault_Interface MT_System_NetworkManagement_WellfleetRouter_Fault_Interface { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami100_Fault_Fan MT_System_NetworkManagement_WesternMultiplexTsunami100_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami100Fan2_Fault_Fan MT_System_NetworkManagement_WesternMultiplexTsunami100Fan2_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480_Fault_Fan MT_System_NetworkManagement_WesternMultiplexTsunami480_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480Fan2_Fault_Fan MT_System_NetworkManagement_WesternMultiplexTsunami480Fan2_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_WesternMultiplexTsunami480Fan3_Fault_Fan MT_System_NetworkManagement_WesternMultiplexTsunami480Fan3_Fault_Fan { get; set; }

        public virtual MT_System_NetworkManagement_Widebank_Fault_Card MT_System_NetworkManagement_Widebank_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_WidebankDS3_Fault_Card MT_System_NetworkManagement_WidebankDS3_Fault_Card { get; set; }

        public virtual MT_System_NetworkManagement_WidebankEnvMon_Fault_PowerSupply MT_System_NetworkManagement_WidebankEnvMon_Fault_PowerSupply { get; set; }

        public virtual MT_System_NetworkManagement_XylanOmni_Fault_Card MT_System_NetworkManagement_XylanOmni_Fault_Card { get; set; }

        public virtual MT_System_OperatingSystem_Mobile MT_System_OperatingSystem_Mobile { get; set; }

        public virtual MT_System_SoftwareItem MT_System_SoftwareItem { get; set; }

        public virtual MT_System_SoftwareUpdate MT_System_SoftwareUpdate { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Collector_Group MT_Veeam_Virt_Extensions_VMware_Collector_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Collector MT_Veeam_Virt_Extensions_VMware_Collector { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_CollectorAndHealthService_Group MT_Veeam_Virt_Extensions_VMware_CollectorAndHealthService_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_CollectorServers_Group MT_Veeam_Virt_Extensions_VMware_CollectorServers_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMCollector_Group MT_Veeam_Virt_Extensions_VMware_EMCollector_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMCollector MT_Veeam_Virt_Extensions_VMware_EMCollector { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMMonitoringGroup MT_Veeam_Virt_Extensions_VMware_EMMonitoringGroup { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMServer_Group MT_Veeam_Virt_Extensions_VMware_EMServer_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMServer MT_Veeam_Virt_Extensions_VMware_EMServer { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_EMTarget MT_Veeam_Virt_Extensions_VMware_EMTarget { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Topology_Group MT_Veeam_Virt_Extensions_VMware_Topology_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_Topology MT_Veeam_Virt_Extensions_VMware_Topology { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_Group MT_Veeam_Virt_Extensions_VMware_vCenter_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC2_Group MT_Veeam_Virt_Extensions_VMware_vCenter_VC2_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC4_Group MT_Veeam_Virt_Extensions_VMware_vCenter_VC4_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter_VC5_Group MT_Veeam_Virt_Extensions_VMware_vCenter_VC5_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenter MT_Veeam_Virt_Extensions_VMware_vCenter { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Group MT_Veeam_Virt_Extensions_VMware_vCenterEvents_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterEvents MT_Veeam_Virt_Extensions_VMware_vCenterEvents { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Group MT_Veeam_Virt_Extensions_VMware_vCenterNetwork_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterNetwork MT_Veeam_Virt_Extensions_VMware_vCenterNetwork { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Group MT_Veeam_Virt_Extensions_VMware_vCenterStorage_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_vCenterStorage MT_Veeam_Virt_Extensions_VMware_vCenterStorage { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VIAPILink MT_Veeam_Virt_Extensions_VMware_VIAPILink { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMCCR_Group MT_Veeam_Virt_Extensions_VMware_VMCCR_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMCCR MT_Veeam_Virt_Extensions_VMware_VMCCR { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Group MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER MT_Veeam_Virt_Extensions_VMware_VMDATA_CENTER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Group MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_SIOCSDRS MT_Veeam_Virt_Extensions_VMware_VMDATASTORE_SIOCSDRS { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDATASTORE MT_Veeam_Virt_Extensions_VMware_VMDATASTORE { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Group MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER MT_Veeam_Virt_Extensions_VMware_VMDSCLUSTER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Group MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Group MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT MT_Veeam_Virt_Extensions_VMware_VMGUEST_FT { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_Group MT_Veeam_Virt_Extensions_VMware_VMGUEST_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template MT_Veeam_Virt_Extensions_VMware_VMGUEST_Template { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGUEST MT_Veeam_Virt_Extensions_VMware_VMGUEST { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestContainer MT_Veeam_Virt_Extensions_VMware_VMGuestContainer { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestContainerLSChild MT_Veeam_Virt_Extensions_VMware_VMGuestContainerLSChild { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMGuestRunsAgent_Group MT_Veeam_Virt_Extensions_VMware_VMGuestRunsAgent_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_DATASTORECONTAINER MT_Veeam_Virt_Extensions_VMware_VMHOST_DATASTORECONTAINER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_DISKCONTAINER MT_Veeam_Virt_Extensions_VMware_VMHOST_DISKCONTAINER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_Group MT_Veeam_Virt_Extensions_VMware_VMHOST_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_MaintenanceModeTarget MT_Veeam_Virt_Extensions_VMware_VMHOST_MaintenanceModeTarget { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_NETCONTAINER MT_Veeam_Virt_Extensions_VMware_VMHOST_NETCONTAINER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_Syslog MT_Veeam_Virt_Extensions_VMware_VMHOST_Syslog { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_FAN MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_FAN { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_MEMORY MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_MEMORY { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_POWER MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_POWER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_PROCESSORS MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_PROCESSORS { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_SENSOR MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_SENSOR { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_STORAGE MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_STORAGE { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_TEMPERATURE MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER_TEMPERATURE { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER MT_Veeam_Virt_Extensions_VMware_VMHOST_VMSENSORCONTAINER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOST MT_Veeam_Virt_Extensions_VMware_VMHOST { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER MT_Veeam_Virt_Extensions_VMware_VMHOSTADAPTER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION MT_Veeam_Virt_Extensions_VMware_VMHOSTCOSPARTITION { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTDATASTORE_Container MT_Veeam_Virt_Extensions_VMware_VMHOSTDATASTORE_Container { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTNET MT_Veeam_Virt_Extensions_VMware_VMHOSTNET { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Group MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH MT_Veeam_Virt_Extensions_VMware_VMHOSTSWITCH { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Group MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMPOOL_Group MT_Veeam_Virt_Extensions_VMware_VMPOOL_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMPOOL MT_Veeam_Virt_Extensions_VMware_VMPOOL { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMVAPP_Group MT_Veeam_Virt_Extensions_VMware_VMVAPP_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMVAPP MT_Veeam_Virt_Extensions_VMware_VMVAPP { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Group MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine_Group { get; set; }

        public virtual MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine MT_Veeam_Virt_Extensions_VMware_VMwareVirtualMachine { get; set; }

        public virtual MT_WatsonBucket MT_WatsonBucket { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PendingSdkDataSource> PendingSdkDataSources { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSignature> PerformanceSignatures { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PerformanceSource> PerformanceSources { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RecursiveMembership> RecursiveMemberships { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RecursiveMembership> RecursiveMemberships1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Relationship> Relationships { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Relationship> Relationships1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SecureStorageSecureReference> SecureStorageSecureReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<State> States { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TypedManagedEntity> TypedManagedEntities { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleGroupType> UserRoleGroupTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<WindowsWorkflowTaskJobStatu> WindowsWorkflowTaskJobStatus { get; set; }
    }
}
