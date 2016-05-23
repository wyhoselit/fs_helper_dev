using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Status.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;

namespace FsWeb.Status.Engine.Tests
{
    [TestClass()]
    public class WebAppExtensionsTests
    {
        private void PrintStatusUrlFormat(string id)
        {
            var baseUrl = "http://localhost:55555";
            var sUrl = id.GetUrlFormat(baseUrl);
            Console.WriteLine(@"{0}={1}", id ,sUrl.ToJson());

            Assert.AreEqual(true, sUrl.BaseUrl.CheckAbsoluteUri());

        }
        [TestMethod()]
        public void StatusGetUrlFormatTest()
        {

            PrintStatusUrlFormat("");
            PrintStatusUrlFormat("/test");
            PrintStatusUrlFormat("/Test@@getvalue,getvalue2");
            PrintStatusUrlFormat("/test?test=1");
            PrintStatusUrlFormat("/Test?test=asdr@@getvalue,getvalue2");
            PrintStatusUrlFormat("/Test?test=asdr&teswt=34@@getvalue,getvalue2");
            PrintStatusUrlFormat("/Test?test=asdr&teswt=34@@getvalue_1.get,getvalue[2].tetg");

            PrintStatusUrlFormat("/Test?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");
            PrintStatusUrlFormat("/Test tt?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");

            PrintStatusUrlFormat("/Test tt/get[0].test?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");
            PrintStatusUrlFormat("/Test tt/get[0].test,?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");


        }
    }
}