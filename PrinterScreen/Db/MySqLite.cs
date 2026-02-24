using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using log4net;
using PrinterScreen.Properties;

namespace PrinterScreen.Db
{
    public class MySqLite
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(MySqLite));

        private static SQLiteConnection connection;

        //与指定的数据库(实际上就是一个文件)建立连接
        private static SQLiteConnection CreateDatabaseConnection()
        {
            var dbFilePath = GetDatabasePath();
            //log.Info("dbFilePath:" + dbFilePath);
            var maxRetries = 5;
            var retries = 0;
            while (retries < maxRetries)
                try
                {
                    return new SQLiteConnection("DataSource = " + dbFilePath);
                }
                catch
                {
                    Thread.Sleep(1000);
                    retries++;
                }

            return new SQLiteConnection("DataSource = " + dbFilePath);
        }


        private static string GetDatabasePath()
        {
            var dbPath = Settings.Default.DbFilePath;
            if (!string.IsNullOrEmpty(dbPath)) return dbPath;
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            dbPath = Path.Combine(localAppData, @"Printer", @"Database");
            return Path.Combine(dbPath, "PrinterDb.db");
        }


        private static void Open(SQLiteConnection connection)
        {
            if (connection.State != ConnectionState.Open) connection.Open();
        }

        //执行非查询SQL语句代码，适用于建表、增删改等
        public static void ExecuteNonQuery(string sql)
        {
            // 确保连接打开
            Open(connection);
            try
            {
                using (var tr = connection.BeginTransaction())
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;
                        command.ExecuteNonQuery();
                    }

                    tr.Commit();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
            }
        }

        public static void ExecuteQuery(string sql)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var tr = connection.BeginTransaction())
                {
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = sql;

                        // 执行查询会返回一个SQLiteDataReader对象
                        var reader = command.ExecuteReader();

                        //reader.Read()方法会从读出一行匹配的数据到reader中。注意：是一行数据。
                        while (reader.Read())
                        {
                            // 有一系列的Get方法，方法的参数是列数。意思是获取第n列的数据，转成Type返回。
                            // 比如这里的语句，意思就是：获取第0列的数据，转成int值返回。
                            var time = reader.GetInt64(0);
                        }
                    }

                    tr.Commit();
                }
            }
        }

        public static SQLiteConnection GetConnection()
        {
            if (connection == null)
            {
                connection = CreateDatabaseConnection();
                connection.Open();
            }

            return connection;
        }
    }
}