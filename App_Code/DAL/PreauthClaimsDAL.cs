using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PreauthClaimsDAL
/// </summary>
public class PreauthClaimsDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    public PreauthClaimsDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable PreauthClaimLockCache(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string SqlQuery = "SELECT PREAUTH,CLAIMS from PPN_CLAIMLOCK where entitycode=@ventitycode";
            cmd = new SqlCommand(SqlQuery, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            da = new SqlDataAdapter(cmd);

            da.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                DataRow row = dt.NewRow();
                row["PREAUTH"] = 10;
                row["CLAIMS"] = 10;
                dt.Rows.Add(row);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


}
