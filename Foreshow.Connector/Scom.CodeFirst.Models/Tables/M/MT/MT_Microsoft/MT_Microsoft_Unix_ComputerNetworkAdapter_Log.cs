namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Unix$ComputerNetworkAdapter_Log")]
    public partial class MT_Microsoft_Unix_ComputerNetworkAdapter_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(64)]
        public string Pre_MACAddress_BBDEC53A_409C_7DBF_05E9_8CA3A6CE2986 { get; set; }

        [StringLength(64)]
        public string Post_MACAddress_BBDEC53A_409C_7DBF_05E9_8CA3A6CE2986 { get; set; }

        [StringLength(256)]
        public string Pre_IPSubnet_A8CAC2E7_70B3_655F_801D_43AA0B7A73B1 { get; set; }

        [StringLength(256)]
        public string Post_IPSubnet_A8CAC2E7_70B3_655F_801D_43AA0B7A73B1 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_A3CE82EE_1185_B420_356A_009C2316C513 { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_A3CE82EE_1185_B420_356A_009C2316C513 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_49D62F30_C2B0_CC16_D179_3E002D024B29 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_49D62F30_C2B0_CC16_D179_3E002D024B29 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
