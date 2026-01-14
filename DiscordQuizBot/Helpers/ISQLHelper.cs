using Dapper;

namespace DiscordQuizBot.Helpers
{
    public interface ISQLHelper
    {
        List<T> ExecSQL<T, U>(string sql, U param);
        List<T> ExecSQL<T>(string sql);
        List<T> ExecSQL<T>(string sql, T Param);
        Task<int> ExecSQLNoRet(string sql);
        T GetRow<T>(string Table, string column, string value, bool quotes);
        T GetRow<T>(string Table, string column, string value, bool quotes, string column2, string value2, bool quotes2);
        List<T> GetRows<T>(string Table, string column, string value, bool quotes);
        List<T> GetRows<T>(string Table, string column, string value, bool quotes, string order);
        List<T> GetTable<T>(string Table);
        List<T> GetTable<T>(string Table, string Order);
        List<T> LoadData<T, U>(string storedProcedure, U parameters);
        T SaveData<T>(string storedProcedure, T parameters);
        DynamicParameters SaveDataReturn(string storedProcedure, DynamicParameters parameters);
        T SaveSQL<T>(string sql, T parameters);
    }
}