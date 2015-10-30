// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NetworkShareAccesser.cs" company="">
//   
// </copyright>
// <summary>
//   Provides access to a network share
//   using (NetworkShareAccesser.Access(REMOTE_COMPUTER_NAME,
//   DOMAIN,
//   USER_NAME,
//   PASSWORD))
//   {
//   File.Copy(@"C:\Some\File\To\copy.txt", @"\\REMOTE-COMPUTER\My\Shared\Target\file.txt");
//   }
//   http://stackoverflow.com/questions/659013/accessing-a-shared-file-unc-from-a-remote-non-trusted-domain-with-credentials
//   WARNING: Please make absolutely sure, that Dispose of the NetworkShareAccesser is called
//   (even if you app crashes!), otherwise an open connection will remain on
//   Windows. You can see all open connections by opening the cmd prompt
//   and enter net use.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.NetworkShare
{
    #region

    using System;
    using System.ComponentModel;
    using System.Reflection;
    using System.Runtime.InteropServices;

    using log4net;

    #endregion

    /// <summary>
    ///     Provides access to a network share
    ///     using (NetworkShareAccesser.Access(REMOTE_COMPUTER_NAME,
    ///     DOMAIN,
    ///     USER_NAME,
    ///     PASSWORD))
    ///     {
    ///     File.Copy(@"C:\Some\File\To\copy.txt", @"\\REMOTE-COMPUTER\My\Shared\Target\file.txt");
    ///     }
    ///     http://stackoverflow.com/questions/659013/accessing-a-shared-file-unc-from-a-remote-non-trusted-domain-with-credentials
    ///     WARNING: Please make absolutely sure, that Dispose of the NetworkShareAccesser is called
    ///     (even if you app crashes!), otherwise an open connection will remain on
    ///     Windows. You can see all open connections by opening the cmd prompt
    ///     and enter net use.
    /// </summary>
    public class NetworkShareAccesser : IDisposable
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _remote computer name.
        /// </summary>
        private string _remoteComputerName;

        /// <summary>
        /// The _remote unc name.
        /// </summary>
        private string _remoteUncName;

        /// <summary>
        /// Initializes a new instance of the <see cref="NetworkShareAccesser"/> class.
        /// </summary>
        /// <param name="remoteComputerName">
        /// The remote computer name.
        /// </param>
        private NetworkShareAccesser(string remoteComputerName)
        {
            Logger.Info("NetworkShareAccesser: " + remoteComputerName);
            RemoteComputerName = remoteComputerName;
            ConnectToShare(true);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NetworkShareAccesser"/> class.
        /// </summary>
        /// <param name="remoteComputerName">
        /// The remote computer name.
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        private NetworkShareAccesser(string remoteComputerName, string username, string password)
        {
            Logger.Info("NetworkShareAccesser: " + remoteComputerName);
            RemoteComputerName = remoteComputerName;
            UserName = username;
            Logger.Info("NetworkShareAccesser: " + username);
            Password = password;
            ConnectToShare(false);
        }

        /// <summary>
        /// Gets or sets the remote computer name.
        /// </summary>
        public string RemoteComputerName
        {
            get
            {
                return _remoteComputerName;
            }

            set
            {
                _remoteComputerName = value;
                _remoteUncName = @"\\" + _remoteComputerName;
            }
        }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// The dispose.
        /// </summary>
        public void Dispose()
        {
            DisconnectFromShare(_remoteUncName);
        }

        /// <summary>
        /// The connect to share.
        /// </summary>
        /// <param name="promptUser">
        /// The prompt user.
        /// </param>
        /// <exception cref="Win32Exception">
        /// </exception>
        private void ConnectToShare(bool promptUser)
        {
            Logger.Info("ConnectToShare: " + _remoteUncName);

            var nr = new NETRESOURCE { dwType = RESOURCETYPE_DISK, lpRemoteName = _remoteUncName };
            int result;
            if (promptUser)
            {
                result = WNetUseConnection(
                    IntPtr.Zero, 
                    nr, 
                    string.Empty, 
                    string.Empty, 
                    CONNECT_INTERACTIVE | CONNECT_PROMPT, 
                    null, 
                    null, 
                    null);
            }
            else
            {
                result = WNetUseConnection(IntPtr.Zero, nr, Password, UserName, 0, null, null, null);
            }

            if (result != NO_ERROR)
            {
                throw new Win32Exception(result);
            }
        }

        /// <summary>
        /// Creates a NetworkShareAccesser for the given computer name. The user will be promted to enter credentials
        /// </summary>
        /// <param name="remoteComputerName">
        /// Name of the remote computer.
        /// </param>
        /// <returns>
        /// The <see cref="NetworkShareAccesser"/>.
        /// </returns>
        public static NetworkShareAccesser Access(string remoteComputerName)
        {
            return new NetworkShareAccesser(remoteComputerName);
        }

        /// <summary>
        /// Creates a NetworkShareAccesser for the given computer name using the given domain/computer name, username and
        ///     password
        /// </summary>
        /// <param name="remoteComputerName">
        /// Name of the remote computer.
        /// </param>
        /// <param name="domainOrComputerName">
        /// Name of the domain or computer.
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <returns>
        /// The <see cref="NetworkShareAccesser"/>.
        /// </returns>
        public static NetworkShareAccesser Access(
            string remoteComputerName, 
            string domainOrComputerName, 
            string username, 
            string password)
        {
            return new NetworkShareAccesser(remoteComputerName, domainOrComputerName + @"\" + username, password);
        }

        /// <summary>
        /// Creates a NetworkShareAccesser for the given computer name using the given username (format:
        ///     domainOrComputername\Username) and password
        /// </summary>
        /// <param name="remoteComputerName">
        /// Name of the remote computer.
        /// </param>
        /// <param name="userName">
        /// domainOrComputername\Username
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <returns>
        /// The <see cref="NetworkShareAccesser"/>.
        /// </returns>
        public static NetworkShareAccesser Access(string remoteComputerName, string userName, string password)
        {
            return new NetworkShareAccesser(remoteComputerName, userName, password);
        }

        /// <summary>
        /// The disconnect from share.
        /// </summary>
        /// <param name="remoteUnc">
        /// The remote unc.
        /// </param>
        /// <exception cref="Win32Exception">
        /// </exception>
        private static void DisconnectFromShare(string remoteUnc)
        {
            var result = WNetCancelConnection2(remoteUnc, CONNECT_UPDATE_PROFILE, false);
            if (result != NO_ERROR)
            {
                throw new Win32Exception(result);
            }
        }

        #region Consts

        /// <summary>
        /// The resourc e_ connected.
        /// </summary>
        private const int RESOURCE_CONNECTED = 0x00000001;

        /// <summary>
        /// The resourc e_ globalnet.
        /// </summary>
        private const int RESOURCE_GLOBALNET = 0x00000002;

        /// <summary>
        /// The resourc e_ remembered.
        /// </summary>
        private const int RESOURCE_REMEMBERED = 0x00000003;

        /// <summary>
        /// The resourcetyp e_ any.
        /// </summary>
        private const int RESOURCETYPE_ANY = 0x00000000;

        /// <summary>
        /// The resourcetyp e_ disk.
        /// </summary>
        private const int RESOURCETYPE_DISK = 0x00000001;

        /// <summary>
        /// The resourcetyp e_ print.
        /// </summary>
        private const int RESOURCETYPE_PRINT = 0x00000002;

        /// <summary>
        /// The resourcedisplaytyp e_ generic.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_GENERIC = 0x00000000;

        /// <summary>
        /// The resourcedisplaytyp e_ domain.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_DOMAIN = 0x00000001;

        /// <summary>
        /// The resourcedisplaytyp e_ server.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_SERVER = 0x00000002;

        /// <summary>
        /// The resourcedisplaytyp e_ share.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_SHARE = 0x00000003;

        /// <summary>
        /// The resourcedisplaytyp e_ file.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_FILE = 0x00000004;

        /// <summary>
        /// The resourcedisplaytyp e_ group.
        /// </summary>
        private const int RESOURCEDISPLAYTYPE_GROUP = 0x00000005;

        /// <summary>
        /// The resourceusag e_ connectable.
        /// </summary>
        private const int RESOURCEUSAGE_CONNECTABLE = 0x00000001;

        /// <summary>
        /// The resourceusag e_ container.
        /// </summary>
        private const int RESOURCEUSAGE_CONTAINER = 0x00000002;

        /// <summary>
        /// The connec t_ interactive.
        /// </summary>
        private const int CONNECT_INTERACTIVE = 0x00000008;

        /// <summary>
        /// The connec t_ prompt.
        /// </summary>
        private const int CONNECT_PROMPT = 0x00000010;

        /// <summary>
        /// The connec t_ redirect.
        /// </summary>
        private const int CONNECT_REDIRECT = 0x00000080;

        /// <summary>
        /// The connec t_ updat e_ profile.
        /// </summary>
        private const int CONNECT_UPDATE_PROFILE = 0x00000001;

        /// <summary>
        /// The connec t_ commandline.
        /// </summary>
        private const int CONNECT_COMMANDLINE = 0x00000800;

        /// <summary>
        /// The connec t_ cm d_ savecred.
        /// </summary>
        private const int CONNECT_CMD_SAVECRED = 0x00001000;

        /// <summary>
        /// The connec t_ localdrive.
        /// </summary>
        private const int CONNECT_LOCALDRIVE = 0x00000100;

        #endregion

        #region Errors

        /// <summary>
        /// The n o_ error.
        /// </summary>
        private const int NO_ERROR = 0;

        /// <summary>
        /// The erro r_ acces s_ denied.
        /// </summary>
        private const int ERROR_ACCESS_DENIED = 5;

        /// <summary>
        /// The erro r_ alread y_ assigned.
        /// </summary>
        private const int ERROR_ALREADY_ASSIGNED = 85;

        /// <summary>
        /// The erro r_ ba d_ device.
        /// </summary>
        private const int ERROR_BAD_DEVICE = 1200;

        /// <summary>
        /// The erro r_ ba d_ ne t_ name.
        /// </summary>
        private const int ERROR_BAD_NET_NAME = 67;

        /// <summary>
        /// The erro r_ ba d_ provider.
        /// </summary>
        private const int ERROR_BAD_PROVIDER = 1204;

        /// <summary>
        /// The erro r_ cancelled.
        /// </summary>
        private const int ERROR_CANCELLED = 1223;

        /// <summary>
        /// The erro r_ extende d_ error.
        /// </summary>
        private const int ERROR_EXTENDED_ERROR = 1208;

        /// <summary>
        /// The erro r_ invali d_ address.
        /// </summary>
        private const int ERROR_INVALID_ADDRESS = 487;

        /// <summary>
        /// The erro r_ invali d_ parameter.
        /// </summary>
        private const int ERROR_INVALID_PARAMETER = 87;

        /// <summary>
        /// The erro r_ invali d_ password.
        /// </summary>
        private const int ERROR_INVALID_PASSWORD = 1216;

        /// <summary>
        /// The erro r_ mor e_ data.
        /// </summary>
        private const int ERROR_MORE_DATA = 234;

        /// <summary>
        /// The erro r_ n o_ mor e_ items.
        /// </summary>
        private const int ERROR_NO_MORE_ITEMS = 259;

        /// <summary>
        /// The erro r_ n o_ ne t_ o r_ ba d_ path.
        /// </summary>
        private const int ERROR_NO_NET_OR_BAD_PATH = 1203;

        /// <summary>
        /// The erro r_ n o_ network.
        /// </summary>
        private const int ERROR_NO_NETWORK = 1222;

        /// <summary>
        /// The erro r_ ba d_ profile.
        /// </summary>
        private const int ERROR_BAD_PROFILE = 1206;

        /// <summary>
        /// The erro r_ canno t_ ope n_ profile.
        /// </summary>
        private const int ERROR_CANNOT_OPEN_PROFILE = 1205;

        /// <summary>
        /// The erro r_ devic e_ i n_ use.
        /// </summary>
        private const int ERROR_DEVICE_IN_USE = 2404;

        /// <summary>
        /// The erro r_ no t_ connected.
        /// </summary>
        private const int ERROR_NOT_CONNECTED = 2250;

        /// <summary>
        /// The erro r_ ope n_ files.
        /// </summary>
        private const int ERROR_OPEN_FILES = 2401;

        // public struct ErrorClass
        // {
        // public int num;
        // public string message;
        // public ErrorClass(int num, string message)
        // {
        // this.num = num;
        // this.message = message;
        // }
        // }
        // // Created with excel formula:
        // // ="new ErrorClass("&A1&", """&PROPER(SUBSTITUTE(MID(A1,7,LEN(A1)-6), "_", " "))&"""), "
        // 		private static ErrorClass[] ERROR_LIST = new ErrorClass[]
        // 		{
        // 		    new ErrorClass(ERROR_ACCESS_DENIED, "Error: Asscess Denied"),
        // new ErrorClass(ERROR_ALREADY_ASSIGNED, "Error: Already Assigned"), 
        // 			new ErrorClass(ERROR_BAD_DEVICE, "Error: Bad Device"), 
        // 			new ErrorClass(ERROR_BAD_NET_NAME, "Error: Bad Net Name"), 
        // 			new ErrorClass(ERROR_BAD_PROVIDER, "Error: Bad Provider"), 
        // 			new ErrorClass(ERROR_CANCELLED, "Error: Cancelled"), 
        // 			new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"), 
        // 			new ErrorClass(ERROR_INVALID_ADDRESS, "Error: Invalid Address"), 
        // 			new ErrorClass(ERROR_INVALID_PARAMETER, "Error: Invalid Parameter"), 
        // 			new ErrorClass(ERROR_INVALID_PASSWORD, "Error: Invalid Password"), 
        // 			new ErrorClass(ERROR_MORE_DATA, "Error: More Data"), 
        // 			new ErrorClass(ERROR_NO_MORE_ITEMS, "Error: No More Items"), 
        // 			new ErrorClass(ERROR_NO_NET_OR_BAD_PATH, "Error: No Net Or Bad Path"), 
        // 			new ErrorClass(ERROR_NO_NETWORK, "Error: No Network"), 
        // 			new ErrorClass(ERROR_BAD_PROFILE, "Error: Bad Profile"), 
        // 			new ErrorClass(ERROR_CANNOT_OPEN_PROFILE, "Error: Cannot Open Profile"), 
        // 			new ErrorClass(ERROR_DEVICE_IN_USE, "Error: Device In Use"), 
        // 			new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"), 
        // 			new ErrorClass(ERROR_NOT_CONNECTED, "Error: Not Connected"), 
        // 			new ErrorClass(ERROR_OPEN_FILES, "Error: Open Files"), 
        // 		};
        // private static string getErrorForNumber(int errNum)
        // {
        // return ERROR_LIST
        // .Where(ec => ec.num == errNum)
        // .First()
        // .message ?? "Error: Unknown, " + errNum;
        // }
        #endregion

        #region PInvoke Signatures

        /// <summary>
        /// The w net use connection.
        /// </summary>
        /// <param name="hwndOwner">
        /// The hwnd owner.
        /// </param>
        /// <param name="lpNetResource">
        /// The lp net resource.
        /// </param>
        /// <param name="lpPassword">
        /// The lp password.
        /// </param>
        /// <param name="lpUserId">
        /// The lp user id.
        /// </param>
        /// <param name="dwFlags">
        /// The dw flags.
        /// </param>
        /// <param name="lpAccessName">
        /// The lp access name.
        /// </param>
        /// <param name="lpBufferSize">
        /// The lp buffer size.
        /// </param>
        /// <param name="lpResult">
        /// The lp result.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        [DllImport("Mpr.dll")]
        private static extern int WNetUseConnection(
            IntPtr hwndOwner, 
            NETRESOURCE lpNetResource, 
            string lpPassword, 
            string lpUserId, 
            int dwFlags, 
            string lpAccessName, 
            string lpBufferSize, 
            string lpResult);

        /// <summary>
        /// The w net cancel connection 2.
        /// </summary>
        /// <param name="lpName">
        /// The lp name.
        /// </param>
        /// <param name="dwFlags">
        /// The dw flags.
        /// </param>
        /// <param name="fForce">
        /// The f force.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        [DllImport("Mpr.dll")]
        private static extern int WNetCancelConnection2(string lpName, int dwFlags, bool fForce);

        /// <summary>
        /// The netresource.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private class NETRESOURCE
        {
            /// <summary>
            /// The dw scope.
            /// </summary>
            public int dwScope = 0;

            /// <summary>
            /// The dw type.
            /// </summary>
            public int dwType;

            /// <summary>
            /// The dw display type.
            /// </summary>
            public int dwDisplayType = 0;

            /// <summary>
            /// The dw usage.
            /// </summary>
            public int dwUsage = 0;

            /// <summary>
            /// The lp local name.
            /// </summary>
            public string lpLocalName = string.Empty;

            /// <summary>
            /// The lp remote name.
            /// </summary>
            public string lpRemoteName = string.Empty;

            /// <summary>
            /// The lp comment.
            /// </summary>
            public string lpComment = string.Empty;

            /// <summary>
            /// The lp provider.
            /// </summary>
            public string lpProvider = string.Empty;
        }

        #endregion
    }
}