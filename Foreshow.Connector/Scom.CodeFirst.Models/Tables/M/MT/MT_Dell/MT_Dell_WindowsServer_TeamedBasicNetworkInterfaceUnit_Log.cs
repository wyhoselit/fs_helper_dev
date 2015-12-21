namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$TeamedBasicNetworkInterfaceUnit_Log")]
    public partial class MT_Dell_WindowsServer_TeamedBasicNetworkInterfaceUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Description_3D37AB28_BA8F_534B_DEDF_3FA388641E5F { get; set; }

        [StringLength(256)]
        public string Post_Description_3D37AB28_BA8F_534B_DEDF_3FA388641E5F { get; set; }

        [StringLength(256)]
        public string Pre_MACAddress_467D65C3_A623_3CEF_11ED_E464F45696C6 { get; set; }

        [StringLength(256)]
        public string Post_MACAddress_467D65C3_A623_3CEF_11ED_E464F45696C6 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_DACCDE27_7521_E2DF_7179_7C0A4C82A25C { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_DACCDE27_7521_E2DF_7179_7C0A4C82A25C { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_6F2D9479_6217_D446_06C0_BD4477249346 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_6F2D9479_6217_D446_06C0_BD4477249346 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_AdapterType_3A606E75_149F_A873_4FCB_CECD135AF982 { get; set; }

        [StringLength(256)]
        public string Post_AdapterType_3A606E75_149F_A873_4FCB_CECD135AF982 { get; set; }

        [StringLength(256)]
        public string Pre_NetConnectionID_3A579055_AD8C_6FC9_6172_1FAB97F28CA8 { get; set; }

        [StringLength(256)]
        public string Post_NetConnectionID_3A579055_AD8C_6FC9_6172_1FAB97F28CA8 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_DC05293D_4539_4432_9A9B_0F6600165399 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_DC05293D_4539_4432_9A9B_0F6600165399 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
