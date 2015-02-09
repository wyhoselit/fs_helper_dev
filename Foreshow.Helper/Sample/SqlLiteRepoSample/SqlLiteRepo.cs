using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace SqlLiteRepoSample
{
    public class SqlLiteRepo
    {
        private readonly string _connectionString;

        public SqlLiteRepo()
        {
            //http://www.codeproject.com/Articles/853842/Csharp-Avoiding-Performance-Issues-with-Inserts-in

            // 'Data' directory in the current directory ( ..\bin\Debug\):
            string dbDirectory = Environment.CurrentDirectory;
            string dbName = "test.db";

            // Add System.IO to the using statements at the top of your code file:
            string dbPath = Path.Combine(dbDirectory, dbName);
            _connectionString = string.Format("Data Source = {0}", dbPath);

            CreateDbIfNotExists(dbPath);
            CreateUsersTable();
            int qtyToAdd = 100;

            // Load some users into a list...
            var usersToAdd = new List<User>();
            for (int i = 0; i < qtyToAdd; i++)
            {
                usersToAdd.Add(new User {Name = "User #" + i});
            }
            // And THEN add them:
            var sw = new Stopwatch();
            ;
            sw.Start();
            int qtyAdded = AddUsers(usersToAdd);
            sw.Stop();

            Console.WriteLine("Added {0} Users successfully in {1} ms",
                qtyAdded, sw.ElapsedMilliseconds);

            //var allUsers = ReadUsers();

            //Console.WriteLine("Read {0} Users from SQLite", allUsers.Count());
            //Console.Read();
        }

        private void CreateDbIfNotExists(string dbPath)
        {
            string directory = Path.GetDirectoryName(dbPath);
            if (!File.Exists(dbPath))
            {
                // Creates directory if it doesn't already exist:
                Directory.CreateDirectory(directory);

                // Creates file if it doesn't already exist:
                SQLiteConnection.CreateFile(dbPath);
            }
        }


        private SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(_connectionString);
        }


        private void CreateUsersTable()
        {
            string sqlTestTable =
                @"CREATE TABLE IF NOT EXISTS Users 
            ( 
                Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                Name TEXT NOT NULL 
            )";

            using (var cn = new SQLiteConnection(_connectionString))
            {
                using (var cmd = new SQLiteCommand(sqlTestTable, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                }
            }
        }


        private int AddUsers(IEnumerable<User> users)
        {
            //http://www.codeproject.com/Articles/853842/Csharp-Avoiding-Performance-Issues-with-Inserts-in

            var results = new List<int>();
            string sqlInsertUsers = @"INSERT INTO [Users] ([Name]) VALUES (@Name);";

            using (var cn = new SQLiteConnection(_connectionString))
            {
                cn.Open();
                using (SQLiteTransaction transaction = cn.BeginTransaction())
                {
                    using (SQLiteCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = sqlInsertUsers;
                        cmd.Parameters.AddWithValue("@Name", "UserName");

                        foreach (User user in users)
                        {
                            //cmd.Parameters["@Name"] = user.Name;
                            //cmd.Parameters["@Name"] = user.Name;
                            results.Add(cmd.ExecuteNonQuery());
                        }
                    }
                    transaction.Commit();
                }
            }
            return results.Sum();
        }

        private List<User> ReadUsers()
        {
            var results = new List<User>();
            string sqlSelectUser = @"Select * from [Users];";
            using (var cn = new SQLiteConnection(_connectionString))
            {
                cn.Open();
                //cn.
            }
            return results;
        }

        public class SQLiteBulkInsert
        {
            //http://procbits.com/2009/09/08/sqlite-bulk-insert
            private readonly string m_beginInsertText;
            private readonly SQLiteConnection m_dbCon;

            private readonly Dictionary<string,object> m_parameters = new Dictionary<string, object>();
            private readonly string m_tableName;
            private bool m_allowBulkInsert = true;
            private SQLiteCommand m_cmd;
            private uint m_commitMax = 10000;

            private uint m_counter;
            private string m_paramDelim = ":";
            private SQLiteTransaction m_trans;

            public SQLiteBulkInsert(SQLiteConnection dbConnection, string tableName)
            {
                m_dbCon = dbConnection;
                m_tableName = tableName;

                var query = new StringBuilder(255);
                query.Append("INSERT INTO [");
                query.Append(tableName);
                query.Append("] (");
                m_beginInsertText = query.ToString();
            }

            public bool AllowBulkInsert
            {
                get { return m_allowBulkInsert; }
                set { m_allowBulkInsert = value; }
            }

            public string CommandText
            {
                get
                {
                    if (m_parameters.Count < 1)
                        throw new SQLiteException("You must add at least one parameter.");

                    var sb = new StringBuilder(255);
                    sb.Append(m_beginInsertText);

                    foreach (string param in m_parameters.Keys)
                    {
                        sb.Append('[');
                        sb.Append(param);
                        sb.Append(']');
                        sb.Append(", ");
                    }
                    sb.Remove(sb.Length - 2, 2);

                    sb.Append(") VALUES (");

                    foreach (string param in m_parameters.Keys)
                    {
                        sb.Append(m_paramDelim);
                        sb.Append(param);
                        sb.Append(", ");
                    }
                    sb.Remove(sb.Length - 2, 2);

                    sb.Append(")");

                    return sb.ToString();
                }
            }

            public uint CommitMax
            {
                get { return m_commitMax; }
                set { m_commitMax = value; }
            }

            public string TableName
            {
                get { return m_tableName; }
            }

            public string ParamDelimiter
            {
                get { return m_paramDelim; }
            }

            public void AddParameter(string name, DbType dbType)
            {
                var param = new SQLiteParameter(m_paramDelim + name, dbType);
                m_parameters.Add(name, param);
            }

            public void Flush()
            {
                try
                {
                    if (m_trans != null)
                        m_trans.Commit();
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not commit transaction. See InnerException for more details", ex);
                }
                finally
                {
                    if (m_trans != null)
                        m_trans.Dispose();

                    m_trans = null;
                    m_counter = 0;
                }
            }

            public void Insert(object[] paramValues)
            {
                if (paramValues.Length != m_parameters.Count)
                    throw new Exception("The values array count must be equal to the count of the number of parameters.");

                m_counter++;

                if (m_counter == 1)
                {
                    if (m_allowBulkInsert)
                        m_trans = m_dbCon.BeginTransaction();

                    m_cmd = m_dbCon.CreateCommand();
                    foreach (SQLiteParameter par in m_parameters.Values)
                        m_cmd.Parameters.Add(par);

                    m_cmd.CommandText = CommandText;
                }

                int i = 0;
                foreach (SQLiteParameter par in m_parameters.Values)
                {
                    par.Value = paramValues[i];
                    i++;
                }

                m_cmd.ExecuteNonQuery();

                if (m_counter == m_commitMax)
                {
                    try
                    {
                        if (m_trans != null)
                            m_trans.Commit();
                    }
                    catch (Exception ex)
                    {
                    }
                    finally
                    {
                        if (m_trans != null)
                        {
                            m_trans.Dispose();
                            m_trans = null;
                        }

                        m_counter = 0;
                    }
                }
            }
        }

        private class User
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }
}