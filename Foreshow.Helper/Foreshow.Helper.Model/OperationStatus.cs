#region

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using log4net;

#endregion

namespace Foreshow.Helper.Model
{
    [DebuggerDisplay("Status: {Status}")]
    public class OperationStatus
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);


        private readonly IList<string> _messages = new List<string>();
        private string _message = string.Empty;
        private Stopwatch _stopWatch = new Stopwatch();

        public bool Status { get; set; }

        public int RecordsAffected { get; set; }

        public string Message
        {
            get
            {
                if (Stopwatch.ElapsedMilliseconds > 0)
                    return String.Format("{0} @ Runtime: {1}s", _message, Stopwatch.ElapsedMilliseconds/1000);
                return _message;
            }
            set { _message += ((_message.Any()) ?  Environment.NewLine  : "") + value; }
        }

        public Stopwatch Stopwatch
        {
            //http://stackoverflow.com/questions/243351/environment-tickcount-vs-datetime-now
            //http://stackoverflow.com/questions/28637/is-datetime-now-the-best-way-to-measure-a-functions-performance
            get { return _stopWatch; }
            set { _stopWatch = value; }
        }

        public IList<string> Messages
        {
            get { return _messages; }
            set
            {
                if (value != null)
                {
                    _messages.Add(String.Format("{0}: {1}"
                        , DateTime.Now.ToString("MM/dd HH:mm:ss")
                        , value
                        ));
                }
            }
        }

        public Object OperationID { get; set; }

        public Object Data { get; set; }

        public string ExceptionMessage { get; set; }

        public string ExceptionStackTrace { get; set; }

        public string ExceptionInnerMessage { get; set; }

        public string ExceptionInnerStackTrace { get; set; }

        public void DebugPrint()
        {
//            Debug.Print(Message);
//            Debug.Print(ExceptionStackTrace);
//            Debug.Print(ExceptionMessage);
//            Debug.Print(ExceptionInnerMessage);
//            Debug.Print(ExceptionInnerStackTrace);
            foreach (var message in Messages)
            {
                Logger.Debug("OperationStatus: " + message);
//                Debug.Print(message);
            }
        }

        public static OperationStatus CreateFromException(string message, Exception ex)
        {
            var callStack = new StackFrame(1, true);
            message += " Method: " + callStack.GetMethod() +
                       " File: " + callStack.GetFileName() +
                       " Line: " + callStack.GetFileLineNumber();
            var opStatus = new OperationStatus
            {
                Status = false,
                Message = message,
                OperationID = null
            };
            Logger.Error("OperationStatus: " + message);

            if (ex == null) return opStatus;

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