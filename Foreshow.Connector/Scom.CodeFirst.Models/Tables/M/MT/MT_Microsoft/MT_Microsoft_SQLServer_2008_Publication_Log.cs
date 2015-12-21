namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$Publication_Log")]
    public partial class MT_Microsoft_SQLServer_2008_Publication_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Description_F5747351_A0E5_602B_F9CE_B9BAB85B7504 { get; set; }

        [StringLength(256)]
        public string Post_Description_F5747351_A0E5_602B_F9CE_B9BAB85B7504 { get; set; }

        [StringLength(256)]
        public string Pre_Name_21BC7BAC_C055_68B9_839A_625F67239B51 { get; set; }

        [StringLength(256)]
        public string Post_Name_21BC7BAC_C055_68B9_839A_625F67239B51 { get; set; }

        public int? Pre_PublicationID_FD9CF7E9_F75B_1437_F468_812B820E6F7B { get; set; }

        public int? Post_PublicationID_FD9CF7E9_F75B_1437_F468_812B820E6F7B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? Pre_IsActive_63554B87_6D77_35DD_92B6_D87FD7614431 { get; set; }

        public bool? Post_IsActive_63554B87_6D77_35DD_92B6_D87FD7614431 { get; set; }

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
