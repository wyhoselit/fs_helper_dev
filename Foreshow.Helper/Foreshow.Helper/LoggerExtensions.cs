// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoggerExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The logger extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System.Diagnostics;
    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     The logger extensions.
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The trace error.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string TraceError(this string message)
        {
            // http://www.hanselman.com/blog/GettingTheLineNumberAndFileNameFromC.aspx
            var callStack = new StackFrame(1, true);
            return message.Add(
                " Method: " + callStack.GetMethod(), 
                "File: " + callStack.GetFileName(), 
                "Line: " + callStack.GetFileLineNumber());
        }

        /// <summary>
        /// The trace method.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public static string TraceMethod(this string message)
        {
            // http://www.hanselman.com/blog/GettingTheLineNumberAndFileNameFromC.aspx
            var callStack = new StackFrame(1, true);
            return message.Add(" <" + callStack.GetMethod() + ">", " @ " + callStack.GetFileLineNumber());
        }
    }
}