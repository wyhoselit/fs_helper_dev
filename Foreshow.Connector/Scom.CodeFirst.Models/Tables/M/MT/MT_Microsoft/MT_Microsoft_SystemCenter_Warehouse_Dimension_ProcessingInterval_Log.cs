namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$Dimension$ProcessingInterval_Log")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_Dimension_ProcessingInterval_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public int? Pre_IntervalInMinutes_88BCC5B4_4899_A7D9_5BB9_A488A8ABF820 { get; set; }

        public int? Post_IntervalInMinutes_88BCC5B4_4899_A7D9_5BB9_A488A8ABF820 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
