namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Linux$Universal$LogicalDisk_Log")]
    public partial class MT_Microsoft_Linux_Universal_LogicalDisk_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_FileSystem_33C79158_2D36_06FA_FAF1_27BB8F983A0C { get; set; }

        [StringLength(256)]
        public string Post_FileSystem_33C79158_2D36_06FA_FAF1_27BB8F983A0C { get; set; }

        [StringLength(256)]
        public string Pre_Compressed_A0DBEDE0_26FF_5814_4600_FD0A42C26F3B { get; set; }

        [StringLength(256)]
        public string Post_Compressed_A0DBEDE0_26FF_5814_4600_FD0A42C26F3B { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_76FE57D8_F808_15E1_EDC0_E929FBA69DEF { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_76FE57D8_F808_15E1_EDC0_E929FBA69DEF { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Size_57A31D54_6A9D_8AE2_087A_9563C8508A5D { get; set; }

        [StringLength(256)]
        public string Post_Size_57A31D54_6A9D_8AE2_087A_9563C8508A5D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        [StringLength(256)]
        public string Post_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
