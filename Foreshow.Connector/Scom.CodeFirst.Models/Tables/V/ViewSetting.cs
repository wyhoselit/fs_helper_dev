namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewSetting")]
    public partial class ViewSetting
    {
        [Key]
        public Guid ViewId { get; set; }

        public string Setting { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual View View { get; set; }
    }
}
