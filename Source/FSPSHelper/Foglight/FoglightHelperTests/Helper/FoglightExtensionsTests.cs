using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FoglightHelperTests
{
    [TestClass]
    public partial class FoglightExtensionsTests
    {
        private readonly FoglightHelper.FoglightHelper _foglightHelper;

        public FoglightExtensionsTests()
        {
            var baseUrl = "https://localhost:8443/api/v1";
            var key = "00f66b8d698ae4:d8a97f4b28673712ed5b4449";

            _foglightHelper = new FoglightHelper.FoglightHelper(baseUrl, key);
            _foglightHelper.SetCacheFolder(Path.Combine(Directory.GetCurrentDirectory(), "Cache"));

            Console.WriteLine(_foglightHelper.OperationStatus.TraceLog);
            Assert.AreEqual(true, _foglightHelper.OperationStatus.Status);
        }

        [TestMethod]
        public void FoglightCacheTests()
        {
            _foglightHelper.SetCacheFolder(Path.Combine(Directory.GetCurrentDirectory(), "Cache"));
        }
    }
}