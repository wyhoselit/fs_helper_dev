namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResolutionState")]
    public partial class ResolutionState
    {
        public Guid ResolutionStateId { get; set; }

        [Column("ResolutionState")]
        public byte ResolutionState1 { get; set; }

        [Required]
        [StringLength(50)]
        public string ResolutionStateName { get; set; }

        public bool IsPredefined { get; set; }

        [StringLength(30)]
        public string ShortcutKey { get; set; }

        public DateTime LastModified { get; set; }

        public DateTime TimeAdded { get; set; }

        public Guid? MPResourceElementId { get; set; }
    }
}
