namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$Build")]
    public partial class MTV_System_Build
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Category_631EE31C_C4C4_5C0E_457F_38A7B8A7B602 { get; set; }

        [StringLength(4000)]
        public string Description_B488292E_46E0_8B80_9882_81716E18947D { get; set; }

        public string Instructions_7906E0D3_0C1A_D992_BC69_B1143F3ACBDA { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Notes_DDB45A4A_11FE_4AFE_DCDE_4AA57DD51568 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(1024)]
        public string Repository_50C49D32_ED99_D8F0_5464_70C88F6D73EE { get; set; }

        [StringLength(1024)]
        public string SourcePath_552FE408_1D0A_891B_9888_D30DC34477DE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Title_D87D7B1D_BD2F_8DAD_D137_49DDBC0896D1 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Version_C296318E_4033_1552_B35C_7EB566351411 { get; set; }
    }
}
