namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$OOB$WSManDevice")]
    public partial class MTV_Microsoft_SystemCenter_OOB_WSManDevice
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public bool? SkipCACheck_D6D1F1CE_2FB5_CB89_BBDC_522617663080 { get; set; }

        [StringLength(256)]
        public string Encoding_35422C78_F585_F787_5C4B_92183000E964 { get; set; }

        [StringLength(256)]
        public string TemplateID_EB0BBD45_B6D3_C5BD_722B_F1CEB6138870 { get; set; }

        public bool? SkipCNCheck_023F6200_E244_FCEB_6221_4D1EAF8079AC { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? Port_92680F63_C31E_AF5E_FA61_1D20CD705FDD { get; set; }

        public int? Timeout_9D7F95B9_1865_8742_1791_D50C30EC30F7 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string IP_6B6DBC67_4C82_8720_CDCD_FE685304AB9E { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string SMBIOSGuid_78F36DB5_FFC2_B416_13B6_CD4E1C88BC15 { get; set; }

        [StringLength(256)]
        public string Name_9B083A4F_E3B9_B1B5_F6FB_1B108130C12D { get; set; }

        [StringLength(256)]
        public string ServiceTag_750D76E1_093C_F435_11F1_A8EC3AC7CC4C { get; set; }
    }
}
