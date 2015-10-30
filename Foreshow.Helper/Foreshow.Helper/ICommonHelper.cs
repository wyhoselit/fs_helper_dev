// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICommonHelper.cs" company="">
//   
// </copyright>
// <summary>
//   Common Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.IO;

    #endregion

    /// <summary>
    ///     Common Helper
    /// </summary>
    public interface ICommonHelper
    {
        /// <summary>
        /// Runs the time.
        /// </summary>
        /// <param name="methondToTime">
        /// The methond to time.
        /// </param>
        /// <returns>
        /// The <see cref="long"/>.
        /// </returns>
        long RunTime(Action methondToTime);

        /// <summary>
        /// Copies the stream.
        /// </summary>
        /// <param name="input">
        /// The input.
        /// </param>
        /// <param name="output">
        /// The output.
        /// </param>
        void CopyStream(Stream input, Stream output);
    }
}