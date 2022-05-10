using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using FSPSHelper.Helper;

namespace FSPSHelper.Model
{
    [Serializable]
    [DebuggerDisplay("Status: {Status}")]
    public class OperationStatus
    {
        /// <summary>
        ///     The logger.
        /// </summary>
        /// <summary>
        ///     The _message.
        /// </summary>
        private string _message = string.Empty;

        public OperationStatus()
            : this(true)
        {
        }

        public OperationStatus(bool status)
        {
            Status = status;
        }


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
            get => _message;

            set => _message = value;
            //_message += (_message.Any() ? Environment.NewLine : string.Empty) + value;
        }
        // http://stackoverflow.com/questions/243351/environment-tickcount-vs-datetime-now
        // http://stackoverflow.com/questions/28637/is-datetime-now-the-best-way-to-measure-a-functions-performance


        /// <summary>
        ///     Gets or sets the operation id.
        /// </summary>
        public object OperationID { get; set; }

        /// <summary>
        ///     Gets or sets the data.
        /// </summary>
        public object Data { get; set; }

        public dynamic DynamicData => Data;
        public ConcurrentBag<object> Trace { get; set; } = new ConcurrentBag<object>();

        /// <summary>
        ///     Gets or sets the exception message.
        /// </summary>
        public string ExceptionMessage { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the exception stack trace.
        /// </summary>
        public string ExceptionStackTrace { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the exception inner message.
        /// </summary>
        public string ExceptionInnerMessage { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the exception inner stack trace.
        /// </summary>
        public string ExceptionInnerStackTrace { get; set; } = string.Empty;

        public string TraceLog
        {
            get
            {
                var trace = string.Empty;
                while (Trace.Count > 0)
                {
                    if (Trace.TryTake(out var t))
                    {
                        if (t is string)
                        {
                            trace += t + "\n";
                        }
                        else
                        {
                            trace += t.ToJson() + "\n";
                        }
                    }
                }

                return trace;
            }
        }

        public void AddTrace(object message, bool consoleWrite = false)
        {
            if (message != null)
            {
                Trace.Add(message);
                //21'0104
                if (consoleWrite)
                {
                    Console.WriteLine(message);
                }
            }
        }

        public void AddTrace(List<object> msgList)
        {
            if (msgList != null)
            {
                foreach (var msg in msgList)
                {
                    Trace.Add(msg);
                }
            }
        }


        public void AddMessage(string message)
        {
            if (message.Length == 0) return;

            _message = $"{_message}{message}\n";
        }

        public void AddMessageLog(string message)
        {
            var thismsg = $"[{DateTime.Now.ToString("yy-MM-dd HH:mm:ss")}] {message}";
            _message = $"{_message}[{thismsg}]\n";
        }

        public void Exception(Exception e)
        {
            //20.10.11
            Console.WriteLine("OperationsStatus: Exception");
            Console.WriteLine(e);
            Status = false;
            if (e == null) return;
            ExceptionMessage = e.Message;

            AddTrace(e.Message);
            //Logger.Error("OperationStatus: StackTrace\n " + ex.StackTrace);

            ExceptionStackTrace = e.StackTrace;

            ExceptionInnerMessage = e.InnerException == null ? null : e.InnerException.Message;
            AddTrace(ExceptionInnerMessage);
            ExceptionInnerStackTrace = e.InnerException == null ? null : e.InnerException.StackTrace;
        }

        /// <summary>
        ///     The create from exception.
        /// </summary>
        /// <param name="message">
        ///     The message.
        /// </param>
        /// <param name="ex">
        ///     The ex.
        /// </param>
        /// <returns>
        ///     The <see cref="OperationStatus" />.
        /// </returns>
        public static OperationStatus CreateFromException(string message, Exception ex)
        {
            //try
            //{
            //    //var callStack = new StackFrame(1, true);
            //    //message += " Method: " + callStack.GetMethod() + " File: " + callStack.GetFileName() + " Line: "
            //    //           + callStack.GetFileLineNumber();
            //    //Logger.Error("OperationStatus CreateFromException: " + message, ex);
            //}
            //catch (Exception)
            //{}

            var opStatus = new OperationStatus {Status = false, Message = message, OperationID = null};


            if (ex == null) return opStatus;
            //20.10.11
            Console.WriteLine("OperationsStatus.CreateFromException:");
            Console.WriteLine(ex);
            //Logger.Error("OperationStatus: Exception\n " + ex.Message);
            opStatus.ExceptionMessage = ex.Message;

            //Logger.Error("OperationStatus: StackTrace\n " + ex.StackTrace);

            opStatus.ExceptionStackTrace = ex.StackTrace;
            opStatus.ExceptionInnerMessage = ex.InnerException == null ? null : ex.InnerException.Message;
            if (opStatus.ExceptionInnerMessage != null)
            {
                //Logger.Error("OperationStatus: ExceptionInnerMessage\n " + opStatus.ExceptionInnerMessage);
            }

            opStatus.ExceptionInnerStackTrace = ex.InnerException == null ? null : ex.InnerException.StackTrace;
            if (opStatus.ExceptionInnerStackTrace != null)
            {
                //Logger.Error("OperationStatus: ExceptionInnerStackTrace\n " + opStatus.ExceptionInnerStackTrace);
            }

            return opStatus;
        }
    }
}