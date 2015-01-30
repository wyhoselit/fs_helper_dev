using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Foreshow.Helper.Model
{
    [DebuggerDisplay("Status: {Status}")]
    public class OperationStatus
    {
        private IList<string> _trace = new List<string>();
        private IList<string> _messages = new List<string>();
        private string _message = string.Empty;
        private Stopwatch _stopWatch = new Stopwatch();

        public bool Status { get; set; }

        public int RecordsAffected { get; set; }

        public string Message
        {
            get
            {
                if (this.Stopwatch.ElapsedMilliseconds > 0)
                    return String.Format("{0} @ Runtime: {1}s", _message, Stopwatch.ElapsedMilliseconds / 1000);
                else return _message;
            }
            set
            {
                _message += ((_message.Length > 0) ? ";" : "") + value;
            }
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
                                    , value.ToString()
                                    ));
                }
            }
        }

        public IList<string> Traces
        {
            get { return _trace; }
            set
            {
                if (value != null)
                {
                    _trace.Add(String.Format("{0}: {1}"
                                    , DateTime.Now.ToString("MM/dd HH:mm:ss")
                                    , value.ToString()
                                    ));
                }
            }
        }

        public void DebugPrint()
        {
            Debug.Print(this.Message);
            Debug.Print(this.ExceptionStackTrace);
            Debug.Print(this.ExceptionMessage);
            Debug.Print(this.ExceptionInnerMessage);
            Debug.Print(this.ExceptionInnerStackTrace);
            foreach (var message in this.Messages)
            {
                Debug.Print(message);
            }
            foreach (var trace in this.Traces)
            {
                Debug.Print(trace);
            }
        }

        public Object OperationID { get; set; }

        public Object Data { get; set; }

        public string ExceptionMessage { get; set; }

        public string ExceptionStackTrace { get; set; }

        public string ExceptionInnerMessage { get; set; }

        public string ExceptionInnerStackTrace { get; set; }

        public static OperationStatus CreateFromException(string message, Exception ex)
        {
            var opStatus = new OperationStatus
            {
                Status = false,
                Message = message,
                OperationID = null
            };

            if (ex != null)
            {
                opStatus.ExceptionMessage = ex.Message;
                opStatus.ExceptionStackTrace = ex.StackTrace;
                opStatus.ExceptionInnerMessage = (ex.InnerException == null) ? null : ex.InnerException.Message;
                opStatus.ExceptionInnerStackTrace = (ex.InnerException == null) ? null : ex.InnerException.StackTrace;
            }
            return opStatus;
        }
    }
}