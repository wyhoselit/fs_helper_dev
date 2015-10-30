// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SCOMManagementServer.cs" company="">
//   
// </copyright>
// <summary>
//   The scom management server.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    #region

    using System.Security;

    #endregion

    /// <summary>
    ///     The scom management server.
    /// </summary>
    public class SCOMManagementServer
    {
        /// <summary>
        ///     Gets or sets the server.
        /// </summary>
        public string Server { get; set; }

        /// <summary>
        ///     Gets or sets the domain.
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        ///     Gets or sets the username.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        ///     Gets or sets the password.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        ///     Gets or sets the secure password.
        /// </summary>
        public SecureString SecurePassword { get; set; }
    }
}