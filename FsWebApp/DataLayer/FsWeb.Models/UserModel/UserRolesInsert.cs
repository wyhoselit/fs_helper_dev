using System;

namespace FsWeb.Models.UserModel
{
    public class UserRolesInsert
    {
        public Guid UserGuid { get; set; }
        public Guid RoleGuid { get; set; }
    }
}