#region

using System;
using System.IO;
using System.Linq;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Foreshow.Helper.Windows.Tests
{
    [TestClass]
    [Ignore]
    public class FileHelperTests
    {
        [TestMethod]
        [TestCategory("File.Helper")]
        public void GetAllFilesTest()
        {
            IFileHelper fileHelper = new FileHelper();
            var currentFolderFiles = fileHelper.GetFilesInfo(@".\", "").ToList();

            Assert.AreNotEqual(0, currentFolderFiles.Count());
            Console.WriteLine("# of Files: {0}", currentFolderFiles.Count());

            Console.WriteLine("File List:\n {0}",
                currentFolderFiles.Select(s => s.Name).ToJson(JsonFormatting.Indented));

            var allFiles = fileHelper.GetFilesInfo(@".\", "", SearchOption.AllDirectories).ToList();

            Assert.AreNotEqual(0, allFiles.Count());
            Console.WriteLine("# of Files: {0}", allFiles.Count());

            Console.WriteLine("File List:\n {0}",
                allFiles.Select(s =>
                    new
                    {
                        s.Name,
                        Size = s.Length.ToDisplayBandwidth("b")
                    }
                    ).ToJson(JsonFormatting.Indented));
        }
    }
}