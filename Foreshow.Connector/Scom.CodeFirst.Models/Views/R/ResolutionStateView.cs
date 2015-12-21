namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResolutionStateView")]
    public partial class ResolutionStateView
    {
        [Key]
        [Column(Order = 0)]
        public Guid ResolutionStateId { get; set; }

        [Key]
        [Column(Order = 1)]
        public byte ResolutionState { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string ResolutionStateName { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsPredefined { get; set; }

        [StringLength(30)]
        public string ShortcutKey { get; set; }

        public Guid? MPResourceElementId { get; set; }
    }
}
