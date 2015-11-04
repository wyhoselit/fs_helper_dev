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
[assembly: AssemblyVersion("1.2015.15308.0944")]
[assembly: AssemblyFileVersion("1.2015.15308.0944")]
[assembly: Repository("Foreshow.Helper")]
[assembly: XmlConfigurator(ConfigFile = @"Foreshow.Helper.Debug.config", Watch = true)]