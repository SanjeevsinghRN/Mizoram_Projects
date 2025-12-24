using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PolicyBAL
/// </summary>
public class PolicyBAL
{
    PolicyDAL objPolcyDAL = null;

    public PolicyBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void InsertUpdateMemberPolicy(Payer_MemebrPolicy_Info objBO)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.InsertUpdateMemberPolicy(objBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public Payer_MemebrPolicy_Info GetMemberPolicyInfo(String PolicyNo, String EntityCode)
    {
        Payer_MemebrPolicy_Info objBO = null;

        try
        {
            objPolcyDAL = new PolicyDAL();
            objBO = objPolcyDAL.GetMemberPolicyInfo(PolicyNo, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolcyDAL = null;
        }

        return objBO;
    }

    public DataTable FillPolicy(string strQry, string entitycode, string InsTPA)
    {
        DataTable poldt = null;

        try
        {
            poldt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            poldt = objPolcyDAL.FillPolicy(strQry, entitycode, InsTPA);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return poldt;
    }

    public DataTable FillPolicyData(string entitytype, string entitycode, string searchstr)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            dt = objPolcyDAL.FillPolicyData(entitytype, entitycode, searchstr);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public void policyProductInsertUpdate(PayerPolicyBO objPolicyBO, int flag)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.policyProductInsertUpdate(objPolicyBO, flag);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public void GetPayerPolicy()
    {
        DataTable EntityDT = null;

        try
        {
            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            string cachekey = entitycode + "_PayerPolicy";
            EntityDT = new DataTable();
            objPolcyDAL = new PolicyDAL();
            EntityDT = objPolcyDAL.GetPayerPolicy(entitycode);
            if (EntityDT.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
            if (EntityDT != null) EntityDT.Dispose();
        }
    }

    public void UpdatePolicyStatus(string status, string userid, string policyid)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.UpdatePolicyStatus(status, userid, policyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public DataTable FillPolicyDetails(string policyid)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            dt = objPolcyDAL.FillPolicyDetails(policyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public DataTable FillPolicies(string entitycode, string InsComp)
    {
        DataTable poldt = null;
        entitycode = entitycode.ToUpper();
        InsComp = InsComp.ToUpper();
        try
        {
            poldt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            poldt = objPolcyDAL.FillPolicies(entitycode, InsComp);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return poldt;
    }

    public DataTable FillMemberPolicyDeatails(string memberid)
    {
        DataTable dtTable = new DataTable();
        try
        {
            objPolcyDAL = new PolicyDAL();
            dtTable = objPolcyDAL.FillMemberPolicyDeatails(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillPolicy(string entitycode, string InsCompCode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPolcyDAL = new PolicyDAL();
            dtTable = objPolcyDAL.FillPolicy(entitycode, InsCompCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dtTable;
    }

    public void payerPolicyUpdate(string PremiumDueDates, string relationcode, string relationEmp, string isPrimary, PayerMembPolicyBO objPolicyBO)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.payerPolicyUpdate(PremiumDueDates, relationcode, relationEmp, isPrimary, objPolicyBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public void MemberPolicyRules(string status, PayerMemberPolicyRulesBO objPolRule)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.MemberPolicyRules(status, objPolRule);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public void MemberPremiumInsertUpdate(PolicyMemberPremiumBO objPremiumBO, int flag)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.MemberPremiumInsertUpdate(objPremiumBO, flag);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public void MemberPremiumDelete(string TransactionId)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.MemberPremiumDelete(TransactionId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public DataTable GetPremiumDueDates(string memberid)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.GetPremiumDueDates(memberid);
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public DataTable FillPremiumDetails(string memberid)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.FillPremiumDetails(memberid);
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public string GetPolicyNo(string memberid)
    {
        string policyno = string.Empty;
        try
        {
            objPolcyDAL = new PolicyDAL();
            policyno = objPolcyDAL.GetPolicyNo(memberid);
        }
        finally
        {
            objPolcyDAL = null;
        }
        return policyno;
    }

    public DataTable GetMemberPremiumReceipt(string memberid, string transactionid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            dt = objPolcyDAL.GetMemberPremiumReceipt(memberid, transactionid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public DataTable getFamilyTypeInfo(string policyno, string entitycode)
    {
        DataTable dt = null;
        policyno = policyno.ToUpper();
        entitycode = entitycode.ToUpper();
        try
        {
            dt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            dt = objPolcyDAL.getFamilyTypeInfo(policyno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;
    }

    public void MemberPolicyInfoUpdate(Payer_MemebrPolicy_Info objPolInfoBO, int flag)
    {
        try
        {
            objPolcyDAL = new PolicyDAL();
            objPolcyDAL.MemberPolicyInfoUpdate(objPolInfoBO, flag);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
    }

    public void GetInsuranceCompanyPolicy(string entitycode, string insCompCode)
    {
        DataTable EntityDT = null;
        objPolcyDAL = new PolicyDAL();
        EntityDT = objPolcyDAL.GetInsuranceCompanyPolicy(insCompCode);
        string Cachekey = "Enable_" + insCompCode + "_INSPayerPolicy";
        if (EntityDT.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            string cachekey1 = insCompCode + "_INSPayerPolicy";
            HttpRuntime.Cache.Insert(cachekey1, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        else
        {
            HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public DataTable FillGroupMemberPolicyData(string memberid)
    {
        DataTable dt = null;

        try
        {
            objPolcyDAL = new PolicyDAL();
            memberid = memberid.ToUpper();
            dt = new DataTable();
            dt = objPolcyDAL.FillGroupMemberPolicyData(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return dt;

    }

    public DataTable GeneratePolicyMIS(string entitycode, string entitytype, string Age1, string Age2, string Gender, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable dtTable = new DataTable();
        try
        {
            objPolcyDAL = new PolicyDAL();
            dtTable = objPolcyDAL.GeneratePolicyMIS(entitycode, entitytype, Age1, Age2, Gender, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, TpaCode, InsCode, AgentCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dtTable;

    }

    public DataTable GeneratePolicyFamilyMIS(string entitycode, string entitytype, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string MembType, string Village, string District, string TpaCode, string InsCode, string AgentCode, string FromDate, string ToDate)
    {
        DataTable dtTable = new DataTable();
        try
        {
            objPolcyDAL = new PolicyDAL();
            dtTable = objPolcyDAL.GeneratePolicyFamilyMIS(entitycode, entitytype, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, MembType, Village, District, TpaCode, InsCode, AgentCode, FromDate, ToDate);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dtTable;

    }

    public DataTable FillPolicyProduct(String entitycode, String InsCompCode, string condQuery)
    {
        DataTable poldt = null;

        try
        {
            poldt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            poldt = objPolcyDAL.FillPolicyProduct(entitycode, InsCompCode, condQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolcyDAL = null;
        }
        return poldt;
    }


    public bool IsMainMemberAvail(string policyno, string entitycode)
    {
        bool result = false;

        try
        {
            objPolcyDAL = new PolicyDAL();
            result = objPolcyDAL.IsMainMemberAvail(policyno, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable fillpolicyenddate(string entitycode, string policyno)
    {
        DataTable poldt = null;

        try
        {
            poldt = new DataTable();
            objPolcyDAL = new PolicyDAL();
            poldt = objPolcyDAL.fillpolicyenddate(entitycode, policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return poldt;
    }

    public DataTable mainmemberpolicydate(string entitycode, string policyno)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.mainmemberpolicydate(entitycode, policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillPremiumOnlineAccesss(string memberid)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.FillPremiumOnlineAccesss(memberid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetProdutDetails(string ENTITYCODE)
    {

        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.GetProdutDetails(ENTITYCODE);
            string cachkey = ENTITYCODE + "_" + "PolicyName";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
        return dt;
    }

    public string GetMemberPolicyProductId(string policyid, string MemberId, string entitycode)
    {
        string retPolicyId = "";
        try
        {
            objPolcyDAL = new PolicyDAL();
            retPolicyId = objPolcyDAL.GetMemberPolicyProductId(policyid, MemberId, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return retPolicyId;
    }

    public DataTable GetHealthSchemeInfo(string ENTITYCODE, string SCHEMEID)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.GetHealthSchemeInfo(ENTITYCODE, SCHEMEID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetPayerHealthScheme(string entitycode, string schemeId)
    {
        DataTable dt = null;
        try
        {
            objPolcyDAL = new PolicyDAL();
            dt = new DataTable();
            dt = objPolcyDAL.GetPayerHealthScheme(entitycode, schemeId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
}
