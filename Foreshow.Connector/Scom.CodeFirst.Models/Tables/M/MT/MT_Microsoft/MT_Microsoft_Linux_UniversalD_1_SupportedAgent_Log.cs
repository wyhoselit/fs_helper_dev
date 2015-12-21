namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Linux$UniversalD$1$SupportedAgent_Log")]
    public partial class MT_Microsoft_Linux_UniversalD_1_SupportedAgent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_OS_6349514B_7EEB_DE04_C50C_285A00EE00B8 { get; set; }

        [StringLength(256)]
        public string Post_OS_6349514B_7EEB_DE04_C50C_285A00EE00B8 { get; set; }

        [StringLength(256)]
        public string Pre_Ext_49586051_5131_BC7B_5134_DBA8D3703A63 { get; set; }

        [StringLength(256)]
        public string Post_Ext_49586051_5131_BC7B_5134_DBA8D3703A63 { get; set; }

        [StringLength(256)]
        public string Pre_ArchKitName_7BEA6A26_0156_BEFD_A8A8_3FDA01BD4214 { get; set; }

        [StringLength(256)]
        public string Post_ArchKitName_7BEA6A26_0156_BEFD_A8A8_3FDA01BD4214 { get; set; }

        [StringLength(256)]
        public string Pre_ArchFriendly_EDFB7C8B_06AD_A29D_AEE6_C3635F1DE91D { get; set; }

        [StringLength(256)]
        public string Post_ArchFriendly_EDFB7C8B_06AD_A29D_AEE6_C3635F1DE91D { get; set; }

        [StringLength(256)]
        public string Pre_ComputerType_E0391E82_5CE2_7326_58E0_906B5FC9C16C { get; set; }

        [StringLength(256)]
        public string Post_ComputerType_E0391E82_5CE2_7326_58E0_906B5FC9C16C { get; set; }

        [StringLength(256)]
        public string Pre_Build_F5434E54_336E_CFAC_71A6_4E55444513B2 { get; set; }

        [StringLength(256)]
        public string Post_Build_F5434E54_336E_CFAC_71A6_4E55444513B2 { get; set; }

        [StringLength(256)]
        public string Pre_Version_E3743D70_22A1_295B_90DF_435211371C77 { get; set; }

        [StringLength(256)]
        public string Post_Version_E3743D70_22A1_295B_90DF_435211371C77 { get; set; }

        [StringLength(256)]
        public string Pre_TaskVersion_EA0A793B_0ABF_51B5_FAB7_3BBD2176253C { get; set; }

        [StringLength(256)]
        public string Post_TaskVersion_EA0A793B_0ABF_51B5_FAB7_3BBD2176253C { get; set; }

        [StringLength(256)]
        public string Pre_Arch_9310B4BE_6F13_04E4_B752_DAFF25CD821E { get; set; }

        [StringLength(256)]
        public string Post_Arch_9310B4BE_6F13_04E4_B752_DAFF25CD821E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_MinVersion_278A3E44_3E19_3987_234F_13BA82CDC1A3 { get; set; }

        [StringLength(256)]
        public string Post_MinVersion_278A3E44_3E19_3987_234F_13BA82CDC1A3 { get; set; }

        [StringLength(256)]
        public string Pre_UnixOS_B17E3389_C578_D855_E65A_909E94D87C00 { get; set; }

        [StringLength(256)]
        public string Post_UnixOS_B17E3389_C578_D855_E65A_909E94D87C00 { get; set; }

        [StringLength(256)]
        public string Pre_KitOSVersion_301D8386_FD22_B267_8770_03D01436D1DB { get; set; }

        [StringLength(256)]
        public string Post_KitOSVersion_301D8386_FD22_B267_8770_03D01436D1DB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
