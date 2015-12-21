namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMHOST_Log")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMHOST_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_systemManufacturer_3155960D_11E9_0F0B_CD46_F7E891C3AC15 { get; set; }

        [StringLength(256)]
        public string Post_systemManufacturer_3155960D_11E9_0F0B_CD46_F7E891C3AC15 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_monitoringGroup_F2FAEE09_FF46_BDAA_A015_6D8F8EEEF1EA { get; set; }

        [StringLength(256)]
        public string Post_monitoringGroup_F2FAEE09_FF46_BDAA_A015_6D8F8EEEF1EA { get; set; }

        public int? Pre_cpuPkgs_410E8D58_97EC_4487_C052_7F287F4549CB { get; set; }

        public int? Post_cpuPkgs_410E8D58_97EC_4487_C052_7F287F4549CB { get; set; }

        [StringLength(256)]
        public string Pre_bmcIp_7A116C9C_188D_9B71_3FF2_714A1849595F { get; set; }

        [StringLength(256)]
        public string Post_bmcIp_7A116C9C_188D_9B71_3FF2_714A1849595F { get; set; }

        [StringLength(256)]
        public string Pre_TaskPath_068767A8_0464_99C3_9852_69252EAA6BCD { get; set; }

        [StringLength(256)]
        public string Post_TaskPath_068767A8_0464_99C3_9852_69252EAA6BCD { get; set; }

        [StringLength(256)]
        public string Pre_datacenterName_534D31D4_7564_C63A_96F5_0E70DD067E48 { get; set; }

        [StringLength(256)]
        public string Post_datacenterName_534D31D4_7564_C63A_96F5_0E70DD067E48 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_systemModel_D6EF31E5_BF56_2A6E_4E68_10CB10AE195B { get; set; }

        [StringLength(256)]
        public string Post_systemModel_D6EF31E5_BF56_2A6E_4E68_10CB10AE195B { get; set; }

        [StringLength(256)]
        public string Pre_vmwareVersion_DBD398F3_D4F9_129F_1D5A_901A38DC65A6 { get; set; }

        [StringLength(256)]
        public string Post_vmwareVersion_DBD398F3_D4F9_129F_1D5A_901A38DC65A6 { get; set; }

        public int? Pre_cpuCores_94A85D97_CCD2_FC2E_7246_E870122661B2 { get; set; }

        public int? Post_cpuCores_94A85D97_CCD2_FC2E_7246_E870122661B2 { get; set; }

        [StringLength(256)]
        public string Pre_cpuModel_AA5F54B8_E17F_DC85_82C2_1696EE52E974 { get; set; }

        [StringLength(256)]
        public string Post_cpuModel_AA5F54B8_E17F_DC85_82C2_1696EE52E974 { get; set; }

        [StringLength(256)]
        public string Pre_systemBIOS_3B5425FB_0E24_676D_C91B_3BAC96AA881D { get; set; }

        [StringLength(256)]
        public string Post_systemBIOS_3B5425FB_0E24_676D_C91B_3BAC96AA881D { get; set; }

        [StringLength(256)]
        public string Pre_id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }

        [StringLength(256)]
        public string Post_id_4D1CE244_A8BA_1D94_DC25_353747C848FE { get; set; }

        [StringLength(256)]
        public string Pre_custom2_F43FD405_6DDB_757A_6C28_288378FB8738 { get; set; }

        [StringLength(256)]
        public string Post_custom2_F43FD405_6DDB_757A_6C28_288378FB8738 { get; set; }

        public double? Pre_cpuTotal_F5D42D04_DFFE_BA9F_0E5E_AC8F0EFD9AEE { get; set; }

        public double? Post_cpuTotal_F5D42D04_DFFE_BA9F_0E5E_AC8F0EFD9AEE { get; set; }

        [StringLength(256)]
        public string Pre_nworksCollector_839AD2C0_7720_BE8E_C2AA_A3CE33E3A6D8 { get; set; }

        [StringLength(256)]
        public string Post_nworksCollector_839AD2C0_7720_BE8E_C2AA_A3CE33E3A6D8 { get; set; }

        [StringLength(256)]
        public string Pre_clusterName_071D8D66_14D6_4FE2_6AA4_75115E377909 { get; set; }

        [StringLength(256)]
        public string Post_clusterName_071D8D66_14D6_4FE2_6AA4_75115E377909 { get; set; }

        [StringLength(256)]
        public string Pre_custom1_D9D457C9_6E69_B549_BE32_20BA2631F229 { get; set; }

        [StringLength(256)]
        public string Post_custom1_D9D457C9_6E69_B549_BE32_20BA2631F229 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public double? Pre_memoryTotalMem_7F8278E3_72CC_90D7_DC45_DD82CFB8668F { get; set; }

        public double? Post_memoryTotalMem_7F8278E3_72CC_90D7_DC45_DD82CFB8668F { get; set; }

        [StringLength(256)]
        public string Pre_vCenterName_D22BD514_C2B1_4151_86B9_8F7CD703C479 { get; set; }

        [StringLength(256)]
        public string Post_vCenterName_D22BD514_C2B1_4151_86B9_8F7CD703C479 { get; set; }

        [StringLength(256)]
        public string Pre_systemSN_0BB71558_503F_A51C_B437_295ECEE4DCC5 { get; set; }

        [StringLength(256)]
        public string Post_systemSN_0BB71558_503F_A51C_B437_295ECEE4DCC5 { get; set; }

        [StringLength(256)]
        public string Pre_custom3_7E1F7B52_E4D7_9E78_FCC5_6F7D7D3F6B58 { get; set; }

        [StringLength(256)]
        public string Post_custom3_7E1F7B52_E4D7_9E78_FCC5_6F7D7D3F6B58 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
