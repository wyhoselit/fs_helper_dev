// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogFileConfigurationTests.cs" company="">
//   
// </copyright>
// <summary>
//   The log file configuration tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Test.Model
{
    #region

    using System;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper.FET.Model;
    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The log file configuration tests.
    /// </summary>
    [TestClass()]
    [Ignore]
    public class LogFileConfigurationTests
    {
        /// <summary>
        /// The call traffic repo pre define log config test.
        /// </summary>
        [TestMethod()]
        [TestCategory("Traffic.LogFileConfig")]
        public void CallTrafficRepoPreDefineLogConfigTest()
        {
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLogConfig.conf");
            File.Delete(configurationFile);
            var configuration = new LogFileConfiguration();
            configuration.LogFolder = @"C:\Traffic\Log";
            configuration.IdFilterList = "id1,id2,id3,id4".Split(",").ToList();

            Console.WriteLine("Origin Log Config");
            Console.WriteLine(configuration.ToJson());

            var trafficRepo = new TrafficRepository(configuration);

            // Change Value Test
            trafficRepo.Configuration.CacheFolder = @"Change cache Folder";

            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("Saved Config File ");
            Console.WriteLine(savedConfig.ToJson());

            Assert.AreEqual(configuration.LogFolder, savedConfig.LogFolder);

            Assert.AreNotEqual(trafficRepo.Configuration.CacheFolder, savedConfig.CacheFolder);
        }

        /// <summary>
        /// The call traffic repo default log config test.
        /// </summary>
        [TestMethod()]
        [TestCategory("Traffic.LogFileConfig")]
        public void CallTrafficRepoDefaultLogConfigTest()
        {
            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLogConfig.conf");
            File.Delete(configurationFile);

            var trafficRepo = new TrafficRepository();
            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("Saved Config File ");
            Console.WriteLine(savedConfig.ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        /// The save log file configuration test.
        /// </summary>
        [TestMethod]
        [TestCategory("Traffic.LogFileConfig")]
        [Ignore]
        public void SaveLogFileConfigurationTest()
        {
            Console.WriteLine("C:\\Traffic\\Log\\Cache\\".IsPathRooted());
            Console.WriteLine("Traffic.log".IsPathRooted());
            Console.WriteLine("Cache\\".IsPathRooted());

            // PrintCurrentDirectory();
            var configuration = new LogFileConfiguration();
            configuration.LogFolder = @"C:\Traffic\Log";
            configuration.IdFilterList = "id1,id2,id3,id4".Split(",").ToList();

            Console.WriteLine("Define Content: ");
            Console.WriteLine(configuration.ToJson(JsonFormatting.Indented));

            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLog.conf");
            configuration.WriteJsonFile(configurationFile, jsonFormat: JsonFormatting.Indented);

            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var configContent = File.ReadAllText(configurationFile);
            Console.WriteLine("Read Json Object Content: ");
            Console.WriteLine(configContent);

            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("saved Content: ");
            Console.WriteLine(savedConfig.ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        /// The print current directory.
        /// </summary>
        public void PrintCurrentDirectory()
        {
            Console.WriteLine("AppDomain.CurrentDomain.BaseDirectory: {0}", AppDomain.CurrentDomain.BaseDirectory);
            Console.WriteLine("Directory.GetCurrentDirectory: {0}", Directory.GetCurrentDirectory());
            Console.WriteLine("Assembly.Location: {0}", this.GetType().Assembly.Location);
        }
    }
}