namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$EnclosureEMM_Log")]
    public partial class MT_Dell_WindowsServer_EnclosureEMM_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_SCSIRate_B326A453_9A69_F2E2_1BCE_353DB15D1CBB { get; set; }

        [StringLength(256)]
        public string Post_SCSIRate_B326A453_9A69_F2E2_1BCE_353DB15D1CBB { get; set; }

        [StringLength(256)]
        public string Pre_ID_5450369F_396D_4AC9_BFE9_95F8EB83C65F { get; set; }

        [StringLength(256)]
        public string Post_ID_5450369F_396D_4AC9_BFE9_95F8EB83C65F { get; set; }

        [StringLength(256)]
        public string Pre_Type_F6734AB8_1DC9_5787_17FF_2B292D76175A { get; set; }

        [StringLength(256)]
        public string Post_Type_F6734AB8_1DC9_5787_17FF_2B292D76175A { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_PartNumber_EB880FF6_77BF_0287_2C4F_D629CC33F31D { get; set; }

        [StringLength(256)]
        public string Post_PartNumber_EB880FF6_77BF_0287_2C4F_D629CC33F31D { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVersion_616D76F4_472D_9D24_95D4_4C6775E4A145 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVersion_616D76F4_472D_9D24_95D4_4C6775E4A145 { get; set; }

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
