namespace NetIQ92CodeFirst
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class NetIQModel : DbContext
    {
        public NetIQModel()
            : base("name=NetIQModel")
        {
        }

        public virtual DbSet<ActionBaseScript> ActionBaseScript { get; set; }
        public virtual DbSet<ActionHistory> ActionHistory { get; set; }
        public virtual DbSet<ActionParentProperty> ActionParentProperty { get; set; }
        public virtual DbSet<ActionTmpl> ActionTmpl { get; set; }
        public virtual DbSet<AgentKey> AgentKey { get; set; }
        public virtual DbSet<AMHeartbeat> AMHeartbeat { get; set; }
        public virtual DbSet<BaseKS> BaseKS { get; set; }
        public virtual DbSet<BaseKS_ObjectType> BaseKS_ObjectType { get; set; }
        public virtual DbSet<blob> blob { get; set; }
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
        public virtual DbSet<CC_OCMPToDelete> CC_OCMPToDelete { get; set; }
        public virtual DbSet<CC_Parameter> CC_Parameter { get; set; }
        public virtual DbSet<CC_SGServerObject> CC_SGServerObject { get; set; }
        public virtual DbSet<CC_SrvEventJobCount> CC_SrvEventJobCount { get; set; }
        public virtual DbSet<CC_ViewCCSG_Modtime> CC_ViewCCSG_Modtime { get; set; }
        public virtual DbSet<CCSMV_ServerForTree> CCSMV_ServerForTree { get; set; }
        public virtual DbSet<Component> Component { get; set; }
        public virtual DbSet<ComponentCurrentVersion> ComponentCurrentVersion { get; set; }
        public virtual DbSet<DataHeader> DataHeader { get; set; }
        public virtual DbSet<DPL_AppDetectCheckParam> DPL_AppDetectCheckParam { get; set; }
        public virtual DbSet<DPL_AppDetectCheckType> DPL_AppDetectCheckType { get; set; }
        public virtual DbSet<DPL_AppDetection> DPL_AppDetection { get; set; }
        public virtual DbSet<DPL_AppDetectResult> DPL_AppDetectResult { get; set; }
        public virtual DbSet<DPL_CheckSum> DPL_CheckSum { get; set; }
        public virtual DbSet<DPL_GlobalParameter> DPL_GlobalParameter { get; set; }
        public virtual DbSet<Event> Event { get; set; }
        public virtual DbSet<EventDetail> EventDetail { get; set; }
        public virtual DbSet<EventDetailAction> EventDetailAction { get; set; }
        public virtual DbSet<EventHistory> EventHistory { get; set; }
        public virtual DbSet<GlobalPref> GlobalPref { get; set; }
        public virtual DbSet<HealthCheckJobsDownForEachMS> HealthCheckJobsDownForEachMS { get; set; }
        public virtual DbSet<icon> icon { get; set; }
        public virtual DbSet<Job> Job { get; set; }
        public virtual DbSet<JobHistory> JobHistory { get; set; }
        public virtual DbSet<JobObject> JobObject { get; set; }
        public virtual DbSet<KPW> KPW { get; set; }
        public virtual DbSet<KSAudit> KSAudit { get; set; }
        public virtual DbSet<licensekey> licensekey { get; set; }
        public virtual DbSet<licensesum> licensesum { get; set; }
        public virtual DbSet<machineinfo> machineinfo { get; set; }
        public virtual DbSet<MachineMntHistory> MachineMntHistory { get; set; }
        public virtual DbSet<modtime> modtime { get; set; }
        public virtual DbSet<MonitoringPolicy> MonitoringPolicy { get; set; }
        public virtual DbSet<MProperty> MProperty { get; set; }
        public virtual DbSet<MPropertyEntityType> MPropertyEntityType { get; set; }
        public virtual DbSet<MPropertyLastSync> MPropertyLastSync { get; set; }
        public virtual DbSet<MPropertyValueBinary> MPropertyValueBinary { get; set; }
        public virtual DbSet<MPropertyValueDatetime> MPropertyValueDatetime { get; set; }
        public virtual DbSet<MPropertyValueFloat> MPropertyValueFloat { get; set; }
        public virtual DbSet<MPropertyValueInt> MPropertyValueInt { get; set; }
        public virtual DbSet<MPropertyValueString> MPropertyValueString { get; set; }
        public virtual DbSet<MPropertyValueText> MPropertyValueText { get; set; }
        public virtual DbSet<MPropertyValueType> MPropertyValueType { get; set; }
        public virtual DbSet<ndNewObj> ndNewObj { get; set; }
        public virtual DbSet<Object> Object { get; set; }
        public virtual DbSet<ObjectType> ObjectType { get; set; }
        public virtual DbSet<ObjectType20> ObjectType20 { get; set; }
        public virtual DbSet<ParameterOverrides> ParameterOverrides { get; set; }
        public virtual DbSet<ParentJobProperty> ParentJobProperty { get; set; }
        public virtual DbSet<ParentJobScript> ParentJobScript { get; set; }
        public virtual DbSet<Preference> Preference { get; set; }
        public virtual DbSet<Props> Props { get; set; }
        public virtual DbSet<QLogonoffHistory> QLogonoffHistory { get; set; }
        public virtual DbSet<Query> Query { get; set; }
        public virtual DbSet<REMachineFacts> REMachineFacts { get; set; }
        public virtual DbSet<Rules> Rules { get; set; }
        public virtual DbSet<ServerGroup> ServerGroup { get; set; }
        public virtual DbSet<SGMember> SGMember { get; set; }
        public virtual DbSet<SRole> SRole { get; set; }
        public virtual DbSet<SRoleRight> SRoleRight { get; set; }
        public virtual DbSet<SRoleView> SRoleView { get; set; }
        public virtual DbSet<SUser> SUser { get; set; }
        public virtual DbSet<SUserLookup> SUserLookup { get; set; }
        public virtual DbSet<SUserRole> SUserRole { get; set; }
        public virtual DbSet<TextPt> TextPt { get; set; }
        public virtual DbSet<timezone> timezone { get; set; }
        public virtual DbSet<TmpObjS> TmpObjS { get; set; }
        public virtual DbSet<Version> Version { get; set; }
        public virtual DbSet<ViewMember> ViewMember { get; set; }
        public virtual DbSet<Views> Views { get; set; }
        public virtual DbSet<ViewServerObject> ViewServerObject { get; set; }
        public virtual DbSet<VirtualJob> VirtualJob { get; set; }
        public virtual DbSet<Agent_IPAddress> Agent_IPAddress { get; set; }
        public virtual DbSet<AMComponents> AMComponents { get; set; }
        public virtual DbSet<ArcAvgDailyData> ArcAvgDailyData { get; set; }
        public virtual DbSet<ArcAvgDailyDataHeader> ArcAvgDailyDataHeader { get; set; }
        public virtual DbSet<ArcAvgHourlyData> ArcAvgHourlyData { get; set; }
        public virtual DbSet<ArcAvgHourlyDataHeader> ArcAvgHourlyDataHeader { get; set; }
        public virtual DbSet<ArcAvgMonthlyData> ArcAvgMonthlyData { get; set; }
        public virtual DbSet<ArcAvgMonthlyDataHeader> ArcAvgMonthlyDataHeader { get; set; }
        public virtual DbSet<ArchiveDataHeader> ArchiveDataHeader { get; set; }
        public virtual DbSet<ArchiveDataPreserveLegend> ArchiveDataPreserveLegend { get; set; }
        public virtual DbSet<ArchiveDataPreserveList> ArchiveDataPreserveList { get; set; }
        public virtual DbSet<ArchiveEvent> ArchiveEvent { get; set; }
        public virtual DbSet<ArchiveEventDetail> ArchiveEventDetail { get; set; }
        public virtual DbSet<CC_CMMGLastRetrievalTimeProfile> CC_CMMGLastRetrievalTimeProfile { get; set; }
        public virtual DbSet<CC_FetchTrace> CC_FetchTrace { get; set; }
        public virtual DbSet<CC_MPropertyValue_temp> CC_MPropertyValue_temp { get; set; }
        public virtual DbSet<CC_OCDeletedMGMember> CC_OCDeletedMGMember { get; set; }
        public virtual DbSet<CC_RefreshTime> CC_RefreshTime { get; set; }
        public virtual DbSet<CC_TempTxtFiller> CC_TempTxtFiller { get; set; }
        public virtual DbSet<CC_ViewWithServerMembershipChange> CC_ViewWithServerMembershipChange { get; set; }
        public virtual DbSet<CustomActionSchedule> CustomActionSchedule { get; set; }
        public virtual DbSet<Data_20180410> Data_20180410 { get; set; }
        public virtual DbSet<Data_20180411> Data_20180411 { get; set; }
        public virtual DbSet<Data_20180412> Data_20180412 { get; set; }
        public virtual DbSet<Data_20180413> Data_20180413 { get; set; }
        public virtual DbSet<Data_20180414> Data_20180414 { get; set; }
        public virtual DbSet<Data_20180415> Data_20180415 { get; set; }
        public virtual DbSet<Data_20180416> Data_20180416 { get; set; }
        public virtual DbSet<Data_20180417> Data_20180417 { get; set; }
        public virtual DbSet<Data_20180418> Data_20180418 { get; set; }
        public virtual DbSet<Data_20180419> Data_20180419 { get; set; }
        public virtual DbSet<Data_20180420> Data_20180420 { get; set; }
        public virtual DbSet<Data_20180421> Data_20180421 { get; set; }
        public virtual DbSet<Data_20180422> Data_20180422 { get; set; }
        public virtual DbSet<Data_20180423> Data_20180423 { get; set; }
        public virtual DbSet<Data_20180424> Data_20180424 { get; set; }
        public virtual DbSet<Data_20180425> Data_20180425 { get; set; }
        public virtual DbSet<Data_20180426> Data_20180426 { get; set; }
        public virtual DbSet<Data_20180427> Data_20180427 { get; set; }
        public virtual DbSet<Data_20180428> Data_20180428 { get; set; }
        public virtual DbSet<Data_20180429> Data_20180429 { get; set; }
        public virtual DbSet<Data_20180430> Data_20180430 { get; set; }
        public virtual DbSet<Data_20180501> Data_20180501 { get; set; }
        public virtual DbSet<Data_20180502> Data_20180502 { get; set; }
        public virtual DbSet<Data_20180503> Data_20180503 { get; set; }
        public virtual DbSet<Data_20180504> Data_20180504 { get; set; }
        public virtual DbSet<Data_20180505> Data_20180505 { get; set; }
        public virtual DbSet<Data_20180506> Data_20180506 { get; set; }
        public virtual DbSet<Data_20180507> Data_20180507 { get; set; }
        public virtual DbSet<Data_20180508> Data_20180508 { get; set; }
        public virtual DbSet<Data_20180509> Data_20180509 { get; set; }
        public virtual DbSet<Data_20180510> Data_20180510 { get; set; }
        public virtual DbSet<Data_20180511> Data_20180511 { get; set; }
        public virtual DbSet<Data_20180512> Data_20180512 { get; set; }
        public virtual DbSet<Data_20180513> Data_20180513 { get; set; }
        public virtual DbSet<Data_20180514> Data_20180514 { get; set; }
        public virtual DbSet<Data_20180515> Data_20180515 { get; set; }
        public virtual DbSet<Data_20180516> Data_20180516 { get; set; }
        public virtual DbSet<Data_20180517> Data_20180517 { get; set; }
        public virtual DbSet<DataLogon> DataLogon { get; set; }
        public virtual DbSet<DataSource> DataSource { get; set; }
        public virtual DbSet<DeletedMachJob> DeletedMachJob { get; set; }
        public virtual DbSet<DeletedObject> DeletedObject { get; set; }
        public virtual DbSet<DiscoveryChecksum> DiscoveryChecksum { get; set; }
        public virtual DbSet<DiscoveryEventStatus> DiscoveryEventStatus { get; set; }
        public virtual DbSet<EventLock> EventLock { get; set; }
        public virtual DbSet<EventStagingCache> EventStagingCache { get; set; }
        public virtual DbSet<EventStagingComment> EventStagingComment { get; set; }
        public virtual DbSet<EventTransition> EventTransition { get; set; }
        public virtual DbSet<JobErrorCount> JobErrorCount { get; set; }
        public virtual DbSet<licensemapping> licensemapping { get; set; }
        public virtual DbSet<licensesql> licensesql { get; set; }
        public virtual DbSet<licensesumBundle> licensesumBundle { get; set; }
        public virtual DbSet<Logon> Logon { get; set; }
        public virtual DbSet<MCVersLang> MCVersLang { get; set; }
        public virtual DbSet<MSDesignation> MSDesignation { get; set; }
        public virtual DbSet<MSStatus> MSStatus { get; set; }
        public virtual DbSet<nqAMTS_BaseJobs> nqAMTS_BaseJobs { get; set; }
        public virtual DbSet<nqAMTS_Jobs> nqAMTS_Jobs { get; set; }
        public virtual DbSet<nqAMTS_JobSchedules> nqAMTS_JobSchedules { get; set; }
        public virtual DbSet<nqAMTS_JobStepParameters> nqAMTS_JobStepParameters { get; set; }
        public virtual DbSet<nqAMTS_JobSteps> nqAMTS_JobSteps { get; set; }
        public virtual DbSet<nqAMTS_Log> nqAMTS_Log { get; set; }
        public virtual DbSet<nqAMTS_LogDetail> nqAMTS_LogDetail { get; set; }
        public virtual DbSet<nqAMTS_Service> nqAMTS_Service { get; set; }
        public virtual DbSet<ParameterOverridesRaw> ParameterOverridesRaw { get; set; }
        public virtual DbSet<PortalJobSummary> PortalJobSummary { get; set; }
        public virtual DbSet<rpObjectDispName> rpObjectDispName { get; set; }
        public virtual DbSet<SExRight> SExRight { get; set; }
        public virtual DbSet<Site> Site { get; set; }
        public virtual DbSet<SRoleKS> SRoleKS { get; set; }
        public virtual DbSet<Ssp> Ssp { get; set; }
        public virtual DbSet<Style> Style { get; set; }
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
        public virtual DbSet<tmpJobObj> tmpJobObj { get; set; }
        public virtual DbSet<tmpMatchingObjList> tmpMatchingObjList { get; set; }
        public virtual DbSet<TmpSJI> TmpSJI { get; set; }
        public virtual DbSet<WebRunningJobForView> WebRunningJobForView { get; set; }
        public virtual DbSet<ArchiveData> ArchiveData { get; set; }
        public virtual DbSet<Data> Data { get; set; }
        public virtual DbSet<KS> KS { get; set; }
        public virtual DbSet<KS_ObjectType> KS_ObjectType { get; set; }
        public virtual DbSet<ObjectProp> ObjectProp { get; set; }
        public virtual DbSet<PortalMasterEventSummary> PortalMasterEventSummary { get; set; }
        public virtual DbSet<PortalSeverityEventSummary> PortalSeverityEventSummary { get; set; }
        public virtual DbSet<VirtualKS> VirtualKS { get; set; }
        public virtual DbSet<VirtualKS_ObjectType> VirtualKS_ObjectType { get; set; }
        public virtual DbSet<vwVirtualKSReconciled> vwVirtualKSReconciled { get; set; }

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
                .HasMany(e => e.ActionBaseScript)
                .WithRequired(e => e.ActionTmpl)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ActionTmpl>()
                .HasMany(e => e.ActionParentProperty)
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

            modelBuilder.Entity<BaseKS>()
                .Property(e => e.tStamp)
                .IsFixedLength();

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
                .HasMany(e => e.DataLogon)
                .WithRequired(e => e.DataHeader)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DPL_AppDetectResult>()
                .Property(e => e.Result)
                .IsFixedLength();

            modelBuilder.Entity<DPL_AppDetectResult>()
                .Property(e => e.tStamp)
                .IsFixedLength();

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
                .WithRequired(e => e.Event)
                .WillCascadeOnDelete();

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

            modelBuilder.Entity<HealthCheckJobsDownForEachMS>()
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
                .HasMany(e => e.ActionTmpl)
                .WithRequired(e => e.Job)
                .HasForeignKey(e => e.OwnerJobID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Job>()
                .HasMany(e => e.EventTransition)
                .WithOptional(e => e.Job)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Job>()
                .HasMany(e => e.JobObject)
                .WithRequired(e => e.Job)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Job>()
                .HasMany(e => e.ParentJobProperty)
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
                .HasMany(e => e.MProperty)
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
                .HasMany(e => e.MProperty)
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
                .HasMany(e => e.JobObject)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.RootSrvObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.JobObject1)
                .WithRequired(e => e.Object1)
                .HasForeignKey(e => e.TargetObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.KPW)
                .WithOptional(e => e.Object)
                .HasForeignKey(e => e.MachineObjID);

            modelBuilder.Entity<Object>()
                .HasOptional(e => e.machineinfo)
                .WithRequired(e => e.Object);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.MCVersLang)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MCMachineObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.ServerGroup)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.SGObjID);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.SGMember)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MemberObjID);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.ViewMember)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MemberObjID);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.SExRight)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.MachineObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.timezone)
                .WithRequired(e => e.Object)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.Views)
                .WithRequired(e => e.Object)
                .HasForeignKey(e => e.RootObjID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Object>()
                .HasMany(e => e.ViewServerObject)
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
                .HasMany(e => e.Object)
                .WithRequired(e => e.ObjectType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ObjectType20>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverrides>()
                .Property(e => e.actionkp)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverrides>()
                .Property(e => e.ksname)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverrides>()
                .Property(e => e.valuestamp)
                .IsFixedLength();

            modelBuilder.Entity<ParameterOverrides>()
                .Property(e => e.ksgname)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverrides>()
                .Property(e => e.rowstamp)
                .IsFixedLength();

            modelBuilder.Entity<ParentJobProperty>()
                .HasMany(e => e.ParentJobScript)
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

            modelBuilder.Entity<Props>()
                .Property(e => e.ReservedVarchar)
                .IsUnicode(false);

            modelBuilder.Entity<Props>()
                .HasMany(e => e.ActionParentProperty)
                .WithRequired(e => e.Props)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<QLogonoffHistory>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<Rules>()
                .HasMany(e => e.Query)
                .WithRequired(e => e.Rules)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .Property(e => e.RoleName)
                .IsUnicode(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SExRight)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SRoleRight)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SRoleView)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SUser)
                .WithRequired(e => e.SRole)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SRole>()
                .HasMany(e => e.SUserRole)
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

            modelBuilder.Entity<Views>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Views>()
                .Property(e => e.ViewType)
                .IsUnicode(false);

            modelBuilder.Entity<Views>()
                .HasMany(e => e.Query)
                .WithRequired(e => e.Views)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Views>()
                .HasMany(e => e.SRoleView)
                .WithRequired(e => e.Views)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Views>()
                .HasOptional(e => e.CC_ViewWithServerMembershipChange)
                .WithRequired(e => e.Views)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Views>()
                .HasMany(e => e.ViewServerObject)
                .WithRequired(e => e.Views)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<VirtualJob>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Agent_IPAddress>()
                .Property(e => e.Agent_IP)
                .IsUnicode(false);

            modelBuilder.Entity<AMComponents>()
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

            modelBuilder.Entity<CC_CMMGLastRetrievalTimeProfile>()
                .Property(e => e.ApplicationName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_CMMGLastRetrievalTimeProfile>()
                .Property(e => e.UserName)
                .IsUnicode(false);

            modelBuilder.Entity<CC_FetchTrace>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<CC_MPropertyValue_temp>()
                .Property(e => e.RowStamp)
                .IsFixedLength();

            modelBuilder.Entity<CC_OCDeletedMGMember>()
                .Property(e => e.RemovedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CC_TempTxtFiller>()
                .Property(e => e.TextField)
                .IsUnicode(false);

            modelBuilder.Entity<CustomActionSchedule>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180410>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180410>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180411>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180411>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180412>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180412>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180413>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180413>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180414>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180414>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180415>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180415>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180416>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180416>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180417>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180417>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180418>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180418>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180419>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180419>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180420>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180420>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180421>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180421>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180422>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180422>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180423>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180423>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180424>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180424>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180425>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180425>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180426>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180426>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180427>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180427>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180428>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180428>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180429>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180429>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180430>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180430>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180501>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180501>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180502>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180502>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180503>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180503>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180504>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180504>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180505>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180505>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180506>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180506>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180507>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180507>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180508>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180508>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180509>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180509>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180510>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180510>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180511>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180511>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180512>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180512>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180513>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180513>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180514>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180514>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180515>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180515>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180516>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180516>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180517>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data_20180517>()
                .Property(e => e.Detaillong)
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

            modelBuilder.Entity<DiscoveryEventStatus>()
                .Property(e => e.AgentName)
                .IsUnicode(false);

            modelBuilder.Entity<DiscoveryEventStatus>()
                .Property(e => e.ViewName)
                .IsUnicode(false);

            modelBuilder.Entity<EventStagingCache>()
                .Property(e => e.tStamp)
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

            modelBuilder.Entity<nqAMTS_Service>()
                .Property(e => e.MachineName)
                .IsUnicode(false);

            modelBuilder.Entity<nqAMTS_Service>()
                .Property(e => e.FQDNName)
                .IsUnicode(false);

            modelBuilder.Entity<nqAMTS_Service>()
                .Property(e => e.Version)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverridesRaw>()
                .Property(e => e.ksname)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterOverridesRaw>()
                .Property(e => e.ksgname)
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

            modelBuilder.Entity<SRoleKS>()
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

            modelBuilder.Entity<ArchiveData>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<ArchiveData>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<Data>()
                .Property(e => e.Detailshort)
                .IsUnicode(false);

            modelBuilder.Entity<Data>()
                .Property(e => e.Detaillong)
                .IsUnicode(false);

            modelBuilder.Entity<KS>()
                .Property(e => e.tStamp)
                .IsFixedLength();

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.Format)
                .IsUnicode(false);

            modelBuilder.Entity<ObjectProp>()
                .Property(e => e.ValueStr)
                .IsUnicode(false);

            modelBuilder.Entity<VirtualKS>()
                .Property(e => e.tStamp)
                .IsFixedLength();
        }
    }
}
