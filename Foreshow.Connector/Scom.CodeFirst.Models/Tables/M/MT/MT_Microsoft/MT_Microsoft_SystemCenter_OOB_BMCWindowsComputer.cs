namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$OOB$BMCWindowsComputer")]
    public partial class MT_Microsoft_SystemCenter_OOB_BMCWindowsComputer
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public bool? HasSMASHDevice_C11E60C1_EAD9_0491_A274_86B937C23DA2 { get; set; }

        [StringLength(256)]
        public string UUID_7B942AFC_EC82_56EA_7CD5_8207C79342A1 { get; set; }

        [StringLength(256)]
        public string SmashDeviceState_F8ED1029_7A9B_5AB4_05AE_73CB04501BD7 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
