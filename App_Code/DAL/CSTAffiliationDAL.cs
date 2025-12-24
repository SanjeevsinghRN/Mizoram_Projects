using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;

public class CSTAffiliationDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region PUBLIC METHODS
    
    public CSTAffiliationDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public DataTable GetALLProviders()
    {
        DataTable EntityDT = null; ;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            //string selectQuery = "select HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME from MASTERHOSPITAL UNION select DCLABNAME ENTITYCODE,DCLABNAME ENTITYNAME from MASTERDCLAB  UNION select ENTITYCODE, ENTITYNAME from HSENTITY_VIEW  where ENTITYTYPE='P' UNION select ENTITYCODE, ENTITYNAME from HSENTITY_VIEW  where ENTITYTYPE='B' ORDER BY ENTITYNAME asc";
            string selectQuery = "select HOSPCODE ENTITYCODE,HOSPNAME ENTITYNAME from MASTERHOSPITAL ORDER BY ENTITYNAME asc";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetClaimServiceType(string serviceType)
    {
        DataTable dt = null; ;
        OleDbDataAdapter EntityAdpt = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQuery = "select MASTER_DATA,MASTER_TYPE_DATA_ID from  MASTERTYPEDATA where MASTER_TYPE_CODE=? ORDER BY MASTER_DATA asc";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ServiceType", serviceType);
            EntityAdpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            EntityAdpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveClaimServiceType(string payercode, string entitycode, string claimServiceType, string userid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = @"INSERT INTO CST_AFFILIATION (PAYERCODE,PROVIDERCODE,SERVICETYPE,CREATEDBY,CREATEDON) VALUES(?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", entitycode);
            cmd.Parameters.AddWithValue("@SERVICETYPE", claimServiceType);
            cmd.Parameters.AddWithValue("@CREATEDBY", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
        }
    }

    public bool alreadyExistServType(string payercode, string entitycode, string claimServiceType)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT * FROM CST_AFFILIATION WHERE PAYERCODE =? AND PROVIDERCODE = ? AND SERVICETYPE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("PROVIDERCODE", entitycode);
            cmd.Parameters.AddWithValue("SERVICETYPE", claimServiceType);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            dr.Close();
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
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return exists;
    }

    public DataTable FillPayerServiceTypeAffGrid(string payercode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null; ;
        OleDbDataAdapter Adpt = null;
        try
        {
            //string selectQuery = "select * ,convert(varchar(10), CREATEDON,103)+' '+RIGHT(convert(varchar, CREATEDON,100),7)CREATEDON1 from  CST_AFFILIATION where payercode=?";
            string selectQuery = "select b.TPANAME,c.HOSPNAME,A.SERVICETYPE,A.CREATEDBY ,convert(varchar(10), A.CREATEDON,103)+' '+RIGHT(convert(varchar, A.CREATEDON,100),7)CREATEDON1,A.PAYERCODE, A.PROVIDERCODE from CST_AFFILIATION A,MASTERTPA B, MASTERHOSPITAL C where A.payercode=B.TPACODE and A.PROVIDERCODE=C.HOSPCODE and payercode=? ORDER BY b.TPANAME asc";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("payercode", payercode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (Adpt != null) Adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillPayerProviderServiceTypeAffGrid(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null; ;
        OleDbDataAdapter Adpt = null;
        string subqry = "";
        try
        {
            //string selectQuery = "select * ,convert(varchar(10), CREATEDON,103)+' '+RIGHT(convert(varchar, CREATEDON,100),7)CREATEDON1 from  CST_AFFILIATION where payercode=? and PROVIDERCODE=?";
            string selectQuery = "select b.TPANAME,c.HOSPNAME,A.SERVICETYPE,A.CREATEDBY ,convert(varchar(10), A.CREATEDON,103)+' '+RIGHT(convert(varchar, A.CREATEDON,100),7)CREATEDON1,A.PAYERCODE, A.PROVIDERCODE from CST_AFFILIATION A,MASTERTPA B, MASTERHOSPITAL C where A.payercode=B.TPACODE and A.PROVIDERCODE=C.HOSPCODE  and A.PROVIDERCODE =? ORDER BY b.TPANAME asc  ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("PROVIDERCODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (Adpt != null) Adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void DeleteClaimServiceType(string payercode, string entitycode, string claimservicetype)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE  from CST_AFFILIATION where PAYERCODE=? and PROVIDERCODE = ? and SERVICETYPE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", entitycode);
            cmd.Parameters.AddWithValue("@SERVICETYPE", claimservicetype);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
        }
    }

    public DataTable FillProviderAffGrid(string entitycode, string payercode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null; ;
        OleDbDataAdapter Adpt = null;
        string subqry = "";
        try
        {
            string selectQuery = "select b.TPANAME,c.HOSPNAME,A.SERVICETYPE,A.CREATEDBY ,convert(varchar(10), A.CREATEDON,103)+' '+RIGHT(convert(varchar, A.CREATEDON,100),7)CREATEDON1,A.PAYERCODE, A.PROVIDERCODE from CST_AFFILIATION A,MASTERTPA B, MASTERHOSPITAL C where A.payercode=B.TPACODE and A.PROVIDERCODE=C.HOSPCODE  and A.PROVIDERCODE =? and A.payercode=? ORDER BY b.TPANAME asc  ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("PROVIDERCODE", entitycode);
            cmd.Parameters.AddWithValue("payercode", payercode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (Adpt != null) Adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
