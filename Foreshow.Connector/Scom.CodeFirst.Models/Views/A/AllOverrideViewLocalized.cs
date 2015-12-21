namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AllOverrideViewLocalized")]
    public partial class AllOverrideViewLocalized
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        public int? CategoryId { get; set; }

        public Guid? TargetId { get; set; }

        [StringLength(256)]
        public string ParentType { get; set; }

        public Guid? ModuleId { get; set; }

        [StringLength(256)]
        public string ModuleName { get; set; }

        public Guid? OverrideableParameterId { get; set; }

        [StringLength(256)]
        public string OverrideableParameterName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ContextId { get; set; }

        public Guid? ContextObjectId { get; set; }

        public string Value { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool Enforced { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(269)]
        public string OverrideType { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool MPIsSealed { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime LastModified { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
