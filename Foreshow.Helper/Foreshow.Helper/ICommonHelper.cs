// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ICommonHelper.cs" company="">
//   
// </copyright>
// <summary>
//   Common Helper
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;
using System.IO;

namespace Foreshow.Helper
{
    #region

    

    #endregion

    /// <summary>
    ///     Common Helper
    /// </summary>
    public interface ICommonHelper
    {
        /// <summary>
        ///     Runs the time.
        /// </summary>
        /// <param name="methondToTime">
        ///     The methond to time.
        /// </param>
        /// <returns>
        ///     The <see cref="long" />.
        /// </returns>
        long GetRunTime(Action methondToTime);

        /// <summary>
        ///     Copies the stream.
        /// </summary>
        /// <param name="input">
        ///     The input.
        /// </param>
        /// <param name="output">
        ///     The output.
        /// </param>
        void CopyStream(Stream input, Stream output);

        T MeasureRunTimeLog<T>(Func<T> func);
    }
}