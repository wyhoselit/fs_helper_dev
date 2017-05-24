using Microsoft.VisualStudio.TestTools.UnitTesting;
using Foreshow.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class DataTableExtensionsTests
    {
        [TestMethod()]
        public void ToDataTableTest()
        {
            var testlist = TestClassSampleData();
            var test2list = TestClass2SampleData();
            var column = "Name,Category,Description,Value,UpdateTime".Split(",");

            var columnFormat2 = "Name,Value,UpdateTime,Category,Description".Split(",");


            Console.WriteLine("column Length:"+ column.Length.ToString().Length);

            var combine = new DataTable();


            combine = testlist.ToDataTable(true, column);
            combine.Merge(test2list.ToDataTable(true, columnFormat2));
            Console.WriteLine("MergeTable NoColumn Mix Type Shaped\n" + combine.ToJson(JsonFormatting.Indented));

            combine = testlist.ToDataTable(true, column);
            combine.Merge(test2list.ToDataTable(true, column));
            Console.WriteLine("MergeTable NoColumn Shaped\n" + combine.ToJson(JsonFormatting.Indented));


            combine = testlist.ToDataTable(true, column);
            combine.Merge(test2list.ToDataTable(false, column));
            Console.WriteLine("MergeTable Mixed Column Shaped\n" + combine.ToJson(JsonFormatting.Indented));



            Console.WriteLine("testTable No Column Shaped\n" + testlist.ToDataTable(true, column).ToJson(JsonFormatting.Indented));


            Console.WriteLine("testTable2 No Column Shaped\n" + test2list.ToDataTable(false, column).ToJson(JsonFormatting.Indented));


            Console.WriteLine("testTable No Column name\n" + testlist.ToDataTable().ToJson(JsonFormatting.Indented));

            Console.WriteLine("testTable Column name\n" + testlist.ToDataTable(noColumnName:false).ToJson(JsonFormatting.Indented));
            
           

        }

        public List<TestClass> TestClassSampleData(int numOfData = 10)
        {
                var testlist = new List<TestClass>();
                for (int i = 0; i < numOfData; i++)
                {
                    var name = Guid.NewGuid().ToString();
                    testlist.Add(new TestClass
                    {
                        Id = i,
                        Name = name,
                        Category = $"Catetory_{i.ToString("0000")}",
                        Description = $"Description for {name}"
                    });
                }
                for (int i = 0; i < numOfData; i++)
                {
                    var name = Guid.NewGuid().ToString();
                    testlist.Add(new TestClass
                    {
                        Id = i,
                        Name = name,
                        Category = $"Catetory_{i.ToString("0000")}",
                        Description = $"Description for {name}"
                    });
                }
                return testlist;
            
        }


        public List<TestClass2> TestClass2SampleData(int numOfData = 10)
        {
            var testlist = new List<TestClass2>();
            for (int i = 0; i < numOfData; i++)
            {
                var name = Guid.NewGuid().ToString();
                testlist.Add(new TestClass2
                {
                    Id = i,
                    Name = name,
                    Category = $"Catetory_{i.ToString("0000")}",
                    Description = $"Description for {name}",
                    Value = NumericHelper.GetRandomNumber(0, 100),
                    UpdateTime = DateTime.Now
                });
            }
           
            return testlist;

        }

        public class TestClass
        {
            public int Id { get; set; }
            public string  Name { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
        }

        public class TestClass2
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public double Value { get; set; }
            public DateTime UpdateTime { get; set; }
        }

    }
}