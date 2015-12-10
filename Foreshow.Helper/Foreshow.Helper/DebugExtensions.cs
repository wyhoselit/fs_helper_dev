// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DebugExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   Debug Extension
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper
{
    #region

    using System;
    using System.Reflection;

    using log4net;

    #endregion

    // http://www.c-sharpcorner.com/uploadfile/mgold/extending-the-string-class/
    /// <summary>
    ///     Debug Extension
    /// </summary>
    public static class DebugExtensions
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// To the logger debug.
        /// </summary>
        /// <param name="obj">
        /// The object.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="args">
        /// The arguments.
        /// </param>
        public static void ToLoggerDebug(this object obj, string message, params object[] args)
        {
            Logger.Debug(message.FormatString(args));
            Logger.Debug(obj.ToJsonNullIgnore());
        }

        /// <summary>
        /// To the logger warn.
        /// </summary>
        /// <param name="obj">
        /// The object.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="args">
        /// The arguments.
        /// </param>
        public static void ToLoggerWarn(this object obj, string message, params object[] args)
        {
            Logger.Warn(message.FormatString(args));
            Logger.Warn(obj.ToJsonNullIgnore());
        }

        /// <summary>
        /// To the logger error.
        /// </summary>
        /// <param name="obj">
        /// The object.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="args">
        /// The arguments.
        /// </param>
        public static void ToLoggerError(this object obj, string message, params object[] args)
        {
            Logger.Error(message.FormatString(args));
            Logger.Error(obj.ToJsonNullIgnore());
        }

        /// <summary>
        /// To the logger error.
        /// </summary>
        /// <param name="obj">
        /// The object.
        /// </param>
        /// <param name="exp">
        /// The exp.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="args">
        /// The arguments.
        /// </param>
        public static void ToLoggerError(this object obj, Exception exp, string message, params object[] args)
        {
            Logger.Error(message.FormatString(args));
            Logger.Error(obj.ToJsonNullIgnore());
            Logger.Error("Exception.", exp);
        }

        /// <summary>
        /// Prints the console.
        /// </summary>
        /// <param name="obj">
        /// The object.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        public static void PrintConsole(this object obj, string message)
        {
            Console.WriteLine("\n{0} \nObject: {1}\nJson Value: {2}\n\n", message, obj.GetType().Name, obj.ToJsonNullIgnore());
        }
    }
}