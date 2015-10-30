// --------------------------------------------------------------------------------------------------------------------
// <copyright file="VirtualTreeExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The virtual tree extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Status.Extensions
{
    #region

    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Media;

    #endregion

    /// <summary>
    /// The virtual tree extensions.
    /// </summary>
    public static class VirtualTreeExtensions
    {
        /// <summary>
        /// The find visual children.
        /// </summary>
        /// <param name="depObj">
        /// The dep obj.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IEnumerable"/>.
        /// </returns>
        public static IEnumerable<T> FindVisualChildren<T>(this DependencyObject depObj) where T : DependencyObject
        {
            // http://stackoverflow.com/questions/974598/find-all-controls-in-wpf-window-by-type
            if (depObj == null)
            {
                yield break;
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                var child = VisualTreeHelper.GetChild(depObj, i);
                if (child.IsNotNull() && child is T)
                {
                    yield return (T)child;
                }

                foreach (var childOfChild in FindVisualChildren<T>(child))
                {
                    yield return childOfChild;
                }
            }
        }
    }
}