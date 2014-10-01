using System;

namespace Foreshow.Helper
{
    //http://www.c-sharpcorner.com/uploadfile/mgold/extending-the-string-class/
    public static class DebugExtensions
    {
        public static void PrintConsole(this object obj, string message)
        {
            Console.WriteLine(String.Format("\n{0} \nObject: {1}\nJson Value: {2}\n\n"
                                            , message
                                            , obj.GetType().Name.ToString()
                                            , obj.ToJson()));
        }

        public static void TraceLog(this Object obj, string message)
        {
           LoggingExtensions.Logging.Log.InitializeWith<LoggingExtensions.NLog.NLogLog>();

           obj.Log().Info(() => "{0}".FormatString(message));
        }
    }
}