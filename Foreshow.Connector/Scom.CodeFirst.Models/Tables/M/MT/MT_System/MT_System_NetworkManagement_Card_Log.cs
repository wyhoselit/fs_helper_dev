namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$Card_Log")]
    public partial class MT_System_NetworkManagement_Card_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Type_EE342F93_0281_0EFE_ABF2_DB4CD1FBFA49 { get; set; }

        [StringLength(256)]
        public string Post_Type_EE342F93_0281_0EFE_ABF2_DB4CD1FBFA49 { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_Tag_E8A9E615_2B67_2870_05F7_0C145655EF06 { get; set; }

        [StringLength(256)]
        public string Post_Tag_E8A9E615_2B67_2870_05F7_0C145655EF06 { get; set; }

        [StringLength(256)]
        public string Pre_SerialNumber_054F8832_F159_0485_5330_3BD2AC9D6D84 { get; set; }

        [StringLength(256)]
        public string Post_SerialNumber_054F8832_F159_0485_5330_3BD2AC9D6D84 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Index_485840CC_D677_55E6_07D1_AB57DB973C52 { get; set; }

        [StringLength(256)]
        public string Post_Index_485840CC_D677_55E6_07D1_AB57DB973C52 { get; set; }

        public int? Pre_RedundantUnitId_A6BB5DE0_E750_B55A_85D5_402C4935532E { get; set; }

        public int? Post_RedundantUnitId_A6BB5DE0_E750_B55A_85D5_402C4935532E { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_Location_950B9F79_0231_94F1_1766_D5F1560EABB6 { get; set; }

        [StringLength(256)]
        public string Post_Location_950B9F79_0231_94F1_1766_D5F1560EABB6 { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Key_1741EEDA_6042_9D0E_1EFB_0B582D0C7A78 { get; set; }

        [StringLength(256)]
        public string Post_Key_1741EEDA_6042_9D0E_1EFB_0B582D0C7A78 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
