#region

using System;
using Foreshow.Helper.Model.DB;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Foreshow.Helper.DB.Tests
{
    [TestClass]
    public class SqlHelperTests
    {
        private DBSetting GetDbSetting()
        {
            return new DBSetting
            {
                DataSource = ".",
                Database = "NTWDCC",
                Auth = LoginType.WindowsUser
            };
        }

        [TestMethod]
        public void ExecuteNonQueryTest()
        {
            ISQLHelper sqlHelper = new SqlHelper(GetDbSetting());
            var tsql = @"EXEC	 [dbo].[NewSMS] N'Test',N'Test',N'Test','{0}','Test';"
                .FormatString(
                DateTime.Now.ToString()
                );


            var optStatus = sqlHelper.ExecuteNonQuery(tsql);

            Assert.AreEqual(true, optStatus.Status);
            Console.WriteLine(optStatus.Message);

        }
    }
}