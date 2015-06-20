#region

using System;
using System.ComponentModel;

#endregion

namespace Foreshow.Helper.Communication.Mail
{
    /// <summary>
    ///     Helper interface used to hide the base <see cref="T:System.Object" />
    ///     members from the fluent API to make it much cleaner
    ///     in Visual Studio intellisense.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IHideObjectMembers
    {
        [EditorBrowsable(EditorBrowsableState.Never)]
        Type GetType();

        [EditorBrowsable(EditorBrowsableState.Never)]
        int GetHashCode();

        [EditorBrowsable(EditorBrowsableState.Never)]
        string ToString();

        [EditorBrowsable(EditorBrowsableState.Never)]
        bool Equals(object obj);
    }
}