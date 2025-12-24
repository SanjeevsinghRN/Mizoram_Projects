using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for ReImbursementClaimsBAL
/// </summary>
public class ReImbursementClaimsBAL
{
    HelperUI objHelperUI = new HelperUI();
    ReImbursementClaimsDAL objReImbursementClaimsDAL = new ReImbursementClaimsDAL();
    public ReImbursementClaimsBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void GetPayerSpecialClaimType(string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.GetPayerSpecialClaimType(entitycode);
            string cachekey = entitycode + "_EnablePayerSpecialClaimType";
            if (dtTable.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerSpecialClaimType";
                HttpRuntime.Cache.Insert(cachekey1, dtTable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
        }
    }

    public DataTable FillRerequestDetails(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillRerequestDetails(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillReImbursementHistory(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillReImbursementHistory(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public String ReImbursementRequestUpdate(ClaimReimburseBO objClaimReimburseBO, string reqType)
    {
        String refno = string.Empty;
        try
        {
            refno = objReImbursementClaimsDAL.ReImbursementRequestUpdate(objClaimReimburseBO, reqType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return refno;
    }

    public void UpdateClaimReImbusementUploadedFile(string refno, string files, string fileremarks)
    {
        try
        {
            objReImbursementClaimsDAL.UpdateClaimReImbusementUploadedFile(refno, files, fileremarks);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillClaimsReImbursement(string entitytype, string entitycode, string userid, string Condition, string sess_tpaZone, string tpaZone, string searchQry, string searchValue)
    {
        DataTable dtTable;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillClaimsReImbursement(entitytype, entitycode, userid, Condition, sess_tpaZone, tpaZone, searchQry, searchValue);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void ClaimReimburseCancel(string refno, string entitytype, string canrem, string userid)
    {
        try
        {
            objReImbursementClaimsDAL.ClaimReimburseCancel(refno, entitytype, canrem, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public string GetClaimReimbursementTparesponse(string refno, string hid)
    {
        string tparesponse = "";
        try
        {
            tparesponse = objReImbursementClaimsDAL.GetClaimReimbursementTparesponse(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return tparesponse;
    }

    public void ClaimsReimbursementValidation(string refno, string hid, string userid, string validationrem)
    {
        try
        {
            objReImbursementClaimsDAL.ClaimsReimbursementValidation(refno, hid, userid, validationrem);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillReImbursementClaimMemberMultiView(string searchType, string memberid)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable =objReImbursementClaimsDAL.FillReImbursementClaimMemberMultiView(searchType, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillReImbursementClaimHistory(string refno, string hid)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillReImbursementClaimHistory(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillReImbursementOnlineAccesss(string policyno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillReImbursementOnlineAccesss(policyno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void InsertClaimsReimburseResponse(ClaimReimburseBO objClaimReimburseBO, string userole)
    {
        try
        {
            objReImbursementClaimsDAL.InsertClaimsReimburseResponse(objClaimReimburseBO, userole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #region ClaimsMIS

    public string GenerateMIS(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {

        string msg = "";
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.GenerateMIS(claimsbo, entitytype, entitycode);
            string cachkey = "ClaimMISReImb_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    msg = "This is the report between " + claimsbo.FromDate.Trim() + " and " + claimsbo.ToDate.Trim() + "";
                }
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public string Generate_PieChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string msg = "";
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.Generate_PieChart(claimsbo, entitytype, entitycode);
            string cachkey = "ClaimMISReImbPChart_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }

            if (claimsbo.PR_TPACODE != string.Empty)
            {
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }
            switch (entitytype)
            {
                case "T":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            msg = " Month " + msg;
                        }
                        else
                        {
                            msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        msg = " Hospital " + msg;
                    }
                    break;
                case "I":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            msg = " Month " + msg;
                        }
                        else
                        {
                            msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        msg = " Hospital " + msg;
                    }
                    break;


            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public string Generate_BarChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string msg = "";
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.Generate_BarChart(claimsbo, entitytype, entitycode);
            string cachkey = "ClaimMISReImbBGraph_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {

                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public DataTable GenerateSPClaims(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.GenerateSPClaims(claimsbo, entitytype, entitycode);
            string cachkey = "ClaimMISReImbSPClaim_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public string Generate_TATChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string msg = "";
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.Generate_TATChart(claimsbo, entitytype, entitycode);
            string cachkey = "claimTATGraph_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }
    #endregion

    #region CLAIM EPAYMENT
    public DataTable FillEFTFiles(string searchquery, string condquery, string searchstr, string payercode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillEFTFiles(searchquery, condquery, searchstr, payercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillPaymentData(string searchquery, string condquery, string hospcode, string searchstr, string payercode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillPaymentData(searchquery, condquery, hospcode, searchstr, payercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void UpdateConfYes(string confrem, string informdate, string Eftfileid, string userid, string entitycode)
    {
        try
        {
            objReImbursementClaimsDAL.UpdateConfYes(confrem, informdate, Eftfileid, userid, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UpdateCancelYes(string confrem, string Eftfileid, string userid, string entitycode)
    {
        try
        {
            objReImbursementClaimsDAL.UpdateCancelYes(confrem, Eftfileid, userid, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillEFTData()
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillEFTData();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable GetBankDetails(string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.GetBankDetails(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void Insertreimbeftfile(string eftrefid, string entitycode, string strFile, double totalamt, int createcount, string userid, DataTable eftfiledt)
    {
        try
        {
            objReImbursementClaimsDAL.Insertreimbeftfile(eftrefid, entitycode, strFile, totalamt, createcount, userid, eftfiledt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillClaimData(string refno, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillClaimData(refno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillPaymentDetails(string EFTFILEID)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objReImbursementClaimsDAL.FillPaymentDetails(EFTFILEID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }


    #endregion

}
