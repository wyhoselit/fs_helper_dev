namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ObjectTemplateStaging")]
    public partial class ObjectTemplateStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ObjectTemplateId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ObjectTemplateName { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ObjectTemplateTypeId { get; set; }

        public Guid? ObjectTemplateTypeConstraint { get; set; }

        [Key]
        [Column(Order = 5)]
        public string ObjectTemplateSubelementXML { get; set; }
    }
}
