using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class UriHelperTests
    {
        [TestMethod()]
        public void DecodeQueryParametersTest()
        {
            DecodeQueryParametersTest("http://test/test.html", new Dictionary<string, string>());
            DecodeQueryParametersTest("http://test/test.html?", new Dictionary<string, string>());
            DecodeQueryParametersTest("http://test/test.html?key=bla/blub.xml", new Dictionary<string, string> { { "key", "bla/blub.xml" } });
            DecodeQueryParametersTest("http://test/test.html?eins=1&zwei=2", new Dictionary<string, string> { { "eins", "1" }, { "zwei", "2" } });
            DecodeQueryParametersTest("http://test/test.html?empty", new Dictionary<string, string> { { "empty", "" } });
            DecodeQueryParametersTest("http://test/test.html?empty=", new Dictionary<string, string> { { "empty", "" } });
            DecodeQueryParametersTest("http://test/test.html?key=1&", new Dictionary<string, string> { { "key", "1" } });
            DecodeQueryParametersTest("http://test/test.html?key=value?&b=c", new Dictionary<string, string> { { "key", "value?" }, { "b", "c" } });
            DecodeQueryParametersTest("http://test/test.html?key=value=what", new Dictionary<string, string> { { "key", "value=what" } });
            DecodeQueryParametersTest("http://www.google.com/search?q=energy+edge&rls=com.microsoft:en-au&ie=UTF-8&oe=UTF-8&startIndex=&startPage=1%22",
                new Dictionary<string, string>
            {
                { "q", "energy+edge" },
                { "rls", "com.microsoft:en-au" },
                { "ie", "UTF-8" },
                { "oe", "UTF-8" },
                { "startIndex", "" },
                { "startPage", "1%22" },
            });


            DecodeQueryParametersTest("http://test/testhtml/empty", new Dictionary<string, string> { { "empty", "" } });

        }

        private static void DecodeQueryParametersTest(string uri, Dictionary<string, string> expected)
        {
            Console.WriteLine("url: " + uri);
            Dictionary<string, string> parameters = new Uri(uri).DecodeQueryParameters();
            Assert.AreEqual(expected.Count, parameters.Count, "Wrong parameter count. Uri: {0}", uri);
            foreach (var parameter in parameters)
            {
                Console.WriteLine("Parameter {0}={1} " ,parameter.Key, parameter.Value);
            }
            
            foreach (var key in expected.Keys)
            {
                Assert.IsTrue(parameters.ContainsKey(key), "Missing parameter key {0}. Uri: {1}", key, uri);
                Assert.AreEqual(expected[key], parameters[key], "Wrong parameter value for {0}. Uri: {1}", parameters[key], uri);
            }

        }

        [TestMethod()]
        public void ParseQueryStringTest()
        {

            ParseQueryStringTest("/Performance/Top[0]AlertLevel.Value?title=Test", new Dictionary<string, string> { { "title", "Test" } });
            ParseQueryStringTest("/test/testhtml/empty", new Dictionary<string, string>());

            ParseQueryStringTest("http://test/test.html", new Dictionary<string, string>());
            ParseQueryStringTest("http://test/test.html?", new Dictionary<string, string>());
            ParseQueryStringTest("http://test/test.html?key=bla/blub.xml", new Dictionary<string, string> { { "key", "bla/blub.xml" } });
            ParseQueryStringTest("http://test/test.html?eins=1&zwei=2", new Dictionary<string, string> { { "eins", "1" }, { "zwei", "2" } });
            ParseQueryStringTest("http://test/test.html?empty", new Dictionary<string, string> { { "empty", "" } });
            ParseQueryStringTest("http://test/test.html?empty=", new Dictionary<string, string> { { "empty", "" } });
            ParseQueryStringTest("http://test/test.html?key=1&", new Dictionary<string, string> { { "key", "1" } });
            ParseQueryStringTest("http://test/test.html?key=value?&b=c", new Dictionary<string, string> { { "key", "value?" }, { "b", "c" } });
            ParseQueryStringTest("http://test/test.html?key=value=what", new Dictionary<string, string> { { "key", "value=what" } });
            ParseQueryStringTest("http://www.google.com/search?q=energy+edge&rls=com.microsoft:en-au&ie=UTF-8&oe=UTF-8&startIndex=&startPage=1%22",
                new Dictionary<string, string>
            {
                { "q", "energy+edge" },
                { "rls", "com.microsoft:en-au" },
                { "ie", "UTF-8" },
                { "oe", "UTF-8" },
                { "startIndex", "" },
                { "startPage", "1%22" },
            });


            ParseQueryStringTest("http://test/testhtml/empty", new Dictionary<string, string> () );
           

        }

        private static void ParseQueryStringTest(string uri, Dictionary<string, string> expected)
        {
            Console.WriteLine("url: " + uri);

            Console.WriteLine("extension: " + uri.Extension() );
            
            
            var parameters = uri.ParseQueryString();
            Assert.AreEqual(expected.Count, parameters.Count, "Wrong parameter count. Uri: {0}", uri);
            foreach (var parameter in parameters)
            {
                Console.WriteLine("Parameter {0}={1} ", parameter.Key, parameter.Value);
            }

            foreach (var key in expected.Keys)
            {
                Assert.IsTrue(parameters.ContainsKey(key), "Missing parameter key {0}. Uri: {1}", key, uri);
                Assert.AreEqual(expected[key], parameters[key], "Wrong parameter value for {0}. Uri: {1}", parameters[key], uri);
            }

        }

        [TestMethod()]
        public void CheckAbsoluteUriTest()
        {
            var baseUrl = "http://localhost:55555";

            Assert.AreEqual(true,  baseUrl.CheckAbsoluteUri() );
            Assert.AreEqual(true, (baseUrl+ "/test").CheckAbsoluteUri());
            Assert.AreEqual(true, (baseUrl+ "/test?test").CheckAbsoluteUri());
            Assert.AreEqual(true, (baseUrl+"/test/templ.dwe,gklewer,sdjfle?test@@getvalue").CheckAbsoluteUri());

        }
    }
}
