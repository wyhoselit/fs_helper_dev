namespace FsWeb.WebAppTests
{
    #region

    using System.IO;

    using FsWeb.Repository;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using Nancy.Testing;

    #endregion

    [TestClass]
    public class ScomConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        private Browser _browser;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo
        }
    }
}