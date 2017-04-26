using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FsWeb.Models.UserModel
{
    public class Users
    {
        public Users()
        {
            Roles = new List<Roles>();
        }
        [Key]
        public Guid Guid { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Hash { get; set; }
        public int FailedLogins { get; set; }
        public DateTime LastFailedLoginDate { get; set; }
        public string LastFailedLoginIpAddress { get; set; }
        public DateTime LastSuccessfulLoginDate { get; set; }
        public string LastLoginSuccessfulIpAddress { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public string LastUpdatedBy { get; set; }
        public virtual ICollection<Roles> Roles { get; set; }
    }
}