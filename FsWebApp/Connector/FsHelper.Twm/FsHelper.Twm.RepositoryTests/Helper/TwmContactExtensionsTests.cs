using System;
using System.Collections.Generic;
using FsHelper.Twm.Repository.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.Twm.Repository.Helper.Tests
{
    [TestClass]
    public class TwmContactExtensionsTests
    {
        public string _contactAp;
        public string _contactDb;
        public string _contactMachine;

        [TestMethod]
        public void JsonToTWmContactsTest()
        {
            var contactMachine = _contactMachine.JsonToTwmContacts();

            Assert.AreEqual(2, contactMachine.Count);
            //foreach (var twmContact in contactMachine)
            //{
            //   Console.WriteLine(twmContact.Hostname +": "+twmContact.AdminPhone());
            //}


            var contactAp = _contactAp.JsonToTwmContacts();
            Assert.AreEqual(2, contactAp.Count);
            //foreach (var twmContact in contactAp)
            //{
            //    Console.WriteLine(twmContact.Hostname +"<"+twmContact.Instance+">"+ ": " + twmContact.AdminPhone());
            //}

            var contactDb = _contactDb.JsonToTwmContacts();
            Assert.AreEqual(1, contactDb.Count);
            //foreach (var twmContact in contactDb)
            //{
            //    Console.WriteLine(twmContact.Hostname + "<" + twmContact.Db_name + ">" + ": " + twmContact.AdminPhone());
            //}

            var twmAllContact = new List<TwmContact>();
            twmAllContact.AddRange(contactMachine);
            twmAllContact.AddRange(contactAp);
            twmAllContact.AddRange(contactDb);
            PrintTwmContacts(twmAllContact);
        }

        public void PrintTwmContacts(List<TwmContact> twmContacts)
        {
            foreach (var twmContact in twmContacts)
            {
                Console.WriteLine(twmContacts.ToString());
            }
        }

        [TestInitialize]
        public void TestInit()
        {
            _contactMachine = @"{
                    ""0"": {
                        ""SN"": ""2925"",
                        ""HOSTNAME"": ""R910D4"",
                        ""ADM1"": ""Eric1Liu"",
                        ""ADM1_PHONE"": ""09????????"",
                        ""ADM2"": ""VDGeorgeHsu"",
                        ""ADM2_PHONE"": ""09????????"",
                        ""DATA_DT"": ""2013-09-09""
                    },
                    ""1"": {
                        ""SN"": ""3120"",
                        ""HOSTNAME"": ""R910DCMS"",
                        ""ADM1"": ""Eric1Liu"",
                        ""ADM1_PHONE"": ""09????????"",
                        ""ADM2"": ""VDGeorgeHsu"",
                        ""ADM2_PHONE"": ""09????????"",
                        ""DATA_DT"": ""2013-09-09""
                    }
                }";
            _contactDb = @"   {
                            ""0"": {
                                ""SN"": ""1051"",
                                ""DB_NAME"": ""PPI"",
                                ""HOSTNAME"": ""R910DCMS"",
                                ""ADM1"": ""PaulaYu"",
                                ""ADM1_PHONE"": ""09????????"",
                                ""ADM2"": ""ClarkWang"",
                                ""ADM2_PHONE"": ""09????????"",
                                ""DATA_DT"": ""2014-02-11""
                            }
                        }";
            _contactAp = @" {
                        ""0"": {
                            ""SN"": ""371"",
                            ""INSTANCE"": ""DCMS_WEB1"",
                            ""HOSTNAME"": ""R910DCMS"",
                            ""ADM1"": ""James4Lin"",
                            ""ADM1_PHONE"": ""09????????"",
                            ""ADM2"": ""StacyLin"",
                            ""ADM2_PHONE"": ""09????????"",
                            ""DATA_DT"": ""2015-03-23""
                        },
                        ""1"": {
                            ""SN"": ""372"",
                            ""INSTANCE"": ""TDCMS_WEB1"",
                            ""HOSTNAME"": ""R910D4"",
                            ""ADM1"": ""James4Lin"",
                            ""ADM1_PHONE"": ""09????????"",
                            ""ADM2"": ""StacyLin"",
                            ""ADM2_PHONE"": ""09????????"",
                            ""DATA_DT"": ""2013-09-13""
                        }
                    }";
        }
    }
}