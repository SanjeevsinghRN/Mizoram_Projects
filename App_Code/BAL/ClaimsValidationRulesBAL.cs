using System;
using System.Data;
using System.Web;

public class ClaimsValidationRulesBAL
{
    #region PRIVATE FIELDS
    ClaimsValidationRulesDAL DAL = null;
    #endregion


    #region PUBLIC METHODS
    public ClaimsValidationRulesBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertClaimsValidationRules(string rulname, string Description, string tablename, string multifld, string RuleID, string Flag)
    {
        try
        {
            DAL = new ClaimsValidationRulesDAL();
            DAL.UpdateInsertClaimsValidationRules(rulname,Description,tablename,multifld,RuleID,Flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable Fillfieldname(string tablename)
    {
        DataTable dt = null;
        try
        {
            DAL = new ClaimsValidationRulesDAL();
            dt = DAL.Fillfieldname(tablename);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
        
    }

    public void GetPayerValidationRules()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new ClaimsValidationRulesDAL();
            dt = DAL.GetPayerValidationRules();
            string cachekey = "MasterPayerVRules";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    public void GetPayerAffRuleSection(string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string cachekey = payercode + "_PayerAffRuleSection";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public DataTable FillRuleDetails(string policyid)
    {
        DataTable dt = null;
        try
        {
            DAL = new ClaimsValidationRulesDAL();
            dt = new DataTable();
            dt = DAL.FillRuleDetails(policyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
            if (dt != null) dt.Dispose();
        }
        return dt;
    }

    public void payerPolicyRulesInsertUpdate(PayerPolicyRulesBO objPolRulesBO, string isrulesadded, string oldruleid, string oldmembzone, string oldproviderzone)
    {
        try
        {
            DAL = new ClaimsValidationRulesDAL();
            DAL.payerPolicyRulesInsertUpdate(objPolRulesBO, isrulesadded, oldruleid, oldmembzone, oldproviderzone);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }

    }

    public DataTable selectPayerPolicyRule(string policyid)
    {
        DataTable CurrentDt = null;

        try
        {
            CurrentDt = new DataTable();
            policyid = policyid.ToUpper();
            DAL = new ClaimsValidationRulesDAL();
            CurrentDt = DAL.selectPayerPolicyRule(policyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }
        return CurrentDt;
    }

    public DataTable selectRelatedPayerPolicyRule(string relpolicies)
    {
        DataTable Newdt = null;

        try
        {
            Newdt = new DataTable();
            DAL = new ClaimsValidationRulesDAL();
            Newdt = DAL.selectRelatedPayerPolicyRule(relpolicies);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }
        return Newdt;
    }

    public void insertPayerPolicyRule(string policyid, string copy_policyid, string copy_ruleid, string copy_mebzoneid, string copy_providerzone)
    {
        try
        {
            DAL = new ClaimsValidationRulesDAL();
            DAL.insertPayerPolicyRule(policyid, copy_policyid, copy_ruleid, copy_mebzoneid, copy_providerzone);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }
    }

    public DataTable FillRuleDetails(string policyId, string policyNo, string insCompCode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            DAL = new ClaimsValidationRulesDAL();
            dtTable = DAL.FillPolicyRuleDetails(policyId, policyNo, insCompCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }
        return dtTable;
    }

    public DataTable GetClaimValidationPayerPolicyRules(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new ClaimsValidationRulesDAL();
            dt = DAL.GetClaimValidationPayerPolicyRules(refno);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #endregion
   
}
