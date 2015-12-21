namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$DBFileGroup_Log")]
    public partial class MT_Microsoft_SQLServer_2008_DBFileGroup_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_GroupName_089687B8_40FA_40A5_46EE_2D01704E8993 { get; set; }

        [StringLength(256)]
        public string Post_GroupName_089687B8_40FA_40A5_46EE_2D01704E8993 { get; set; }

        [StringLength(256)]
        public string Pre_GroupID_A046CDB0_F5E1_EA2A_A4A6_DD15325D9341 { get; set; }

        [StringLength(256)]
        public string Post_GroupID_A046CDB0_F5E1_EA2A_A4A6_DD15325D9341 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? Pre_ReadOnly_90404D2F_673B_E9DB_4D97_E67E88484CB7 { get; set; }

        public bool? Post_ReadOnly_90404D2F_673B_E9DB_4D97_E67E88484CB7 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public double? Pre_Size_60353D88_4EA7_817C_D25F_FA14E1BFB9F0 { get; set; }

        public double? Post_Size_60353D88_4EA7_817C_D25F_FA14E1BFB9F0 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
