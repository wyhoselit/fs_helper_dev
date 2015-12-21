namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$Publisher_Log")]
    public partial class MT_Microsoft_SQLServer_2008_Publisher_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_DistributionDB_20C505C0_6BC8_5231_3087_63507839DC71 { get; set; }

        [StringLength(256)]
        public string Post_DistributionDB_20C505C0_6BC8_5231_3087_63507839DC71 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Name_A62FD2BF_0477_A853_2F7B_6F87AB561351 { get; set; }

        [StringLength(256)]
        public string Post_Name_A62FD2BF_0477_A853_2F7B_6F87AB561351 { get; set; }

        [StringLength(256)]
        public string Pre_DataSource_C0ABF477_F815_C1C4_0725_C5D512CE2146 { get; set; }

        [StringLength(256)]
        public string Post_DataSource_C0ABF477_F815_C1C4_0725_C5D512CE2146 { get; set; }

        [StringLength(256)]
        public string Pre_WorkingDirectory_DE1541A5_CA8C_1F81_D6BC_BA2445C0F3B7 { get; set; }

        [StringLength(256)]
        public string Post_WorkingDirectory_DE1541A5_CA8C_1F81_D6BC_BA2445C0F3B7 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_PublisherType_80458D05_DECD_7954_FD89_C3D98D8E7FB0 { get; set; }

        [StringLength(256)]
        public string Post_PublisherType_80458D05_DECD_7954_FD89_C3D98D8E7FB0 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
