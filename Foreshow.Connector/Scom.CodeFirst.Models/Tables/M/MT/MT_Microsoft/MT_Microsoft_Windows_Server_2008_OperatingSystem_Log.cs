namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$2008$OperatingSystem_Log")]
    public partial class MT_Microsoft_Windows_Server_2008_OperatingSystem_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_InstallType_F8BFE2D9_5D1D_AB8B_F370_BC77F8924599 { get; set; }

        [StringLength(256)]
        public string Post_InstallType_F8BFE2D9_5D1D_AB8B_F370_BC77F8924599 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
