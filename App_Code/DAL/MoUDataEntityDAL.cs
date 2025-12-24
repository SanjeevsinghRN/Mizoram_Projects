using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for MoUDataEntityDAL
/// </summary>
public class MoUDataEntityDAL
{
    #region PRIVATE FIELDS
    PAYER_BRANCHMANAGE BranchBO = null;
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public MoUDataEntityDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillMoUdetails(string payercode, string providercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;

        try
        {
            branchdt = new DataTable();
            string sql = "SELECT PAYERCODE,PROVIDERCODE,CONVERT(varchar(10),MOU_SDATE,103)MOU_SDATE,CONVERT(varchar(10),MOU_ENDDATE,103)MOU_ENDDATE,MOUFILE,PARTNER,EMAIL,(CASE WHEN MOUREMARKS IS NULL THEN NULL  ELSE SUBSTRING(MOUREMARKS,0,20) +'...' END) MOUREMARKS,MOUREMARKS MOUREMARKS1,MOU_SDATE MOU_SDATE1 FROM PAYER_MOUS WHERE payercode=? AND providercode=? order by MOU_SDATE1 desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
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
        return branchdt;
    }

    public void SaveMoUdetails(PayerMOUBO MOUBO, string flag)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (flag == "Update")
            {
                sql = " UPDATE PAYER_MOUS set PARTNER=?,EMAIL=?,MOUFILE=?, MOUREMARKS=? where  PAYERCODE=? and PROVIDERCODE=? and  MOU_SDATE=CONVERT(datetime,?,103) and MOU_ENDDATE=CONVERT(datetime,?,103) ";
            }
            else if (flag == "Insert")
            {
                sql = " insert into PAYER_MOUS (PARTNER,EMAIL,MOUFILE,MOUREMARKS,PAYERCODE,PROVIDERCODE,MOU_SDATE,MOU_ENDDATE)   values(?,?,?,?,?,?,CONVERT(datetime,?,103),CONVERT(datetime,?,103) )";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vPARTNER", MOUBO.PARTNER);
            Cmd.Parameters.AddWithValue("@vEMAIL", MOUBO.EMAIL);
            Cmd.Parameters.AddWithValue("@vMOUFILE", MOUBO.MOUFILE);
            Cmd.Parameters.AddWithValue("@vMOUREMARKS", MOUBO.MOUREMARKS);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", MOUBO.PAYERCODE);
            Cmd.Parameters.AddWithValue("@vPROVIDERCODE", MOUBO.PROVIDERCODE);
            Cmd.Parameters.AddWithValue("@vMOU_SDATE", MOUBO.MOU_SDATE);
            Cmd.Parameters.AddWithValue("@vMOU_ENDDATE", MOUBO.MOU_ENDDATE);
            conn.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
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

    public void DeleteMoUdetails(string PAYERCODE, string PROVIDERCODE, string MOU_SDATE, string MOU_ENDDATE)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            sql = " delete from PAYER_MOUS where PAYERCODE=? and PROVIDERCODE=? and MOU_SDATE= CONVERT(datetime,?,103) and MOU_ENDDATE =CONVERT(datetime,?,103)";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            Cmd.Parameters.AddWithValue("@vPROVIDERCODE", PROVIDERCODE);
            Cmd.Parameters.AddWithValue("@vMOU_SDATE", MOU_SDATE);
            Cmd.Parameters.AddWithValue("@vMOU_ENDDATE", MOU_ENDDATE);
            conn.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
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

    public DataTable GetMoUdetails(string payercode, string tpacode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;

        try
        {
            branchdt = new DataTable();
            string sql = "SELECT ENTITYCODE,PROVIDERCODE,HOSPNAME ENTITYNAME,b.LOC,GRADE,moufrom,mouto,MOUFILE FROM(SELECT ENTITYCODE,PROVIDERCODE,ENTITYNAME,LOC,GRADE,MOU_SDATE moufrom,MOU_ENDDATE mouto,MOUFILE FROM (SELECT ENTITYCODE,''PROVIDERCODE,ENTITYNAME,LOC,GRADE,NULL MOU_SDATE,NULL MOU_ENDDATE,'' MOUFILE FROM power_entityview a,AFFILIATION b LEFT OUTER JOIN PACKAGERATE_GRADE c ON(b.HOSPCODE=c.PROVIDERCODE AND PAYERCODE=?) WHERE a.ENTITYCODE=b.HOSPCODE AND b.TPACODE=?) s UNION (SELECT PROVIDERCODE ENTITYCODE,PROVIDERCODE,''ENTITYNAME,''LOC,''GRADE,MAX(MOU_SDATE)MOU_SDATE,MAX(MOU_ENDDATE)MOU_ENDDATE,MAX(MOUFILE)MOUFILE FROM PAYER_MOUS WHERE payercode=? GROUP BY PAYERCODE,PROVIDERCODE ))a LEFT OUTER JOIN(SELECT * FROM MASTERHOSPITAL) b ON(ENTITYCODE=HOSPCODE)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            cmd.Parameters.AddWithValue("@vtpacode", tpacode);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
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
        return branchdt;
    }

    public DataTable SearchMoUdetails(string SrchStr, string entitycode)
    {
        DataTable branchdt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string condquery = "";
        try
        {
            branchdt = new DataTable();
            if (SrchStr.Contains("'"))
            {
                SrchStr = SrchStr.Replace("'", "''");
            }
            if (SrchStr.Length > 2)
            {
                condquery += " and ( UPPER(ENTITYNAME) like '%'+?+'%' OR UPPER(LOC) like '%'+?+'%' or UPPER(ENTITYCODE) like '%'+?+'%' ) ";
            }
            string sql= "SELECT ENTITYCODE,ENTITYNAME,LOC,GRADE,CONVERT(datetime,MOU_SDATE,103)moufrom,CONVERT(datetime,MOU_ENDDATE,103)mouto,MOUFILE FROM (SELECT DISTINCT ENTITYCODE, ENTITYNAME,LOC,GRADE FROM (SELECT * FROM power_entityview WHERE ENTITYCODE IS NOT NULL and  ENTITYTYPE='H' " + condquery + "   ) a  LEFT OUTER JOIN (SELECT * FROM PACKAGERATE_GRADE WHERE PAYERCODE=?) c  ON (a.ENTITYCODE=c.PROVIDERCODE ))xy LEFT OUTER JOIN  (SELECT PAYERCODE,PROVIDERCODE,MAX(MOU_SDATE)MOU_SDATE, MAX(MOU_ENDDATE)MOU_ENDDATE,MAX(MOUFILE)MOUFILE  FROM PAYER_MOUS WHERE payercode=? GROUP BY PAYERCODE,PROVIDERCODE )yz ON(xy.ENTITYCODE=yz.PROVIDERCODE) ORDER BY ENTITYNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            if (SrchStr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", SrchStr);
                cmd.Parameters.AddWithValue("@param2", SrchStr);
                cmd.Parameters.AddWithValue("@param3", SrchStr);
            }
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }

    public DataTable GetHRMJobRoleAsHR(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;

        try
        {
            branchdt = new DataTable();
            string sql = "SELECT JOBROLE FROM HR_JOBROLEASHR WHERE entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);         
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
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
        return branchdt;
    }
    #endregion
}
