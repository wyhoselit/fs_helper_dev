namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetworkAdapter_Log")]
    public partial class MT_System_NetworkManagement_NetworkAdapter_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ConnectionType_11F3E366_768F_B9B2_981B_D76E3134BFF9 { get; set; }

        [StringLength(256)]
        public string Post_ConnectionType_11F3E366_768F_B9B2_981B_D76E3134BFF9 { get; set; }

        [StringLength(256)]
        public string Pre_Mode_FF09B78B_0073_E3B1_65F2_9AFB7C4DDB64 { get; set; }

        [StringLength(256)]
        public string Post_Mode_FF09B78B_0073_E3B1_65F2_9AFB7C4DDB64 { get; set; }

        [StringLength(256)]
        public string Pre_InterfaceAlias_2035543B_5D9B_0F67_CFFB_A88CFA5FECF4 { get; set; }

        [StringLength(256)]
        public string Post_InterfaceAlias_2035543B_5D9B_0F67_CFFB_A88CFA5FECF4 { get; set; }

        [StringLength(256)]
        public string Pre_Key_56E2F5F2_6ADC_E2CB_47A7_6E05FC1E614B { get; set; }

        [StringLength(256)]
        public string Post_Key_56E2F5F2_6ADC_E2CB_47A7_6E05FC1E614B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_MaxTransferUnit_A9729253_9250_0A7A_2861_108AC35A3466 { get; set; }

        public int? Post_MaxTransferUnit_A9729253_9250_0A7A_2861_108AC35A3466 { get; set; }

        public double? Pre_MaxSpeed_52CDACE5_DDB8_8E57_9652_EE3D8E7EDDF3 { get; set; }

        public double? Post_MaxSpeed_52CDACE5_DDB8_8E57_9652_EE3D8E7EDDF3 { get; set; }

        [StringLength(256)]
        public string Pre_Index_4BE271B0_C7B6_0F7F_C353_EBF953814EC1 { get; set; }

        [StringLength(256)]
        public string Post_Index_4BE271B0_C7B6_0F7F_C353_EBF953814EC1 { get; set; }

        [StringLength(256)]
        public string Pre_Type_04643D19_CF43_9BA0_9061_415EEBDDA965 { get; set; }

        [StringLength(256)]
        public string Post_Type_04643D19_CF43_9BA0_9061_415EEBDDA965 { get; set; }

        public bool? Pre_IsConnector_AA43610E_FBCB_C623_7C0D_DBFD9E958EC0 { get; set; }

        public bool? Post_IsConnector_AA43610E_FBCB_C623_7C0D_DBFD9E958EC0 { get; set; }

        public int? Pre_Mib2IfType_21173373_B321_8F94_50AC_0AB67AD5EDBF { get; set; }

        public int? Post_Mib2IfType_21173373_B321_8F94_50AC_0AB67AD5EDBF { get; set; }

        [StringLength(256)]
        public string Pre_DuplexMode_0620ED44_A0A7_0FB3_9EA1_0CA4541F0633 { get; set; }

        [StringLength(256)]
        public string Post_DuplexMode_0620ED44_A0A7_0FB3_9EA1_0CA4541F0633 { get; set; }

        [StringLength(256)]
        public string Pre_DuplexSource_BE3BEF00_E52F_F459_96A6_80E40EAD4AA0 { get; set; }

        [StringLength(256)]
        public string Post_DuplexSource_BE3BEF00_E52F_F459_96A6_80E40EAD4AA0 { get; set; }

        [StringLength(256)]
        public string Pre_Description_320F05C1_078A_56E4_E9D4_66B7BE15995B { get; set; }

        [StringLength(256)]
        public string Post_Description_320F05C1_078A_56E4_E9D4_66B7BE15995B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(38)]
        public string Pre_InterfaceNumber_43A7A034_C295_70A1_DDCB_D2804DF4749F { get; set; }

        [StringLength(38)]
        public string Post_InterfaceNumber_43A7A034_C295_70A1_DDCB_D2804DF4749F { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
