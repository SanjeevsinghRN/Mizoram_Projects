using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for IndentBillLimitDAL
/// </summary>
public class IndentBillLimitDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public IndentBillLimitDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public void InsertIndentBillLimit(string entitycode, double indentminvalue, double indentmaxvalue, double claimbillminvalue, double claimbillmaxvalue, string Userid)
    {
        OleDbCommand cmd = null;        
        string sql = "";
        try
        {
            sql = "INSERT INTO HC_INDENT_BILL_LIMIT_MASTER(ENTITY_CODE,INDENT_MIN_VALUE,INDENT_MAX_VALUE,CLAIM_BILL_MIN_VALUE,CLAIM_BILL_MAX_VALUE,UPDATED_BY,UPDATE_TIME) VALUES(?,?,?,?,?,?,SYSDATETIME()) ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@vINDENT_MIN_VALUE", indentminvalue);
            cmd.Parameters.AddWithValue("@vINDENT_MAX_VALUE", indentmaxvalue);
            cmd.Parameters.AddWithValue("@vCLAIM_BILL_MIN_VALUE", claimbillminvalue);
            cmd.Parameters.AddWithValue("@vCLAIM_BILL_MAX_VALUE", claimbillmaxvalue);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", Userid);              
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
            
        }        
    }

    public void UpdateIndentBillLimit(string entitycode, double indentminvalue, double indentmaxvalue, double claimbillminvalue, double claimbillmaxvalue, string Userid)
    {
        OleDbCommand cmd = null;        
        string sql = "";
        try
        {

            sql = "UPDATE HC_INDENT_BILL_LIMIT_MASTER SET INDENT_MIN_VALUE=?,INDENT_MAX_VALUE=?,CLAIM_BILL_MIN_VALUE=?,CLAIM_BILL_MAX_VALUE=?,UPDATED_BY=?,UPDATE_TIME=sysdatetime() WHERE ENTITY_CODE=? ";            
            cmd = new OleDbCommand(sql, conn);           
            cmd.Parameters.AddWithValue("@vINDENT_MIN_VALUE", indentminvalue);
            cmd.Parameters.AddWithValue("@vINDENT_MAX_VALUE",indentmaxvalue);
            cmd.Parameters.AddWithValue("@vCLAIM_BILL_MIN_VALUE", claimbillminvalue);
            cmd.Parameters.AddWithValue("@vCLAIM_BILL_MAX_VALUE", claimbillmaxvalue);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", Userid);
            cmd.Parameters.AddWithValue("@vENTITY_CODE",entitycode);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }      
    }

    public DataTable FillIndentBillLimit(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select INDENT_MIN_VALUE,INDENT_MAX_VALUE,CLAIM_BILL_MIN_VALUE,CLAIM_BILL_MAX_VALUE from HC_INDENT_BILL_LIMIT_MASTER where  ENTITY_CODE  = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
