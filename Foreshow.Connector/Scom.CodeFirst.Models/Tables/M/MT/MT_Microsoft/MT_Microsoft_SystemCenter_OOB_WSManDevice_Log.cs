namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$OOB$WSManDevice_Log")]
    public partial class MT_Microsoft_SystemCenter_OOB_WSManDevice_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? Pre_SkipCACheck_D6D1F1CE_2FB5_CB89_BBDC_522617663080 { get; set; }

        public bool? Post_SkipCACheck_D6D1F1CE_2FB5_CB89_BBDC_522617663080 { get; set; }

        [StringLength(256)]
        public string Pre_Encoding_35422C78_F585_F787_5C4B_92183000E964 { get; set; }

        [StringLength(256)]
        public string Post_Encoding_35422C78_F585_F787_5C4B_92183000E964 { get; set; }

        [StringLength(256)]
        public string Pre_TemplateID_EB0BBD45_B6D3_C5BD_722B_F1CEB6138870 { get; set; }

        [StringLength(256)]
        public string Post_TemplateID_EB0BBD45_B6D3_C5BD_722B_F1CEB6138870 { get; set; }

        public bool? Pre_SkipCNCheck_023F6200_E244_FCEB_6221_4D1EAF8079AC { get; set; }

        public bool? Post_SkipCNCheck_023F6200_E244_FCEB_6221_4D1EAF8079AC { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Pre_Port_92680F63_C31E_AF5E_FA61_1D20CD705FDD { get; set; }

        public int? Post_Port_92680F63_C31E_AF5E_FA61_1D20CD705FDD { get; set; }

        public int? Pre_Timeout_9D7F95B9_1865_8742_1791_D50C30EC30F7 { get; set; }

        public int? Post_Timeout_9D7F95B9_1865_8742_1791_D50C30EC30F7 { get; set; }

        [StringLength(256)]
        public string Pre_IP_6B6DBC67_4C82_8720_CDCD_FE685304AB9E { get; set; }

        [StringLength(256)]
        public string Post_IP_6B6DBC67_4C82_8720_CDCD_FE685304AB9E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
