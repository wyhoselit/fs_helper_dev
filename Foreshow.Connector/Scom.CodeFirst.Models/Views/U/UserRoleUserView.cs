namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleUserView")]
    public partial class UserRoleUserView
    {
        [Key]
        [Column(Order = 0)]
        public long UserId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string UserSid { get; set; }
    }
}
