using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for ExceptionLogging
/// </summary>
public class ExceptionLogging
{
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    public ExceptionLogging()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public   void LogErrorToDB(Exception ex,string errortype)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Log - " + DateTime.Now + "******");
        sb.Append(Environment.NewLine);
        sb.Append(Environment.NewLine);
        sb.Append("Exception Type : " + ex.GetType().Name + "******");
        sb.Append(Environment.NewLine);
        sb.Append("Error Message : " + ex.Message + "******");
        sb.Append(Environment.NewLine);
        sb.Append("Error Source : " + ex.Source + "******");
        sb.Append(Environment.NewLine);
        if (ex.StackTrace != null)
        {
            sb.Append("Error Trace : " + ex.StackTrace + "******");
        }
        Exception innerEx = ex.InnerException;
        while (innerEx != null)
        {
            sb.Append(Environment.NewLine);
            sb.Append(Environment.NewLine);
            sb.Append("Exception Type : " + innerEx.GetType().Name + "******");
            sb.Append(Environment.NewLine);
            sb.Append("Error Message : " + innerEx.Message + "******");
            sb.Append(Environment.NewLine);
            sb.Append("Error Source : " + innerEx.Source + "******");
            sb.Append(Environment.NewLine);
            if (ex.StackTrace != null)
            {
                sb.Append("Error Trace : " + innerEx.StackTrace + "******");
            }
            innerEx = innerEx.InnerException;
        }
        //String Connection = ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString;
        //SqlConnection conn = new SqlConnection(Connection);
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Sp_LogException", conn1);
            //cmd = new SqlCommand("Sp_LogException", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            //SqlParameter param = new SqlParameter();
            cmd.Parameters.AddWithValue("@ExceptionMessage", sb.ToString());
            cmd.Parameters.AddWithValue("@Source", errortype);
            //cmd.Parameters.AddWithValue("@ExceptionMessage", SqlDbType.NVarChar).Value = sb.ToString();
            //cmd.Parameters.AddWithValue("@Source", SqlDbType.VarChar).Value = "Your Appliaction Name";
            //conn.Open();
            //cmd.ExecuteNonQuery();
            //conn.Close();
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
}