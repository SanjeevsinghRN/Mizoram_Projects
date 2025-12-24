using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for ABDMLogDAL
/// </summary>
public class ABDMLogDAL
{
  
    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    
    public ABDMLogDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public int getSequenceNo()
    {
        int result = 0;
        SqlCommand cmd = null;
        SqlDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT current_value FROM sys.sequences WHERE name = 'APIRequest' ;";
            cmd = new SqlCommand(Strsql, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    result = Convert.ToInt32(reader["current_value"]);
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return result;

    }
    public string InsertDataTransaction(string entitycode, string methodName, string status, string requestPath,string url)
    {
        //String RefNo = String.Empty;
        //SqlCommand InsCmd = null;
        //SqlParameter Reffno = null;
        //SqlTransaction txn = null;
        string result = string.Empty;
        string sql = "";
        try
        {
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }

            using (SqlTransaction tran = conn.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    sql = @"INSERT INTO ABDM_INTEGRATION_LOG(HOSPCODE,METHOD_NAME,REQUEST_JSON_PATH,REQUEST_DATE,STATUS,API_URL) VALUES
                        (@hospcode,@methodname,@requestPath,GETDATE(),@STATUS,@URL)";
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.Text;
                    Cmd.Parameters.AddWithValue("@hospcode", entitycode);
                    Cmd.Parameters.AddWithValue("@methodname", methodName);
                    Cmd.Parameters.AddWithValue("@requestPath", requestPath);
                    Cmd.Parameters.AddWithValue("@STATUS", status);
                    Cmd.Parameters.AddWithValue("@URL", url);
                    Cmd.ExecuteNonQuery();
                }

                using (SqlCommand Cmd = new SqlCommand())
                {
                    string query2 = "Select @@Identity";
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn;
                    Cmd.CommandText = query2;
                    object res = Cmd.ExecuteScalar();
                    result = (string)res.ToString();
                }

                tran.Commit();
                conn.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return result;
    }
    public void UpdateDataTransaction(int sequenceNo, string responsePATH, string status)
    {
        string sql = "";
        try
        {
            if (sequenceNo>0)
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    using (SqlCommand Cmd = new SqlCommand())
                    {
                        sql = @" UPDATE ABDM_INTEGRATION_LOG SET RESPONSE_JSON_PATH=@responsePath,RESPONSE_DATE=GETDATE(),STATUS=@status WHERE REQUEST_ID=@REQUESTID";
                        Cmd.Transaction = tran;
                        Cmd.Connection = conn;
                        Cmd.CommandText = sql;
                        Cmd.CommandType = CommandType.Text;                      
                        Cmd.Parameters.AddWithValue("@responsePath", responsePATH);
                        Cmd.Parameters.AddWithValue("@REQUESTID", sequenceNo);
                        Cmd.Parameters.AddWithValue("@status", status);
                        Cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    conn.Close();
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    public void UpdateRequestFilePath(int sequenceNo, string RequestPath)
    {
        string sql = "";
        try
        {
            if (sequenceNo>0)
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    using (SqlCommand Cmd = new SqlCommand())
                    {
                        sql = @"UPDATE ABDM_INTEGRATION_LOG SET REQUEST_JSON_PATH=@requestPath WHERE REQUEST_ID=@REQUESTID";
                        Cmd.Transaction = tran;
                        Cmd.Connection = conn;
                        Cmd.CommandText = sql;
                        Cmd.CommandType = CommandType.Text;
                        Cmd.Parameters.AddWithValue("@requestPath", RequestPath);
                        Cmd.Parameters.AddWithValue("@REQUESTID", sequenceNo);                        
                        Cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    conn.Close();
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
}