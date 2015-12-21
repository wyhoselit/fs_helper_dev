namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class GlobalSetting
    {
        [Key]
        public Guid ManagedTypePropertyId { get; set; }

        public string SettingValue { get; set; }

        public DateTime LastModified { get; set; }
    }
}
