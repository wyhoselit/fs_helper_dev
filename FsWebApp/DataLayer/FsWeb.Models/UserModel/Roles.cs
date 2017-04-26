using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FsWeb.Models.UserModel
{
    public class Roles
    {
        public Roles()
        {
            Users = new List<Users>();
        }
        [Key]
        public Guid RoleGuid { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public virtual ICollection<Users> Users { get; set; }
    }
}