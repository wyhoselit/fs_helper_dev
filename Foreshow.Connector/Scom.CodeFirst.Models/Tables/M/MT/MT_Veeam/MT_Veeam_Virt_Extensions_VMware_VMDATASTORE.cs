namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMDATASTORE")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMDATASTORE
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string custom3_63BBD467_4929_2587_1E8A_0A42B661CABA { get; set; }

        [StringLength(256)]
        public string datacenterName_FB66B07C_411D_C61B_FBD5_9AC095605025 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string taskPath_FC792BC2_E3E2_F366_7CF3_4810F1305A31 { get; set; }

        public double? diskSize_846CC1C8_532C_0AC2_F810_7C728240F00E { get; set; }

        [StringLength(256)]
        public string storagePod_0A7CCC5C_6C88_A1A6_4FE0_8514A32BE61B { get; set; }

        [Required]
        [StringLength(256)]
        public string id_343EE437_43AD_0B48_FB82_80D4A79D2C64 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string vCenterName_DAE41853_811F_6AA8_1035_7D0908B895B0 { get; set; }

        [StringLength(256)]
        public string custom2_751E8E9A_B5E7_1072_0240_5F33EE1E9543 { get; set; }

        [StringLength(256)]
        public string folderName_954DA2A5_AF28_56C7_3A52_E5E54E44DC6C { get; set; }

        [StringLength(256)]
        public string sdrs_D2CA0D9E_66A3_59E1_62A1_42F1CD8A2028 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string fsType_FC5F0E0D_4EAD_E7A7_82EB_C2CB862EA2CE { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string sioc_A2F69E76_F5BF_7D61_15A5_6A61B5EA98FD { get; set; }

        [StringLength(256)]
        public string custom1_A397298B_BF82_4FDD_AA03_A03A1D0AA262 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
