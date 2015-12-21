namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_HealthService_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_RequestCompression { get; set; }

        public bool? Post_RequestCompression { get; set; }

        public int? Pre_MaximumSizeOfAllTransferredFiles { get; set; }

        public int? Post_MaximumSizeOfAllTransferredFiles { get; set; }

        public int? Pre_Port { get; set; }

        public int? Post_Port { get; set; }

        [StringLength(256)]
        public string Pre_ThirdPartyAuthenticationUri { get; set; }

        [StringLength(256)]
        public string Post_ThirdPartyAuthenticationUri { get; set; }

        public bool? Pre_IsRHS { get; set; }

        public bool? Post_IsRHS { get; set; }

        public DateTime? Pre_InstallTime { get; set; }

        public DateTime? Post_InstallTime { get; set; }

        public bool? Pre_HeartbeatEnabled { get; set; }

        public bool? Post_HeartbeatEnabled { get; set; }

        public bool? Pre_CreateListener { get; set; }

        public bool? Post_CreateListener { get; set; }

        public bool? Pre_InitiatesConnectionToParent { get; set; }

        public bool? Post_InitiatesConnectionToParent { get; set; }

        public int? Pre_MaximumQueueSize { get; set; }

        public int? Post_MaximumQueueSize { get; set; }

        [StringLength(256)]
        public string Pre_PatchList { get; set; }

        [StringLength(256)]
        public string Post_PatchList { get; set; }

        public bool? Pre_IsManuallyInstalled { get; set; }

        public bool? Post_IsManuallyInstalled { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? Pre_IsAgent { get; set; }

        public bool? Post_IsAgent { get; set; }

        [StringLength(256)]
        public string Pre_AuthenticationName { get; set; }

        [StringLength(256)]
        public string Post_AuthenticationName { get; set; }

        public bool? Pre_ActiveDirectoryManaged { get; set; }

        public bool? Post_ActiveDirectoryManaged { get; set; }

        [StringLength(256)]
        public string Pre_Version { get; set; }

        [StringLength(256)]
        public string Post_Version { get; set; }

        [StringLength(256)]
        public string Pre_InstalledBy { get; set; }

        [StringLength(256)]
        public string Post_InstalledBy { get; set; }

        [StringLength(256)]
        public string Pre_ActionAccountIdentity { get; set; }

        [StringLength(256)]
        public string Post_ActionAccountIdentity { get; set; }

        public bool? Pre_ProxyingEnabled { get; set; }

        public bool? Post_ProxyingEnabled { get; set; }

        public int? Pre_HeartbeatInterval { get; set; }

        public int? Post_HeartbeatInterval { get; set; }

        public bool? Pre_IsGateway { get; set; }

        public bool? Post_IsGateway { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Protocol { get; set; }

        [StringLength(256)]
        public string Post_Protocol { get; set; }

        public bool? Pre_IsManagementServer { get; set; }

        public bool? Post_IsManagementServer { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
