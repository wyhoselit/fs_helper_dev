// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SqlHelperTests.cs" company="">
//   
// </copyright>
// <summary>
//   The sql helper tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.DB.Tests
{
    #region

    using System;

    using Foreshow.Helper.Model.DB;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The sql helper tests.
    /// </summary>
    [TestClass]
    public class SqlHelperTests
    {
        /// <summary>
        /// The get db setting.
        /// </summary>
        /// <returns>
        /// The <see cref="DBSetting"/>.
        /// </returns>
        private DBSetting GetDbSetting()
        {
            return new DBSetting { DataSource = ".", Database = "NTWDCC", Auth = LoginType.WindowsUser };
        }

        /// <summary>
        /// The execute non query test.
        /// </summary>
        [TestMethod]
        public void ExecuteNonQueryTest()
        {
            ISQLHelper sqlHelper = new SqlHelper(GetDbSetting());
            var tsql =
                @"EXEC	 [dbo].[NewSMS] N'Test',N'Test',N'Test','{0}','Test';".FormatString(DateTime.Now.ToString());

            var optStatus = sqlHelper.ExecuteNonQuery(tsql);

            Assert.AreEqual(true, optStatus.Status);
            Console.WriteLine(optStatus.Message);
        }
    }
}