namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KnowledgeArticle")]
    public partial class KnowledgeArticle
    {
        [Key]
        [Column(Order = 0)]
        public Guid KnowledgeArticleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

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
        public bool KnowledgeVisible { get; set; }

        [Key]
        [Column(Order = 6)]
        public string KnowledgeContent { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
