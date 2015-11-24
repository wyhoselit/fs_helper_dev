// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AssemblyInfo.cs" company="">
//   
// </copyright>
// <summary>
//   AssemblyInfo.cs
// </summary>
// --------------------------------------------------------------------------------------------------------------------

#region

using System.Reflection;
using System.Runtime.InteropServices;

using log4net.Config;

#endregion

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("Foreshow.Helper.FET")]
[assembly: AssemblyDescription("Helper for FET")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Foreshow")]
[assembly: AssemblyProduct("Foreshow.Helper.FET.Properties")]
[assembly: AssemblyCopyright("Copyright ©  2015")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("f771554e-c925-430b-a8aa-42907215209c")]

// Version information for an assembly consists of the following four values:
//      Major Version
//      Minor Version
//      Build Number
//      Revision
[assembly: AssemblyVersion("1.2015.15328.0409")]
[assembly: AssemblyFileVersion("1.2015.15328.0409")]

// Log4Net configuration file location
//http://stackoverflow.com/questions/1028375/how-do-you-configure-and-enable-log4net-for-a-stand-alone-class-library-assembly
//http://www.codeproject.com/Articles/140911/log4net-Tutorial
//http://haacked.com/archive/2006/09/27/Log4Net_Troubleshooting.aspx/
//http://logging.apache.org/log4net/release/faq.html#internalDebug
[assembly: Repository("Foreshow.Helper.FET")]
[assembly: XmlConfigurator(ConfigFile = @"Foreshow.Helper.FET.Debug.config", Watch = true)]