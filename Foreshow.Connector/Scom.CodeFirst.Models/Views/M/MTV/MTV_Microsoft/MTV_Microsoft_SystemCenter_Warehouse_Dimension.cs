namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$Warehouse$Dimension")]
    public partial class MTV_Microsoft_SystemCenter_Warehouse_Dimension
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DimensionId_8671BAF1_2ABA_A8E7_F891_2ABEDB17F0DA { get; set; }
    }
}
