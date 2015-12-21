namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$NetworkAdapter")]
    public partial class MT_System_NetworkManagement_NetworkAdapter
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ConnectionType_11F3E366_768F_B9B2_981B_D76E3134BFF9 { get; set; }

        [StringLength(256)]
        public string Mode_FF09B78B_0073_E3B1_65F2_9AFB7C4DDB64 { get; set; }

        [StringLength(256)]
        public string InterfaceAlias_2035543B_5D9B_0F67_CFFB_A88CFA5FECF4 { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_56E2F5F2_6ADC_E2CB_47A7_6E05FC1E614B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? MaxTransferUnit_A9729253_9250_0A7A_2861_108AC35A3466 { get; set; }

        public double? MaxSpeed_52CDACE5_DDB8_8E57_9652_EE3D8E7EDDF3 { get; set; }

        [StringLength(256)]
        public string Index_4BE271B0_C7B6_0F7F_C353_EBF953814EC1 { get; set; }

        [StringLength(256)]
        public string Type_04643D19_CF43_9BA0_9061_415EEBDDA965 { get; set; }

        public bool? IsConnector_AA43610E_FBCB_C623_7C0D_DBFD9E958EC0 { get; set; }

        public int? Mib2IfType_21173373_B321_8F94_50AC_0AB67AD5EDBF { get; set; }

        [StringLength(256)]
        public string DuplexMode_0620ED44_A0A7_0FB3_9EA1_0CA4541F0633 { get; set; }

        [StringLength(256)]
        public string DuplexSource_BE3BEF00_E52F_F459_96A6_80E40EAD4AA0 { get; set; }

        [StringLength(256)]
        public string Description_320F05C1_078A_56E4_E9D4_66B7BE15995B { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(38)]
        public string InterfaceNumber_43A7A034_C295_70A1_DDCB_D2804DF4749F { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
