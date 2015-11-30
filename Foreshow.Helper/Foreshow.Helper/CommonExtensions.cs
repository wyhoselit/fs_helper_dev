// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CommonExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Common Extensions for Object
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     Common Extensions for Object
    /// </summary>
    public static class CommonExtensions
    {

        // http://www.dailycoding.com/Posts/top_5_small_but_must_have_extension_methods.aspx
        /// <summary>
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="result">
        /// The result.
        /// </param>
        /// <returns>
        /// </returns>
        public delegate bool TryParseHandler<T>(string value, out T result);

        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Determines whether the specified object is null.
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool IsNull(this object source)
        {
            return source == null;
        }

        /// <summary>
        /// Determines whether [is not null] [the specified object].
        /// </summary>
        /// <param name="source">
        /// The source.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool IsNotNull(this object source)
        {
            return source != null;
        }

        // http://stackoverflow.com/questions/2961656/generic-tryparse

        /// <summary>
        /// Tries the parse.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <param name="handler">
        /// The handler.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public static T TryParse<T>(string value, TryParseHandler<T> handler) where T : struct
        {
            T result;
            return handler(value, out result) ? result : new T();
        }
    }
}