namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$ModularChassis$DRACMC_Log")]
    public partial class MT_Dell_ModularChassis_DRACMC_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_587AA78C_EAFB_EE0F_16DC_5E283340265C { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_587AA78C_EAFB_EE0F_16DC_5E283340265C { get; set; }

        [StringLength(256)]
        public string Pre_ChassisName_353A9E63_1D3D_96E6_8C24_AF903686279D { get; set; }

        [StringLength(256)]
        public string Post_ChassisName_353A9E63_1D3D_96E6_8C24_AF903686279D { get; set; }

        [StringLength(256)]
        public string Pre_UID_5415F800_E10D_3519_1889_99B9EDD7127D { get; set; }

        [StringLength(256)]
        public string Post_UID_5415F800_E10D_3519_1889_99B9EDD7127D { get; set; }

        [StringLength(256)]
        public string Pre_Version_2FBCF428_5C38_E750_DBA0_09253C0A6845 { get; set; }

        [StringLength(256)]
        public string Post_Version_2FBCF428_5C38_E750_DBA0_09253C0A6845 { get; set; }

        [StringLength(256)]
        public string Pre_ProdName_0EAAD520_75B7_5335_3B6E_1D5B20A7131B { get; set; }

        [StringLength(256)]
        public string Post_ProdName_0EAAD520_75B7_5335_3B6E_1D5B20A7131B { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_858534E7_ACE1_8CB7_E5EC_A9296E64E580 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_858534E7_ACE1_8CB7_E5EC_A9296E64E580 { get; set; }

        [StringLength(256)]
        public string Pre_Description_FCAAADF1_1F21_5F2B_17AE_E753E1CA905C { get; set; }

        [StringLength(256)]
        public string Post_Description_FCAAADF1_1F21_5F2B_17AE_E753E1CA905C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_B9F0B785_9D40_7A67_157F_A0E8F5168EC3 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_B9F0B785_9D40_7A67_157F_A0E8F5168EC3 { get; set; }

        [StringLength(256)]
        public string Pre_IPAddress_7ABBFC86_D55C_2B81_9384_A471535083EA { get; set; }

        [StringLength(256)]
        public string Post_IPAddress_7ABBFC86_D55C_2B81_9384_A471535083EA { get; set; }

        [StringLength(256)]
        public string Pre_OOBURL_35B661BE_05E6_D47D_A79E_8C28D79C482A { get; set; }

        [StringLength(256)]
        public string Post_OOBURL_35B661BE_05E6_D47D_A79E_8C28D79C482A { get; set; }

        [StringLength(256)]
        public string Pre_DeviceKey_7BF0EF40_F1A7_91F0_ED7D_5FE7D0A8B7BF { get; set; }

        [StringLength(256)]
        public string Post_DeviceKey_7BF0EF40_F1A7_91F0_ED7D_5FE7D0A8B7BF { get; set; }

        [StringLength(256)]
        public string Pre_ShortProductName_26E056FD_C4FC_653A_5CA1_621F17FFB248 { get; set; }

        [StringLength(256)]
        public string Post_ShortProductName_26E056FD_C4FC_653A_5CA1_621F17FFB248 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Firmware_0FB1B7D6_16F8_E516_5AC6_8086882C52C8 { get; set; }

        [StringLength(256)]
        public string Post_Firmware_0FB1B7D6_16F8_E516_5AC6_8086882C52C8 { get; set; }

        [StringLength(256)]
        public string Pre_CommunityString_B15613EA_8DC9_C4AD_B456_4985E5C4EE3C { get; set; }

        [StringLength(256)]
        public string Post_CommunityString_B15613EA_8DC9_C4AD_B456_4985E5C4EE3C { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
