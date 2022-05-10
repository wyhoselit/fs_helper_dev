using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SEClientTests
{
    public partial class StatusClientTests
    {

        [TestMethod]
        public void GetAllAssetsTests()
        {
            try
            {
                var exportAsset = _objectModel.ExportAllAssets(_exportFolder);
                Assert.AreEqual(true, exportAsset.IsGood(), exportAsset.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        [TestMethod]
        public void GetExportAssetTests()
        {
            try
            {
                var assetFolder = $"{_exportFolder}\\Assets";
                DirectoryInfo di = new DirectoryInfo(assetFolder);
                XmlDocument xmlDoc = new XmlDocument();

                foreach (var fi in di.GetFiles().Where(w => w.Name.Contains("FsDemo")))
                {
                    Console.WriteLine($"{fi.FullName}");

                    //string _byteOrderMarkUtf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
                    //if (xml.StartsWith(_byteOrderMarkUtf8))
                    //{
                    //    xml = xml.Remove(0, _byteOrderMarkUtf8.Length);
                    //}

                    xmlDoc.Load(fi.FullName);
                    var jsonText = JsonConvert.SerializeXmlNode(xmlDoc);
                    System.IO.File.WriteAllText($"{fi.FullName}.json", jsonText);

                    JObject jobj = JObject.Parse(jsonText);

                    //var exportAsset = jobj.SelectTokens("$..ExportComponent[?(@.IsDocument == 'false')]");

                    //foreach (var a in exportAsset)
                    //{
                    //    var c = a.ToString();

                    //    Console.WriteLine(c);

                    //}

                    var exportDataItems = jobj.SelectTokens("$..ExportDataItem");
                    foreach (var item in exportDataItems)
                    {
                        var i = item.ToString();
                        Console.WriteLine(item.Path);
                        Console.WriteLine();
                        Console.WriteLine(item);
                    }

                    //foreach (var allKey in allKeys.Take(10))
                    //{
                    //    Console.WriteLine($"{allKey}");
                    //}
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
