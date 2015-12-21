namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class FavoriteView
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(200)]
        public string UserSid { get; set; }

        public Guid ViewId { get; set; }

        public Guid InstanceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string FavoriteViewName { get; set; }

        public virtual View View { get; set; }
    }
}
