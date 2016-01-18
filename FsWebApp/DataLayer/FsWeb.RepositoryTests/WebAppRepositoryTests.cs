using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Tests
{
    using System.IO;

    using Foreshow.Helper;

    [TestClass()]
    public class WebAppRepositoryTests
    {
        [TestMethod()]
        public void WebAppRepositoryInitTest()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath)) File.Delete(dbPath);


            WebAppRepository repo = new WebAppRepository(dbPath);
            
            var config = repo.GetAllRepositoryConfigs();
            Console.WriteLine(config.ToJson());
            
            
        }
    }
}
