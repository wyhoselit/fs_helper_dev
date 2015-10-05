#region

using System.Diagnostics;
using System.Reflection;
using log4net;

#endregion

namespace Foreshow.Helper
{
    public static class LoggerExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static string TraceError(this string message)
        {
//        http://www.hanselman.com/blog/GettingTheLineNumberAndFileNameFromC.aspx
            var callStack = new StackFrame(1, true);
            return message.Add(
                " Method: " + callStack.GetMethod(),
                "File: " + callStack.GetFileName(),
                "Line: " + callStack.GetFileLineNumber()
                );
        }

        public static string TraceMethod(this string message)
        {
            //        http://www.hanselman.com/blog/GettingTheLineNumberAndFileNameFromC.aspx
            var callStack = new StackFrame(1, true);
            return message.Add(
                " <" + callStack.GetMethod() + ">",
                " @ " + callStack.GetFileLineNumber()
                );
        }
    }
}