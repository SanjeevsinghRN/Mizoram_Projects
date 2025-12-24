using System;
using System.Data;
using System.Web;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

public class ClaimBillCustomizationMsaterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ClaimBillCustomizationMsaterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable FillClaimsCustMasterGrid(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string Query = "select HEADERNAME,SUBHEADERNAME,ROWID,CREATEDBY,(CONVERT(varchar,CREATEDON,103)+' '+ RIGHT(convert(varchar, CREATEDON,100),7))CREATEDON,ENTITYCODE from CLAIM_CUSTOMIZATION_MASTER where ENTITYCODE = ?";
            cmd = new OleDbCommand(Query, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveClaimsBillHeadings(DataTable dtClaimsHeading,string userid,string createdon,string entitycode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("Sp_Claims_Bill_Customization", conn1); //Sp_Claims_Bill_Customization
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@CLAIM_CUSTOMIZATION", SqlDbType.Structured);
            param.Value = dtClaimsHeading;
            cmd.Parameters.AddWithValue("@CREATEDBY", userid);
            cmd.Parameters.AddWithValue("@CREATEDON", createdon);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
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

    #endregion
}
