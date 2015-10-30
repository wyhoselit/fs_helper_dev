// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NetworkShareAccesserTests.cs" company="">
//   
// </copyright>
// <summary>
//   The network share accesser tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.NetworkShare.Tests
{
    #region

    using System;
    using System.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The network share accesser tests.
    /// </summary>
    [TestClass]
    public class NetworkShareAccesserTests
    {
        /// <summary>
        /// The access test 115.
        /// </summary>
        [TestMethod]
        public void AccessTest115()
        {
            var remote_computer = "10.2.1.15";
            var domain = "Foreshow";
            var username = "slowhand_huang";
            var password = "zj*****";

            var remotePath = @"C:\Foreshow.Reports.Package\Tools\md5summer.exe".ToUncPath(remote_computer);
            Console.WriteLine(remotePath);

            try
            {
                using (NetworkShareAccesser.Access(remote_computer, domain, username, password))
                {
                    var copyFile = @"D:\Downloads\" + remotePath.GetFileName();
                    File.Copy(remotePath, copyFile);
                    Assert.AreEqual(true, File.Exists(copyFile));
                    var file = new FileInfo(copyFile);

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

        /// <summary>
        /// The access test h v 01.
        /// </summary>
        [TestMethod]
        public void AccessTestHV01()
        {
            var remote_computer = "10.2.0.11";
            var domain = "Foreshow";
            var username = "slowhand_huang";
            var password = "zj6v***";

            var remotePath = @"TMP\test.txt".ToUncPath(remote_computer);
            Console.WriteLine(remotePath);

            try
            {
                using (NetworkShareAccesser.Access(remote_computer, domain, username, password))
                {
                    var copyFile = @"D:\Downloads\" + remotePath.GetFileName();
                    File.Copy(remotePath, copyFile);
                    Assert.AreEqual(true, File.Exists(copyFile));
                    var file = new FileInfo(copyFile);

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