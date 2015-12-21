namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserSettingsStore")]
    public partial class UserSettingsStore
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserSettingStoreId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string SID { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid UserSettingStoreTypeId { get; set; }

        [Required]
        public byte[] Content { get; set; }

        public DateTime LastModified { get; set; }

        public DateTime LastAccess { get; set; }
    }
}
