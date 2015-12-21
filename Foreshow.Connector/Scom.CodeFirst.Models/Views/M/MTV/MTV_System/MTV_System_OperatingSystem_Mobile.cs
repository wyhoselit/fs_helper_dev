namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$OperatingSystem$Mobile")]
    public partial class MTV_System_OperatingSystem_Mobile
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
        public string Language_7EC34044_AB9D_B408_4A79_B7BB3D32734F { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1024)]
        public string Name_8E54E4DE_CCA3_1356_0295_A72F9A2D3990 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(1024)]
        public string Publisher_0925D731_1114_7EAD_30A6_E6D026518D97 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string Version_0B0671B2_5477_68B0_1C3B_111E091C15AD { get; set; }
    }
}
