using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.WebApp.Modules;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.WebApp.Modules.Tests
{
    using System.Collections;
    using System.IO;
    using System.Reflection;
    using System.Runtime;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Models;
    using FsWeb.Repository;

    using Nancy;
    using Nancy.Helpers;
    using Nancy.Testing;

    [TestClass()]
    public class SDataModuleTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsDbRepo;

        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            //var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //
            //var dbPath =
            //    @"E:\Projects\FSHelper.Dev\FsWebApp\DataLayer\FsWeb.RepositoryTests\bin\Debug\App_Data\webAppConfig.db";
            var dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";
            //if (File.Exists(dbPath)) File.Delete(dbPath);

            _webAppRepo = new WebAppRepository(dbPath);
            _fsDbRepo = new FsDashboardRepository(_webAppRepo);

            var nagiosConfig = new NagiosConnectorConfiguration()
            {
                Active = true,
                CacheDatabaseMinute = 2,
                CacheFolder =
                    _webAppRepo.Configuration.WebAppCachePath
                    .GetFolder(),
                MysqlServer = "localhost",
                MysqlPort = 3306,
                MysqlDatabase = "nagios",
                MysqlUsername = "nagios",
                MysqlPassword = "nagios",
            };
            //_webAppRepo.SaveNagiosConfiguration(nagiosConfig);

            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<SDataModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsDbRepo);
                }
            );

            _browser = new Browser(bootStrapper);
        }
        [TestMethod()]
        public async Task topNstateViewGetIdTest()
        {
            ///HealthState/TopNStateView/Top[7].Visibility?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P
            var url = HttpUtility.UrlPathEncode(
                "/sdata/healthstate/topNstateView" 
                //+ "[7].Visibility"
                //+ "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P"
            );
            var getIdTest = _browser.Get(url
                    );
            var result = getIdTest.Body.AsString();
            Console.WriteLine(result);
            
            Assert.AreEqual(HttpStatusCode.OK, getIdTest.StatusCode);
        }


        public object GetPropertyValue(object obj, string propertyName)
        {
            try
            {
                //if (propertyName.Contains("."))//complex type nested
                //{
                //    var temp = propertyName.Split(new char[] { '.' }, 2);
                //    return GetPropertyValue(GetPropertyValue(obj, temp[0]), temp[1]);
                //}
                //else
                //{
                //    var prop = obj.GetType().GetProperty(propertyName);
                //    return prop != null ? prop.GetValue(obj, null) : null;
                //}

                ////http://stackoverflow.com/questions/2535287/getting-nested-object-property-value-using-reflection
                //propertyName = propertyName.Trim();
                //foreach (var prop in propertyName.Split('.'))
                //{
                //    Console.WriteLine(" Prop: " + prop);
                //    var thisObj = obj.GetType().GetPropertyType(prop);
                //    Console.WriteLine(thisObj.ToJsonNullIgnore());
                //}

                foreach (var s in propertyName.Split('.'))
                {
                    var prop = obj.GetType().GetProperty(s, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (prop.IsNotNull())
                    {
                        obj = prop.GetValue(obj, null);
                    }
                    if (prop.IsNull())
                    {
                        var type = obj.GetType().GetField(s, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        if (type.IsNotNull())
                            obj = type.GetValue(obj);
                    }

                }
                return obj;

                //foreach (var prop in propertyName.Split('.').Select(s =>
                //    obj.GetType().GetProperty(s
                //        ,
                //            BindingFlags.IgnoreCase |
                //            BindingFlags.Public |
                //            BindingFlags.Instance
                //    )))
                //    obj = prop.GetValue(obj, null);

                //return obj;

                //http://stackoverflow.com/questions/264745/bindingflags-ignorecase-not-working-for-type-getproperty
                //var propertyInfo = obj.GetType().GetProperty(
                //    property, 
                //        BindingFlags.IgnoreCase |
                //        BindingFlags.Public | 
                //        BindingFlags.Instance
                //    );
                //if (propertyInfo.IsNotNull())
                //{
                //    return propertyInfo.GetValue(obj, null);
                //}
                //return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        [TestMethod]
        public async Task GetNestValueTest()
        {
            var analysisView = new TopNHealthStateAnalysisView()
                                   {
                                       Title = "this is title",
                                       HealthStateSummary = new HealthStateSummary()
                                                                {
                                                                    CriticalCount = 10,
                                                                    OnLineCount = 20,
                                                                },
                                   };
            analysisView.AnalysisValue.Avg = 200;
            analysisView.HealthStateView.Add(new FsHealthStateView()
                                                 {
                                                     FullName = "Test Fullname."
                                                 });
            Console.WriteLine(analysisView.ToJsonNullIgnore());
            //Console.WriteLine(GetEnumerablePropertyValue(analysisView, "HealthStateView[0]"));
            Console.WriteLine(analysisView.GetPropertyValue("HealthStateView[0].FullName"));

        //https://github.com/NancyFx/Nancy/wiki/Model-binding
            Console.WriteLine("_0"+analysisView.GetPropertyValue("HealthStateView_0.FullName"));
            Console.WriteLine("_2" + analysisView.GetPropertyValue("HealthStateView_2.FullName"));

            //analysisView.Title = "THis is TItle";
            //Console.WriteLine(analysisView.GetPropertyValue("title"));

          Console.WriteLine(GetPropertyValue(analysisView, "HealthStateSummary.criticalCount"));  
            Console.WriteLine("============");
            Console.WriteLine(analysisView.GetPropertyValue("HealthStateSummary.CriticalCount"));
            Console.WriteLine(analysisView.GetPropertyValue("HealthStateSummary.OnLineCount"));
            

            //GetPropertyValue(analysisView, "AnalysisValue.avg");
            Console.WriteLine(analysisView.GetPropertyValue("AnalysisValue.Avg"));
            
        }

        [TestMethod]
        public async Task topNstateAnalysisViewTest()
        {
        //https://github.com/NancyFx/Nancy/wiki/Testing-your-application
            //https://github.com/NancyFx/Nancy/wiki/Defining-routes
            //https://github.com/NancyFx/Nancy/blob/master/src/Nancy.Demo.ConstraintRouting/ConstraintRoutingModule.cs

            ///HealthState/TopNStateView/Top[7].Visibility?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P
            var url = HttpUtility.UrlPathEncode(
                "/sdata/healthstate/topNstateAnalysisView/healthStateView_2.displayName");
            var getIdTest = _browser.Get(url,
                (with) =>
                    {
                        with.HttpRequest();
                        with.Query("title", "eStore 週邊介接系統");
                        with.Query("servicename","check url");
                        with.Query("group", "estore");
                        with.Query("HostAlias", "e_");
                        with.Query("replace", "estore_(.*)=e_$1|.*URL Status=U|check.*=P");
                    });
            var result = getIdTest.Body.AsString();
            Console.WriteLine(result);

            Assert.AreEqual(HttpStatusCode.OK, getIdTest.StatusCode);

            url = HttpUtility.UrlPathEncode(
                "/sdata/healthstate/topNstateAnalysisView/AnalysisValue.Mean");
            getIdTest = _browser.Get(url,
                (with) =>
                {
                    with.HttpRequest();
                    with.Query("title", "eStore 週邊介接系統");
                    with.Query("servicename", "check url");
                    with.Query("group", "estore");
                    with.Query("HostAlias", "e_");
                    with.Query("replace", "estore_(.*)=e_$1|.*URL Status=U|check.*=P");
                    with.Query("numFormat", "#");
                });
            result = getIdTest.Body.AsString();
            Console.WriteLine(result);

        }
    }



}



