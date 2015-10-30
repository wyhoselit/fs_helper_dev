// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IHideObjectMembers.cs" company="">
//   
// </copyright>
// <summary>
//   Helper interface used to hide the base <see cref="T:System.Object" />
//   members from the fluent API to make it much cleaner
//   in Visual Studio intellisense.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System;
    using System.ComponentModel;

    #endregion

    /// <summary>
    ///     Helper interface used to hide the base <see cref="T:System.Object" />
    ///     members from the fluent API to make it much cleaner
    ///     in Visual Studio intellisense.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IHideObjectMembers
    {
        /// <summary>
        /// The get type.
        /// </summary>
        /// <returns>
        /// The <see cref="Type"/>.
        /// </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        Type GetType();

        /// <summary>
        /// The get hash code.
        /// </summary>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        int GetHashCode();

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        string ToString();

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="obj">
        /// The obj.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        bool Equals(object obj);
    }
}