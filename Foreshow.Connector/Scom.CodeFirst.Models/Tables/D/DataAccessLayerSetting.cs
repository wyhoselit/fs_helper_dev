namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DataAccessLayerSetting")]
    public partial class DataAccessLayerSetting
    {
        public int DataAccessLayerSettingId { get; set; }

        public byte SettingType { get; set; }

        [Column(TypeName = "xml")]
        [Required]
        public string SettingData { get; set; }

        public DateTime LastModified { get; set; }
    }
}
