// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusMappingExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The status mapping extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsWeb.Repository.Status
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    using FsDashboard.Model.ViewModel;

    #endregion

    /// <summary>
    ///     The status mapping extensions.
    /// </summary>
    public static class StatusMappingExtensions
    {
        /// <summary>
        ///     The to csv format.
        /// </summary>
        /// <param name="dataMapping">
        ///     The data mapping.
        /// </param>
        /// <returns>
        ///     The <see cref="string" />.
        /// </returns>
        public static string ToCsvFormat(this List<StatusDataMappingFormat> dataMapping)
        {
            var thisCsv =
                dataMapping.Select(
                    s =>
                    "{0},{1},{2},{3},{4},{5},{6},{7}".FormatString(
                        s.MappingMode,
                        s.InitialValue,
                        s.MonitoringServer,
                        s.RateServer.TotalMilliseconds,
                        s.ServerItemBrowsePath,
                        s.MonitoringDataProvider,
                        s.RateDataProvider.TotalMilliseconds,
                        s.DataProviderBrowsePath)).ToList().Join("\r\n");
            return thisCsv;
        }

        /// <summary>
        ///     The get property to list.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        /// <param name="name">
        ///     The name.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<string> GetPropertyToList(this object obj, string name)
        {
            var objProp = obj.GetProperties();
            var thisProps = new List<string>();

            thisProps.AddRange(objProp.Select(propertyInfo => "{0}.{1}".FormatString(name, propertyInfo.Name)));
            return thisProps;
        }

        /// <summary>
        ///     The get property top to list.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        /// <param name="top">
        ///     The top.
        /// </param>
        /// <param name="name">
        ///     The name.
        /// </param>
        /// <returns>
        ///     The <see cref="List" />.
        /// </returns>
        public static List<string> GetPropertyTopToList(
            this object obj,
            int top,
            string name = "Top",
            string except = "")
        {
            var objProp = obj.GetProperties();
            var topList = new List<string>();
            for (var t = 0; t < top; t++)
            {
                topList.AddRange(
                    objProp.Select(propertyInfo => "{0}[{1}].{2}".FormatString(name, t, propertyInfo.Name)));
            }

            return
                topList.Except(
                    topList.Where(
                        w =>
                        !except.IsEmpty()
                        && except.Split(",").Any(ef => w.Contains(ef, StringComparison.OrdinalIgnoreCase)))).ToList();
        }

        public static List<string> GetPropertyTopPageToList(
            this object obj,
            int top,
            string name = "Top",
            string except = "")
        {
            var objProp = obj.GetProperties();
            var topList = new List<string>();
            for (var t = 0; t < top; t++)
            {
                topList.AddRange(
                    objProp.Select(propertyInfo => "{0}_{1}.{2}".FormatString(name, t, propertyInfo.Name)));
            }

            return
                topList.Except(
                    topList.Where(
                        w =>
                        !except.IsEmpty()
                        && except.Split(",").Any(ef => w.Contains(ef, StringComparison.OrdinalIgnoreCase)))).ToList();
        }
        public static List<string> GetPropertyTopGroupToList(
            this object obj,
            int top,
            int group = 2,
            string name = "Top",
            string except = "")
        {
            var objProp = obj.GetProperties();
            var topList = new List<string>();
            for (var t = 0; t < top; t++)
            {
                for (int g = 0; g < group; g++)
                {
                    topList.AddRange(
                        objProp.Select(propertyInfo => "{0}[{1}][{2}].{3}".FormatString(name, t, g, propertyInfo.Name)));

                    topList.AddRange(
                        objProp.Select(propertyInfo => "{0}[{1}][{2}].{3}".FormatString(name, t, g, propertyInfo.Name)));
                }
            }

            return
                topList.Except(
                    topList.Where(
                        w =>
                        !except.IsEmpty()
                        && except.Split(",").Any(ef => w.Contains(ef, StringComparison.OrdinalIgnoreCase)))).ToList();
        }
    }
}