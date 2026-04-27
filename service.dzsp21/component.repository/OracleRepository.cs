using AutoMapper;

using component.common.model;
using component.common.model.Struct;
using component.helper.Interface;
using component.logger;

using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace component.repository
{
    public delegate void NeedDbConnection();
    public class OracleRepository : IOracleRepository
    {
        private string _databaseServerProvider { get; set; }
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        //private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly ICryptographyHelper _cryptographyHelper;
        private readonly AppSettings _appSettings;

        public OracleRepository(IMapper mapper, ILogger logger, ICryptographyHelper cryptographyHelper, AppSettings appSettings)//, ISessionTokenHandler sessionTokenHandler
        {
            _mapper = mapper;
            _logger = logger;
            //_sessionTokenHandler = sessionTokenHandler;
            _cryptographyHelper = cryptographyHelper;
            _appSettings = appSettings;
        }

        public void CreateConnection(string databaseServerProvider)
        {
            if (!string.IsNullOrEmpty(databaseServerProvider))
            {
                _databaseServerProvider = databaseServerProvider;
                return;
            }

            throw new Exception("No database server provider provided.");
        }

        #region Connection String Helper
        //public static event NeedDbConnection OnNeedDbConnection;
        //private const string CONNECTIONSTRINGSTBL_SESSION = "ConnectionStringsTbl";
        public string GetConnectionString(string databseServerProvider)
        {
            string connectionstring = null;
            switch (databseServerProvider)
            {
                case DatabaseProvider.E_PORTAL_CONNECTION:
                    connectionstring = _appSettings.ConnectionStrings.EPortalConnection;
                    break;
                case DatabaseProvider.MY_TRAINING_CONNECTION:
                    connectionstring = _appSettings.ConnectionStrings.MyTrainingConnection;
                    break;
                    //default:
                    //    NeedDbConnection onNeedDbConnection = OnNeedDbConnection;
                    //    if (onNeedDbConnection != null)
                    //    {
                    //        OnNeedDbConnection();
                    //    }

                    //    var dbConnectionString = DbConnectionStrings?.Where(c => c.Name.Equals(databseServerProvider, System.StringComparison.CurrentCultureIgnoreCase))?.FirstOrDefault();
                    //    if (dbConnectionString != null)
                    //    {
                    //        connectionstring = $"data source = {_cryptographyHelper.Decrypt(dbConnectionString.DataSource, dbConnectionString.Key)};"
                    //            + $"user id={_cryptographyHelper.Decrypt(dbConnectionString.Schema, dbConnectionString.Key)};"
                    //            + $"password={_cryptographyHelper.Decrypt(dbConnectionString.Password, dbConnectionString.Key)};";
                    //    }
                    //    break;
            }
            return connectionstring;
        }
        //private List<DbConnectionInfo> DbConnectionStrings
        //{
        //    get
        //    {
        //        if (!_sessionTokenHandler.Exists(CONNECTIONSTRINGSTBL_SESSION))
        //        {
        //            return null;
        //        }
        //        else
        //        {
        //            return _sessionTokenHandler.Get<List<DbConnectionInfo>>(CONNECTIONSTRINGSTBL_SESSION);
        //        }
        //    }
        //    set
        //    {
        //        _sessionTokenHandler.Set(CONNECTIONSTRINGSTBL_SESSION, value);
        //    }
        //}
        #endregion

        #region Oracle Data Access
        private OracleConnection CreateConnection()
        {
            var connectionString = GetConnectionString(_databaseServerProvider);
            if (!string.IsNullOrEmpty(connectionString))
            {
                var connection = new OracleConnection(connectionString);
                connection.KeepAlive = true;
                return connection;
            }
            throw new Exception("No database connection provided.");
        }
        private OracleConnection GetConnection()
        {
            return CreateConnection();
        }

        private void CloseConnection(OracleConnection connection)
        {
            var oracleConnection = connection;
            oracleConnection.Close();
            oracleConnection.Dispose();
        }
        private OracleCommand CreateCommand(string commandText, CommandType commandType, OracleConnection connection)
        {
            return new OracleCommand
            {
                CommandText = commandText,
                Connection = connection,
                CommandType = commandType,
                BindByName = true,
                CommandTimeout = 120
            };
        }

        private OracleDataAdapter CreateAdapter(OracleCommand command)
        {
            return new OracleDataAdapter(command);
        }
        #endregion

        #region ADO.Net

        public DataTable GetDataTable(string commandText, CommandType commandType, OracleParameter[] parameters = null)
        {
            DataTable dataTable = null;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();
                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                        {
                            command.BindByName = true;
                            command.Parameters.AddRange(parameters);
                        }
                        var dataset = new DataSet();
                        var dataAdaper = CreateAdapter(command);
                        dataAdaper.Fill(dataset);

                        dataTable = dataset.Tables[0];
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return dataTable;
        }

        public DataSet GetDataSet(string commandText, CommandType commandType, OracleParameter[] parameters = null)
        {
            DataSet dataSet = new DataSet();
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();
                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        var dataAdaper = CreateAdapter(command);
                        dataAdaper.Fill(dataSet);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return dataSet;
        }

        public T ExecuteReader<T>(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            T result = default(T);
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();
                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        IDataReader reader = command.ExecuteReader();
                        result = _mapper.Map<T>(reader);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return result;
        }

        public DataTable ExecuteReaderDataTable(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            DataTable dataTable = new DataTable();
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();
                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        IDataReader reader = command.ExecuteReader();
                        dataTable.Load(reader);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return dataTable;
        }

        public async Task<int> Delete(string commandText, CommandType commandType, OracleParameter[] parameters = null)
        {
            var count = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        count = await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return count;
        }

        public async Task<int> Insert(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            var count = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        count = await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return count;
        }

        public async Task<int> Insert(string commandText, CommandType commandType, OracleParameter[] parameters, int lastId)
        {
            lastId = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        object newId = await command.ExecuteScalarAsync();
                        lastId = Convert.ToInt32(newId);
                    }
                }
                catch (Exception) { throw; }
                finally
                {
                    CloseConnection(connection);
                }
            }

            return lastId;
        }

        public long Insert(string commandText, CommandType commandType, OracleParameter[] parameters, out long lastId)
        {
            lastId = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);

                        object newId = command.ExecuteScalar();
                        lastId = Convert.ToInt64(newId);
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }

            return lastId;
        }

        public T InsertWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = InsertWithTransaction(commandText, commandType, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }

        public List<ParameterValue> InsertWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                List<ParameterValue> objPara = new List<ParameterValue>();
                connection.Open();
                transactionScope = connection.BeginTransaction();

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }
                    return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                    {
                        Key = x.ParameterName,
                        Value = x.Value
                    }).ToList();
                }
            }
        }

        public T InsertWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = InsertWithTransaction(commandText, commandType, isolationLevel, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }

        public List<ParameterValue> InsertWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                connection.Open();
                transactionScope = connection.BeginTransaction(isolationLevel);

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }
                    return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                    {
                        Key = x.ParameterName,
                        Value = x.Value
                    }).ToList();
                }
            }
        }

        public async Task<int> Update(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            var count = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(parameters);
                        count = await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception) { throw; }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return count;
        }

        public T UpdateWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = UpdateWithTransaction(commandText, commandType, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }

        public List<ParameterValue> UpdateWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                connection.Open();
                transactionScope = connection.BeginTransaction();

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }

                    return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                    {
                        Key = x.ParameterName,
                        Value = x.Value
                    }).ToList();
                }
            }
        }

        public T UpdateWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = UpdateWithTransaction(commandText, commandType, isolationLevel, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }
        public List<ParameterValue> UpdateWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                connection.Open();
                transactionScope = connection.BeginTransaction(isolationLevel);

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }

                    return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                    {
                        Key = x.ParameterName,
                        Value = x.Value
                    }).ToList();
                }
            }
        }

        public async Task<object> GetScalarValue(string commandText, CommandType commandType, OracleParameter[] parameters = null)
        {
            object value = null;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                        {
                            foreach (var parameter in parameters)
                            {
                                command.Parameters.Add(parameter);
                            }
                        }

                        value = await command.ExecuteScalarAsync();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return value;
        }

        public T DeletetWithTransaction<T>(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = DeletetWithTransaction(commandText, commandType, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }

        public List<ParameterValue> DeletetWithTransaction(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                connection.Open();
                transactionScope = connection.BeginTransaction();

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            command.Parameters.Add(parameter);
                        }
                    }

                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }
                    if (parameters != null)
                    {
                        return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                        {
                            Key = x.ParameterName,
                            Value = x.Value
                        }).ToList();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public T DeletetWithTransaction<T>(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            List<ParameterValue> outParams = DeletetWithTransaction(commandText, commandType, isolationLevel, parameters);
            if (outParams != null && outParams.Any() && outParams.FirstOrDefault().Value != null)
                return _mapper.Map<T>(outParams.FirstOrDefault().Value);
            return default(T);
        }

        public List<ParameterValue> DeletetWithTransaction(string commandText, CommandType commandType, IsolationLevel isolationLevel, OracleParameter[] parameters)
        {
            IDbTransaction transactionScope = null;
            using (var connection = CreateConnection())
            {
                connection.Open();
                transactionScope = connection.BeginTransaction(isolationLevel);

                using (var command = CreateCommand(commandText, commandType, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var parameter in parameters)
                        {
                            command.Parameters.Add(parameter);
                        }
                    }

                    try
                    {
                        command.ExecuteNonQuery();
                        transactionScope.Commit();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex.ToString());
                        transactionScope.Rollback();
                    }
                    finally
                    {
                        CloseConnection(connection);
                    }
                    return new List<OracleParameter>(parameters).Where(x => x.Direction == ParameterDirection.Output || x.Direction == ParameterDirection.ReturnValue).Select(x => new ParameterValue
                    {
                        Key = x.ParameterName,
                        Value = x.Value
                    }).ToList();
                }
            }
        }

        public async Task<int> BulkUpdate(string commandText, CommandType commandType, OracleParameter[] parameters)
        {
            var count = 0;
            using (var connection = CreateConnection())
            {
                try
                {
                    connection.Open();

                    using (var command = CreateCommand(commandText, commandType, connection))
                    {
                        if (parameters != null)
                            command.Parameters.AddRange(ConvertParameters(parameters));
                        count = await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception) { throw; }
                finally
                {
                    CloseConnection(connection);
                }
            }
            return count;
        }
        private static OracleParameter[] ConvertParameters(object[] parameters)
        {
            parameters = parameters ?? new object[] { };

            int parametersCount = parameters.Length;
            OracleParameter[] parametersArray =
                new OracleParameter[parametersCount];

            for (int i = 0; i < parametersCount; i++)
            {
                object parameter = parameters[i];
                OracleParameter oracleParameter;

                if (parameter is OracleParameter)
                {
                    oracleParameter = (OracleParameter)parameter;
                    if (null == oracleParameter.Value)
                    {
                        oracleParameter.Value = DBNull.Value;
                    }
                }
                else
                {
                    oracleParameter = new OracleParameter();

                    oracleParameter.Value = parameter == null ?
                        DBNull.Value :
                        parameter;
                }

                // adding udt mapping for the parameter
                if (oracleParameter.Value != null &&
                    oracleParameter.Value is IOracleCustomTypeFactory)
                {
                    MemberInfo info = oracleParameter.Value.GetType();
                    OracleCustomTypeMappingAttribute[] attributes =
                            info.GetCustomAttributes(
                        typeof(OracleCustomTypeMappingAttribute),
                            false
                        ) as OracleCustomTypeMappingAttribute[];
                    if (null != attributes && attributes.Length > 0)
                    {
                        oracleParameter.UdtTypeName = attributes[0].UdtTypeName;
                    }
                }

                parametersArray[i] = oracleParameter;
            }

            return parametersArray;
        }
        public abstract class CustomCollectionTypeBase<TType, TValue> : CustomTypeBase<TType>, IOracleArrayTypeFactory where TType : CustomTypeBase<TType>, new()
        {
            [OracleArrayMapping()]
            public TValue[] Values;

            public override void FromCustomObject(OracleConnection connection, object pointerUdt)
            {
                OracleUdt.SetValue(connection, pointerUdt, 0, Values);
            }

            public override void ToCustomObject(OracleConnection connection, object pointerUdt)
            {
                Values = (TValue[])OracleUdt.GetValue(connection, pointerUdt, 0);
            }

            public Array CreateArray(int elementCount)
            {
                return new TValue[elementCount];
            }

            public Array CreateStatusArray(int elementCount)
            {
                return new OracleUdtStatus[elementCount];
            }
        }
        public abstract class CustomTypeBase<T> : IOracleCustomType, IOracleCustomTypeFactory, INullable where T : CustomTypeBase<T>, new()
        {
            private bool _isNull;

            public IOracleCustomType CreateObject()
            {
                return new T();
            }

            public abstract void FromCustomObject(OracleConnection connection, object pointerUdt);

            public abstract void ToCustomObject(OracleConnection connection, object pointerUdt);

            public bool IsNull
            {
                get { return this._isNull; }
            }

            public static T Null
            {
                get { return new T { _isNull = true }; }
            }
        }

        [OracleCustomTypeMapping("SYS.ODCINUMBERLIST")]
        public class IntArrayType : CustomCollectionTypeBase<IntArrayType, int>
        {
        }
        [OracleCustomTypeMapping("SYS.ODCIVARCHAR2LIST")]
        public class StringArrayType : CustomCollectionTypeBase<StringArrayType, string>
        {
        }

        #endregion      
    }
}
