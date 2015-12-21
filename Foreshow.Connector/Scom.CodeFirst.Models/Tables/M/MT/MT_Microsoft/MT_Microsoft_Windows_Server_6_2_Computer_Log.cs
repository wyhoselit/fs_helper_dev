namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Windows$Server$6$2$Computer_Log")]
    public partial class MT_Microsoft_Windows_Server_6_2_Computer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_InstallType_3C1BB00E_3184_F081_1E1F_1B41A54D11BB { get; set; }

        [StringLength(256)]
        public string Post_InstallType_3C1BB00E_3184_F081_1E1F_1B41A54D11BB { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
