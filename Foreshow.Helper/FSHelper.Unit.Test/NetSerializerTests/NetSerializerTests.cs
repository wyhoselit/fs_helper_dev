using System;
using System.IO;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NetSerializer;

namespace NetSerializerTests
{
    [TestClass]
    public class NetSerializerTests
    {
        [TestMethod]
        public void TestSerializerUsage()
        {
            var ser = new Serializer(new[] { typeof(OperationStatus) });
            var o = OperationStatus.CreateFromException("Test", new NullReferenceException());

            Console.WriteLine(o.ToJson());
            byte[] data;

            using (var ms = new MemoryStream())
            {
                ser.Serialize(ms, o);
                data = ms.ToArray();
            }
            OperationStatus ds;

            using (var ms = new MemoryStream(data))
            {
               ds = (OperationStatus) ser.Deserialize(ms);
            }

            Console.WriteLine(ds.ToJson());
        }
    }
}
