using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;


public class ClaimProcessFeesDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion
    
    #region CONSTRUCTOR
    public ClaimProcessFeesDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertClaimProcessFee(string entitycode, string feetype, string feevalue, string STEnable)
    {
        OleDbCommand cmd = null;
        string sql = "";
        OleDbDataReader dr = null;
        double intfeevalue = Convert.ToDouble(feevalue);
        try
        {
            sql = "select * from CLAIM_PROCESS_FEES where entitycode=?";
            cmd = new OleDbCommand(sql,conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                sql = "UPDATE CLAIM_PROCESS_FEES SET  feetype=?,feevalue=?,SERVICETAXENABLE =? WHERE  ENTITYCODE=?";
                cmd = new OleDbCommand(sql, conn);
            }
            else
            {
                sql = "INSERT INTO CLAIM_PROCESS_FEES(feetype,feevalue,SERVICETAXENABLE,entitycode) VALUES(?,?,?,?)";
                cmd = new OleDbCommand(sql, conn);
            }
            cmd.Parameters.AddWithValue("@fetype", feetype);
            cmd.Parameters.AddWithValue("@feevalue", intfeevalue);
            cmd.Parameters.AddWithValue("@STEnable", STEnable);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    public DataTable display(string entitycode)
    {
        DataTable dt = null; 
        SqlCommand cmd = null;
        SqlDataAdapter oda = null;
        try
        {
            dt = new DataTable();
            string sql = "select *  FROM CLAIM_PROCESS_FEES where entitycode=@Entitycode";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@Entitycode",entitycode);
            oda = new SqlDataAdapter(cmd);
            oda.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion

}
