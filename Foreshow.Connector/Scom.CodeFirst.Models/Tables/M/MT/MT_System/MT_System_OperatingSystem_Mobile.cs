namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$OperatingSystem$Mobile")]
    public partial class MT_System_OperatingSystem_Mobile
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [Required]
        [StringLength(1024)]
        public string Name_8E54E4DE_CCA3_1356_0295_A72F9A2D3990 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string Language_7EC34044_AB9D_B408_4A79_B7BB3D32734F { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string Version_0B0671B2_5477_68B0_1C3B_111E091C15AD { get; set; }

        [StringLength(1024)]
        public string Publisher_0925D731_1114_7EAD_30A6_E6D026518D97 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
