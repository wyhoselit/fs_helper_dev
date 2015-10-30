// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CommonHelper.cs" company="">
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
    using System.Diagnostics;
    using System.IO;
    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     Common Helper
    /// </summary>
    public class CommonHelper : ICommonHelper
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Runs the time.
        /// </summary>
        /// <param name="methondToTime">
        /// The methond to time.
        /// </param>
        /// <returns>
        /// The <see cref="long"/>.
        /// </returns>
        public long RunTime(Action methondToTime)
        {
            // http://stackoverflow.com/questions/18119018/how-to-use-stopwatch-multiple-times-in-c
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            methondToTime();
            stopWatch.Stop();
            return stopWatch.ElapsedMilliseconds;
        }

        /// <summary>
        /// Copies the stream.
        /// </summary>
        /// <param name="input">
        /// The input.
        /// </param>
        /// <param name="output">
        /// The output.
        /// </param>
        public void CopyStream(Stream input, Stream output)
        {
            // http://stackoverflow.com/questions/864140/write-file-from-assembly-resource-stream-to-disk

            // Insert null checking here for production
            var buffer = new byte[8192];

            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, bytesRead);
            }
        }
    }
}