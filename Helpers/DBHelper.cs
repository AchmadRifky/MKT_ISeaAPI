using Microsoft.Data.SqlClient;
using ISeaAPI.Models;
using Newtonsoft.Json;
using System.Data;

namespace ISeaAPI.Helpers
{
    public class DBHelper
    {
        public static int DEFAULT_TIMEOUT = Convert.ToInt32(SysConfig.LengthTimeoutDB_Seconds);
        public class Parameter
        {
            string parName;
            object parValue;
            SqlDbType parType;

            public string Name
            {
                get { return parName; }
                set { parName = value; }
            }

            public object Value
            {
                get { return parValue; }
                set { parValue = value; }
            }

            public SqlDbType Type
            {
                get { return parType; }
                set { parType = value; }
            }

            public Parameter(string pName, object pValue, SqlDbType pType)
            {
                parName = pName;
                parValue = pValue;
                parType = pType;
            }
        }

        public class SerializationHelper
        {
            public static string ObjectToJsonString(object obj)
            {
                try
                {
                    var json = JsonConvert.SerializeObject(obj);
                    return json;
                }
                catch
                {
                    throw;
                }
            }
        }


        public static SimpleResult ReadAllRows(ref List<Dictionary<String, String>> parRecords, string parQuery, List<Parameter> parQueryParameters = null, int parTimeout = -1)
        {
            SimpleResult result = new SimpleResult() { Success = true };
            int idxNoColumnName = 1;

            if (parRecords == null)
            {
                parRecords = new List<Dictionary<String, String>>();
            }
            else
            {
                parRecords.Clear();
            }

            using (SqlConnection sqlConnection = new SqlConnection(SysConfig.ConString))
            {
                sqlConnection.Open();

                //Executing query
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    try
                    {
                        //Preparing sqlCommand
                        sqlCommand.Connection = sqlConnection;
                        sqlCommand.Parameters.Clear();
                        sqlCommand.CommandType = CommandType.Text;
                        if (parTimeout > -1)
                        {
                            sqlCommand.CommandTimeout = parTimeout;
                        }
                        else
                        {
                            sqlCommand.CommandTimeout = int.Parse(SysConfig.LengthTimeoutDB_Seconds);
                        }
                        sqlCommand.CommandText = parQuery;

                        //Add Query Parameters if any
                        if (parQueryParameters != null && parQueryParameters.Count > 0)
                        {
                            for (int i = 0; i < parQueryParameters.Count; i++)
                            {
                                if (parQueryParameters[i].Name.Trim() != "") sqlCommand.Parameters.Add(parQueryParameters[i].Name, parQueryParameters[i].Type).Value = parQueryParameters[i].Value;
                            }
                        }

                        //Execute Reader
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var record = new Dictionary<String, String>();
                                    var idxSameColumnName = 1;
                                    var columnName = "";

                                    for (var i = 1; i <= reader.FieldCount; i++)
                                    {
                                        columnName = reader.GetName(i - 1).Trim();

                                        if (columnName == "")
                                        {
                                            columnName = "Unknown_" + idxNoColumnName.ToString().Trim();
                                            idxNoColumnName += 1;
                                        }
                                        else if (record.ContainsKey(columnName))
                                        {
                                            idxSameColumnName = 1;
                                            columnName = reader.GetName(i - 1).Trim() + "_" + idxSameColumnName.ToString().Trim();

                                            while (record.ContainsKey(columnName))
                                            {
                                                idxSameColumnName += 1;
                                                columnName = reader.GetName(i - 1).Trim() + "_" + idxSameColumnName.ToString().Trim();
                                            }
                                        }

                                        if (Type.GetTypeCode(reader[i - 1].GetType()) == TypeCode.DateTime)
                                        {
                                            record.Add(columnName, (Convert.IsDBNull(reader[i - 1]) ? "19000101000000" : DateTime.Parse(reader[i - 1].ToString()).ToString("yyyyMMddHHmmss")));
                                        }
                                        else
                                        {
                                            record.Add(columnName, (Convert.IsDBNull(reader[i - 1]) ? "" : reader[i - 1].ToString().Trim()));
                                        }
                                    }

                                    parRecords.Add(record);
                                }
                            }
                            reader.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Success = false;
                        result.Messages.Add(ex.Message + " | Parameter " + (String)SerializationHelper.ObjectToJsonString(parQueryParameters) + " | Query => " + parQuery.Replace(Environment.NewLine, " ") + "| StackTrace => " + ex.StackTrace);
                    }
                }
            }

            return result;
        }

        public static SimpleResult ReadAllRows_CommonCommand(SqlCommand parSqlCommand, ref List<Dictionary<String, String>> parRecords, string parQuery, List<Parameter> parQueryParameters = null)
        {
            SimpleResult result = new SimpleResult() { Success = true };
            int idxNoColumnName = 1;

            if (parRecords == null)
            {
                parRecords = new List<Dictionary<String, String>>();
            }
            else
            {
                parRecords.Clear();
            }

            try
            {
                parSqlCommand.CommandText = parQuery;

                //Add Query Parameters if any
                if (parQueryParameters != null && parQueryParameters.Count > 0)
                {
                    parSqlCommand.Parameters.Clear();
                    for (int i = 0; i < parQueryParameters.Count; i++)
                    {
                        if (parQueryParameters[i].Name.Trim() != "") parSqlCommand.Parameters.Add(parQueryParameters[i].Name, parQueryParameters[i].Type).Value = parQueryParameters[i].Value;
                    }
                }

                //Execute Reader
                using (SqlDataReader reader = parSqlCommand.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var record = new Dictionary<String, String>();
                            var idxSameColumnName = 1;
                            var columnName = "";

                            for (var i = 1; i <= reader.FieldCount; i++)
                            {
                                columnName = reader.GetName(i - 1).Trim();

                                if (columnName == "")
                                {
                                    columnName = "Unknown_" + idxNoColumnName.ToString().Trim();
                                    idxNoColumnName += 1;
                                }
                                else if (record.ContainsKey(columnName))
                                {
                                    idxSameColumnName = 1;
                                    columnName = reader.GetName(i - 1).Trim() + "_" + idxSameColumnName.ToString().Trim();

                                    while (record.ContainsKey(columnName))
                                    {
                                        idxSameColumnName += 1;
                                        columnName = reader.GetName(i - 1).Trim() + "_" + idxSameColumnName.ToString().Trim();
                                    }
                                }

                                if (Type.GetTypeCode(reader[i - 1].GetType()) == TypeCode.DateTime)
                                {
                                    record.Add(columnName, (Convert.IsDBNull(reader[i - 1]) ? "19000101000000" : DateTime.Parse(reader[i - 1].ToString()).ToString("yyyyMMddHHmmss")));
                                }
                                else
                                {
                                    record.Add(columnName, (Convert.IsDBNull(reader[i - 1]) ? "" : reader[i - 1].ToString().Trim()));
                                }
                            }

                            parRecords.Add(record);
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Messages.Add(ex.Message + " | Parameter " + (String)SerializationHelper.ObjectToJsonString(parQueryParameters) + " | Query => " + parQuery.Replace(Environment.NewLine, " ") + "| StackTrace => " + ex.StackTrace);
            }

            return result;
        }
        public static SimpleResult ExecuteNonQuery(List<string> parQueries, List<Parameter> parQueryParameters = null, int parTimeout = -1)
        {
            SimpleResult result = new SimpleResult() { Success = true };

            string tQuery = string.Empty;

            using (SqlConnection sqlConnection = new SqlConnection(SysConfig.ConString))
            {
                sqlConnection.Open();

                using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
                {
                    using (SqlCommand sqlCommand = new SqlCommand())
                    {
                        try
                        {
                            //Preparing sqlCommand
                            sqlCommand.Connection = sqlConnection;
                            sqlCommand.Transaction = sqlTransaction;
                            sqlCommand.CommandType = CommandType.Text;
                            if (parTimeout > -1)
                            {
                                sqlCommand.CommandTimeout = parTimeout;
                            }
                            else
                            {
                                sqlCommand.CommandTimeout = int.Parse(SysConfig.LengthTimeoutDB_Seconds);
                            }
                            sqlCommand.Parameters.Clear();

                            //Add Query Parameters if any
                            if (parQueryParameters != null && parQueryParameters.Count > 0)
                            {
                                for (int i = 0; i < parQueryParameters.Count; i++)
                                {
                                    if (parQueryParameters[i].Name.Trim() != "") sqlCommand.Parameters.Add(parQueryParameters[i].Name, parQueryParameters[i].Type).Value = parQueryParameters[i].Value;
                                }
                            }

                            //Execute each query
                            for (int i = 0; i < parQueries.Count; i++)
                            {
                                tQuery = parQueries[i];
                                sqlCommand.CommandText = parQueries[i];
                                sqlCommand.ExecuteNonQuery();
                            }

                            sqlTransaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                sqlTransaction.Rollback();
                            }
                            catch (Exception ex_inner)
                            {
                                result.Success = false;
                                result.Messages.Add(ex_inner.Message + " | Parameter " + (String)SerializationHelper.ObjectToJsonString(parQueryParameters) + " | Query => " + tQuery + "| StackTrace => " + ex_inner.StackTrace);
                                return result;
                            }

                            result.Success = false;
                            result.Messages.Add(ex.Message + " | Parameter " + (String)SerializationHelper.ObjectToJsonString(parQueryParameters) + " | Query => " + tQuery + "| StackTrace => " + ex.StackTrace);
                        }
                    }
                }
            }

            return result;
        }

        public static SimpleResult ExecuteNonQuery_CommonCommand(SqlCommand parSqlCommand, string parStrSQL, List<Parameter> parQueryParameters = null)
        {
            var returnVal = new SimpleResult() { Success = true };

            try
            {
                parSqlCommand.Parameters.Clear();

                //Add Query Parameters if any
                if (parQueryParameters != null && parQueryParameters.Count > 0)
                {
                    for (int i = 0; i < parQueryParameters.Count; i++)
                    {
                        if (parQueryParameters[i].Name.Trim() != "") parSqlCommand.Parameters.Add(parQueryParameters[i].Name, parQueryParameters[i].Type).Value = parQueryParameters[i].Value;
                    }
                }

                parSqlCommand.CommandText = parStrSQL;
                parSqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string err = ex.Message + " | Parameter " + (String)SerializationHelper.ObjectToJsonString(parQueryParameters) + " | Query => " + parStrSQL.Replace(System.Environment.NewLine, " ") + " | StackTrace => " + ex.StackTrace;
                returnVal.Success = false;
                returnVal.FlagValidation = false;
                returnVal.Messages.Add(err);
            }

            return returnVal;
        }

        public static string InsertAndGetIdentity(string query, List<Parameter> parameters = null, int timeout = -1)
        {
            string newId = "";

            using (SqlConnection sqlConnection = new SqlConnection(SysConfig.ConString))
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.Connection = sqlConnection;
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.CommandText = query;
                    sqlCommand.CommandTimeout = timeout > -1
                        ? timeout
                        : int.Parse(SysConfig.LengthTimeoutDB_Seconds);

                    sqlCommand.Parameters.Clear();

                    if (parameters != null)
                    {
                        foreach (var p in parameters)
                        {
                            sqlCommand.Parameters.Add(p.Name, p.Type).Value = p.Value;
                        }
                    }

                    object result = sqlCommand.ExecuteScalar(); // ⬅️ ambil SCOPE_IDENTITY()
                    newId = result?.ToString(); // null-safe
                }
            }

            return newId;
        }



    }
}
