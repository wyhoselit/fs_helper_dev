namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$Server$2008$Processor")]
    public partial class MTV_Microsoft_Windows_Server_2008_Processor
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string DataWidth_21878C22_48E2_1407_F5B4_CF68030D1728 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string PerfmonInstance_D9F24F7F_5F69_3957_C3FA_83E52FA2B9FC { get; set; }

        [StringLength(256)]
        public string Speed_63FCC508_C266_B5BD_D85F_B869060D02AC { get; set; }

        [StringLength(256)]
        public string PCache_C850609B_66A9_C097_4BD6_50B8868DD766 { get; set; }

        [StringLength(256)]
        public string Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Type_3DB40B9D_F976_57F6_1151_D29CDDCCF213 { get; set; }

        [StringLength(256)]
        public string CPUKey_01D7EA09_C2C3_9A37_E4B5_0BD808CC5127 { get; set; }

        [StringLength(256)]
        public string Version_FFCB5B03_1D64_AEB2_825C_A634720A50E8 { get; set; }

        [StringLength(256)]
        public string BrandId_4D2D1F0F_6EF5_3F6D_4F6D_147893CBABBF { get; set; }

        [StringLength(256)]
        public string Manufacturer_94B9446C_BDCE_D07F_D22A_5635D701A54C { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string MaxClockSpeed_A6D24082_7396_9EEA_B402_42068E3CB443 { get; set; }

        [StringLength(256)]
        public string Family_F43AEAC5_0D7F_4BD3_18A5_19E8EEF1D751 { get; set; }

        [StringLength(256)]
        public string Revision_A9A91540_E675_991A_CB6E_98D778D4397D { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? IsMobile_D0B9C870_5A26_6EEA_0164_27DE27D794B9 { get; set; }

        [StringLength(256)]
        public string Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        public bool? IsMulticore_8AB9F307_1D4D_7C05_E698_0C812452AB21 { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
