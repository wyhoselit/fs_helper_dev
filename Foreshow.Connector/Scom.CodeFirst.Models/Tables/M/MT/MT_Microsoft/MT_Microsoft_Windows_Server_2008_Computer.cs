namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$Computer")]
    public partial class MT_Microsoft_Windows_Server_2008_Computer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string InstallType_5DB9F8C8_6206_8822_86C1_3DB1FC6E77DD { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
