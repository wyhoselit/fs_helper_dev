using System;
using System.IO;
using System.Text;
using Foreshow.Helper;
using FsHelper.SiteScope.Model;
using FsHelper.SiteScope.Repository;
using log4net;

namespace SiteScope.Api.Debug.Helper
{
    public class SiteScopeEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (Program));
        private readonly SiteScopeRepository _ssRepo;
        private readonly SitescopeConfig _debugConfig;

        public SiteScopeEngine(SitescopeConfig config)
        {
            if (config == null)
            {
                Logger.Error(new ArgumentNullException("No config"));
                throw new ArgumentNullException("No Config.");
            }
            _debugConfig = config;
            SiteScopeConfiguration = new SiteScopeConfiguration
            {
                ApiUrl = config.Server,
                Username = config.Username,
                Password = config.Password
            }; 
            _ssRepo = new SiteScopeRepository(SiteScopeConfiguration);
        }

        public SiteScopeConfiguration SiteScopeConfiguration { get; }

        public void SaveLastDataAnalysis()
        {
            var startMin = (_debugConfig.Start !=null || _debugConfig.Start!=0) 
                                    ?Math.Abs(_debugConfig.Start)  : 1;
            var times = (_debugConfig.Times != null || _debugConfig.Times != 0)
                                    ? Math.Abs(_debugConfig.Times) : 25;

            var debugFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Debugs");
            
            var analysis = new StringBuilder();
            analysis.AppendLine(
                "LastMin,# Kpi,Start,End, last UnixTime(min),last UnixTime(max), last Time(min),last Time(max),Current Time,Age,RawFile");
            for (var i = 1; i <= times; i++)
            {
                var now = DateTime.Now;
                var current = startMin + (times - i);
                var query = new SiteScopeGetDataQuery(current);
                var xmlData = _ssRepo.GetPerformanceDataXml(query);
                var debugFilename = Path.Combine(
                            now.ToString("yyyyMdd_HH"), 
                            "{0}_{1}".FormatString(now.ToString("mm"),
                            current) );
                
                SaveFile(Path.Combine(debugFolder, debugFilename+".xml"), xmlData);
                var start = query.StartTime.DateTimeToUnixTimestamp() *1000;
                var end = query.EndTime.DateTimeToUnixTimestamp() * 1000;

                var perfData = _ssRepo.GetLastData(xmlData);
                SaveFile(Path.Combine(debugFolder, debugFilename + ".csv"),
                    perfData.ToCsv());

                analysis.AppendLine(perfData.ToAnalysisString(current,
                   start,
                   end,
                   now, debugFilename));
                //startMin++;
            }
            var filename =Path.Combine(
                debugFolder,
                "Analysis_" + DateTime.Now.ToString("yyyyMdd_HH") + ".csv"
                );
            SaveFile(filename, analysis.ToString());
            Console.WriteLine(analysis);
        }

        

        private void SaveFile(string filename, string data)
        {
            if (!filename.IsPathRooted())
            {
                filename = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename);
            }
            if (!Directory.Exists(filename.GetFolder()))
            {
                Directory.CreateDirectory(filename.GetFolder());
            }

            if (!File.Exists(filename))
            {
                File.WriteAllText(filename, data, Encoding.UTF8);
            }
            else
            {
                File.AppendAllText(filename, data);
            }
        }
    }
}