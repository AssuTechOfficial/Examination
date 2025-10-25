using Examination.Models.LoginDetails;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Examination.SQLHelpers
{
    public class SqlHelper
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        public static string SQLConnection = string.Empty;

        SqlConnection conn = new SqlConnection(SQLConnection);

        public DataTable Authentication(LoginDetail login)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> parameters = new List<SqlParameter>();
                parameters.Add(new SqlParameter("@UserName", login.UserName));
                parameters.Add(new SqlParameter("@Password", login.Password));
                parameters.Add(new SqlParameter("@UserType", login.UserType));
                ds = ExecuteProcedure("sp_Authentication", parameters.ToArray());
                return ds.Tables[0];
            }
            catch (Exception ex)
            {
            }
            return null;
        }
        public DataSet ExecuteProcedure(string procedureName, params SqlParameter[] parameters)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(procedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }
            catch (Exception ex)
            { 

            }
            return ds;
        }
        public int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            int result = 0;
            try
            {
                SqlCommand cmd = new SqlCommand(procedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            { 
            }
            finally
            {
                conn.Close();
            }
            return result;
        }
        public DataSet ExecuteQuery(string storeProcedureName, params SqlParameter[] Parameters)
        { 
            try
            {
                conn.Open();
                SqlCommand sqlcmd = new SqlCommand(storeProcedureName, conn);
                SqlDataAdapter sqlad = new SqlDataAdapter(sqlcmd);
                sqlcmd.Parameters.AddRange(Parameters);
                sqlad.Fill(ds);
                conn.Close();
            }
            catch (Exception ex)
            {
            }
            return ds;
        }
        public int InsertQuery(string query)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public DataTable SelectGetData(string query)
        {
            try
            {
                conn.Open();
                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                sda.Fill(dt);
                conn.Close();
            }
            catch { }

            return dt;
        }
    }
}
