namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$HealthServiceWatcher_Log")]
    public partial class MT_Microsoft_SystemCenter_HealthServiceWatcher_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_HealthServiceName_99D29D74_5B01_D1BC_43D1_E61D6C08E82C { get; set; }

        [StringLength(256)]
        public string Post_HealthServiceName_99D29D74_5B01_D1BC_43D1_E61D6C08E82C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_HealthServiceId_F9E9639F_8EFF_C9F6_76A6_D0978519D188 { get; set; }

        [StringLength(256)]
        public string Post_HealthServiceId_F9E9639F_8EFF_C9F6_76A6_D0978519D188 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
