namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Apm$NTServiceEndpoint_Log")]
    public partial class MT_Microsoft_SystemCenter_Apm_NTServiceEndpoint_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DisplayName_A45C4681_E80A_4607_63AF_DF251F053AAC { get; set; }

        [StringLength(256)]
        public string Post_DisplayName_A45C4681_E80A_4607_63AF_DF251F053AAC { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string Pre_ServiceProcessName_1A855131_1FD1_D87C_AAFF_A1E67CE5D9E3 { get; set; }

        public string Post_ServiceProcessName_1A855131_1FD1_D87C_AAFF_A1E67CE5D9E3 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_DE79E2EA_8E0F_6F62_A835_0C4085477FBC { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_DE79E2EA_8E0F_6F62_A835_0C4085477FBC { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
