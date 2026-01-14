using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscordQuizBot.Helpers
{
    public class SQLHelper : ISQLHelper
    {
        readonly IConfiguration _config;
        private readonly ILogger<SQLHelper> _logger;
        private IDbConnection statiConnection { get; set; }

        private string DBString;
        public SQLHelper(IConfiguration config, ILogger<SQLHelper> logger)
        {
            _config = config;
            _logger = logger;
            DBString = _config["ConnectionString"];
            statiConnection = new SqlConnection(DBString);

        }

        public List<T> LoadData<T, U>(string storedProcedure, U parameters)
        {

            using IDbConnection connection = new SqlConnection(DBString);
            List<T> rows = connection.Query<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure).ToList();
            return rows;
        }



        public T SaveData<T>(string storedProcedure, T parameters)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            connection.Execute(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
            return parameters;
        }

        public async Task<int> ExecSQLNoRet(string sql)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            int res = await connection.ExecuteAsync(sql, new { }, commandTimeout: 60);
            return res;
        }


        public List<T> ExecSQL<T>(string sql)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            List<T> Results = connection.Query<T>(sql, new { }, commandTimeout: 60).ToList();
            return Results;
        }

        public List<T> ExecSQL<T, U>(string sql, U param)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            List<T> Results = connection.Query<T>(sql, param, commandTimeout: 60).ToList();
            return Results;
        }

        public T SaveSQL<T>(string sql, T parameters)
        {

            using IDbConnection connection = new SqlConnection(DBString);
            connection.Execute(sql, parameters, commandType: CommandType.StoredProcedure);
            return parameters;
        }

        public List<T> ExecSQL<T>(string sql, T Param)
        {
            using IDbConnection connection = new SqlConnection(DBString);

            List<T> Results = connection.Query<T>(sql, Param, commandTimeout: 60).ToList();


            return Results;
        }

        public List<T> GetTable<T>(string Table)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            List<T> Results = connection.Query<T>("select * from " + Table, new { }).ToList();
            return Results;

        }

        public List<T> GetTable<T>(string Table, string Order)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            List<T> Results = connection.Query<T>("select * from " + Table + " Order by " + Order, new { }).ToList();
            return Results;

        }

        public List<T> GetRows<T>(string Table, string column, string value, bool quotes)

        {
            if (quotes) value = "'" + value + "'";
            using IDbConnection connection = new SqlConnection(DBString);
            string Query = "select * from " + Table + " where " + column + " = " + value;
            List<T> Results = connection.Query<T>(Query, new { }).ToList();
            return Results;
        }
        public List<T> GetRows<T>(string Table, string column, string value, bool quotes, string order)

        {
            if (quotes) value = "'" + value + "'";
            using IDbConnection connection = new SqlConnection(DBString);
            string Query = "select * from " + Table + " where " + column + " = " + value;
            Query += " Order by " + order;
            List<T> Results = connection.Query<T>(Query, new { }).ToList();
            return Results;
        }

        public T GetRow<T>(string Table, string column, string value, bool quotes)

        {
            if (quotes) value = "'" + value + "'";
            using IDbConnection connection = new SqlConnection(DBString);
            string Query = "select * from " + Table + " where " + column + " = " + value;
            var Results = connection.Query<T>(Query, new { }).ToList().FirstOrDefault();
            return Results;
        }

        public T GetRow<T>(string Table, string column, string value, bool quotes, string column2, string value2, bool quotes2)

        {
            if (quotes) value = "'" + value + "'";
            if (quotes2) value2 = "'" + value2 + "'";
            using IDbConnection connection = new SqlConnection(DBString);
            string Query = "select * from " + Table + " where " + column + " = " + value + " and " + column2 + " = " + value2;
            var Results = connection.Query<T>(Query, new { }).ToList().FirstOrDefault();
            return Results;
        }

        public DynamicParameters SaveDataReturn(string storedProcedure, DynamicParameters parameters)
        {
            using IDbConnection connection = new SqlConnection(DBString);
            connection.Execute(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
            return parameters;
        }


    }
}
