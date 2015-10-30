// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AutoMapperConfiguration.cs" company="">
//   
// </copyright>
// <summary>
//   The auto mapper configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model
{
    #region

    using System;

    using AutoMapper;

    #endregion

    /// <summary>
    /// The auto mapper configuration.
    /// </summary>
    [Obsolete]
    public static class AutoMapperConfiguration
    {
        /// <summary>
        /// The configuration.
        /// </summary>
        public static void Configuration()
        {
            ////http://stackoverflow.com/questions/6825244/where-to-place-automapper-createmaps
            Mapper.Initialize(
                cfg =>
                    {
                        cfg.AddProfile(new TrafficRawAutoMapProfile());
                        cfg.AddProfile(new LogStatusRawAutoMapProfile());
                    });
        }
    }
}