namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$Warehouse$Dimension")]
    public partial class MT_Microsoft_SystemCenter_Warehouse_Dimension
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid DimensionId_8671BAF1_2ABA_A8E7_F891_2ABEDB17F0DA { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
