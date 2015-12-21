namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AutoIncrementAvailableRange")]
    public partial class AutoIncrementAvailableRange
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagedTypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagedTypePropertyId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long FirstAvailableValue { get; set; }
    }
}
