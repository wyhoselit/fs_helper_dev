namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagementPackStaging")]
    public partial class ManagementPackStaging
    {
        [Key]
        public Guid ManagementPackId { get; set; }

        public bool MPIsSealed { get; set; }

        [Required]
        [StringLength(256)]
        public string MPName { get; set; }

        [Required]
        [StringLength(256)]
        public string MPFriendlyName { get; set; }

        public Guid MPVersionDependentId { get; set; }

        [StringLength(20)]
        public string MPVersion { get; set; }

        [StringLength(32)]
        public string MPKeyToken { get; set; }

        public bool MPReadOnly { get; set; }

        public DateTime MPLastModified { get; set; }

        public DateTime MPCreated { get; set; }

        public string MPXML { get; set; }

        public string MPSchemaTypes { get; set; }

        public string MPRunTimeXML { get; set; }

        public bool IsSnapshot { get; set; }

        public bool ContentReadable { get; set; }
    }
}
