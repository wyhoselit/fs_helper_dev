// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusDataConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The status data configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Repository
{
    #region

    using System.Data.Entity;
    using System.Data.Entity.SqlServer;

    #endregion

    /// <summary>
    /// The status data configuration.
    /// </summary>
    public class StatusDataConfiguration : DbConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StatusDataConfiguration"/> class.
        /// </summary>
        public StatusDataConfiguration()
        {
            // http://www.martinwilley.com/net/data/efcodefirstconfig.html
            SetExecutionStrategy("System.Data.SqlClient", () => new SqlAzureExecutionStrategy());

            // SetDefaultConnectionFactory(new LocalDbConnectionFactory("v11.0"));
        }
    }
}