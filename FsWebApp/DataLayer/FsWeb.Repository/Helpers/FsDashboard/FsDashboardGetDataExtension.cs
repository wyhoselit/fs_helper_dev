// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardGetDataExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard get data extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Helpers.FsDashboard
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;

    using FsWeb.Models;

    using global::FsDashboard.Model;

    using log4net;
    using AutoMapper;

    using Foreshow.Helper;

    using FsWeb.Repository.Nagios.Helpers;
    using FsWeb.Repository.Netiq.Helpers;
    using FsWeb.Repository.Scom.Helpers;

    #endregion

    /// <summary>
    /// The fs dashboard get data extension.
    /// </summary>
    public static class FsDashboardGetDataExtension
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    }
}