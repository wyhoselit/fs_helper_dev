using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;
using Newtonsoft.Json;

namespace FsWeb.Repository.Configuration
{
    public class WebAppContextHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static int RequiredDatabaseVersion = 6;
        //public static int DefaultDatabaseVersion = 3;
        //context.SchemaInfoes.AddOrUpdate update default version @ WebAppContextHelper.Seed


        public WebAppContextHelper()
        {
            Migrations = new Dictionary<int, IList<string>>();
            MigrationVersionScom20160923();
            MigrationVersionNetiq20161103();
            MigrationVersion20161209();
            MigrationVersion20170417_Widget();
            MigrationVersionZabbix20180824();
            MigrationVersionGeneralConfiguration20181012();
            //MigrationVersionGeneralConfiguration20181030();
            RequiredDatabaseVersion = Migrations.Max(k => k.Key);
        }

        //private void MigrationVersionGeneralConfiguration20181030()
        //{

        //    //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/

        //    Logger.Debug("MigrationVersionGeneralConfiguration20181030");
        //    IList<string> steps = new List<string>();
        //    steps.Add(@"ALTER TABLE GConnectorConfigs ADD COLUMN 	CacheDataMinute float default 5.0;");
        //    Migrations.Add(7, steps);

        //}

        private void MigrationVersionGeneralConfiguration20181012()
        {
            IList<string> steps = new List<string>();
            Logger.Debug("MigrationVersionGeneralConfiguration20181012: add steps");
            steps.Add(@"CREATE TABLE ""GConnectorConfigs"" ([Id] INTEGER PRIMARY KEY, [Type] nvarchar, [Config] nvarchar, [Active] bit NOT NULL, [CacheDataMinute] real  default 5.0, [CollectPerformance] bit NOT NULL, [CollectHealthState] bit NOT NULL)");
            
            Migrations.Add(6,steps);
        }

        private void MigrationVersionZabbix20180824()
        {
            IList<string> steps = new List<string>();
            Logger.Debug("MigrationVersionZabbix20180824");
            steps.Add(@"CREATE TABLE ""ZabbixConfigurations"" ([Id] INTEGER PRIMARY KEY, [MysqlServer] nvarchar, [MysqlDatabase] nvarchar, [MysqlPort] int NOT NULL, [MysqlUsername] nvarchar, [MysqlPassword] nvarchar, [CacheDatabaseMinute] integer NOT NULL, [Active] bit NOT NULL, [CollectPerformance] bit NOT NULL, [CollectHealthState] bit NOT NULL)");
            Migrations.Add(5, steps);
        }

        public Dictionary<int, IList<string>> Migrations { get; set; }

        private void MigrationVersion20170417_Widget()
        {
            IList<string> steps = new List<string>();
            steps.Add(@"
        CREATE TABLE ""WidgetSettings"" ([WidgetId] INTEGER, [Label] nvarchar,  [Name] nvarchar, [WidgetType] nvarchar, [WidgetFilters] nvarchar, [ApiConfig] nvarchar, [CreateBy] nvarchar, [ModificationTime] datetime NOT NULL, PRIMARY KEY(WidgetId))
        ");

            Logger.Debug("MigrationVersion20170417_Widget");
            Migrations.Add(4, steps);
        }

        private void MigrationVersion20161209()
        {
            Logger.Debug("MigrationVersion20161209");
            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE NetiqConnectorConfigurations RENAME TO _NetiqConnectorConfigurations_old;");
            steps.Add(@"CREATE TABLE `NetiqConnectorConfigurations` (
	                `Id`	INTEGER,
	                `NetiqDbDataSource`	nvarchar,
	                `NetiqDbIntegratedSerurity`	bit NOT NULL,
	                `NetiqDbDatabase`	nvarchar,
	                `NetiqDbUsername`	nvarchar,
	                `NetiqDbPassword`	nvarchar,
	                `CacheDatabaseMinute`	integer NOT NULL,
	                `CacheFolder`	nvarchar,
	                `Active`	bit NOT NULL,
	                `OutdateHours`	float NOT NULL,
	                `CollectPerformance`	bit NOT NULL,
	                `CollectHealthState`	bit NOT NULL,
	                `CollectAlert`	bit NOT NULL,
	                PRIMARY KEY(`Id`)
                );");
            steps.Add(@"
            Insert into NetiqConnectorConfigurations
                  (Id
                    ,NetiqDbDataSource,NetiqDbIntegratedSerurity
                    ,NetiqDbDatabase,NetiqDbUsername,NetiqDbPassword
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active,OutdateHours
                    , CollectPerformance ,CollectHealthState ,CollectAlert)
                select 
                    Id
                    ,NetiqDbDataSource,NetiqDbIntegratedSerurity
                    ,NetiqDbDatabase,NetiqDbUsername,NetiqDbPassword
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active,OutdateHours
                    , CollectPerformance ,CollectHealthState ,CollectAlert
                From _NetiqConnectorConfigurations_old;
            ");
            steps.Add(@"DROP TABLE _NetiqConnectorConfigurations_old;");

            steps.Add(@"ALTER TABLE NagiosConfiguration RENAME TO _NagiosConfiguration_old;");
            steps.Add(@"
            CREATE TABLE `NagiosConfigurations` (
	            `Id`	INTEGER,
	            `MysqlServer`	nvarchar,
	            `MysqlDatabase`	nvarchar,
	            `MysqlPort`	int NOT NULL,
	            `MysqlUsername`	nvarchar,
	            `MysqlPassword`	nvarchar,
	            `CacheDatabaseMinute`	integer NOT NULL,
	            `CacheFolder`	nvarchar,
	            `Active`	bit NOT NULL,
	            `CollectPerformance`	bit NOT NULL,
	            `CollectHealthState`	bit NOT NULL,
                `Discriminator`	nvarchar(128) NOT NULL,
	            PRIMARY KEY(`Id`)
            );
            ");
            steps.Add(@"
            Insert into NagiosConfigurations
                  (Id
                    ,MysqlServer,MysqlPort
                    ,MysqlDatabase,MysqlUsername,MysqlPassword
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active
                    , CollectPerformance ,CollectHealthState, Discriminator )
                select 
                    Id
                    ,MysqlServer,MysqlPort
                    ,MysqlDatabase,MysqlUsername,MysqlPassword
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active
                    , CollectPerformance ,CollectHealthState ,Discriminator
                From _NagiosConfiguration_old;
            ");
            steps.Add(@"DROP TABLE _NagiosConfiguration_old;");

            steps.Add(@"ALTER TABLE ScomConnectorConfigurations RENAME TO _ScomConnectorConfigurations_old;");

            steps.Add(@"
            CREATE TABLE `ScomConnectorConfigurations` (
	            `Id`	INTEGER,
	            `ScomDbDataSource`	nvarchar,
	            `ScomDbIntegratedSerurity`	bit NOT NULL,
	            `ScomDbDatabase`	nvarchar,
	            `ScomDbUsername`	nvarchar,
	            `ScomDbPassword`	nvarchar,
	            `ScomWebUrl`	nvarchar,
	            `CacheDatabaseMinute`	integer NOT NULL,
	            `CacheFolder`	nvarchar,
	            `Active`	bit NOT NULL,
	            `CollectPerformance`	bit NOT NULL,
	            `CollectHealthState`	bit NOT NULL,
	            `CollectAlert`	bit NOT NULL,
                `Discriminator`	nvarchar(128) NOT NULL,
	            PRIMARY KEY(`Id`)
            );
            ");
            steps.Add(@"
            Insert into ScomConnectorConfigurations
                  (Id
                    ,ScomDbDataSource,ScomDbIntegratedSerurity
                    ,ScomDbDatabase,ScomDbUsername,ScomDbPassword
                    ,ScomWebUrl
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active
                    , CollectPerformance ,CollectHealthState ,CollectAlert
                    ,Discriminator)
                select 
                   Id
                    ,ScomDbDataSource,ScomDbIntegratedSerurity
                    ,ScomDbDatabase,ScomDbUsername,ScomDbPassword
                    ,ScomWebUrl
                    ,CacheDatabaseMinute,CacheFolder
                    ,Active
                    , CollectPerformance ,CollectHealthState ,CollectAlert
                    ,Discriminator
                From _ScomConnectorConfigurations_old;
            ");
            steps.Add(@"DROP TABLE _ScomConnectorConfigurations_old;");


            steps.Add(@"ALTER TABLE SitescopeConnectorConfigurations RENAME TO _SitescopeConnectorConfigurations_old;");
            steps.Add(@"
            CREATE TABLE `SitescopeConnectorConfigurations` (
	            `Id`	INTEGER,
	            `Server`	nvarchar,
	            `Username`	nvarchar,
	            `Password`	nvarchar,
	            `AgeInMinute`	float NOT NULL,
	            `CacheDatabaseMinute`	integer NOT NULL,
	            `Active`	bit NOT NULL,
	            `CollectPerformance`	bit NOT NULL,
	            `CollectHealthState`	bit NOT NULL,
                `Discriminator`	nvarchar(128) NOT NULL,
	            PRIMARY KEY(`Id`)
            );
            ");
            steps.Add(@"
            Insert into SitescopeConnectorConfigurations
                  (Id
                    ,Server
                    ,Username,Password
                    ,AgeInMinute
                    ,CacheDatabaseMinute
                    ,Active
                    , CollectPerformance ,CollectHealthState,Discriminator )
                select 
                    Id
                    ,Server
                    ,Username,Password
                    ,AgeInMinute
                    ,CacheDatabaseMinute
                    ,Active
                    , CollectPerformance ,CollectHealthState ,Discriminator
                From _SitescopeConnectorConfigurations_old;
            ");
            steps.Add(@"DROP TABLE _SitescopeConnectorConfigurations_old;");

            Migrations.Add(3, steps);
        }

        private void MigrationVersionNetiq20161103()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/

            Logger.Debug("MigrationVersionNetiq20161103");
            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE NetiqConnectorConfigurations ADD COLUMN 	OutdateHours real default 0;");
            Migrations.Add(2, steps);
        }

        private void MigrationVersionScom20160923()
        {
            Logger.Debug("MigrationVersionScom20160923");
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/

            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE ScomConnectorConfigurations ADD COLUMN 	ScomWebUrl nvarchar;");
            Migrations.Add(1, steps);
        }
    }
}