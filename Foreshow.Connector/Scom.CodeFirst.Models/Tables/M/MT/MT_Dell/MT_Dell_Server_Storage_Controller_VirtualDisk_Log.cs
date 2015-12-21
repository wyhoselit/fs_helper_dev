namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$VirtualDisk_Log")]
    public partial class MT_Dell_Server_Storage_Controller_VirtualDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Name_BBE9B7B4_85CC_37AF_16D4_1A7B32E24929 { get; set; }

        [StringLength(256)]
        public string Post_Name_BBE9B7B4_85CC_37AF_16D4_1A7B32E24929 { get; set; }

        [StringLength(256)]
        public string Pre_Cachecade_1724FFD6_D2DE_8FA7_18EC_26E6550FDF34 { get; set; }

        [StringLength(256)]
        public string Post_Cachecade_1724FFD6_D2DE_8FA7_18EC_26E6550FDF34 { get; set; }

        [StringLength(256)]
        public string Pre_Layout_CCEE9C04_674E_C44B_8632_A964E081EE85 { get; set; }

        [StringLength(256)]
        public string Post_Layout_CCEE9C04_674E_C44B_8632_A964E081EE85 { get; set; }

        [StringLength(256)]
        public string Pre_WritePolicy_0905A017_49C9_8EFD_7578_10FBC76A85A7 { get; set; }

        [StringLength(256)]
        public string Post_WritePolicy_0905A017_49C9_8EFD_7578_10FBC76A85A7 { get; set; }

        [StringLength(256)]
        public string Pre_Type_460BDDEB_385F_D0BD_4397_E0606720A6B2 { get; set; }

        [StringLength(256)]
        public string Post_Type_460BDDEB_385F_D0BD_4397_E0606720A6B2 { get; set; }

        [StringLength(256)]
        public string Pre_Size_13CA3128_B9CA_DABA_46EC_4D91D5465019 { get; set; }

        [StringLength(256)]
        public string Post_Size_13CA3128_B9CA_DABA_46EC_4D91D5465019 { get; set; }

        [StringLength(256)]
        public string Pre_StripeElementSize_068AEA0B_C1B0_10BA_1B17_C2A4CAEBC911 { get; set; }

        [StringLength(256)]
        public string Post_StripeElementSize_068AEA0B_C1B0_10BA_1B17_C2A4CAEBC911 { get; set; }

        [StringLength(256)]
        public string Pre_ReadPolicy_0BF897C1_60D8_A295_CE6D_42E862C44DF1 { get; set; }

        [StringLength(256)]
        public string Post_ReadPolicy_0BF897C1_60D8_A295_CE6D_42E862C44DF1 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_CachePolicy_31161D0E_E5F6_BE66_C48E_6C8B4EF4293B { get; set; }

        [StringLength(256)]
        public string Post_CachePolicy_31161D0E_E5F6_BE66_C48E_6C8B4EF4293B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_ID_67AAC223_F198_5A8B_686B_E38697F87F47 { get; set; }

        [StringLength(256)]
        public string Post_ID_67AAC223_F198_5A8B_686B_E38697F87F47 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_MediaType_5340213D_402C_0C02_E210_218B1918F053 { get; set; }

        [StringLength(256)]
        public string Post_MediaType_5340213D_402C_0C02_E210_218B1918F053 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
