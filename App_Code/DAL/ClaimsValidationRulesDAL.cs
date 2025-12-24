using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web;

public class ClaimsValidationRulesDAL
{
    
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    double dblVal = 0;
    #endregion

    #region PUBLIC METHODS

    public ClaimsValidationRulesDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertClaimsValidationRules(string rulname, string Description, string tablename, string multifld, string RuleID, string Flag)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (Flag == "Save")
            {
                sql = "INSERT INTO PPN_CLAIMVALIDATION_RULES(RULEID,RULENAME,RULEDESC,TABLENAME,FIELDNAME) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HRNEWSID'),?,?,?,?)";
            }
            else
            {
                sql = "UPDATE PPN_CLAIMVALIDATION_RULES SET RULENAME=?,RULEDESC=?,TABLENAME=?,FIELDNAME=? WHERE RULEID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@RULENAME", rulname);
            cmd.Parameters.AddWithValue("@RULEDESC", Description);
            cmd.Parameters.AddWithValue("@TABLENAME", tablename);
            cmd.Parameters.AddWithValue("@FIELDNAME", multifld);
            if (Flag== "Update")
            {
                cmd.Parameters.AddWithValue("@RULEID",RuleID);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable Fillfieldname(string tablename)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable columnDt = null;
        try
        {
            sql = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME =? order by COLUMN_NAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tab2", tablename);
            da = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            da.Fill(columnDt);
            
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (da != null) da.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return columnDt;

    }

    public  DataTable GetPayerValidationRules()
    {
        OleDbDataAdapter da = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT RULEID,RULENAME,TABLENAME,FIELDNAME,RULEDESC,REPLACE(FIELDNAME,'|',',') FIELDNAME1 FROM PPN_CLAIMVALIDATION_RULES order by Rulename asc";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPayerAffRuleSection(string payercode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            dt = new DataTable();
            string sql = "SELECT a.RULEID,RULENAME,SECTIONCODE,a.SECTIONID FROM PAYER_SECTIONRULE_AFF a,PPN_CLAIMVALIDATION_RULES b,PPN_POLICYSECTION c WHERE a.ruleid=b.ruleid and a.sectionid=c.SECTIONID AND a.ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", payercode);
            oda = new OleDbDataAdapter(cmd);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillRuleDetails(string policyid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string strQry = "SELECT a.RULEID,a.POLICYID,ISCOVERAGE,COMPARERULE,BASEVALUE ,BVPERCENT,BVABS,WPRINCEPTION,WPR,a.SECTIONID,b.RULENAME,a.SECTIONCODE,RULE_REMARKS,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK ,COPAY_NON_NETWORK FROM PPN_CLAIMVALIDATION_RULES b, PAYER_POLICY_RULES a WHERE a.RULEID=b.ruleid AND POLICYID=? order by RULENAME";
        try
        {
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("POLICYID", policyid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void payerPolicyRulesInsertUpdate(PayerPolicyRulesBO objPolRulesBO, string isrulesadded, string oldruleid, string oldmembzone, string oldproviderzone)
    {
        string sql = string.Empty;
        if (isrulesadded == "yes")
        {
            sql = "UPDATE PAYER_POLICY_RULES SET ISCOVERAGE=?,COMPARERULE=?,BASEVALUE=?,BVPERCENT=?,BVABS=?,WPRINCEPTION=?,WPR=?,SECTIONCODE=?,SECTIONID=?,RULE_REMARKS=?,MEMB_PREM_ZONE=? ,MEMB_PROVIDER_ZONE=?,COPAY_NETWORK=?,COPAY_NON_NETWORK=?,RULEID=? WHERE POLICYID=? AND RULEID=? AND MEMB_PREM_ZONE=? and MEMB_PROVIDER_ZONE=?";
        }
        else
        {
            sql = "INSERT INTO PAYER_POLICY_RULES(ISCOVERAGE,COMPARERULE,BASEVALUE,BVPERCENT,BVABS,WPRINCEPTION,WPR,SECTIONCODE,SECTIONID,RULE_REMARKS,MEMB_PREM_ZONE ,MEMB_PROVIDER_ZONE,COPAY_NETWORK,COPAY_NON_NETWORK,RULEID,POLICYID) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
        }
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vISCOVERAGE", objPolRulesBO.ISCOVERAGE);
            cmd.Parameters.AddWithValue("vCOMPARERULE", objPolRulesBO.COMPARERULE);
            cmd.Parameters.AddWithValue("vBASEVALUE", objPolRulesBO.BASEVALUE);
            if (objPolRulesBO.BVPERCENT == dblVal)
            {
                cmd.Parameters.AddWithValue("vBVPERCENT", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vBVPERCENT", objPolRulesBO.BVPERCENT);
            }

            if (objPolRulesBO.BVABS == 0)
            {
                cmd.Parameters.AddWithValue("BVABS", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("BVABS", objPolRulesBO.BVABS);
            }
            if (objPolRulesBO.WPRINCEPTION == 0)
            {
                cmd.Parameters.AddWithValue("vWPRINCEPTION", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vWPRINCEPTION", objPolRulesBO.WPRINCEPTION);
            }
            if (objPolRulesBO.WPR == 0)
            {
                cmd.Parameters.AddWithValue("vWPR", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vWPR", objPolRulesBO.WPR);
            }
            cmd.Parameters.AddWithValue("vSECTIONCODE", objPolRulesBO.SECTIONCODE);

            cmd.Parameters.AddWithValue("vSECTIONID", objPolRulesBO.SECTIONID);
            cmd.Parameters.AddWithValue("vRULE_REMARKS", objPolRulesBO.RULE_REMARKS);
            cmd.Parameters.AddWithValue("vMEMB_PREM_ZONE", objPolRulesBO.MEMB_PREM_ZONE);
            cmd.Parameters.AddWithValue("vMEMB_PROVIDER_ZONE", objPolRulesBO.MEMB_PROVIDER_ZONE);

            if (objPolRulesBO.COPAY_NETWORK == dblVal)
            {
                cmd.Parameters.AddWithValue("vCOPAY_NETWORK", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vCOPAY_NETWORK", objPolRulesBO.COPAY_NETWORK);
            }
            if (objPolRulesBO.COPAY_NON_NETWORK == dblVal)
            {
                cmd.Parameters.AddWithValue("vCOPAY_NON_NETWORK", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vCOPAY_NON_NETWORK", objPolRulesBO.COPAY_NON_NETWORK);
            }
            if (objPolRulesBO.RULEID == 0)
            {
                cmd.Parameters.AddWithValue("vRULEID", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("vRULEID", objPolRulesBO.RULEID);
            }
            cmd.Parameters.AddWithValue("vPOLICYID", objPolRulesBO.POLICYID);

            if (isrulesadded == "yes")
            {
                cmd.Parameters.AddWithValue("vOldRULEID", oldruleid);
                cmd.Parameters.AddWithValue("oldmembzone", oldmembzone);
                cmd.Parameters.AddWithValue("oldproviderzone", oldproviderzone);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable selectPayerPolicyRule(string policyid)
    {
        DataTable CurrentDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            CurrentDt = new DataTable();
            string selectqry = "SELECT POLICYID,RULEID,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE  FROM PAYER_POLICY_RULES WHERE UPPER(POLICYID)=?";
            cmd = new OleDbCommand(selectqry, conn);
            cmd.Parameters.AddWithValue("vPOLICYID", policyid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(CurrentDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return CurrentDt;
    }

    public DataTable selectRelatedPayerPolicyRule(string relpolicies)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable Newdt = null;
        try
        {
            Newdt = new DataTable();
            string selectqry = "SELECT POLICYID,RULEID,ISCOVERAGE,COMPARERULE,BASEVALUE,BVPERCENT,BVABS,WPRINCEPTION,WPR,SECTIONID,RULE_REMARKS,SECTIONCODE,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK,COPAY_NON_NETWORK FROM PAYER_POLICY_RULES WHERE POLICYID IN (" + relpolicies + ")";
            cmd = new OleDbCommand(selectqry, conn);
            cmd.Parameters.AddWithValue("vPOLICYID", relpolicies);
            da = new OleDbDataAdapter(cmd);
            da.Fill(Newdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Newdt;
    }

    public void insertPayerPolicyRule(string policyid, string copy_policyid, string copy_ruleid, string copy_mebzoneid, string copy_providerzone)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "insert into PAYER_POLICY_RULES(POLICYID,RULEID,ISCOVERAGE,COMPARERULE,BASEVALUE,BVPERCENT,BVABS,WPRINCEPTION,WPR,SECTIONID,RULE_REMARKS,SECTIONCODE,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK,COPAY_NON_NETWORK) select ?,RULEID,ISCOVERAGE,COMPARERULE,BASEVALUE,BVPERCENT,BVABS,WPRINCEPTION,WPR,SECTIONID,RULE_REMARKS,SECTIONCODE,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK,COPAY_NON_NETWORK from PAYER_POLICY_RULES where POLICYID=? AND RULEID=? AND MEMB_PREM_ZONE=? and MEMB_PROVIDER_ZONE=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vPOLICYID", policyid);
            cmd.Parameters.AddWithValue("vcopy_policyid", copy_policyid);
            cmd.Parameters.AddWithValue("vcopy_ruleid", copy_ruleid);
            cmd.Parameters.AddWithValue("vcopy_mebzoneid", copy_mebzoneid);
            cmd.Parameters.AddWithValue("vcopy_providerzone", copy_providerzone);
            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable FillPolicyRuleDetails(string policyId, string policyNo, string insCompCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string selectqry = " SELECT * FROM (SELECT '' POLICYNO,a.RULEID,a.POLICYID,ISCOVERAGE,COMPARERULE,BASEVALUE ,BVPERCENT,BVABS,WPRINCEPTION,WPR,a.SECTIONID,b.RULENAME,a.SECTIONCODE,RULE_REMARKS,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK ,COPAY_NON_NETWORK FROM PPN_CLAIMVALIDATION_RULES b, PAYER_POLICY_RULES a WHERE a.RULEID=b.ruleid AND POLICYID=? ) AA WHERE ruleid NOT IN(SELECT RULEID FROM PAYER_MEMBPOLICY_RULES a WHERE POLICYNO=? AND INSCOMPCODE=?) UNION SELECT a.POLICYNO,a.RULEID,a.POLICYNO POLICYID,ISCOVERAGE,COMPARERULE,BASEVALUE ,BVPERCENT,BVABS,WPRINCEPTION,WPR,a.SECTIONID,b.RULENAME,a.SECTIONCODE,RULE_REMARKS,MEMB_PREM_ZONE,MEMB_PROVIDER_ZONE,COPAY_NETWORK ,COPAY_NON_NETWORK FROM PPN_CLAIMVALIDATION_RULES b, PAYER_MEMBPOLICY_RULES a WHERE a.RULEID=b.ruleid AND UPPER(POLICYNO)=? AND INSCOMPCODE=? ";
        try
        {
            dt = new DataTable();
            cmd = new OleDbCommand(selectqry, conn);
            cmd.Parameters.AddWithValue("POLICYID", policyId);
            cmd.Parameters.AddWithValue("vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("INSCOMPCODE", insCompCode);
            cmd.Parameters.AddWithValue("vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("INSCOMPCODE", insCompCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetClaimValidationPayerPolicyRules(string refno)
    {
        OleDbDataAdapter da = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT a.RULEID,a.POLICYID,ISCOVERAGE,COMPARERULE,BASEVALUE ,BVPERCENT,BVABS,WPRINCEPTION,WPR,a.SECTIONID,b.RULENAME,a.SECTIONCODE,RULE_REMARKS,'' ASSESMENTREM FROM PPN_CLAIMVALIDATION_RULES b, PAYER_POLICY_RULES a WHERE a.RULEID=b.ruleid AND POLICYID IN(SELECT POLICYTYPE FROM PAYER_MEMBPOLICY WHERE  memberid IN (SELECT pr_tpaid FROM PATIENTINFODETAILS WHERE refno=?)) order by RULENAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
