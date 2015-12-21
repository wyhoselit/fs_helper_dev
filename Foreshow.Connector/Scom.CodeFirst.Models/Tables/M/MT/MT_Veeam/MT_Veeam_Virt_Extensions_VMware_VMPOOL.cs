namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMPOOL")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMPOOL
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string cpuAllocation_4201F635_6E3E_0AF7_BC15_1159EA1C084F { get; set; }

        [StringLength(256)]
        public string cpuLimit_3FC08297_83F7_3392_999F_B399FB8CCC78 { get; set; }

        [StringLength(256)]
        public string memoryLimit_7DAB96A7_E223_1A2C_AD79_EE679AB1C73A { get; set; }

        [StringLength(256)]
        public string memoryShares_31F41C8E_FB53_BB21_AC19_B00C9CD7B686 { get; set; }

        [StringLength(256)]
        public string datacenterName_335C6C9E_E606_AA10_1037_A4C9A4369271 { get; set; }

        public int? cpuShares_7EAF99EE_0E42_AF0B_3FD5_CE2AD314327C { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string custom3_E53FFA65_E5F2_33E5_6B82_8D56C99D9907 { get; set; }

        [StringLength(256)]
        public string memoryAllocation_12F16776_1976_1B36_048D_FE33E6F5138D { get; set; }

        public int? memoryReservation_9644286F_6F93_71FA_AACE_C6B899325A59 { get; set; }

        [StringLength(256)]
        public string parentContainer_6A4A890C_BEE1_E579_64CB_62EC5454B705 { get; set; }

        [StringLength(256)]
        public string clusterId_53BAFCD7_C286_4C8D_237E_172050AFE26E { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Required]
        [StringLength(256)]
        public string id_9ED11C99_71D6_F08B_98C8_9173976B718B { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public int? cpuReservation_E174398D_648A_7376_D974_085D7871CF3C { get; set; }

        [StringLength(256)]
        public string vCenterName_7D0C5F56_6ACD_85F7_08C8_2037A494CE3C { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
