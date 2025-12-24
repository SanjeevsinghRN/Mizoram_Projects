using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for ReferralTypeMasterDAL
/// </summary>
public class ReferralTypeMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ReferralTypeMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateItem(string btnType, string Id, string ReferralType, string EntryBy,string entitycode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_REFERRAL_TYPE_MASTER (ENTITY_CODE,REFERRAL_TYPE,CREATED_BY,CREATED_ON) VALUES (?,?,?,sysdatetime())";
            }
            else
            {
                sql = "UPDATE HC_REFERRAL_TYPE_MASTER SET ENTITY_CODE=?,REFERRAL_TYPE=?,CREATED_BY=?,CREATED_ON=sysdatetime() WHERE REFERRAL_TYPE_ID=?";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vREFERRAL_TYPE", ReferralType);
            cmd.Parameters.AddWithValue("@vCREATED_BY", EntryBy);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vREFERRAL_TYPE_ID", Id);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed) { conn.Close(); }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable FillReferralTypeDetails(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            string sql = "SELECT REFERRAL_TYPE_ID ,REFERRAL_TYPE ,CREATED_BY,(CONVERT(VARCHAR(10),CREATED_ON,103)+' '+RIGHT(CONVERT(VARCHAR,CREATED_ON,100),7))CREATED_ON FROM HC_REFERRAL_TYPE_MASTER WHERE ENTITY_CODE=@vEntityCode";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public bool CheckIfExists(string entitycode, string ReferralType)
    {
        bool flag = false;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        try
        {
            string selectString = "SELECT REFERRAL_TYPE FROM HC_REFERRAL_TYPE_MASTER WHERE ENTITY_CODE=? and REFERRAL_TYPE=?";
            cmd = new OleDbCommand(selectString, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vREFERRAL_TYPE", ReferralType);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null) { odr.Close(); odr.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }

    public DataTable GetAllReferralTypes()
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            string sql = "SELECT REFERRAL_TYPE_ID ,REFERRAL_TYPE FROM HC_REFERRAL_TYPE_MASTER";
            cmd = new SqlCommand(sql, conn1);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion
}
