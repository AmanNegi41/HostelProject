using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for SqlDBHelper
/// </summary>
/// 

namespace HostelProject.Demo
{
    public class SqlDBHelper
    {
        //const string CONNECTION_STRING = @"Data Source=43.255.152.21;Initial Catalog=HostelDB;User Id=HostelDB;password=rahul@123;";

        const string CONNECTION_STRING = @"Data Source=DESKTOP-HDU48AQ\MSSQLSERVERDEV;Initial Catalog=HostelDB;Integrated Security=True";
        public SqlDBHelper()
        {

        }
        internal static DataTable ExecuteSelectCommand(string CommandName, CommandType cmdType, SqlParameter[] parameter)
        {
            DataTable table = null;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(parameter);
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            table = new DataTable();
                            da.Fill(table);
                        }
                    }
                    catch
                    {

                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }
            return table;
        }
        internal static DataSet ExecuteSelectCommandDSwtparam(string CommandName, CommandType cmdType, SqlParameter[] parameter)
        {
            DataSet ds = null;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(parameter);
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            ds = new DataSet();
                            da.Fill(ds);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }

            return ds;
        }

        internal static DataSet ExecuteSelectCommandDS(string CommandName, CommandType cmdType)
        {
            DataSet ds = null;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            ds = new DataSet();
                            da.Fill(ds);
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }

            return ds;
        }
        internal static DataTable ExecuteSelectCommandwtparam(string CommandName, CommandType cmdType)
        {
            DataTable table = null;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    try
                    {
                        if (con.State != ConnectionState.Open)
                        {
                            con.Open();
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            table = new DataTable();
                            da.Fill(table);
                        }
                    }
                    catch
                    {

                    }
                    finally
                    {
                        con.Close();
                    }
                }
            }

            return table;
        }


        public static string ExecuteNonQuery(string CommandName, CommandType cmdType, SqlParameter[] parameters)
        {
            string result = "";
            SqlTransaction trans;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();

                }
                trans = con.BeginTransaction();
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = trans;
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    parameters[parameters.Length - 1].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddRange(parameters);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        trans.Commit();
                        result = cmd.Parameters["@return"].Value.ToString();
                    }
                    catch
                    {
                        trans.Rollback();
                    }
                    finally
                    {
                        trans.Dispose();
                        con.Close();
                    }
                }
                return result;
            }
        }

        public static int ExecuteNonQueryss(string CommandName, CommandType cmdType, SqlParameter[] parameters)
        {
            int result = 0;
            SqlTransaction trans;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();

                }
                trans = con.BeginTransaction();
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = trans;
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(parameters);

                    try
                    {
                        result = cmd.ExecuteNonQuery();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                    }
                    finally
                    {
                        trans.Dispose();
                        con.Close();
                    }
                }
                return result;
            }
        }
        public static string Executescalar(string CommandName, CommandType cmdType, SqlParameter[] parameters)
        {
            string result = "";
            SqlTransaction trans;
            using (SqlConnection con = new SqlConnection(CONNECTION_STRING))
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();

                }
                trans = con.BeginTransaction();
                using (SqlCommand cmd = con.CreateCommand())
                {
                    cmd.Transaction = trans;
                    cmd.CommandType = cmdType;
                    cmd.CommandText = CommandName;
                    cmd.Parameters.AddRange(parameters);
                    try
                    {
                        result = (string)cmd.ExecuteScalar();
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                    }
                    finally
                    {
                        trans.Dispose();
                        con.Close();
                    }
                }
                return result;
            }
        }
    }
}