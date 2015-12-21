namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMDVSWITCH")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMDVSWITCH
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string folderName_F4AAE9BC_4120_D363_9456_3C97B70CDD06 { get; set; }

        [StringLength(256)]
        public string custom3_58631461_0AA5_410B_492E_9A8D558E3258 { get; set; }

        public int? numPorts_8768DBF6_F305_9CE8_6998_E7CB5A0FBEF5 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string manufacturer_8FF61D0E_ED60_1EF7_9E71_AD92C282AC88 { get; set; }

        [StringLength(256)]
        public string networkIOControl_2A644064_4AC7_BEF3_BBDC_2E7EDABC0D0A { get; set; }

        [Required]
        [StringLength(256)]
        public string id_ACD1237C_EDE5_BF5E_B2C2_072ADC1D823E { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string vCenterName_3C4298EF_14CB_9207_E6A4_DECFDE002B3A { get; set; }

        [StringLength(256)]
        public string faultToleranceLogging_65F6EC89_C7D2_DCC6_C6BA_2B7F3CDFD7A9 { get; set; }

        public int? uplinkNumPorts_513DBC9D_2FFA_C9D2_4C19_15F86C10F957 { get; set; }

        [StringLength(256)]
        public string datacenterName_A1D9B7E9_B56D_DD78_CFC3_24E42562335D { get; set; }

        [StringLength(256)]
        public string directPathIOControl_048CA8C6_3FAE_6086_F285_6C928EB306DE { get; set; }

        [StringLength(256)]
        public string version_DF53009C_DE71_E584_5DEC_632097C84368 { get; set; }

        [StringLength(256)]
        public string vMotion_D109E8A0_9877_34C8_A70F_AA7F1248E567 { get; set; }

        [StringLength(256)]
        public string managementTraffic_51DD0693_A154_D733_1365_1DDEA912D986 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
