namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$Detailed$PSUnit_Log")]
    public partial class MT_Dell_WindowsServer_Detailed_PSUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_IsSwitchingSupply_9EA33681_8C1F_7B87_E725_4774E34259E6 { get; set; }

        [StringLength(256)]
        public string Post_IsSwitchingSupply_9EA33681_8C1F_7B87_E725_4774E34259E6 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_42268632_AC81_F6D6_8DE7_CE33F1A3B96E { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_42268632_AC81_F6D6_8DE7_CE33F1A3B96E { get; set; }

        [StringLength(256)]
        public string Pre_TotalOutputPower_4000F58E_68AE_7C5F_0179_D84B4A29F312 { get; set; }

        [StringLength(256)]
        public string Post_TotalOutputPower_4000F58E_68AE_7C5F_0179_D84B4A29F312 { get; set; }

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
