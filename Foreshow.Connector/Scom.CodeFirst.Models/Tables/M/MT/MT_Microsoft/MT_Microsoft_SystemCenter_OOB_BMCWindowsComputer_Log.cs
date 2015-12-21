namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$OOB$BMCWindowsComputer_Log")]
    public partial class MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public bool? Pre_HasSMASHDevice_C11E60C1_EAD9_0491_A274_86B937C23DA2 { get; set; }

        public bool? Post_HasSMASHDevice_C11E60C1_EAD9_0491_A274_86B937C23DA2 { get; set; }

        [StringLength(256)]
        public string Pre_UUID_7B942AFC_EC82_56EA_7CD5_8207C79342A1 { get; set; }

        [StringLength(256)]
        public string Post_UUID_7B942AFC_EC82_56EA_7CD5_8207C79342A1 { get; set; }

        [StringLength(256)]
        public string Pre_SmashDeviceState_F8ED1029_7A9B_5AB4_05AE_73CB04501BD7 { get; set; }

        [StringLength(256)]
        public string Post_SmashDeviceState_F8ED1029_7A9B_5AB4_05AE_73CB04501BD7 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
