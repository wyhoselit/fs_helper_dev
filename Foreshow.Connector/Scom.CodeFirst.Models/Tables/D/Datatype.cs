namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Datatype")]
    public partial class Datatype
    {
        public Guid DatatypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string DatatypeName { get; set; }

        public byte DatatypeAccessibility { get; set; }

        public Guid? BaseDatatypeId { get; set; }

        public string Implementation { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? DescriptionFormatStringId { get; set; }

        public string SchemaXsd { get; set; }

        public Guid? Assembly { get; set; }

        public virtual StringResource StringResource { get; set; }
    }
}
