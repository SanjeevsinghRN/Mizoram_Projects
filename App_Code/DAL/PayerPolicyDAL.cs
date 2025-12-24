using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;

/// <summary>
/// Summary description for payerPolicyDAL
/// </summary>
public class PayerPolicyDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PayerPolicyDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetPayerPolicy()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;

        try
        {
            string EntityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            string query = "SELECT POLICYID,POLICYNAME,PAYER_ZONE,INSCOMP_CODE,SUM_ASSURED,CONVERT(VARCHAR(10),POLICY_SDATE,103) POLICY_SDATE,CONVERT(VARCHAR(10),POLICY_EDATE,103) POLICY_EDATE  FROM PAYER_POLICY WHERE STATUS=? AND (entitycode=? OR INSCOMP_CODE=? OR INSCOMP_CODE IN(SELECT ENTITYCODE FROM ENTITY_TPA_AFFILIATION WHERE TPACODE=?))";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "Active");
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);

            adpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    #endregion
}
