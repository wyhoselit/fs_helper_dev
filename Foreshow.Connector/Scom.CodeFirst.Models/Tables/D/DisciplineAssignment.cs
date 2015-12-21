namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DisciplineAssignment")]
    public partial class DisciplineAssignment
    {
        [Key]
        [Column(Order = 0)]
        public Guid ResourceStoreId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid DisciplineId { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime LastModified { get; set; }

        public virtual Discipline Discipline { get; set; }

        public virtual ResourceStore ResourceStore { get; set; }
    }
}
