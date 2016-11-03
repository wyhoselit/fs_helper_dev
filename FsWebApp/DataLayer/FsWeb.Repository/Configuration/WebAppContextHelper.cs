using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;

namespace FsWeb.Repository.Configuration
{
    public class WebAppContextHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public static int RequiredDatabaseVersion = 2;

        public WebAppContextHelper()
        {
            Migrations = new Dictionary<int, IList<string>>();
            MigrationVersionScom20160923();
            MigrationVersionNetiq20161103();
            RequiredDatabaseVersion = Migrations.Max(k => k.Key);
        }
        public Dictionary<int, IList<string>> Migrations { get; set; }
        
        private void MigrationVersionNetiq20161103()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/

            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE NetiqConnectorConfigurations ADD COLUMN 	OutdateHours real default 0;");
            Migrations.Add(2, steps);
        }

        private void MigrationVersionScom20160923()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
            
            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE ScomConnectorConfigurations ADD COLUMN 	ScomWebUrl nvarchar;");
            Migrations.Add(1, steps);
        }
    }
}
