using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    using Newtonsoft.Json;

    [TestClass()]
    public class IEnumerableExtensionsTests
    {
        [TestMethod()]
        public void To2DArrayTest()
        {
            var lst = new List<List<string>>() { new List<string>() { "Alpha", "Beta", "Gamma" },
                                     new List<string>() { "One", "Two", "Three" },
                                     new List<string>() { "A" }
                                 };
            var newArray = lst.To2DArray();

            Console.WriteLine(newArray.ToJson());
        }

        [TestMethod()]
        public void To2DArrayAllPropertiesTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Name = "Two", Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three", Age = 45 });

            Console.WriteLine(lines.ToJson());
            //var range = lines.To2DArray("id","age");
            var range = lines.To2DArray();
            Console.WriteLine(range.ToJson());

            //test the result
            //for (var i = 0; i < lines.Count; i++)
            //{
            //    for (var j = 0; j < 3; j++)//3 lambdas passed to function
            //    {
            //        Console.Write(range[i, j] + ",");
            //    }
            //    Console.WriteLine();
            //}
        }
        [TestMethod()]
        public void To2DArrayAllPropertiesNullTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray();

            Console.WriteLine(range.ToJson());

            //test the result
            for (var i = 0; i < lines.Count; i++)
            {
                for (var j = 0; j < 3; j++)//3 lambdas passed to function
                {
                    Console.Write(range[i, j] + ",");
                }
                Console.WriteLine();
            }
        }
        [TestMethod()]
        public void To2DArrayFiledsSelectNullTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray("Name", "Age");

            Console.WriteLine(range.ToJson());


            range = lines.To2DArray("Age", "Name");

            Console.WriteLine(range.ToJson());

        }

        [TestMethod()]
        public void To2DArrayFiledsSelectNaPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArray("Name", "Ag");

            Console.WriteLine(range.ToJson());


        }


        [TestMethod()]
        public void DataShapedObjectAllPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.DataShapedObject();

            var json = range.ToJson();
            Console.WriteLine(json);

        }
        [TestMethod()]
        public void DataShapedObjectSelectTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.DataShapedObject("Name", "Age");

            Console.WriteLine(range.ToJson());

            range = lines.DataShapedObject("age", "name");

            Console.WriteLine(range.ToJson());

            range = lines.DataShapedObject("ag", "name");

            Console.WriteLine(range.ToJson());
        }

        [TestMethod()]
        public void To2DArrayStringFiledsAllPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArrayString();

            var json = range.ToJson();
            Console.WriteLine(json);

            var twoDArray = JsonConvert.DeserializeObject<string[,]>(json);
            Console.WriteLine(twoDArray[1, 1]);

        }

        [TestMethod()]
        public void To2DArrayStringFiledsSelectNaPropertyTest()
        {

            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //Console.WriteLine(lines.ToJson());
            var range = lines.To2DArrayString("Name", "Ag");

            Console.WriteLine(range.ToJson());


        }



        class Line
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }

        [TestMethod()]
        public void TransposeTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });

            //var test =  lines.AsQueryable().Transpose();
            //Console.WriteLine(test.ToJson());
        }

        [TestMethod()]
        public void ApplySortTest()
        {
            var lines = new List<Line>();
            lines.Add(new Line() { Id = 1, Name = "One", Age = 25 });
            lines.Add(new Line() { Id = 2, Age = 35 });
            lines.Add(new Line() { Id = 3, Name = "Three" });
            Console.WriteLine(lines.ToJson());
           var linesort =  lines.ApplySort("age");
            Console.WriteLine(linesort.ToJson());
        }
    }
}
