using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.Twm
{
    using System.Collections.Generic;
    using System.Data.Entity.Core.Metadata.Edm;
    using System.Linq;

    using Foreshow.Helper;

    [TestClass]
    public class TwmContactTests
    {
        public string _contactMachine;

        public string _contactDb;

        public string _contactAp;



        [TestMethod]
        public void TestToObject()
        {
            var contact = _contactMachine.FromJson<SortedList<string, Contact>>();

            Assert.AreEqual(2, contact.Count);
            Console.WriteLine(contact.ToJsonNullIgnore());

            var contactList = contact.Select(s => s.Value).ToList();

            foreach (var thisContact in contactList)
            {
                Console.WriteLine(thisContact.ToJsonNullIgnore());
                Console.WriteLine(thisContact);
                Console.WriteLine();
            }

        }

        public class Contact
        {
            public string Sn { get; set; }
            public string Hostname { get; set; }
            public string Adm1 { get; set; }
            public string Adm1_Phone { get; set; }
            public string Adm2 { get; set; }
            public string Adm2_Phone { get; set; }
            public string Instance { get; set; }
            public string Db_name { get; set; }

            public virtual string AdminPhone
            {
                get
                {
                    return "".Add(
                        "{0}:{1}".FormatString(Adm1, Adm1_Phone), 
                        "{0}:{1}".FormatString(Adm2, Adm2_Phone)
                        );

                }
            }
            public override string ToString()
            {
                return Hostname + ":" + AdminPhone;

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
