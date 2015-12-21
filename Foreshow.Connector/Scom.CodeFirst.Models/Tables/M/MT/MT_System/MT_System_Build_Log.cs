namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Build_Log")]
    public partial class MT_System_Build_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(1024)]
        public string Pre_SourcePath_552FE408_1D0A_891B_9888_D30DC34477DE { get; set; }

        [StringLength(1024)]
        public string Post_SourcePath_552FE408_1D0A_891B_9888_D30DC34477DE { get; set; }

        public Guid? Pre_Category_631EE31C_C4C4_5C0E_457F_38A7B8A7B602 { get; set; }

        public Guid? Post_Category_631EE31C_C4C4_5C0E_457F_38A7B8A7B602 { get; set; }

        [StringLength(1024)]
        public string Pre_Repository_50C49D32_ED99_D8F0_5464_70C88F6D73EE { get; set; }

        [StringLength(1024)]
        public string Post_Repository_50C49D32_ED99_D8F0_5464_70C88F6D73EE { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_DDB45A4A_11FE_4AFE_DCDE_4AA57DD51568 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_DDB45A4A_11FE_4AFE_DCDE_4AA57DD51568 { get; set; }

        [StringLength(4000)]
        public string Pre_Description_B488292E_46E0_8B80_9882_81716E18947D { get; set; }

        [StringLength(4000)]
        public string Post_Description_B488292E_46E0_8B80_9882_81716E18947D { get; set; }

        [StringLength(256)]
        public string Pre_Title_D87D7B1D_BD2F_8DAD_D137_49DDBC0896D1 { get; set; }

        [StringLength(256)]
        public string Post_Title_D87D7B1D_BD2F_8DAD_D137_49DDBC0896D1 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string Pre_Instructions_7906E0D3_0C1A_D992_BC69_B1143F3ACBDA { get; set; }

        public string Post_Instructions_7906E0D3_0C1A_D992_BC69_B1143F3ACBDA { get; set; }

        [StringLength(256)]
        public string Pre_Version_C296318E_4033_1552_B35C_7EB566351411 { get; set; }

        [StringLength(256)]
        public string Post_Version_C296318E_4033_1552_B35C_7EB566351411 { get; set; }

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
