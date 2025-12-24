using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for UpdateLockTimeDAL
/// </summary>
public class UpdateLockTimeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public UpdateLockTimeDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string[]  LoadLockTime(string Entitycode)
    {
        DataTable branchdt = null;
        string[] StrArr = new string[2]; 
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            branchdt = new DataTable();
            string sql = "select PREAUTH,CLAIMS from PPN_CLAIMLOCK where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntitycode", Entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
            if (branchdt.Rows.Count > 0)
            {
                StrArr[0] = branchdt.Rows[0]["PREAUTH"].ToString();
                StrArr[1] = branchdt.Rows[0]["CLAIMS"].ToString();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return StrArr;
    }

    public void SaveLockTime(string preauth, string claims, string entitycode, string flag)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (flag == "Update")
            {
                sql = "update  PPN_CLAIMLOCK set PREAUTH=?,CLAIMS=? where entitycode=? ";
            }
            else if (flag == "Insert")
            {
                sql = "INSERT into PPN_CLAIMLOCK(PREAUTH,CLAIMS,entitycode) values(?,?,?)";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vpreauth", preauth);
            Cmd.Parameters.AddWithValue("@vclaims", claims);
            Cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            Cmd.ExecuteNonQuery();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Cmd != null) { Cmd.Dispose(); }
        }
    }
    #endregion
}
