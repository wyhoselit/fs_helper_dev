namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$OperatingSystem")]
    public partial class MT_Microsoft_Windows_Server_2008_OperatingSystem
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string InstallType_F8BFE2D9_5D1D_AB8B_F370_BC77F8924599 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
