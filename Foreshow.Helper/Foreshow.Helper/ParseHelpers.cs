using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper
{
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;

    using Newtonsoft.Json;

    ///http://stackoverflow.com/questions/364253/how-to-deserialize-xml-document
    ///        Copy content of your XML file to clipboard
    ///Add to your solution new, empty class file (Shift+Alt+C)
    ///Open that file and in menu click Edit > Paste special > Paste XML As Classes
    //public class JSONRoot
    //{
    //    public catalog catalog { get; set; }
    //}
    //// ...
    public static class ParseHelpers
    {
        public static Stream ToStream(this string @this)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(@this);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        /// <summary>
        ///  string xml = File.ReadAllText(@"D:\file.xml");
        //    var catalog1 = xml.ParseXML<catalog>();
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="this"></param>
        /// <returns></returns>
        public static T ParseXML<T>(this string @this) where T : class
        {
            var reader = XmlReader.Create(@this.Trim().ToStream(), new XmlReaderSettings() { ConformanceLevel = ConformanceLevel.Document });
            return new XmlSerializer(typeof(T)).Deserialize(reader) as T;
        }
        /// <summary>
        ///     string json = File.ReadAllText(@"D:\file.json");
        //      var catalog2 = json.ParseJSON<JSONRoot>();
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="this"></param>
        /// <returns></returns>
        public static T ParseJSON<T>(this string @this) where T : class, new()
        {
            return @this.Trim().FromJson<T>();
                
        }

    }

}
