namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$GeoLocation_Log")]
    public partial class MT_System_GeoLocation_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Longitude_66A0755C_8AA3_C5E9_E85E_7794D32FC074 { get; set; }

        [StringLength(256)]
        public string Post_Longitude_66A0755C_8AA3_C5E9_E85E_7794D32FC074 { get; set; }

        [StringLength(256)]
        public string Pre_Id_4FC9C771_4A44_3B75_909A_E0AC502CC2FE { get; set; }

        [StringLength(256)]
        public string Post_Id_4FC9C771_4A44_3B75_909A_E0AC502CC2FE { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Latitude_D86A5093_7028_7C84_7DB7_79A0C5F2CB87 { get; set; }

        [StringLength(256)]
        public string Post_Latitude_D86A5093_7028_7C84_7DB7_79A0C5F2CB87 { get; set; }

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
