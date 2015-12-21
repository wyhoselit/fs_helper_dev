namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SQLServer$2008$DBEngine")]
    public partial class MT_Microsoft_SQLServer_2008_DBEngine
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
