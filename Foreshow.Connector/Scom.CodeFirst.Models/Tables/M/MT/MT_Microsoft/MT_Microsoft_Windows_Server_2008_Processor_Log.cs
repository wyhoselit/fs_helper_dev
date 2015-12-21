namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$Processor_Log")]
    public partial class MT_Microsoft_Windows_Server_2008_Processor_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_DataWidth_21878C22_48E2_1407_F5B4_CF68030D1728 { get; set; }

        [StringLength(256)]
        public string Post_DataWidth_21878C22_48E2_1407_F5B4_CF68030D1728 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_PerfmonInstance_D9F24F7F_5F69_3957_C3FA_83E52FA2B9FC { get; set; }

        [StringLength(256)]
        public string Post_PerfmonInstance_D9F24F7F_5F69_3957_C3FA_83E52FA2B9FC { get; set; }

        [StringLength(256)]
        public string Pre_Speed_63FCC508_C266_B5BD_D85F_B869060D02AC { get; set; }

        [StringLength(256)]
        public string Post_Speed_63FCC508_C266_B5BD_D85F_B869060D02AC { get; set; }

        [StringLength(256)]
        public string Pre_PCache_C850609B_66A9_C097_4BD6_50B8868DD766 { get; set; }

        [StringLength(256)]
        public string Post_PCache_C850609B_66A9_C097_4BD6_50B8868DD766 { get; set; }

        [StringLength(256)]
        public string Pre_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Post_Description_73629F4A_6999_08C0_A5CC_D5A6AC1BFC87 { get; set; }

        [StringLength(256)]
        public string Pre_Type_3DB40B9D_F976_57F6_1151_D29CDDCCF213 { get; set; }

        [StringLength(256)]
        public string Post_Type_3DB40B9D_F976_57F6_1151_D29CDDCCF213 { get; set; }

        [StringLength(256)]
        public string Pre_CPUKey_01D7EA09_C2C3_9A37_E4B5_0BD808CC5127 { get; set; }

        [StringLength(256)]
        public string Post_CPUKey_01D7EA09_C2C3_9A37_E4B5_0BD808CC5127 { get; set; }

        [StringLength(256)]
        public string Pre_Version_FFCB5B03_1D64_AEB2_825C_A634720A50E8 { get; set; }

        [StringLength(256)]
        public string Post_Version_FFCB5B03_1D64_AEB2_825C_A634720A50E8 { get; set; }

        [StringLength(256)]
        public string Pre_BrandId_4D2D1F0F_6EF5_3F6D_4F6D_147893CBABBF { get; set; }

        [StringLength(256)]
        public string Post_BrandId_4D2D1F0F_6EF5_3F6D_4F6D_147893CBABBF { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_94B9446C_BDCE_D07F_D22A_5635D701A54C { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_94B9446C_BDCE_D07F_D22A_5635D701A54C { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_DF2FF114_783D_E8EC_DC76_0FC98EF70DB4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_MaxClockSpeed_A6D24082_7396_9EEA_B402_42068E3CB443 { get; set; }

        [StringLength(256)]
        public string Post_MaxClockSpeed_A6D24082_7396_9EEA_B402_42068E3CB443 { get; set; }

        [StringLength(256)]
        public string Pre_Family_F43AEAC5_0D7F_4BD3_18A5_19E8EEF1D751 { get; set; }

        [StringLength(256)]
        public string Post_Family_F43AEAC5_0D7F_4BD3_18A5_19E8EEF1D751 { get; set; }

        [StringLength(256)]
        public string Pre_Revision_A9A91540_E675_991A_CB6E_98D778D4397D { get; set; }

        [StringLength(256)]
        public string Post_Revision_A9A91540_E675_991A_CB6E_98D778D4397D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_IsMobile_D0B9C870_5A26_6EEA_0164_27DE27D794B9 { get; set; }

        public bool? Post_IsMobile_D0B9C870_5A26_6EEA_0164_27DE27D794B9 { get; set; }

        [StringLength(256)]
        public string Pre_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        [StringLength(256)]
        public string Post_Name_4C76A76A_1C63_4F95_77AD_13CCC16904C2 { get; set; }

        public bool? Pre_IsMulticore_8AB9F307_1D4D_7C05_E698_0C812452AB21 { get; set; }

        public bool? Post_IsMulticore_8AB9F307_1D4D_7C05_E698_0C812452AB21 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
