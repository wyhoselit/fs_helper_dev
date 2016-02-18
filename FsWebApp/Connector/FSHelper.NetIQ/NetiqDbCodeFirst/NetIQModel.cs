namespace NetiqDbCodeFirst
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class NetIQModel : DbContext
    {
        public NetIQModel()
            : base("name=NetIQdbConn")
        {
        }

        public virtual DbSet<ActionBaseScript> ActionBaseScripts { get; set; }
        public virtual DbSet<ActionHistory> ActionHistories { get; set; }
        public virtual DbSet<ActionParentProperty> ActionParentProperties { get; set; }
        public virtual DbSet<ActionTmpl> ActionTmpls { get; set; }
        public virtual DbSet<AgentKey> AgentKeys { get; set; }
        public virtual DbSet<AMHeartbeat> AMHeartbeats { get; set; }
        public virtual DbSet<blob> blobs { get; set; }
        public virtual DbSet<CC_CacheManager> CC_CacheManager { get; set; }
        public virtual DbSet<CC_CMLastModFetchTime> CC_CMLastModFetchTime { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTime_Event> CC_CMMGLastRetrievalTime_Event { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTime_Job> CC_CMMGLastRetrievalTime_Job { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTime_ObjType> CC_CMMGLastRetrievalTime_ObjType { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTime_Server> CC_CMMGLastRetrievalTime_Server { get; set; }
        public virtual DbSet<CC_CommandExecuted> CC_CommandExecuted { get; set; }
        public virtual DbSet<CC_FetchTrace_Event> CC_FetchTrace_Event { get; set; }
        public virtual DbSet<CC_ManagementGroup> CC_ManagementGroup { get; set; }
        public virtual DbSet<CC_MGMember> CC_MGMember { get; set; }
        public virtual DbSet<CC_MGServer> CC_MGServer { get; set; }
        public virtual DbSet<CC_MPCCMPMapping> CC_MPCCMPMapping { get; set; }
        public virtual DbSet<CC_OCMPToDelete> CC_OCMPToDelete { get; set; }
        public virtual DbSet<CC_Parameter> CC_Parameter { get; set; }
        public virtual DbSet<CC_SGServerObject> CC_SGServerObject { get; set; }
        public virtual DbSet<CC_SrvEventJobCount> CC_SrvEventJobCount { get; set; }
        public virtual DbSet<CC_ViewCCSG_Modtime> CC_ViewCCSG_Modtime { get; set; }
        public virtual DbSet<CCSMV_ServerForTree> CCSMV_ServerForTree { get; set; }
        public virtual DbSet<Component> Components { get; set; }
        public virtual DbSet<ComponentCurrentVersion> ComponentCurrentVersions { get; set; }
        public virtual DbSet<ComponentVersionHistory> ComponentVersionHistories { get; set; }
        public virtual DbSet<DataHeader> DataHeaders { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<EventDetail> EventDetails { get; set; }
        public virtual DbSet<EventDetailAction> EventDetailActions { get; set; }
        public virtual DbSet<EventHistory> EventHistories { get; set; }
        public virtual DbSet<GlobalPref> GlobalPrefs { get; set; }
        public virtual DbSet<HealthCheckJobsDownForEachM> HealthCheckJobsDownForEachMS { get; set; }
        public virtual DbSet<icon> icons { get; set; }
        public virtual DbSet<Job> Jobs { get; set; }
        public virtual DbSet<JobHistory> JobHistories { get; set; }
        public virtual DbSet<JobObject> JobObjects { get; set; }
        public virtual DbSet<KPW> KPWs { get; set; }
        public virtual DbSet<K> KS { get; set; }
        public virtual DbSet<KS_ObjectType> KS_ObjectType { get; set; }
        public virtual DbSet<KSHistory> KSHistories { get; set; }
        public virtual DbSet<KSScript> KSScripts { get; set; }
        public virtual DbSet<KSStringDef> KSStringDefs { get; set; }
        public virtual DbSet<licensekey> licensekeys { get; set; }
        public virtual DbSet<licensesum> licensesums { get; set; }
        public virtual DbSet<machineinfo> machineinfoes { get; set; }
        public virtual DbSet<MachineMntHistory> MachineMntHistories { get; set; }
        public virtual DbSet<modtime> modtimes { get; set; }
        public virtual DbSet<MonitoringPolicy> MonitoringPolicies { get; set; }
        public virtual DbSet<MProperty> MProperties { get; set; }
        public virtual DbSet<MPropertyEntityType> MPropertyEntityTypes { get; set; }
        public virtual DbSet<MPropertyLastSync> MPropertyLastSyncs { get; set; }
        public virtual DbSet<MPropertyValueBinary> MPropertyValueBinaries { get; set; }
        public virtual DbSet<MPropertyValueDatetime> MPropertyValueDatetimes { get; set; }
        public virtual DbSet<MPropertyValueFloat> MPropertyValueFloats { get; set; }
        public virtual DbSet<MPropertyValueInt> MPropertyValueInts { get; set; }
        public virtual DbSet<MPropertyValueString> MPropertyValueStrings { get; set; }
        public virtual DbSet<MPropertyValueText> MPropertyValueTexts { get; set; }
        public virtual DbSet<MPropertyValueType> MPropertyValueTypes { get; set; }
        public virtual DbSet<ndNewObj> ndNewObjs { get; set; }
        public virtual DbSet<Object> Objects { get; set; }
        public virtual DbSet<ObjectType> ObjectTypes { get; set; }
        public virtual DbSet<ObjectType20> ObjectType20 { get; set; }
        public virtual DbSet<ParameterOverride> ParameterOverrides { get; set; }
        public virtual DbSet<ParentJobProperty> ParentJobProperties { get; set; }
        public virtual DbSet<ParentJobScript> ParentJobScripts { get; set; }
        public virtual DbSet<Preference> Preferences { get; set; }
        public virtual DbSet<Prop> Props { get; set; }
        public virtual DbSet<QLogonoffHistory> QLogonoffHistories { get; set; }
        public virtual DbSet<Query> Queries { get; set; }
        public virtual DbSet<REMachineFact> REMachineFacts { get; set; }
        public virtual DbSet<Rule> Rules { get; set; }
        public virtual DbSet<SqlAgentJob> SqlAgentJobs { get; set; }
        public virtual DbSet<SRole> SRoles { get; set; }
        public virtual DbSet<SRoleRight> SRoleRights { get; set; }
        public virtual DbSet<SRoleView> SRoleViews { get; set; }
        public virtual DbSet<SUser> SUsers { get; set; }
        public virtual DbSet<SUserLookup> SUserLookups { get; set; }
        public virtual DbSet<SUserRole> SUserRoles { get; set; }
        public virtual DbSet<sysdiagram> sysdiagrams { get; set; }
        public virtual DbSet<TextPt> TextPts { get; set; }
        public virtual DbSet<timezone> timezones { get; set; }
        public virtual DbSet<TmpObj> TmpObjS { get; set; }
        public virtual DbSet<Version> Versions { get; set; }
        public virtual DbSet<View> Views { get; set; }
        public virtual DbSet<ViewServerObject> ViewServerObjects { get; set; }
        public virtual DbSet<VirtualJob> VirtualJobs { get; set; }
        public virtual DbSet<VirtualK> VirtualKS { get; set; }
        public virtual DbSet<Agent_IPAddress> Agent_IPAddress { get; set; }
        public virtual DbSet<AMComponent> AMComponents { get; set; }
        public virtual DbSet<ArcAvgDailyData> ArcAvgDailyDatas { get; set; }
        public virtual DbSet<ArcAvgDailyDataHeader> ArcAvgDailyDataHeaders { get; set; }
        public virtual DbSet<ArcAvgHourlyData> ArcAvgHourlyDatas { get; set; }
        public virtual DbSet<ArcAvgHourlyDataHeader> ArcAvgHourlyDataHeaders { get; set; }
        public virtual DbSet<ArcAvgMonthlyData> ArcAvgMonthlyDatas { get; set; }
        public virtual DbSet<ArcAvgMonthlyDataHeader> ArcAvgMonthlyDataHeaders { get; set; }
        public virtual DbSet<ArchiveData> ArchiveDatas { get; set; }
        public virtual DbSet<ArchiveDataHeader> ArchiveDataHeaders { get; set; }
        public virtual DbSet<ArchiveDataPreserveLegend> ArchiveDataPreserveLegends { get; set; }
        public virtual DbSet<ArchiveDataPreserveList> ArchiveDataPreserveLists { get; set; }
        public virtual DbSet<ArchiveEvent> ArchiveEvents { get; set; }
        public virtual DbSet<ArchiveEventDetail> ArchiveEventDetails { get; set; }
        public virtual DbSet<blobBACKUP> blobBACKUPs { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTimeProfile> CC_CMMGLastRetrievalTimeProfile { get; set; }
        public virtual DbSet<CC_DeletedKS> CC_DeletedKS { get; set; }
        public virtual DbSet<CC_FetchTrace> CC_FetchTrace { get; set; }
        public virtual DbSet<CC_MonitoringPolicy> CC_MonitoringPolicy { get; set; }
        public virtual DbSet<CC_OCDeletedMGMember> CC_OCDeletedMGMember { get; set; }
        public virtual DbSet<CC_RefreshTime> CC_RefreshTime { get; set; }
        public virtual DbSet<CC_TempTxtFiller> CC_TempTxtFiller { get; set; }
        public virtual DbSet<CC_ViewWithServerMembershipChange> CC_ViewWithServerMembershipChange { get; set; }
        public virtual DbSet<CustomActionSchedule> CustomActionSchedules { get; set; }
        public virtual DbSet<Datum> Data { get; set; }
        public virtual DbSet<DataHeaderRetry> DataHeaderRetries { get; set; }
        public virtual DbSet<DataLogon> DataLogons { get; set; }
        public virtual DbSet<DataSource> DataSources { get; set; }
        public virtual DbSet<DeletedMachJob> DeletedMachJobs { get; set; }
        public virtual DbSet<DeletedObject> DeletedObjects { get; set; }
        public virtual DbSet<DiscoveryChecksum> DiscoveryChecksums { get; set; }
        public virtual DbSet<DiscoveryEventStatu> DiscoveryEventStatus { get; set; }
        public virtual DbSet<DPL_AppDetectCheckParam> DPL_AppDetectCheckParam { get; set; }
        public virtual DbSet<DPL_AppDetectCheckType> DPL_AppDetectCheckType { get; set; }
        public virtual DbSet<DPL_AppDetection> DPL_AppDetection { get; set; }
        public virtual DbSet<DPL_AppDetectResult> DPL_AppDetectResult { get; set; }
        public virtual DbSet<DPL_CheckSum> DPL_CheckSum { get; set; }
        public virtual DbSet<EventLock> EventLocks { get; set; }
        public virtual DbSet<EventTransition> EventTransitions { get; set; }
        public virtual DbSet<JobErrorCount> JobErrorCounts { get; set; }
        public virtual DbSet<licensemapping> licensemappings { get; set; }
        public virtual DbSet<licensesql> licensesqls { get; set; }
        public virtual DbSet<licensesumBundle> licensesumBundles { get; set; }
        public virtual DbSet<Logon> Logons { get; set; }
        public virtual DbSet<MCVersLang> MCVersLangs { get; set; }
        public virtual DbSet<MSDesignation> MSDesignations { get; set; }
        public virtual DbSet<MSStatu> MSStatus { get; set; }
        public virtual DbSet<PortalJobSummary> PortalJobSummaries { get; set; }
        public virtual DbSet<QDW_ArchiveData> QDW_ArchiveData { get; set; }
        public virtual DbSet<QDW_DTSTracking> QDW_DTSTracking { get; set; }
        public virtual DbSet<QDW_Map_TypeLeafLevel> QDW_Map_TypeLeafLevel { get; set; }
        public virtual DbSet<QDW_Map_TypeObjectApp> QDW_Map_TypeObjectApp { get; set; }
        public virtual DbSet<QDW_Object> QDW_Object { get; set; }
        public virtual DbSet<QDW_ObjectProperty> QDW_ObjectProperty { get; set; }
        public virtual DbSet<QDW_ServerGroupTable> QDW_ServerGroupTable { get; set; }
        public virtual DbSet<QDW_VKSObjectApp> QDW_VKSObjectApp { get; set; }
        public virtual DbSet<QDW_VKSObjectType> QDW_VKSObjectType { get; set; }
        public virtual DbSet<rpInfoGroup> rpInfoGroups { get; set; }
        public virtual DbSet<rpObjectDispName> rpObjectDispNames { get; set; }
        public virtual DbSet<SExRight> SExRights { get; set; }
        public virtual DbSet<Site> Sites { get; set; }
        public virtual DbSet<SRoleK> SRoleKS { get; set; }
        public virtual DbSet<Ssp> Ssps { get; set; }
        public virtual DbSet<Style> Styles { get; set; }
        public virtual DbSet<tmp_actions> tmp_actions { get; set; }
        public virtual DbSet<tmp_MonitoringPolicy> tmp_MonitoringPolicy { get; set; }
        public virtual DbSet<tmp_rootmach> tmp_rootmach { get; set; }
        public virtual DbSet<tmp_ViewHierarchy> tmp_ViewHierarchy { get; set; }
        public virtual DbSet<tmp_WebAncestorGroups> tmp_WebAncestorGroups { get; set; }
        public virtual DbSet<tmp_WebChildrenEvent> tmp_WebChildrenEvent { get; set; }
        public virtual DbSet<tmp_WebChildrenJob> tmp_WebChildrenJob { get; set; }
        public virtual DbSet<tmp_WebParentEvent> tmp_WebParentEvent { get; set; }
        public virtual DbSet<tmp_WebParentEvent2> tmp_WebParentEvent2 { get; set; }
        public virtual DbSet<tmp_WebParentJob> tmp_WebParentJob { get; set; }
        public virtual DbSet<tmp_WebParentJob2> tmp_WebParentJob2 { get; set; }
        public virtual DbSet<tmpJobObj> tmpJobObjs { get; set; }
        public virtual DbSet<tmpMatchingObjList> tmpMatchingObjLists { get; set; }
        public virtual DbSet<TmpSJI> TmpSJIs { get; set; }
        public virtual DbSet<ViewHierarchy> ViewHierarchies { get; set; }
        public virtual DbSet<WebRunningJobForView> WebRunningJobForViews { get; set; }
        public virtual DbSet<ObjectProp> ObjectProps { get; set; }
        public virtual DbSet<PortalMasterEventSummary> PortalMasterEventSummaries { get; set; }
        public virtual DbSet<PortalSeverityEventSummary> PortalSeverityEventSummaries { get; set; }
        public virtual DbSet<VDailyAverageData> VDailyAverageDatas { get; set; }
        public virtual DbSet<vData> vDatas { get; set; }
        public virtual DbSet<vData2> vData2 { get; set; }
        public virtual DbSet<vDataHeader> vDataHeaders { get; set; }
        public virtual DbSet<vDataHeaderXML> vDataHeaderXMLs { get; set; }
        public virtual DbSet<vEvent> vEvents { get; set; }
        public virtual DbSet<VHourlyAverageData> VHourlyAverageDatas { get; set; }
        public virtual DbSet<VMonthlyAverageData> VMonthlyAverageDatas { get; set; }
        public virtual DbSet<vtimezone> vtimezones { get; set; }
        public virtual DbSet<vViewServer> vViewServers { get; set; }
        public virtual DbSet<vwVirtualKSReconciled> vwVirtualKSReconcileds { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ActionHistory>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<ActionHistory>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<ActionHistory>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ActionHistory>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<ActionTmpl>()
                .Property(e => e.ActionName)
                .IsUnicode(false);

            modelBuilder.Entity<ActionTmpl>()
                .HasMany(e => e.ActionBaseScripts)
                .WithRequired(e => e.ActionTmpl)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ActionTmpl>()
                .HasMany(e => e.ActionParentProperties)
                .WithRequired(e => e.ActionTmpl)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.GenerateEvent)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.GenerateData)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.GenerateUpEvent)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.NeedICMPping)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.PerformTracert)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.ConnectMCPort)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.ProbeviaRPC)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.TestRegistry)
                .IsUnicode(false);

            modelBuilder.Entity<AMHeartbeat>()
                .Property(e => e.CheckAgentStatus)
                .IsUnicode(false);

            modelBuilder.Entity<blob>()
                .Property(e => e.comment)
                .IsUnicode(false);

            modelBuilder.Entity<CC_CacheManager>()
                .Property(e => e.Version)
                .IsUnicode(false);

            modelBuilder.Entity<CC_CMLastModFetchTime>()
                .Property(e => e.TableName)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<CC_CommandExecuted>()
                .Property(e => e.ReservedChar1)
                .IsUnicode(false);

            modelBuilder.Entity<CC_FetchTrace_Event>()
                .Property(e => e.Status)
                .IsFixedLength();

            modelBuilder.Entity<CC_ManagementGroup>()
                .Property(e => e.MGName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_Parameter>()
                .Property(e => e.ParamName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_Parameter>()
                .Property(e => e.Format)
                .IsUnicode(false);

            modelBuilder.Entity<CC_Parameter>()
                .Property(e => e.ValueStr)
                .IsUnicode(false);

            modelBuilder.Entity<Component>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ComponentCurrentVersion>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<ComponentVersionHistory>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeader>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<DataHeader>()
                .HasMany(e => e.Data)
                .WithRequired(e => e.DataHeader)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DataHeader>()
                .HasMany(e => e.DataLogons)
                .WithRequired(e => e.DataHeader)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.EventMsg)
                .IsUnicode(false);

            modelBuilder.Entity<Event>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<Event>()
                .HasOptional(e => e.EventDetail)
                .WithRequired(e => e.Event);

            modelBuilder.Entity<Event>()
                .HasOptional(e => e.EventTransition)
                .WithRequired(e => e.Event)
                .WillCascadeOnDelete();

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.TypeObjName)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.AgentMsgshort)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.AgentMsglong)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.ActionIdxString)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetail>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<EventDetail>()
                .HasMany(e => e.EventDetailActions)
                .WithRequired(e => e.EventDetail)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<EventDetailAction>()
                .Property(e => e.AKPName)
                .IsUnicode(false);

            modelBuilder.Entity<EventDetailAction>()
                .Property(e => e.ActionMsg)
                .IsUnicode(false);

            modelBuilder.Entity<EventHistory>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<EventHistory>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<EventHistory>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<GlobalPref>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<HealthCheckJobsDownForEachM>()
                .Property(e => e.JobIDXML)
                .IsUnicode(false);

            modelBuilder.Entity<icon>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<icon>()
                .Property(e => e.description)
                .IsUnicode(false);

            modelBuilder.Entity<Job>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<Job>()
                .Property(e => e.BuildID)
                .IsUnicode(false);

            modelBuilder.Entity<Job>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<Job>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<Job>()
                .HasMany(e => e.ActionTmpls)
                .WithRequired(e => e.Job)
                .HasForeignKey(e => e.OwnerJobID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Job>()
                .HasMany(e => e.EventTransitions)
                .WithOptional(e => e.Job)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Job>()
                .HasMany(e => e.JobObjects)
                .WithRequired(e => e.Job)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Job>()
                .HasMany(e => e.ParentJobProperties)
                .WithRequired(e => e.Job)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobHistory>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<JobHistory>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<JobHistory>()
                .Property(e => e.BuildID)
                .IsUnicode(false);

            modelBuilder.Entity<JobHistory>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<JobHistory>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<JobObject>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<KPW>()
                .Property(e => e.Label)
                .IsUnicode(false);

            modelBuilder.Entity<KPW>()
                .Property(e => e.SubLabel)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.OriginKSName)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.Comment)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.BuildID)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.Help)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.Delimiter)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.PathDelimiter)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<K>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<K>()
                .HasMany(e => e.KS_ObjectType)
                .WithRequired(e => e.K)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<K>()
                .HasMany(e => e.KSScripts)
                .WithRequired(e => e.K)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<K>()
                .HasMany(e => e.KSStringDefs)
                .WithRequired(e => e.K)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<K>()
                .HasMany(e => e.KS1)
                .WithMany(e => e.KS)
                .Map(m => m.ToTable("KSLib_KS").MapLeftKey("KSLibID").MapRightKey("KSID"));

            modelBuilder.Entity<KSHistory>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<KSHistory>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<KSHistory>()
                .Property(e => e.BuildID)
                .IsUnicode(false);

            modelBuilder.Entity<KSHistory>()
                .Property(e => e.LogComment)
                .IsUnicode(false);

            modelBuilder.Entity<KSHistory>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<KSScript>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<licensesum>()
                .Property(e => e.viewname)
                .IsUnicode(false);

            modelBuilder.Entity<licensesum>()
                .Property(e => e.displayname)
                .IsUnicode(false);

            modelBuilder.Entity<MachineMntHistory>()
                .Property(e => e.MCMachineName)
                .IsUnicode(false);

            modelBuilder.Entity<MachineMntHistory>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<MProperty>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyEntityType>()
                .HasMany(e => e.MProperties)
                .WithRequired(e => e.MPropertyEntityType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MPropertyLastSync>()
                .Property(e => e.LastMarkQDB)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueBinary>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueDatetime>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueFloat>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueInt>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueString>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueText>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<MPropertyValueType>()
                .HasMany(e => e.MProperties)
                .WithRequired(e => e.MPropertyValueType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.p_name)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str1)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str2)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str3)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str4)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str5)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str6)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str7)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.str8)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.typename)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.p_typename)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.objpath)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.objpath2)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.RenameFrom)
                .IsUnicode(false);

            modelBuilder.Entity<ndNewObj>()
                .Property(e => e.Operation)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String1)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String2)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String3)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String4)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String5)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String6)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String7)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .Property(e => e.String8)
                .IsUnicode(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_MGServer)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.SrvObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_MGServer1)
                .WithRequired(e => e.Object1)
                .HasForeignKey(e => e.RootMachineObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_SGServerObject)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.SGObjID);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_SGServerObject1)
                .WithRequired(e => e.Object1)
                .HasForeignKey(e => e.SrvObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_SGServerObject2)
                .WithRequired(e => e.Object2)
                .HasForeignKey(e => e.MachObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.CC_SrvEventJobCount)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.SrvObjID);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.JobObjects)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.RootSrvObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.JobObjects1)
                .WithRequired(e => e.Object1)
                .HasForeignKey(e => e.TargetObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.KPWs)
                .WithOptional(e => e.Object)
                .HasForeignKey(e => e.MachineObjID);

            modelBuilder.Entity<Object>()
                .HasOptional(e => e.machineinfo)
                .WithRequired(e => e.Object);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.MCVersLangs)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MCMachineObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.SExRights)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MachineObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.timezones)
                .WithRequired(e => e.Object)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.ViewHierarchies)
                .WithRequired(e => e.Object)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.Views)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.RootObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.ViewServerObjects)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.SrvObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header1)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header2)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header3)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header4)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header5)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header6)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header7)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.Header8)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectType>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<ObjectType>()
                .HasMany(e => e.KS_ObjectType)
                .WithRequired(e => e.ObjectType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ObjectType>()
                .HasMany(e => e.Objects)
                .WithRequired(e => e.ObjectType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ObjectType>()
                .HasMany(e => e.VirtualKS)
                .WithMany(e => e.ObjectTypes)
                .Map(m => m.ToTable("VirtualKS_ObjectType").MapLeftKey("TypeID").MapRightKey("VirtualKSID"));

            modelBuilder.Entity<ObjectType20>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverride>()
                .Property(e => e.actionkp)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverride>()
                .Property(e => e.ksname)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverride>()
                .Property(e => e.valuestamp)
                .IsFixedLength();

            modelBuilder.Entity<ParameterOverride>()
                .Property(e => e.ksgname)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverride>()
                .Property(e => e.rowstamp)
                .IsFixedLength();

            modelBuilder.Entity<ParentJobProperty>()
                .HasMany(e => e.ParentJobScripts)
                .WithRequired(e => e.ParentJobProperty)
                .HasForeignKey(e => new { e.JobID, e.VersID })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Preference>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<Preference>()
                .Property(e => e.SectionName)
                .IsUnicode(false);

            modelBuilder.Entity<Preference>()
                .Property(e => e.KeyName)
                .IsUnicode(false);

            modelBuilder.Entity<Preference>()
                .Property(e => e.Value)
                .IsUnicode(false);

            modelBuilder.Entity<Prop>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<Prop>()
                .HasMany(e => e.ActionParentProperties)
                .WithRequired(e => e.Prop)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<QLogonoffHistory>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<Rule>()
                .HasMany(e => e.Queries)
                .WithRequired(e => e.Rule)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .Property(e => e.RoleName)
                .IsUnicode(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SExRights)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SRoleRights)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SRoleViews)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SUsers)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SUserRoles)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SUser>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<SUser>()
                .Property(e => e.LoginName)
                .IsUnicode(false);

            modelBuilder.Entity<SUserLookup>()
                .Property(e => e.SName)
                .IsUnicode(false);

            modelBuilder.Entity<SUserRole>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<TextPt>()
                .Property(e => e.TextField)
                .IsUnicode(false);

            modelBuilder.Entity<Version>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<Version>()
                .Property(e => e.Component)
                .IsUnicode(false);

            modelBuilder.Entity<Version>()
                .Property(e => e.Version1)
                .IsUnicode(false);

            modelBuilder.Entity<View>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<View>()
                .Property(e => e.ViewType)
                .IsUnicode(false);

            modelBuilder.Entity<View>()
                .HasMany(e => e.Queries)
                .WithRequired(e => e.View)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<View>()
                .HasMany(e => e.SRoleViews)
                .WithRequired(e => e.View)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<View>()
                .HasOptional(e => e.CC_ViewWithServerMembershipChange)
                .WithRequired(e => e.View)
                .WillCascadeOnDelete();

            modelBuilder.Entity<View>()
                .HasMany(e => e.ViewHierarchies)
                .WithRequired(e => e.View)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<View>()
                .HasMany(e => e.ViewServerObjects)
                .WithRequired(e => e.View)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<VirtualJob>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<VirtualK>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<VirtualK>()
                .Property(e => e.Comment)
                .IsUnicode(false);

            modelBuilder.Entity<VirtualK>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<Agent_IPAddress>()
                .Property(e => e.Agent_IP)
                .IsUnicode(false);

            modelBuilder.Entity<AMComponent>()
                .Property(e => e.ComponentName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgDailyDataHeader>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgDailyDataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgDailyDataHeader>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgDailyDataHeader>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgDailyDataHeader>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgHourlyDataHeader>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgHourlyDataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgHourlyDataHeader>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgHourlyDataHeader>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgHourlyDataHeader>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgMonthlyDataHeader>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgMonthlyDataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgMonthlyDataHeader>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgMonthlyDataHeader>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArcAvgMonthlyDataHeader>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveData>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveData>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataHeader>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataHeader>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataHeader>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataHeader>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataPreserveLegend>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveDataPreserveList>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEvent>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEvent>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEvent>()
                .Property(e => e.EventMsg)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEventDetail>()
                .Property(e => e.TypeObjName)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEventDetail>()
                .Property(e => e.AgentMsgshort)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEventDetail>()
                .Property(e => e.AgentMsglong)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEventDetail>()
                .Property(e => e.ActionIdxString)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveEventDetail>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<blobBACKUP>()
                .Property(e => e.comment)
                .IsUnicode(false);

            modelBuilder.Entity<CC_CMMGLastRetrievalTimeProfile>()
                .Property(e => e.ApplicationName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_CMMGLastRetrievalTimeProfile>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_DeletedKS>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CC_DeletedKS>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<CC_FetchTrace>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CC_MonitoringPolicy>()
                .Property(e => e.KSGName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_MonitoringPolicy>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<CC_OCDeletedMGMember>()
                .Property(e => e.RemovedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CC_TempTxtFiller>()
                .Property(e => e.TextField)
                .IsUnicode(false);

            modelBuilder.Entity<CustomActionSchedule>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<Datum>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Datum>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Datum>()
                .Property(e => e.ReservedVarchar1)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeaderRetry>()
                .Property(e => e.Legend)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeaderRetry>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeaderRetry>()
                .Property(e => e.KPName)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeaderRetry>()
                .Property(e => e.HiddenLegend)
                .IsUnicode(false);

            modelBuilder.Entity<DataHeaderRetry>()
                .Property(e => e.StreamName)
                .IsUnicode(false);

            modelBuilder.Entity<DataLogon>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<DataSource>()
                .Property(e => e.DataSourceName)
                .IsUnicode(false);

            modelBuilder.Entity<DataSource>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<DataSource>()
                .Property(e => e.DatabaseName)
                .IsUnicode(false);

            modelBuilder.Entity<DataSource>()
                .Property(e => e.SubDatabaseName)
                .IsUnicode(false);

            modelBuilder.Entity<DataSource>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<DeletedMachJob>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<DeletedMachJob>()
                .Property(e => e.PrimaryMS)
                .IsUnicode(false);

            modelBuilder.Entity<DeletedMachJob>()
                .Property(e => e.SecondaryMS)
                .IsUnicode(false);

            modelBuilder.Entity<DeletedObject>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<DeletedObject>()
                .Property(e => e.FullObjPath)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryChecksum>()
                .Property(e => e.ViewName)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryChecksum>()
                .Property(e => e.Version)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryChecksum>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryEventStatu>()
                .Property(e => e.AgentName)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryEventStatu>()
                .Property(e => e.ViewName)
                .IsUnicode(false);

            modelBuilder.Entity<DPL_AppDetectResult>()
                .Property(e => e.Result)
                .IsFixedLength();

            modelBuilder.Entity<EventTransition>()
                .Property(e => e.EventMsg)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String1)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String2)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String3)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String4)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String5)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String6)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String7)
                .IsUnicode(false);

            modelBuilder.Entity<licensemapping>()
                .Property(e => e.String8)
                .IsUnicode(false);

            modelBuilder.Entity<licensesql>()
                .Property(e => e.viewname)
                .IsUnicode(false);

            modelBuilder.Entity<licensesql>()
                .Property(e => e.sql)
                .IsUnicode(false);

            modelBuilder.Entity<Logon>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<MSDesignation>()
                .Property(e => e.PrimaryMSNameSpecifiedAtAgent)
                .IsUnicode(false);

            modelBuilder.Entity<MSDesignation>()
                .Property(e => e.SecondaryMSNameSpecifiedAtAgent)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_DTSTracking>()
                .Property(e => e.RDBServerName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_DTSTracking>()
                .Property(e => e.RDBSQLServerName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_DTSTracking>()
                .Property(e => e.RDBDatabaseName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_DTSTracking>()
                .Property(e => e.Version)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_DTSTracking>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeLeafLevel>()
                .Property(e => e.ParentTypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeLeafLevel>()
                .Property(e => e.TypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeObjectApp>()
                .Property(e => e.ParentTypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeObjectApp>()
                .Property(e => e.TypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeObjectApp>()
                .Property(e => e.ApplicationLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Map_TypeObjectApp>()
                .Property(e => e.LeafLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.TypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.ParentTypeName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String1)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String2)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String3)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String4)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String5)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String6)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String7)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.String8)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.RootMachineName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.RootSrvName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.ApplicationLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_Object>()
                .Property(e => e.LeafLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ObjectProperty>()
                .Property(e => e.Property)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ObjectProperty>()
                .Property(e => e.Entry)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ServerGroupTable>()
                .Property(e => e.SiteName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ServerGroupTable>()
                .Property(e => e.ViewName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ServerGroupTable>()
                .Property(e => e.GroupName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_ServerGroupTable>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_VKSObjectApp>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_VKSObjectApp>()
                .Property(e => e.ApplicationLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_VKSObjectApp>()
                .Property(e => e.LeafLevel)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_VKSObjectType>()
                .Property(e => e.KSName)
                .IsUnicode(false);

            modelBuilder.Entity<QDW_VKSObjectType>()
                .Property(e => e.TypeName)
                .IsUnicode(false);

            modelBuilder.Entity<rpInfoGroup>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<rpInfoGroup>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<rpInfoGroup>()
                .Property(e => e.AggregationName)
                .IsUnicode(false);

            modelBuilder.Entity<rpInfoGroup>()
                .Property(e => e.Aggregation)
                .IsUnicode(false);

            modelBuilder.Entity<rpObjectDispName>()
                .Property(e => e.ObjTypeQDBName)
                .IsUnicode(false);

            modelBuilder.Entity<rpObjectDispName>()
                .Property(e => e.ObjTypeDisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<rpObjectDispName>()
                .Property(e => e.ComponentName)
                .IsUnicode(false);

            modelBuilder.Entity<Site>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Site>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<SRoleK>()
                .Property(e => e.KSCategory)
                .IsUnicode(false);

            modelBuilder.Entity<Ssp>()
                .Property(e => e.storedprocedure)
                .IsUnicode(false);

            modelBuilder.Entity<Style>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Style>()
                .Property(e => e.uuid)
                .IsUnicode(false);

            modelBuilder.Entity<tmp_actions>()
                .Property(e => e.actionksname)
                .IsUnicode(false);

            modelBuilder.Entity<tmp_actions>()
                .Property(e => e.actiontext)
                .IsUnicode(false);

            modelBuilder.Entity<tmpMatchingObjList>()
                .Property(e => e.typename)
                .IsUnicode(false);

            modelBuilder.Entity<tmpMatchingObjList>()
                .Property(e => e.list)
                .IsUnicode(false);

            modelBuilder.Entity<TmpSJI>()
                .Property(e => e.kpp)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.Format)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.ValueStr)
                .IsUnicode(false);

            modelBuilder.Entity<vData>()
                .Property(e => e.Detail)
                .IsUnicode(false);

            modelBuilder.Entity<vData>()
                .Property(e => e.AgentYear)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<vData2>()
                .Property(e => e.DayOfWeek)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.RawKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.ModKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.ModLegend)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.KSLegend)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.Units)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeader>()
                .Property(e => e.ObjectName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.RawKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.ModKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.ModLegend)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.KSLegend)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.Units)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.ObjectName)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.DynamicLegendXML)
                .IsUnicode(false);

            modelBuilder.Entity<vDataHeaderXML>()
                .Property(e => e.SchemaXML)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.ModKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.Status)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.Severity)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.ServerName)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.ObjectName)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.ShortEventMessage)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.LongEventMessage)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.UserAcknowledged)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.RawKSName)
                .IsUnicode(false);

            modelBuilder.Entity<vEvent>()
                .Property(e => e.TypeObjName)
                .IsUnicode(false);

            modelBuilder.Entity<vViewServer>()
                .Property(e => e.ObjectName)
                .IsUnicode(false);

            modelBuilder.Entity<vViewServer>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<vViewServer>()
                .Property(e => e.ParentObjectName)
                .IsUnicode(false);

            modelBuilder.Entity<vwVirtualKSReconciled>()
                .Property(e => e.Proper_KS_Name)
                .IsUnicode(false);

            modelBuilder.Entity<vwVirtualKSReconciled>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<vwVirtualKSReconciled>()
                .Property(e => e.Comment)
                .IsUnicode(false);
        }
    }
}
