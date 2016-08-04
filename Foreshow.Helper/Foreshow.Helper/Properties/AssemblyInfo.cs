// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AssemblyInfo.cs" company="">
//   
// </copyright>
// <summary>
//   AssemblyInfo.cs
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#region

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.

using System.Reflection;
using System.Runtime.InteropServices;

using log4net.Config;

#endregion

[assembly: AssemblyTitle("Foreshow Helper")]
[assembly: AssemblyDescription("Foreshow Helper")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Foreshow")]
[assembly: AssemblyProduct("Foreshow.Helper.Properties")]
[assembly: AssemblyCopyright("Copyright ©  2015")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("2685c0bf-611b-4382-bc35-c4b012f8ba73")]

// Version information for an assembly consists of the following four values:
//      Major Version
//      Minor Version
//      Build Number
//      Revision
[assembly: AssemblyVersion("1.2016.16217.0836")]
[assembly: AssemblyFileVersion("1.2016.16217.0836")]
[assembly: Repository("ForeshowHelper")]
[assembly: XmlConfigurator(ConfigFile = @"FSHelper.Log.config", Watch = true)]

    //http://stackoverflow.com/questions/14288206/log4net-multiple-projects
    //http://stackoverflow.com/questions/10380123/log-multiple-assemblies-using-log4net

    //http://www.codeproject.com/Articles/18720/Use-Multiple-log-net-Outputs-from-One-Application
    //<appender name="classApp1" type="log4net.Appender.RollingFileAppender">
    //  <file value="NewLog.txt" />
    //  <layout type="log4net.Layout.PatternLayout">
    //    <conversionPattern value="%d [%t] %-5p %c - %m%n" />
    //  </layout>
    //</appender>
    //    <logger name="ClassLibrary1">
    //  <level value="ERROR" />
    //  <maximumFileSize value="256KB" />
    //  <param name="Threshold" value="ERROR"/>

    //  <appender-ref ref="classApp1" />
    //</logger>
//http://stackoverflow.com/questions/1999382/intermittent-log4net-rollingfileappender-locked-file-issue
//http://hectorcorrea.com/blog/log4net-thread-safe-but-not-process-safe/17

//<appender name="LogFileAppender" type="log4net.Appender.RollingFileAppender,log4net">
//  <file type="log4net.Util.PatternString" value=".\\App_Data\\Log[%processid]" />
//  <param name="AppendToFile" value="true" />
//  <datePattern value=".yyyy-MM-dd'.txt'" />
//  <rollingStyle value="Composite" />
//  <maxSizeRollBackups value="5" />
//  <maximumFileSize value="100KB" />
//  <staticLogFileName value="true" />
//  <layout type="log4net.Layout.PatternLayout">
//    <conversionPattern value="[LOGENTRY] %date %-5level %logger{2} - %message %newline" />
//  <layout>
//<appender>
//http://stackoverflow.com/questions/27493863/log4net-not-logging-in-worker-threads-with-minimallock-model
//http://stackoverflow.com/questions/1165084/log4net-rolling-daily-filename-with-date-in-the-file-name
//http://stackoverflow.com/questions/1165084/log4net-rolling-daily-filename-with-date-in-the-file-name


