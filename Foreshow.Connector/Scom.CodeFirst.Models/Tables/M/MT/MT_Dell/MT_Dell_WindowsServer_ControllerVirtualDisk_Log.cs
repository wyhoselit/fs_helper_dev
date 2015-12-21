namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$ControllerVirtualDisk_Log")]
    public partial class MT_Dell_WindowsServer_ControllerVirtualDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_WritePolicy_EDA92BEE_2CCE_00B6_D90C_59820D8E2AC5 { get; set; }

        [StringLength(256)]
        public string Post_WritePolicy_EDA92BEE_2CCE_00B6_D90C_59820D8E2AC5 { get; set; }

        [StringLength(256)]
        public string Pre_ID_7A6EDC4D_B85E_C682_488C_5A73B36F6E1F { get; set; }

        [StringLength(256)]
        public string Post_ID_7A6EDC4D_B85E_C682_488C_5A73B36F6E1F { get; set; }

        [StringLength(256)]
        public string Pre_Type_14A87842_7233_F23E_98FA_BEE0F21BED4E { get; set; }

        [StringLength(256)]
        public string Post_Type_14A87842_7233_F23E_98FA_BEE0F21BED4E { get; set; }

        [StringLength(256)]
        public string Pre_Layout_15A0A644_EF21_5648_DB3A_3CFC7D32DA67 { get; set; }

        [StringLength(256)]
        public string Post_Layout_15A0A644_EF21_5648_DB3A_3CFC7D32DA67 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceName_81BFFDAC_AACB_DCA9_1E6D_5D2C70FC462C { get; set; }

        [StringLength(256)]
        public string Post_DeviceName_81BFFDAC_AACB_DCA9_1E6D_5D2C70FC462C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_CachePolicy_9EEB7348_AEC7_6194_C6A2_507BFFA6B57E { get; set; }

        [StringLength(256)]
        public string Post_CachePolicy_9EEB7348_AEC7_6194_C6A2_507BFFA6B57E { get; set; }

        [StringLength(256)]
        public string Pre_ReadPolicy_2AFFDE53_2531_F77E_3A3B_61242F81029C { get; set; }

        [StringLength(256)]
        public string Post_ReadPolicy_2AFFDE53_2531_F77E_3A3B_61242F81029C { get; set; }

        [StringLength(256)]
        public string Pre_StripeElementSize_74F0096F_258A_01BB_6354_95EA839D104B { get; set; }

        [StringLength(256)]
        public string Post_StripeElementSize_74F0096F_258A_01BB_6354_95EA839D104B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Size_BAC7C588_A607_88B4_313D_F98E2AEDC483 { get; set; }

        [StringLength(256)]
        public string Post_Size_BAC7C588_A607_88B4_313D_F98E2AEDC483 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
