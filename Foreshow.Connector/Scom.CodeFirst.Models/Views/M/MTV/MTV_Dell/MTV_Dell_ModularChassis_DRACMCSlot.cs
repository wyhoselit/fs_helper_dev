namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$ModularChassis$DRACMCSlot")]
    public partial class MTV_Dell_ModularChassis_DRACMCSlot
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ServiceTag_9EAE3860_BE1B_6FA5_3C93_959A7F0F80F8 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OccupiedSlot_8BC9B573_E5F9_6A40_BED6_8312DC922364 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string PowerStatus_0F02727E_8FDC_7AE2_7120_B3233E043DC2 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string UID_5415F800_E10D_3519_1889_99B9EDD7127D { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
