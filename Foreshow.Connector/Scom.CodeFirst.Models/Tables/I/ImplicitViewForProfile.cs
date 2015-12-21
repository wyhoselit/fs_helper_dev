namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ImplicitViewForProfile")]
    public partial class ImplicitViewForProfile
    {
        [Key]
        [Column(Order = 0)]
        public Guid ProfileId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ViewId { get; set; }
    }
}
