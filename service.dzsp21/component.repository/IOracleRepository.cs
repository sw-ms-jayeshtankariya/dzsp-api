using component.common.model;

using Oracle.ManagedDataAccess.Client;

using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace component.repository
{
    public interface IOracleRepository
    {
        void CreateConnection(string databaseServerProvider);
        //OracleConnection GetConnection();
        //void CloseConnection(OracleConnection connection);

        #region ADO.Net

        DataTable GetDataTable(string commandText, CommandType commandType, OracleParameter[] parameters = null);

        DataSet GetDataSet(string commandText, CommandType commandType, OracleParameter[] parameters = null);

        T ExecuteReader<T>(string commandText, CommandType commandType, OracleParameter[] parameters);
        DataTable ExecuteReaderDataTable(string commandText, CommandType commandType, OracleParameter[] parameters);
        Task<int> Delete(string commandText, CommandType commandType, OracleParameter[] parameters = null);

        Task<int> Insert(string commandText, CommandType commandType, OracleParameter[] parameters);

        Task<int> Insert(string commandText, CommandType commandType, OracleParameter[] parameters, int lastId);

        long Insert(string commandText, CommandType commandType, OracleParameter[] parameters, out long lastId);

        T InsertWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters);

        List<ParameterValue> InsertWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters);

        T InsertWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);

        List<ParameterValue> InsertWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);

        Task<int> Update(string commandText, CommandType commandType, OracleParameter[] parameters);

        T UpdateWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters);
        List<ParameterValue> UpdateWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters);

        T UpdateWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);
        List<ParameterValue> UpdateWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);

        Task<object> GetScalarValue(string commandText, CommandType commandType, OracleParameter[] parameters = null);

        List<ParameterValue> DeletetWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters);

        List<ParameterValue> DeletetWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);

        T DeletetWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters);

        T DeletetWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters);

        Task<int> BulkUpdate(string commandText, CommandType commandType, OracleParameter[] parameters);
        #endregion
    }
}