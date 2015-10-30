// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRange.cs" company="">
//   
// </copyright>
// <summary>
//   The Range interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    /// <summary>
    /// The Range interface.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public interface IRange<T>
    {
        /// <summary>
        ///     Gets or sets the start.
        /// </summary>
        T Start { get; set; }

        /// <summary>
        ///     Gets or sets the end.
        /// </summary>
        T End { get; set; }

        /// <summary>
        /// The includes.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool Includes(T value);

        /// <summary>
        /// The includes.
        /// </summary>
        /// <param name="range">
        /// The range.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool Includes(IRange<T> range);

        /// <summary>
        /// The get intersection.
        /// </summary>
        /// <param name="range1">
        /// The range 1.
        /// </param>
        /// <param name="range2">
        /// The range 2.
        /// </param>
        /// <returns>
        /// The <see cref="IRange"/>.
        /// </returns>
        IRange<T> GetIntersection(IRange<T> range1, IRange<T> range2);

        /// <summary>
        /// The overlap.
        /// </summary>
        /// <param name="range1">
        /// The range 1.
        /// </param>
        /// <param name="range2">
        /// The range 2.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        bool Overlap(IRange<T> range1, IRange<T> range2);
    }
}