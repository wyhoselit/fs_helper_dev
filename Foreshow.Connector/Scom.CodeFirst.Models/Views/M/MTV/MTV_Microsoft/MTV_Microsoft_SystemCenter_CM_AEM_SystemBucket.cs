namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$CM$AEM$SystemBucket")]
    public partial class MTV_Microsoft_SystemCenter_CM_AEM_SystemBucket
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string BucketType_95B4B312_C7F9_6A2D_97C0_BA5CB9D385A0 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string CabFileName_0F49EED0_4C10_E783_9501_984915C37256 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string HitTime_F0515FB1_116F_73DA_2689_3A6B96D4B8C5 { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string MachineName_646B3C35_0F69_F4B9_0ED7_34F91F77B1F8 { get; set; }

        [StringLength(256)]
        public string MSGenericSolution_1E87F53F_534A_CF63_0564_9F6AD17C0208 { get; set; }

        public int? MSGenericSolutionId_06FC3453_454C_5EE4_FEE7_F99E9262B6B1 { get; set; }

        public int? MSResponseTypeId_246C271B_3598_0017_3CA8_A337B64030A8 { get; set; }

        [StringLength(256)]
        public string MSResponseUrl_35AB5B1F_C13E_3D65_BF3A_08CFD25CC6EB { get; set; }

        public int? MSSolutionId_97BE7CB1_C3D5_9A50_5FE6_D14EA8FD4880 { get; set; }

        [StringLength(256)]
        public string MSSpecificSolution_A0530CE8_CCA9_3D2F_558C_4BE0459B8E5C { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string UserName_D2BBAFEC_A957_D13B_2C94_C74026455AE1 { get; set; }
    }
}
