namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KnowledgeArticleStaging")]
    public partial class KnowledgeArticleStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid KnowledgeReferenceId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string ElementName { get; set; }

        [StringLength(256)]
        public string SubElementName { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool KnowledgeVisible { get; set; }

        [Key]
        [Column(Order = 5)]
        public string KnowledgeContent { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
