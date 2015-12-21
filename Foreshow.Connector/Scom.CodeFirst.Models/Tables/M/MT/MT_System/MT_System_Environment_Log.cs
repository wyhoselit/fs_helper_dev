namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$Environment_Log")]
    public partial class MT_System_Environment_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Title_7EDD3AD7_9D62_E344_B491_009A7F148B28 { get; set; }

        [StringLength(256)]
        public string Post_Title_7EDD3AD7_9D62_E344_B491_009A7F148B28 { get; set; }

        public Guid? Pre_Category_EB2925F6_7D2C_452B_610F_9FCC5A4F1480 { get; set; }

        public Guid? Post_Category_EB2925F6_7D2C_452B_610F_9FCC5A4F1480 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_Description_B41C928F_E14B_83D5_3F2C_E693AE032A45 { get; set; }

        [StringLength(4000)]
        public string Post_Description_B41C928F_E14B_83D5_3F2C_E693AE032A45 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_71980D64_C983_7EA4_B3D7_4740CEBB42E2 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_71980D64_C983_7EA4_B3D7_4740CEBB42E2 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
