#region

using System;
using log4net;

#endregion

namespace Foreshow.Helper
{

    //http://www.c-sharpcorner.com/uploadfile/mgold/extending-the-string-class/
    public static class DebugExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(DebugExtensions));

        public static void ToLoggerDebug(this object obj, string message, params object[] args)
        {
            Logger.Debug(message.FormatString(args));
            Logger.Debug(obj.ToJson());
        }
        public static void ToLoggerWarn(this object obj, string message, params object[] args)
        {
            Logger.Warn(message.FormatString(args));
            Logger.Warn(obj.ToJson());
        }
        public static void ToLoggerError(this object obj, string message, params object[] args)
        {
            Logger.Error(message.FormatString(args));
            Logger.Error(obj.ToJson());
        }
        public static void ToLoggerError(this object obj,Exception exp, string message, params object[] args)
        {
            Logger.Error(message.FormatString(args));
            Logger.Error(obj.ToJson());
            Logger.Error("Exception.",exp);
        }

        public static void PrintConsole(this object obj, string message)
        {
            Console.WriteLine("\n{0} \nObject: {1}\nJson Value: {2}\n\n", message, obj.GetType().Name, obj.ToJson());
        }
        
    }
}