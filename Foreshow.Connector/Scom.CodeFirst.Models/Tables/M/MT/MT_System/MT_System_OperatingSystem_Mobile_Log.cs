namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$OperatingSystem$Mobile_Log")]
    public partial class MT_System_OperatingSystem_Mobile_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(1024)]
        public string Pre_Name_8E54E4DE_CCA3_1356_0295_A72F9A2D3990 { get; set; }

        [StringLength(1024)]
        public string Post_Name_8E54E4DE_CCA3_1356_0295_A72F9A2D3990 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Language_7EC34044_AB9D_B408_4A79_B7BB3D32734F { get; set; }

        [StringLength(256)]
        public string Post_Language_7EC34044_AB9D_B408_4A79_B7BB3D32734F { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Version_0B0671B2_5477_68B0_1C3B_111E091C15AD { get; set; }

        [StringLength(256)]
        public string Post_Version_0B0671B2_5477_68B0_1C3B_111E091C15AD { get; set; }

        [StringLength(1024)]
        public string Pre_Publisher_0925D731_1114_7EAD_30A6_E6D026518D97 { get; set; }

        [StringLength(1024)]
        public string Post_Publisher_0925D731_1114_7EAD_30A6_E6D026518D97 { get; set; }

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
