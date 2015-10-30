// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusServerConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The status server configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Model
{
    #region

    using System;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper.Repository.Model;

    #endregion

    /// <summary>
    /// The status server configuration.
    /// </summary>
    public class StatusServerConfiguration
    {
        /// <summary>
        /// The _profile definition.
        /// </summary>
        private ArrayOfProfileDefinition _profileDefinition;

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusServerConfiguration"/> class.
        /// </summary>
        /// <param name="calculationProfile">
        /// The calculation profile.
        /// </param>
        /// <param name="dbSetting">
        /// The database setting.
        /// </param>
        public StatusServerConfiguration(string calculationProfile, DbSetting dbSetting)
        {
            DbSetting = dbSetting;
            CalculationProfile = calculationProfile;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatusServerConfiguration"/> class.
        /// </summary>
        /// <param name="calculationProfile">
        /// The calculation profile.
        /// </param>
        /// <param name="dataSource">
        /// The data source.
        /// </param>
        /// <param name="database">
        /// The database.
        /// </param>
        /// <param name="integratedSecurity">
        /// if set to <c>true</c> [integrated security].
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        public StatusServerConfiguration(
            string calculationProfile, 
            string dataSource, 
            string database, 
            bool integratedSecurity = true, 
            string username = "", 
            string password = "")
        {
            DbSetting = new DbSetting
                            {
                                DataSource = dataSource, 
                                Database = database, 
                                IntegratedSecuity = integratedSecurity, 
                                UserName = username, 
                                Password = password
                            };
            CalculationProfile = calculationProfile;
        }

        /// <summary>
        /// Gets or sets the db setting.
        /// </summary>
        public DbSetting DbSetting { get; set; }

        /// <summary>
        /// Gets or sets the calculation profile.
        /// </summary>
        public string CalculationProfile { get; set; }

        /// <summary>
        ///     Gets or sets the database grooming period.
        /// </summary>
        /// <value>
        ///     The database grooming period.
        /// </value>
        public TimeSpan DbGroomingPeriod { get; set; }

        /// <summary>
        /// Gets the profile definitions.
        /// </summary>
        public ArrayOfProfileDefinition ProfileDefinitions
        {
            get
            {
                if (_profileDefinition.IsNotNull())
                {
                    return _profileDefinition;
                }

                if (!File.Exists(CalculationProfile))
                {
                    if (!CalculationProfile.IsPathRooted())
                    {
                        CalculationProfile = Path.Combine(
                            Assembly.GetExecutingAssembly().Location.GetFolder(), 
                            CalculationProfile);
                    }

                    if (!File.Exists(CalculationProfile))
                    {
                        return null;
                    }
                }

                _profileDefinition = CalculationProfile.ReadXmlFile<ArrayOfProfileDefinition>();

                return _profileDefinition;
            }
        }
    }
}