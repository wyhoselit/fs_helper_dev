using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Communication.NetworkShare;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Communication.NetworkShare.Tests
{
    [TestClass()]
    public class NetworkShareAccesserTests
    {
        [TestMethod()]
        public void AccessTest115()
        {
            var remote_computer = "10.2.1.15";
            var domain = "Foreshow";
            var username = "slowhand_huang";
            var password = "zj6vu.4";

            var remotePath = @"C:\Foreshow.Reports.Package\Tools\md5summer.exe".ToUncPath(remote_computer);
            Console.WriteLine(remotePath);



            try
            {
                using (NetworkShareAccesser.Access(remote_computer,
                                 domain,
                                 username,
                                 password))
                {
                    var copyFile = @"D:\Downloads\" + remotePath.GetFileName();
                    File.Copy(remotePath, copyFile);
                    Assert.AreEqual(true, File.Exists(copyFile));
                    FileInfo file = new FileInfo(copyFile);

                    Console.WriteLine(file.FullName);
                    Console.WriteLine(file.Length);
                    Console.WriteLine(file.CreationTime);
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine("Exception : " + exp.Message);
            }

        }
        [TestMethod()]
        public void AccessTestHV01()
        {
            var remote_computer = "10.2.0.11";
            var domain = "Foreshow";
            var username = "slowhand_huang";
            var password = "zj6vu.4";

            var remotePath = @"TMP\test.txt".ToUncPath(remote_computer);
            Console.WriteLine(remotePath);

                    

            try
            {
                using (NetworkShareAccesser.Access(remote_computer,
                                 domain,
                                 username,
                                 password))
                {
                    var copyFile = @"D:\Downloads\" + remotePath.GetFileName();
                    File.Copy(remotePath, copyFile) ;
                    Assert.AreEqual(true, File.Exists(copyFile));
                    FileInfo file = new FileInfo(copyFile);
                    
                    Console.WriteLine(file.FullName);
                    Console.WriteLine(file.Length);
                    Console.WriteLine(file.CreationTime);
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine("Exception : " + exp.Message);
            }

        }

    }
}
