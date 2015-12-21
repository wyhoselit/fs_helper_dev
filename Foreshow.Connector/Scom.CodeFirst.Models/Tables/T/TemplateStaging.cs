namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TemplateStaging")]
    public partial class TemplateStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid TemplateId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string TemplateName { get; set; }

        public string TemplateConfiguration { get; set; }

        [Key]
        [Column(Order = 3)]
        public string TemplateReferences { get; set; }

        public string TemplateImplementation { get; set; }

        [StringLength(256)]
        public string Purpose { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
