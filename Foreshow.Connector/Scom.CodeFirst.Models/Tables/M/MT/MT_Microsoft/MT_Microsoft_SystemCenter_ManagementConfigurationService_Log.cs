namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$ManagementConfigurationService_Log")]
    public partial class MT_Microsoft_SystemCenter_ManagementConfigurationService_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_7CA37376_3C78_6543_8575_5D8BB29F3880 { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_7CA37376_3C78_6543_8575_5D8BB29F3880 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceProcessName_626BBC3A_7B19_B10C_1BA6_0753BDC334C4 { get; set; }

        [StringLength(256)]
        public string Post_ServiceProcessName_626BBC3A_7B19_B10C_1BA6_0753BDC334C4 { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(1000)]
        public string Pre_Description_EE27B9EE_18AB_E2E3_D4CA_F0EFA702A463 { get; set; }

        [StringLength(1000)]
        public string Post_Description_EE27B9EE_18AB_E2E3_D4CA_F0EFA702A463 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DisplayName_D445248D_CBE1_9C0D_FA7C_8CBCDD91DB5E { get; set; }

        [StringLength(256)]
        public string Post_DisplayName_D445248D_CBE1_9C0D_FA7C_8CBCDD91DB5E { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
