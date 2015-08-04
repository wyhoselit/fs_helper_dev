using System;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.FET.Test.Model
{
    [TestClass()]
    [Ignore]
    public class LogFileConfigurationTests
    {

        [TestMethod()]
        [TestCategory("Traffic.LogFileConfig")]
        public void CallTrafficRepoPreDefineLogConfigTest()
        {

            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLogConfig.conf");
            File.Delete(configurationFile);
            LogFileConfiguration configuration = new LogFileConfiguration();
            configuration.LogFolder = @"C:\Traffic\Log";
            configuration.IdFilterList = "id1,id2,id3,id4".Split(",").ToList();

            Console.WriteLine("Origin Log Config");
            Console.WriteLine(configuration.ToJson());

            TrafficRepository trafficRepo = new TrafficRepository(configuration);

            //Change Value Test
            trafficRepo.Configuration.CacheFolder = @"Change cache Folder";

            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("Saved Config File ");
            Console.WriteLine(savedConfig.ToJson());

            Assert.AreEqual(configuration.LogFolder, savedConfig.LogFolder);

            Assert.AreNotEqual(trafficRepo.Configuration.CacheFolder, savedConfig.CacheFolder);

        }

        [TestMethod()]
        [TestCategory("Traffic.LogFileConfig")]
        public void CallTrafficRepoDefaultLogConfigTest()
        {

            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLogConfig.conf");
            File.Delete(configurationFile);

            TrafficRepository trafficRepo = new TrafficRepository();
            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("Saved Config File ");
            Console.WriteLine(savedConfig.ToJson(JsonFormatting.Indented));
        }

        [TestMethod]
        [TestCategory("Traffic.LogFileConfig")]
        [Ignore]
        public void SaveLogFileConfigurationTest()
        {
            
            Console.WriteLine("C:\\Traffic\\Log\\Cache\\".IsPathRooted());
            Console.WriteLine("Traffic.log".IsPathRooted());
            Console.WriteLine("Cache\\".IsPathRooted());

            //PrintCurrentDirectory();
            LogFileConfiguration configuration = new LogFileConfiguration();
            configuration.LogFolder = @"C:\Traffic\Log";
            configuration.IdFilterList = "id1,id2,id3,id4".Split(",").ToList();

            Console.WriteLine("Define Content: ");
            Console.WriteLine(configuration.ToJson(JsonFormatting.Indented));

            var appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            var configurationFile = Path.Combine(appBaseDir, "TrafficLog.conf");
            configuration.WriteJsonFile(configurationFile,jsonFormat:JsonFormatting.Indented);

            Assert.AreEqual(expected: true, actual: File.Exists(configurationFile));
            var configContent = File.ReadAllText(configurationFile);
            Console.WriteLine("Read Json Object Content: ");
            Console.WriteLine(configContent);

            var savedConfig = configurationFile.ReadJsonFile<LogFileConfiguration>();
            Console.WriteLine("saved Content: ");
            Console.WriteLine(savedConfig.ToJson(JsonFormatting.Indented));
        }


        public void PrintCurrentDirectory()
        {
            Console.WriteLine("AppDomain.CurrentDomain.BaseDirectory: {0}", AppDomain.CurrentDomain.BaseDirectory);
            Console.WriteLine("Directory.GetCurrentDirectory: {0}", Directory.GetCurrentDirectory());
            Console.WriteLine("Assembly.Location: {0}", this.GetType().Assembly.Location);
        }
    }
}
