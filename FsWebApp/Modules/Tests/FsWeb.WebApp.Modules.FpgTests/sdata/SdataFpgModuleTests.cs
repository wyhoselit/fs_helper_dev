using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.WebApp.Modules.Fpg.sdata;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model;
using FsDashboard.Model.ViewModel;
using FsWeb.Repository;
using FsWeb.WebApp.Modules.Fpg.Extensions;
using Nancy;
using Nancy.Json;
using Nancy.Testing;

namespace FsWeb.WebApp.Modules.Fpg.sdata.Tests
{
    [TestClass()]
    public class SdataFpgModuleTests
    {
        private static IWebAppRepository _webAppRepo;

        private static IFsDashboardRepository _fsdbRepo;

        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = String.Empty;
            ;
            dbPath = Path.Combine("App_Data", "webAppConfig.db");
            dbPath = @"E:\WebApp\FsWebApp\App_Data\webAppDb.db";

            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

            _fsdbRepo = new FsDashboardRepository(_webAppRepo);
            var bootStrapper = new ConfigurableBootstrapper(
                w =>
                {
                    w.Module<SdataFpgModule>();
                    w.Dependencies(_webAppRepo);
                    w.Dependencies(_fsdbRepo);
                });
            JsonSettings.MaxJsonLength = int.MaxValue;
            _browser = new Browser(bootStrapper);
        }


        [TestMethod()]
        public void SdataFpgModuleTest()
        {
            var response = _browser.Get("/sdata/fpg/scomperf");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());

            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString();
            var dataDic = data.FromJson<TopNAnalysisView>();

            Console.WriteLine(dataDic.ToJson());
            var array = dataDic.TopNArray.To2DArrayString();

            Console.WriteLine(array.ToJsonNullIgnore());
            ;
        }


        [TestMethod()]
        public void SdataFpgModuleSortTest()
        {
            var response = _browser.Get("/sdata/fpg/scomperf", with =>
            {
                with.HttpRequest();
                with.Query("sort", "-cpu");
            });
            
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, response.ToJson());
            //
            Console.WriteLine(response.Body.AsString());

            var dataItem = response.Body
                                            .AsString()
                                            .FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString();
            var dataDic = data.FromJson<TopNAnalysisView>();

            Console.WriteLine(dataDic.ToJson());
            var array = dataDic.TopNArray.To2DArrayString();

            Console.WriteLine(array.ToJsonNullIgnore());
            ;
        }



        [TestMethod]
        public void FpgModuleTest()
        {
            var response = _browser.Get("/sdata/fpg/winrt");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            //
            Console.WriteLine(response.Body.AsString());

            var dataItem = response.Body.AsString().FromJson<StatusDataItem>();

            var data = dataItem.Value.ToString();
            var dataDic = data.FromJson<TopNAnalysisView>();

            Console.WriteLine(dataDic.ToJson());
        }

        public class ErrorDTO
        {
            public string Type { get; set; }

            public string Data { get; set; }
        }

        [TestMethod]
        public async Task DataTableTest()
        {
            //http://stackoverflow.com/questions/25633527/transpose-a-listt-using-c-sharp
            var testList = new List<ErrorDTO>
                               {
                                   new ErrorDTO { Data = "x", Type = "Type1" },
                                   new ErrorDTO { Data = "y", Type = "Type1" },
                                   new ErrorDTO { Data = "z", Type = "Type1" },
                                   new ErrorDTO { Data = "y", Type = "Type2" },
                                   new ErrorDTO { Data = "y", Type = "Type3" },
                                   new ErrorDTO { Data = "z", Type = "Type2" }
                               };
            var typed =
                testList.GroupBy(d => d.Type)
                    .Select(g => new { Type = g.Key, Data = g.Select(d => d.Data).ToList() })
                    .ToList();

            var table = new DataTable();
            foreach (var type in typed)
            {
                table.Columns.Add(type.Type);
            }

            var maxCount = typed.Max(t => t.Data.Count);
            for (var i = 0; i < maxCount; i++)
            {
                var row = table.NewRow();
                foreach (var type in typed)
                {
                    if (type.Data.Count > i)
                    {
                        row[type.Type] = type.Data[i];
                    }
                }
                table.Rows.Add(row);
            }
            var tableToList = table.AsDynamicEnumerable();

            Console.WriteLine(tableToList.ToJson());

            var tableToDynamic = table.ToDynamic();
            Console.WriteLine(tableToDynamic.ToJson());

            //Console.WriteLine(table.ToJson());
            //List<DataRow> list = table.AsEnumerable().ToList();
            //Console.WriteLine(list);
        }

    }
}