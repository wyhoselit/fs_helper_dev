namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$Dimension_Log")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_Dimension_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_DimensionId_8671BAF1_2ABA_A8E7_F891_2ABEDB17F0DA { get; set; }

        public Guid? Post_DimensionId_8671BAF1_2ABA_A8E7_F891_2ABEDB17F0DA { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
