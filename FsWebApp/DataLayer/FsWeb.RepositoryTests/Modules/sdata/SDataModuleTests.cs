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
    using System.Reflection;
    using System.Runtime;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;

    using FsDashboard.Repository.Models.ViewModel;

    using FsWeb.Repository;

    using Nancy;
    using Nancy.Helpers;
    using Nancy.Testing;

    [TestClass()]
    public class SDataModuleTests
    {
        private static IWebAppRepository _webAppRepo;

        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            //var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            //var dbPath =
            //    @"E:\Projects\FSHelper.Dev\FsWebApp\DataLayer\FsWeb.RepositoryTests\bin\Debug\App_Data\webAppConfig.db";
            var dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";
            _webAppRepo = new WebAppRepository(dbPath);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<SDataModule>();
                    w.Dependencies<IWebAppRepository>(_webAppRepo);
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
        public async Task GetPropertyTest()
        {
            var cb = new TopNHealthStateAnalysisView();
            var allProps = cb.GetType().GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).OrderBy(pi => pi.Name).ToList();
            var allFields = cb.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).OrderBy(pi => pi.Name).ToList();
        }

        public object GetEnumerablePropertyValue(object obj, string propertyName)
        {
            var matches = propertyName.RegMatchs(@"^(.*)\[(\d+)\]");
            Match match = matches[0];
            //0 is the whole match
            int index = int.Parse(match.Groups[2].Value); //the regex guarantees that the second group is an integer, so no further check is needed
            var s = match.Groups[1].Value;
            obj = obj.GetPropertyValue(s);

            var enumerable = obj as IEnumerable;
            var i = 0;
            foreach (var value in enumerable)
            {
                if (i == index)
                    return value;
                i++;
            }
            return null;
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
            //https://github.com/NancyFx/Nancy/wiki/Defining-routes
            //https://github.com/NancyFx/Nancy/blob/master/src/Nancy.Demo.ConstraintRouting/ConstraintRoutingModule.cs

            ///HealthState/TopNStateView/Top[7].Visibility?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P
            var url = HttpUtility.UrlPathEncode(
                "/sdata/healthstate/topNstateAnalysisView/healthStateSummary.criticalCount"
                //+ "[7].Visibility"s
                //+ "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P"
            );
            var getIdTest = _browser.Get(url
                    );
            var result = getIdTest.Body.AsString();
            Console.WriteLine(result);

            Assert.AreEqual(HttpStatusCode.OK, getIdTest.StatusCode);
        }
    }
}
