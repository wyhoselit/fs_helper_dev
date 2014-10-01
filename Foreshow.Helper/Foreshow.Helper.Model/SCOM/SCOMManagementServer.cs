using System.Security;

namespace Foreshow.Helper.Model.SCOM
{
    public class SCOMManagementServer
    {
        public string Server { get; set; }

        public string Domain { get; set; }

        public string Username { get; set; }

        public SecureString Password { get; set; }
    }
}