namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_HealthService
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? RequestCompression { get; set; }

        public int? MaximumSizeOfAllTransferredFiles { get; set; }

        public int? Port { get; set; }

        [StringLength(256)]
        public string ThirdPartyAuthenticationUri { get; set; }

        public bool? IsRHS { get; set; }

        public DateTime? InstallTime { get; set; }

        public bool? HeartbeatEnabled { get; set; }

        public bool? CreateListener { get; set; }

        public bool? InitiatesConnectionToParent { get; set; }

        public int? MaximumQueueSize { get; set; }

        [StringLength(256)]
        public string PatchList { get; set; }

        public bool? IsManuallyInstalled { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? IsAgent { get; set; }

        [StringLength(256)]
        public string AuthenticationName { get; set; }

        public bool? ActiveDirectoryManaged { get; set; }

        [StringLength(256)]
        public string Version { get; set; }

        [StringLength(256)]
        public string InstalledBy { get; set; }

        [StringLength(256)]
        public string ActionAccountIdentity { get; set; }

        public bool? ProxyingEnabled { get; set; }

        public int? HeartbeatInterval { get; set; }

        public bool? IsGateway { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Protocol { get; set; }

        public bool? IsManagementServer { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
