// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OperationStatus.cs" company="">
//   
// </copyright>
// <summary>
//   The operation status.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Reflection;

    using log4net;

    #endregion

    /// <summary>
    ///     The operation status.
    /// </summary>
    [DebuggerDisplay("Status: {Status}")]
    public class OperationStatus
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        ///     The _messages.
        /// </summary>
        private readonly IList<string> _messages = new List<string>();

        /// <summary>
        ///     The _message.
        /// </summary>
        private string _message = string.Empty;

        /// <summary>
        ///     The _stop watch.
        /// </summary>
        private Stopwatch _stopWatch = new Stopwatch();

        /// <summary>
        ///     Gets or sets a value indicating whether status.
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        ///     Gets or sets the records affected.
        /// </summary>
        public int RecordsAffected { get; set; }

        /// <summary>
        ///     Gets or sets the message.
        /// </summary>
        public string Message
        {
            get
            {
                if (Stopwatch.ElapsedMilliseconds > 0)
                {
                    return string.Format("{0} @ Runtime: {1}s", _message, Stopwatch.ElapsedMilliseconds / 1000);
                }

                return _message;
            }

            set
            {
                _message += (_message.Any() ? Environment.NewLine : string.Empty) + value;
            }
        }

        /// <summary>
        ///     Gets or sets the stopwatch.
        /// </summary>
        public Stopwatch Stopwatch
        {
            // http://stackoverflow.com/questions/243351/environment-tickcount-vs-datetime-now
            // http://stackoverflow.com/questions/28637/is-datetime-now-the-best-way-to-measure-a-functions-performance
            get
            {
                return _stopWatch;
            }

            set
            {
                _stopWatch = value;
            }
        }

        /// <summary>
        ///     Gets or sets the messages.
        /// </summary>
        public IList<string> Messages
        {
            get
            {
                return _messages;
            }

            set
            {
                if (value != null)
                {
                    _messages.Add(string.Format("{0}: {1}", DateTime.Now.ToString("MM/dd HH:mm:ss"), value));
                }
            }
        }

        /// <summary>
        ///     Gets or sets the operation id.
        /// </summary>
        public object OperationID { get; set; }

        /// <summary>
        ///     Gets or sets the data.
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        ///     Gets or sets the exception message.
        /// </summary>
        public string ExceptionMessage { get; set; }

        /// <summary>
        ///     Gets or sets the exception stack trace.
        /// </summary>
        public string ExceptionStackTrace { get; set; }

        /// <summary>
        ///     Gets or sets the exception inner message.
        /// </summary>
        public string ExceptionInnerMessage { get; set; }

        /// <summary>
        ///     Gets or sets the exception inner stack trace.
        /// </summary>
        public string ExceptionInnerStackTrace { get; set; }

        /// <summary>
        ///     The debug print.
        /// </summary>
        public void DebugPrint()
        {
            // Debug.Print(Message);
            // Debug.Print(ExceptionStackTrace);
            // Debug.Print(ExceptionMessage);
            // Debug.Print(ExceptionInnerMessage);
            // Debug.Print(ExceptionInnerStackTrace);
            foreach (var message in Messages)
            {
                Logger.Debug("OperationStatus: " + message);

                // Debug.Print(message);
            }
        }

        /// <summary>
        /// The create from exception.
        /// </summary>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="ex">
        /// The ex.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public static OperationStatus CreateFromException(string message, Exception ex)
        {
            var callStack = new StackFrame(1, true);
            message += " Method: " + callStack.GetMethod() + " File: " + callStack.GetFileName() + " Line: "
                       + callStack.GetFileLineNumber();
            var opStatus = new OperationStatus { Status = false, Message = message, OperationID = null };
            Logger.Error("OperationStatus: " + message);

            if (ex == null)
            {
                return opStatus;
            }

            Logger.Error("OperationStatus: Exception\n " + ex.Message);
            opStatus.ExceptionMessage = ex.Message;

            Logger.Error("OperationStatus: StackTrace\n " + ex.StackTrace);

            opStatus.ExceptionStackTrace = ex.StackTrace;
            opStatus.ExceptionInnerMessage = (ex.InnerException == null) ? null : ex.InnerException.Message;
            if (opStatus.ExceptionInnerMessage != null)
            {
                Logger.Error("OperationStatus: ExceptionInnerMessage\n " + opStatus.ExceptionInnerMessage);
            }

            opStatus.ExceptionInnerStackTrace = (ex.InnerException == null) ? null : ex.InnerException.StackTrace;
            if (opStatus.ExceptionInnerStackTrace != null)
            {
                Logger.Error("OperationStatus: ExceptionInnerStackTrace\n " + opStatus.ExceptionInnerStackTrace);
            }

            return opStatus;
        }
    }
}