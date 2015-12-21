namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KnowledgeView")]
    public partial class KnowledgeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid KnowledgeReferenceId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string ElementName { get; set; }

        [StringLength(256)]
        public string SubElementName { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool Visible { get; set; }

        [Key]
        [Column(Order = 6)]
        public string Content { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime LastModified { get; set; }

        [Key]
        [Column(Order = 9)]
        public Guid LanguagePackId { get; set; }
    }
}
