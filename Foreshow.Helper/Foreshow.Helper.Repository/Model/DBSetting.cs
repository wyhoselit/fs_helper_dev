// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DbSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The db setting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Repository.Model
{
    /// <summary>
    /// The db setting.
    /// </summary>
    public class DbSetting
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DbSetting"/> class.
        /// </summary>
        public DbSetting()
        {
            DataSource = ".";
            IntegratedSecuity = true;
        }

        /// <summary>
        /// Gets or sets the data source.
        /// </summary>
        public string DataSource { get; set; }

        /// <summary>
        /// Gets or sets the database.
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether integrated secuity.
        /// </summary>
        public bool IntegratedSecuity { get; set; }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        public string Password { get; set; }
    }
}