namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$DBLogFile_Log")]
    public partial class MT_Microsoft_SQLServer_2008_DBLogFile_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Drive_8368A92C_E46E_BA88_1375_CCDC6C6B9183 { get; set; }

        [StringLength(256)]
        public string Post_Drive_8368A92C_E46E_BA88_1375_CCDC6C6B9183 { get; set; }

        [StringLength(256)]
        public string Pre_FileID_5F58B4D9_A14E_ADD9_2267_7BC1B2BBF575 { get; set; }

        [StringLength(256)]
        public string Post_FileID_5F58B4D9_A14E_ADD9_2267_7BC1B2BBF575 { get; set; }

        public double? Pre_Size_96344B6D_A619_1260_2F97_53B0D88722A2 { get; set; }

        public double? Post_Size_96344B6D_A619_1260_2F97_53B0D88722A2 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_FilePath_5478A5B7_8EE3_7FD5_6DDA_3548DC0DC22F { get; set; }

        [StringLength(256)]
        public string Post_FilePath_5478A5B7_8EE3_7FD5_6DDA_3548DC0DC22F { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_FileName_D870290C_A66A_A220_73C9_2106223D70DE { get; set; }

        [StringLength(256)]
        public string Post_FileName_D870290C_A66A_A220_73C9_2106223D70DE { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
