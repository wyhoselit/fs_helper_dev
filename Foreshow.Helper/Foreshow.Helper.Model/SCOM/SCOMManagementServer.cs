using System.Security;

namespace Foreshow.Helper.Model.SCOM
{
    public class SCOMManagementServer
    {
        public string Server { get; set; }

        public string Domain { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public SecureString SecurePassword { get; set; }
    }
}