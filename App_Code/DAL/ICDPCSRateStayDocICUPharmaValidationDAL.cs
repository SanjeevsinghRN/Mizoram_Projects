using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

/// <summary>
/// Summary description for ICDPCSRateStayDocICUPharmaValidationDAL
/// </summary>
public class ICDPCSRateStayDocICUPharmaValidationDAL
{
    #region Private Fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region Constructor
    public ICDPCSRateStayDocICUPharmaValidationDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PublicMethods

    public DataTable FillIC10PCS(string EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
        string qry = "";
        try
        {
            sql = "SELECT a.ENTITYCODE,PKGICDCODE,PROVIDERCITY,GENDER,AGEGROUP,(isnull(cast(STAYDURMIN as varchar),'') + '-' + isnull(cast(STAYDURMAX as varchar),'')) duration,('A:'+isnull(cast(PKG_GAMIN as varchar),'') +'-'+isnull(cast(PKG_GAMAX as varchar),'') + 'B:'+isnull(cast(PKG_GBMIN as varchar),'')+'-'+isnull(cast(PKG_GBMAX as varchar),'')+ 'C:'+isnull(cast(PKG_GCMIN as varchar),'')+'-'+isnull(cast(PKG_GCMAX as varchar),'') + ' D:'+isnull(cast(PKG_GCMIN as varchar),'') +'-'+isnull(cast(PKG_GCMAX as varchar),''))TAXMALE,isnull(cast(ROOMRENT_MIN as varchar),'') +' - '+ isnull(cast(ROOMRENT_MAX as varchar),'') +':'+(' A:'+isnull(cast(ROOMRENT_GAMIN as varchar),'') +'-'+isnull(cast(ROOMRENT_GAMAX as varchar),'') + '  B:'+isnull(cast(ROOMRENT_GBMIN as varchar),'')+'-'+isnull(cast(ROOMRENT_GBMAX as varchar),'') + ' C:'+isnull(cast(ROOMRENT_GCMIN as varchar),'') +'-'+isnull(cast(ROOMRENT_GCMAX as varchar),'') + ' D:'+isnull(cast(ROOMRENT_GDMIN as varchar),'') +'-'+isnull(cast(ROOMRENT_GDMAX as varchar),''))roomrent,isnull(cast(ICU_MIN as varchar),'')+' - '+ isnull(cast(ICU_MAX as varchar),'') +':'+(' A:'+isnull(cast(ICU_GAMIN as varchar),'') +'-'+isnull(cast(ICU_GAMAX as varchar),'')+ '  B:'+isnull(cast(ICU_GBMIN as varchar),'')+'-'+isnull(cast(ICU_GBMAX as varchar),'')+ ' C:'+isnull(cast(ICU_GCMIN as varchar),'')+'-'+isnull(cast(ICU_GCMAX as varchar),'')+ ' D:'+isnull(cast(ICU_GDMIN as varchar),'') +'-'+isnull(cast(ICU_GDMAX as varchar),''))ICUrent,isnull(cast(SURGEONFEE_MIN as varchar),'')+' - '+ isnull(cast(SURGEONFEE_MAX as varchar),'')+':'+(' A:'+isnull(cast(SURGEONFEE_GAMIN as varchar),'') +'-'+isnull(cast(SURGEONFEE_GAMAX as varchar),'')+ '  B:'+isnull(cast(SURGEONFEE_GBMIN as varchar),'')+'-'+isnull(cast(SURGEONFEE_GBMAX as varchar),'') + ' C:'+isnull(cast(SURGEONFEE_GCMIN as varchar),'')+'-'+isnull(cast(SURGEONFEE_GCMAX as varchar),'') + ' D:'+isnull(cast(SURGEONFEE_GDMIN as varchar),'') +'-'+isnull(cast(SURGEONFEE_GDMAX as varchar),''))SURGEONFEE,isnull(cast(DOCFEE_MIN as varchar),'')+' - '+ isnull(cast(DOCFEE_MAX as varchar),'')+':'+(' A:'+isnull(cast(DOCFEE_GAMIN as varchar),'')+'-'+isnull(cast(DOCFEE_GAMAX as varchar),'')+ '  B:'+isnull(cast(DOCFEE_GBMIN as varchar),'')+'-'+isnull(cast(DOCFEE_GBMAX as varchar),'')+ ' C:'+isnull(cast(DOCFEE_GCMIN as varchar),'')+'-'+isnull(cast(DOCFEE_GCMAX as varchar),'')+ ' D:'+isnull(cast(DOCFEE_GDMIN as varchar),'') +'-'+isnull(cast(DOCFEE_GDMAX as varchar),''))DOCRATE,isnull(cast(NURSEFEE_MIN as varchar),'') +' - '+ isnull(cast(NURSEFEE_MAX as varchar),'')+':'+(' A:'+isnull(cast(NURSEFEE_GAMIN as varchar),'') +'-'+isnull(cast(NURSEFEE_GAMAX as varchar),'') + '  B:'+isnull(cast(NURSEFEE_GBMIN as varchar),'')+'-'+isnull(cast(NURSEFEE_GBMAX as varchar),'')+ ' C:'+isnull(cast(NURSEFEE_GCMIN as varchar),'')+'-'+isnull(cast(NURSEFEE_GCMAX as varchar),'')+ ' D:'+isnull(cast(NURSEFEE_GDMIN as varchar),'')+'-'+isnull(cast(NURSEFEE_GDMAX as varchar),''))NURSRATE,isnull(cast(PHARMA_MIN as varchar),'')+' - '+ isnull(cast(PHARMA_MAX as varchar),'')+':'+(' A:'+isnull(cast(PHARMA_GAMIN as varchar),'') +'-'+isnull(cast(PHARMA_GAMAX as varchar),'')+ '  B:'+isnull(cast(PHARMA_GBMIN as varchar),'')+'-'+isnull(cast(PHARMA_GBMAX as varchar),'')+ ' C:'+isnull(cast(PHARMA_GCMIN as varchar),'')+'-'+isnull(cast(PHARMA_GCMAX as varchar),'')+ ' D:'+isnull(cast(PHARMA_GDMIN as varchar),'')+'-'+isnull(cast(PHARMA_GDMAX as varchar),''))PHARMARATE,isnull(cast(LAB_MIN as varchar),'')+' - '+ isnull(cast(LAB_MAX as varchar),'')+':'+(' A:'+isnull(cast(LAB_GAMIN as varchar),'') +'-'+isnull(cast(LAB_GAMAX as varchar),'') + '  B:'+isnull(cast(LAB_GBMIN as varchar),'')+'-'+isnull(cast(LAB_GBMAX as varchar),'') + ' C:'+isnull(cast(LAB_GCMIN as varchar),'')+'-'+isnull(cast(LAB_GCMAX as varchar),'') + ' D:'+isnull(cast(LAB_GDMIN as varchar),'') +'-'+isnull(cast(LAB_GDMAX as varchar),''))LABRATE,isnull(cast(IMPLANT_MIN as varchar),'')+' - '+ isnull(cast(IMPLANT_MAX as varchar),'')+':'+(' A:'+isnull(cast(IMPLANT_GAMIN as varchar),'')+'-'+isnull(cast(IMPLANT_GAMAX as varchar),'')+ '  B:'+isnull(cast(IMPLANT_GBMIN as varchar),'')+'-'+isnull(cast(IMPLANT_GBMAX as varchar),'')+ ' C:'+isnull(cast(IMPLANT_GCMIN as varchar),'')+'-'+isnull(cast(IMPLANT_GCMAX as varchar),'')+ ' D:'+isnull(cast(IMPLANT_GDMIN as varchar),'')+'-'+isnull(cast(IMPLANT_GDMAX as varchar),''))IMPLANTRATE,isnull(cast(OT_MIN as varchar),'') +' - '+ isnull(cast(OT_MAX as varchar),'')+':'+(' A:'+isnull(cast(OT_GAMIN as varchar),'') +'-'+isnull(cast(OT_GAMAX as varchar),'')+ '  B:'+isnull(cast(OT_GBMIN as varchar),'')+'-'+isnull(cast(OT_GBMAX as varchar),'')+ ' C:'+isnull(cast(OT_GCMIN as varchar),'')+'-'+isnull(cast(OT_GCMAX as varchar),'') + ' D:'+isnull(cast(OT_GDMIN as varchar),'') +'-'+isnull(cast(OT_GDMAX as varchar),''))OTRATE,isnull(cast(DIALYSIS_MIN as varchar),'')+' - '+ isnull(cast(DIALYSIS_MAX as varchar),'') +':'+(' A:'+isnull(cast(DIALYSIS_GAMIN as varchar),'')+'-'+isnull(cast(DIALYSIS_GAMAX as varchar),'')+ '  B:'+isnull(cast(DIALYSIS_GBMIN as varchar),'')+'-'+isnull(cast(DIALYSIS_GBMAX as varchar),'')+ ' C:'+isnull(cast(DIALYSIS_GCMIN as varchar),'')+'-'+isnull(cast(DIALYSIS_GCMAX as varchar),'')+ ' D:'+isnull(cast(DIALYSIS_GDMIN as varchar),'') +'-'+isnull(cast(DIALYSIS_GDMAX as varchar),''))DIALYSISRATE,b.ENTITYNAME,ROW_NUMBER() OVER (ORDER BY a.ENTITYCODE ASC) AS ROWNUM,PKGICDDESC FROM PPN_PACKAGEICD_RULES a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ";
            if (EntityCode.Length>2)
            {
                qry = qry + "and a.ENTITYCODE=?";               
            }
            sql = sql + qry + " ORDER BY b.ENTITYNAME";
            branchdt = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            if (EntityCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch(Exception ex)
        {
            throw ex;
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

    public void InsertPackageRule(PPNPACKAGEICDRULESBO ICDPkgBO, string flag, string[] StrPkgRules)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            cmd = new OleDbCommand("PPN_ICDPCS_RULES", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFlag",flag);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ICDPkgBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPKGICDCODE", ICDPkgBO.PKGICDCODE);
            cmd.Parameters.AddWithValue("@vPKGICDDESC", ICDPkgBO.PKGICDDESC);
            cmd.Parameters.AddWithValue("@vCity", ICDPkgBO.PROVIDERCITY);
            for (int i = 0; i < StrPkgRules.Length; i++)
            {
                if (IsDouble(StrPkgRules[i].ToString()))
                {
                    cmd.Parameters.AddWithValue("@vPkgRules",Convert.ToDouble(StrPkgRules[i].ToString()));
                }
                else
                {
                    cmd.Parameters.AddWithValue("@vPkgRules", DBNull.Value);
                }
            }
            cmd.Parameters.AddWithValue("@vGENDER", ICDPkgBO.GENDER);
            cmd.Parameters.AddWithValue("@vAGEGROUP", ICDPkgBO.AGEGROUP);  
            conn.Open();    
            cmd.ExecuteNonQuery();

        }
        catch(Exception ex)
        { 
          throw ex;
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

    public DataTable GetPackageRuleData(string EntityCode, string city, string cptcode, string gender, string group)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;
        string sql = "";
      try
        {
            sql = "select * from PPN_PACKAGEICD_RULES where ENTITYCODE=? and PROVIDERCITY=? and PKGICDCODE=? and GENDER=? and AGEGROUP=?";
          
            branchdt = new DataTable();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vcity",city);
            cmd.Parameters.AddWithValue("@vcptcode",cptcode);
            cmd.Parameters.AddWithValue("@vgender",gender);
            cmd.Parameters.AddWithValue("@vgroup",group);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception ex)
        {
            throw ex;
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

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }
     #endregion
}
