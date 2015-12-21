namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LocalizedText")]
    public partial class LocalizedText
    {
        [Key]
        [Column(Order = 0)]
        public Guid LTStringId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3)]
        public string LanguageCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte LTStringType { get; set; }

        public Guid? ManagementPackId { get; set; }

        [StringLength(256)]
        public string ElementName { get; set; }

        public Guid? MPElementId { get; set; }

        [StringLength(256)]
        public string SubElementName { get; set; }

        public string LTValue { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public Guid? DisplayStringId { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
