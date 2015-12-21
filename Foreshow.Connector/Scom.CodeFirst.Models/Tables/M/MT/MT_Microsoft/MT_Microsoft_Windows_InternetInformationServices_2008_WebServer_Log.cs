namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$InternetInformationServices$2008$WebServer_Log")]
    public partial class MT_Microsoft_Windows_InternetInformationServices_2008_WebServer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Pre_IIS5IsolationMode_49072D21_9BFE_0316_AA65_3AB266EC58D5 { get; set; }

        [StringLength(255)]
        public string Post_IIS5IsolationMode_49072D21_9BFE_0316_AA65_3AB266EC58D5 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public bool? Pre_LogIsUTF8_7E3113AE_733E_B76E_A93D_3C5D0E5FE5B6 { get; set; }

        public bool? Post_LogIsUTF8_7E3113AE_733E_B76E_A93D_3C5D0E5FE5B6 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
