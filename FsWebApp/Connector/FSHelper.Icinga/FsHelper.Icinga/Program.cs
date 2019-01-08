using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Repository;

namespace FsHelper.Icinga
{
    class Program
    {
        static void Main(string[] args)
        {
            //IcingaConfiguration config = new IcingaConfiguration("10.2.10.60", 3306, "icingadmz_1116", "icinga", "icinga");

            //config.ToJson(JsonFormatting.Indented).SaveToFile("config.json");

            IcingaConfiguration config = "config.json".ReadJsonFile<IcingaConfiguration>();

            Console.WriteLine($"config: {config.ToJson()}");
        
            Console.WriteLine($"Check Connection");

            IIcingaRepository repo = new IcingaRepository(config);
            OperationStatus status = repo.DbConnectionStatus;

            Console.WriteLine("Return");
            Console.WriteLine(status.ToJsonNullIgnore(JsonFormatting.Indented));

        }
    }
}
