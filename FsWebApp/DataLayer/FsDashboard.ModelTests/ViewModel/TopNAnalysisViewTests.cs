using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsDashboard.Model.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Foreshow.Helper;
using Foreshow.Helper.Model;

namespace FsDashboard.Model.ViewModel.Tests
{
    [TestClass()]
    public class TopNAnalysisViewTests
    {
        [TestMethod()]
        public void TopNAnalysisViewToJsonTest()
        {
            var obj = new TopNAnalysisView();
            var toJson = obj.ToJson(JsonFormatting.Indented);
            Console.WriteLine("ToJson: " + toJson);


        }

        [TestMethod()]
        public void SetTopNDataTableToXmlTest()
        {
            var obj = new TopNAnalysisView();
             var serializer = new XmlSerializer(typeof(TopNAnalysisView));
            var xml = "";

            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    serializer.Serialize(writer, obj);
                    xml = sww.ToString(); // Your XML
                }
            }

            Console.WriteLine("XML: ");
            Console.WriteLine( xml);

            Console.WriteLine(obj.ToXml());
        }

        [TestMethod()]
        public void MergeTopNDataTableTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetTopNDataTableTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void ToStringTest()
        {
            Assert.Fail();
        }
    }
}