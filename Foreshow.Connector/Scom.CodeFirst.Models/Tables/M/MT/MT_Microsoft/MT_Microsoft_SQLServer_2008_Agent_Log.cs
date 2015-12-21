namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$Agent_Log")]
    public partial class MT_Microsoft_SQLServer_2008_Agent_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DisplayName_766D8ECC_0B45_D20B_9094_1EC046C8B843 { get; set; }

        [StringLength(256)]
        public string Post_DisplayName_766D8ECC_0B45_D20B_9094_1EC046C8B843 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_85B37283_EE55_242B_7853_EB0353C412FF { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_85B37283_EE55_242B_7853_EB0353C412FF { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Account_42C0581D_B77A_7941_81F3_6F3353011BD3 { get; set; }

        [StringLength(256)]
        public string Post_Account_42C0581D_B77A_7941_81F3_6F3353011BD3 { get; set; }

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
