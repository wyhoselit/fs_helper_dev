using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using log4net.Core;

namespace Foreshow.Helper
{
    public static class LoggerExtensions
    {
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
                " <" + callStack.GetMethod() +">",
                " @ " + callStack.GetFileLineNumber()
                );
        }

    }
}
