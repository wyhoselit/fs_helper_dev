// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SCOMMonitoringObject.cs" company="">
//   
// </copyright>
// <summary>
//   Monitoring Object to Helper MonitoringObject
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text;
    using System.Text.RegularExpressions;

    #endregion

    /// <summary>
    ///     Monitoring Object to Helper MonitoringObject
    /// </summary>
    public class SCOMMonitoringObject
    {
        // http://technet.microsoft.com/en-us/library/hh531736.aspx

        // Microsoft.EnterpriseManagement.Core.dll
        // http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid_members.aspx

        /// <summary>
        ///     Gets or sets the id.
        /// </summary>
        [Key]
        public virtual Guid Id { get; set; } // MonitoringBaseWithId.Id
        // http://msdn.microsoft.com/en-us/library/microsoft.enterprisemanagement.common.monitoringbasewithid.id.aspx
        // BaseManagedEntityId

        /// <summary>
        ///     Gets or sets the display name.
        /// </summary>
        public virtual string DisplayName { get; set; }

        /// <summary>
        ///     Gets or sets the full name.
        /// </summary>
        public virtual string FullName { get; set; }

        /// <summary>
        ///     Gets or sets the name.
        /// </summary>
        public virtual string Name { get; set; }

        /// <summary>
        ///     Gets or sets the path.
        /// </summary>
        public virtual string Path { get; set; }

        /// <summary>
        ///     Gets the display name long format.
        /// </summary>
        public string DisplayNameLongFormat
        {
            get
            {
                var sb = new StringBuilder();

                sb.Append((this.Path != null && this.Path != string.Empty) ? this.Path + ";" : string.Empty);
                sb.Append(
                    (this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path)
                        ? this.DisplayName
                        : string.Empty);
                sb.Append(
                    (this.Name != null && this.Name != string.Empty && this.Name != this.DisplayName)
                        ? "[" + this.Name + "]"
                        : string.Empty);

                return sb.ToString();
            }
        }

        /// <summary>
        ///     Gets the display name short format.
        /// </summary>
        public string DisplayNameShortFormat
        {
            get
            {
                var sb = new StringBuilder();
                var replaceDomain = new Regex(@"(.*?)\..*");
                sb.Append(
                    (this.Path != null && this.Path != string.Empty)
                        ? replaceDomain.Replace(this.Path, @"$1") + ";"
                        : string.Empty);
                sb.Append(
                    (this.DisplayName != null && this.DisplayName != string.Empty && this.DisplayName != this.Path)
                        ? replaceDomain.Replace(this.DisplayName, @"$1")
                        : string.Empty);
                return sb.ToString();
            }
        }
    }
}