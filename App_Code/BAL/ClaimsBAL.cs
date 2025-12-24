using System;
using System.Data;
using System.Web.Caching;
using System.Web;

public class ClaimsBAL
{
    ClaimsDAL objClaimDAL = new ClaimsDAL();

    public ClaimsBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillClaims(string status, string memberid)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objClaimDAL.FillClaims(status, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }

    public DataTable getClaimInfo(string policyno, string entitycode)
    {
        DataTable dt = null;
        policyno = policyno.ToUpper();
        entitycode = entitycode.ToUpper();

        try
        {
            dt = new DataTable();
            dt = objClaimDAL.getClaimInfo(policyno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string ClaimsInsert(ExtendedClaimsBO objExtclaimBO, ClaimsBrowserBO objClmBrowserBO, PatientInfoDetailsBO objPatinfoBO, TpaClaimInfoBO objTpaClaimBO, ClaimHistoryTableBO objClaimhistBO, string[] DetailsText, string[] BillAmntText, string[] iSPackageText, string ipop, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string referNo = string.Empty;
        try
        {
            referNo = objClaimDAL.ClaimsInsert(objExtclaimBO, objClmBrowserBO, objPatinfoBO, objTpaClaimBO, objClaimhistBO, DetailsText, BillAmntText, iSPackageText, ipop, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referNo;
    }

    public string ClaimsInsert_RTA(ExtendedClaimsBO objExtclaimBO, ClaimsBrowserBO objClmBrowserBO, PatientInfoDetailsBO objPatinfoBO, TpaClaimInfoBO objTpaClaimBO, ClaimHistoryTableBO objClaimhistBO, string[] DetailsText, string[] BillAmntText, string[] iSPackageText, string ipop, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string referNo = string.Empty;
        try
        {
            referNo = objClaimDAL.ClaimsInsert_RTA(objExtclaimBO, objClmBrowserBO, objPatinfoBO, objTpaClaimBO, objClaimhistBO, DetailsText, BillAmntText, iSPackageText, ipop, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referNo;
    }

    public int checkrefvalid(string refno, string Hid)
    {
        int i = 0;
        objClaimDAL = new ClaimsDAL();
        try
        {
            i = objClaimDAL.checkrefvalid(refno, Hid);
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            objClaimDAL = null;
        }
        return i;
    }

    public DataTable FillClaimsGridView(string btnType, string tpaName, string userName, string getview)
    {
        DataTable globalDataTable = null;

        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objClaimDAL.FillClaimsGridView(btnType, tpaName, userName, getview);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return globalDataTable;
    }

    public string[] SelectClaimStatus(string getview, string refno)
    {
        try
        {
            string[] ClaimStatus = objClaimDAL.SelectClaimStatus(getview, refno);
            return ClaimStatus;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataSet GenerateClaimsStatics(string entitycode, string entitytype)
    {
        DataSet ds = new DataSet();

        try
        {
            ds = objClaimDAL.GenerateClaimsStatics(entitycode, entitytype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return ds;
    }

    public DataTable FillSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillAdvanceSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillAdvanceSearchGridView( hospcode,  tablename,  status,  username,  refno,  calender1,  calender2,  calender3,  package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public void CreateClaimsAdjudicationEnableCache(string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.CreateClaimsAdjudicationEnableCache(entityCode);
            string claimEnable = "N";
            string Cachekey = entityCode + "_ClaimsAdjudicationEnable";
            if (dt.Rows.Count > 0)
            {
                claimEnable = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
            }
            HttpRuntime.Cache.Insert(Cachekey, claimEnable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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

    public void ClaimsAssignedDoctor(string AssignedDoctorId, string AssignedDoctor, string Remarks, string AssignedBy, string refno, string hid)
    {
        try
        {
            objClaimDAL.ClaimsAssignedDoctor(AssignedDoctorId, AssignedDoctor, Remarks, AssignedBy, refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void Update_MoveTo_M_and_M(string REFNO, string HID, string MOVETO_MM, string REMARKS, string SUBMITTED_BY)
    {
        try
        {
            objClaimDAL.Update_MoveTo_M_and_M(REFNO,HID,MOVETO_MM,REMARKS,SUBMITTED_BY);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillTPAClaimsGridView(string btnType, string userrole, string entitycode, string tpazone, string tpavalue, string txtname, string status, string category, string subcategory)
    {
        //int CacheExp = 10;
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objClaimDAL.FillTPAClaimsGridView(btnType, userrole, entitycode, tpazone, tpavalue, txtname, status,category, subcategory);

        }
        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
        return globalDataTable;
    }
    //
    public DataTable GetClaimsInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory,string noofStay,string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetClaimsInbox_DayCareProcedure(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_DayCareProcedure(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetClaimsInbox_RTA(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_RTA(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    
    public DataTable GetClaimsInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetClaimsInboxSearch(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, noofStay, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetClaimsInboxSearch_DayCareProcedure(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetClaimsInboxSearch_DayCareProcedure(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, noofStay, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #region TPAClaimInbox and ClaimTPA

    public string ClaimTPAInsert(TPADetailsBO objTPADetailsBO, ExtendedClaimsBO objExtendedClaimsBO, ClaimHistoryTableBO objClaimHistoryTableBO, string[] txtbox, string[] isconfirm, string pisEnable_flag, string policyno, string entitycode, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string referNo = string.Empty;
        try
        {
            referNo= objClaimDAL.ClaimTPAInsert(objTPADetailsBO, objExtendedClaimsBO, objClaimHistoryTableBO, txtbox, isconfirm, pisEnable_flag, policyno, entitycode, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referNo;
    }

    public void Claim_SaveBy_Validator(string refno, string hid, string userid, string valRemarks, string claimStatus, string isexist)
    {
        try
        {
            objClaimDAL = new ClaimsDAL();
            objClaimDAL.Claim_SaveBy_Validator(refno, hid, userid, valRemarks, claimStatus, isexist);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Claim_SaveBy_Validator_RTA(string refno, string hid, string userid, string valRemarks, string claimStatus, string isexist)
    {
        try
        {
            objClaimDAL = new ClaimsDAL();
            objClaimDAL.Claim_SaveBy_Validator_RTA(refno, hid, userid, valRemarks, claimStatus, isexist);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetCommonView(string entitycode, string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetCommonView(entitycode, refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetClaimHistoryData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimHistoryData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public TpaClaimInfoBO GetTpaClaimDetails(string refno)
    {
        TpaClaimInfoBO objTpaClaimInfoBO = null;
        try
        {
            objTpaClaimInfoBO = new TpaClaimInfoBO();
            objTpaClaimInfoBO = objClaimDAL.GetTpaClaimDetails(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return objTpaClaimInfoBO;
    }

    public DataTable GetExtendedClaims(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetExtendedClaims(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
public DataTable GetExtendedClaims_RTA(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetExtendedClaims_RTA(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }


    public void ClaimUpdateInsertCGHSCLAIMVALID(string isexist, string userid, string valRemarks, string refno, string hid, string claimstatus)
    {
        try
        {
            objClaimDAL.ClaimUpdateInsertCGHSCLAIMVALID(isexist, userid, valRemarks, refno, hid, claimstatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetAllClaimsBrowserFile(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = dt = objClaimDAL.GetAllClaimsBrowserFile(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetTPADetails(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetTPADetails(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetClaimUplodedFile(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimUplodedFile(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetClaimTPACGHSCLAIMVALID(string refno, string hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimTPACGHSCLAIMVALID(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GethistorytableCGHSADDRESSDATA(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GethistorytableCGHSADDRESSDATA(refno);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public DataTable GetCLAIMSHISTORYCGHSCLAIMVALIDDATA(string refno, string hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetCLAIMSHISTORYCGHSCLAIMVALIDDATA(refno, hid);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public void ClaimAuditInsert(CGHSClaimValidBO objCGHSClaimValidBO)
    {
        try
        {
            objClaimDAL.ClaimAuditInsert(objCGHSClaimValidBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void ClaimAuditValidate(CGHSClaimValidBO objCGHSClaimValidBO)
    {
        try
        {
            objClaimDAL.ClaimAuditValidate(objCGHSClaimValidBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable fillClaimsScoreCard(string refno, string type)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.fillClaimsScoreCard(refno, type);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public DataTable FillPayersearchclaimsGridView(string entitycode, string btntype, string hosptname, string zone, string searchkey)
    {
        DataTable globalDT = null;
        try
        {
            globalDT = new DataTable();
            globalDT = objClaimDAL.FillPayersearchclaimsGridView(entitycode, btntype, hosptname, zone, searchkey);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return globalDT;
    }

    #endregion

    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objClaimDAL = new ClaimsDAL();
            dt = objClaimDAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillHOSPClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objClaimDAL = new ClaimsDAL();
            dt = objClaimDAL.FillHOSPClaimsGridView(entitycode, tablename, username, tpaname, issearch);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public ClaimHistoryTableBO GetSelectedClaimHistoryData(string refno, string historyid)
    {
        ClaimHistoryTableBO objClaimHistoryTableBO = null;
        try
        {
            objClaimHistoryTableBO = new ClaimHistoryTableBO();
            objClaimHistoryTableBO = objClaimDAL.GetSelectedClaimHistoryData(refno, historyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return objClaimHistoryTableBO;
    }

    public DataTable GetAllExtendedClaims(string refno, string hid, string historyid)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetAllExtendedClaims(refno, hid, historyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetAllExtendedClaims_RTA(string refno, string hid, string historyid)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetAllExtendedClaims_RTA(refno, hid, historyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string ClaimsCMOHeaderResponse(ExtendedClaimsBO objExtendedClaimsBO, TPADetailsBO objTPADetailsBO, TpaClaimInfoBO objTpaClaimInfoBO, string userrole, string pisEnable_flag, string POLICYNO, string ENTITYCODE, double cmmtApprAmnt, PmJayTransactionBO PmJayTranBO, string jsonPmjay, ClaimHistoryTableBO objClaimHistoryTableBO, string jsonPmjayNew, string jsonPmjayFiles)
    {
        string referrNo = string.Empty;
        try
        {
            referrNo=objClaimDAL.ClaimsCMOHeaderResponse(objExtendedClaimsBO, objTPADetailsBO, objTpaClaimInfoBO, userrole, pisEnable_flag, POLICYNO, ENTITYCODE, cmmtApprAmnt, PmJayTranBO, jsonPmjay, objClaimHistoryTableBO, jsonPmjayNew, jsonPmjayFiles);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    public string[] GetClaimValidation(string refno, string historyid)
    {
        string[] ClaimValid = null;
        try
        {
            ClaimValid = objClaimDAL.GetClaimValidation(refno, historyid);
        }
        catch (Exception Ex)
        {

            throw Ex;
        }


        return ClaimValid;
    }

    public void ClaimsHeadRoleEnable_Entity(string entitycode)
    {
        bool isenable = false;
        double cachexp = 1;
        try
        {
            isenable = objClaimDAL.ClaimsHeadRoleEnable_Entity(entitycode);
            string cachekey = "CLAIMSHEADEnable_" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, isenable, null, DateTime.Now.AddDays(cachexp), TimeSpan.Zero);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillPreviousClaim(string entitycode, string membid, string cardno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.FillPreviousClaim(entitycode, membid, cardno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;

    }

    public DataTable GetViewValues(string view, string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetViewValues(view, refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string[] GetBilltotFianalDaig(string refno)
    {
        string[] st = null;
        try
        {
            st = new string[2];
            st = objClaimDAL.GetBilltotFianalDaig(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return st;
    }

    public string[] GetDischargedateProceduredescription(string refno)
    {
        string[] st = null;
        try
        {
            st = new string[2];
            st = objClaimDAL.GetDischargedateProceduredescription(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return st;
    }

    #region HSAdvancedSearch
    public DataTable FillHSClaimSearchGridView(string Hospital, string DdlTPA, string userName, string refno, string status, string calender1, string calender2)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillHSClaimSearchGridView(Hospital, DdlTPA, userName, refno, status, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objClaimsDAL = null;
        }
        return dt;
    }
    #endregion

    #region HSTransactionTrail
    public DataTable FillTransactionTrailClaimsGridView(string userName, string hospcode, string tpacode, string viewSearch)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillTransactionTrailClaimsGridView(userName, hospcode, tpacode, viewSearch);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objClaimsDAL = null;
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetailClaims(string refno)
    {
        DataTable dt = null;
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillHsTransactionTrailDetailClaims(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objClaimsDAL = null;
        }
        return dt;
    }
    #endregion


    #region HSADMIN CLAIMS
    public DataTable GetClaimInfoDetails(string datequery, string orderquery)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objClaimDAL.GetClaimInfoDetails(datequery, orderquery);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    #endregion

    public DataTable GetCommonViewData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetCommonViewData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string ClaimReRequestSave(PatientInfoDetailsBO objPatientInfoDetailsBO, ClaimsBrowserBO objClaimsBrowserBO, TpaClaimInfoBO objTpaClaimInfoBO, ExtendedClaimsBO objExtendedClaimsBO, HospitalDetailsBO objHospitalDetailsBO,ClaimHistoryTableBO objClaimHistoryTableBO, string memberId, string status, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string referrNo = string.Empty;
        try
        {
            referrNo=objClaimDAL.ClaimReRequestSave(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO,objClaimHistoryTableBO, memberId, status, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    public string ClaimReRequestSave_RTA(PatientInfoDetailsBO objPatientInfoDetailsBO, ClaimsBrowserBO objClaimsBrowserBO, TpaClaimInfoBO objTpaClaimInfoBO, ExtendedClaimsBO objExtendedClaimsBO, HospitalDetailsBO objHospitalDetailsBO, ClaimHistoryTableBO objClaimHistoryTableBO, string memberId, string status, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string referrNo = string.Empty;
        try
        {
            referrNo = objClaimDAL.ClaimReRequestSave_RTA(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO, objClaimHistoryTableBO, memberId, status, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    public DataTable getDisplayData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimPatienrtInfo(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getDisplayData_RTA(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimPatienrtInfo_RTA(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillHospitalSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillHospitalSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillHospitalAdvanceSearch(string tpacode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        ClaimsDAL objClaimsDAL = new ClaimsDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsDAL.FillHospitalAdvanceSearch(tpacode, tablename, status, username, refno, calender1, calender2, calender3, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    #region ClaimsMIS

    public DataTable getDefaultHistoryMISReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.getDefaultHistoryMISReport(entitycode);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public DataTable GenerateClaimHistoryMISReport(string entitycode, string tpaddl, string ddlhospcode, string ddlstatus, string ddlrequesttype, string ddlzone, string tatddl, string querypendddl, string districtddl, string catecogyddl, string timetype, string fromdate, string todate, string dateSearchCommand)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GenerateClaimHistoryMISReport(entitycode, tpaddl, ddlhospcode, ddlstatus, ddlrequesttype, ddlzone, tatddl, querypendddl, districtddl, catecogyddl, timetype, fromdate, todate, dateSearchCommand);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public DataTable GenerateClaimHistoryExpanMISReport(string entitycode, string ddlhospcode, string ddlstatus, string ddlrequesttype, string ddlzone, string tatddl, string querypendddl, string districtddl, string catecogyddl, string timetype, string fromdate, string todate, string dateSearchCommand)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GenerateClaimHistoryExpanMISReport(entitycode, ddlhospcode, ddlstatus, ddlrequesttype, ddlzone, tatddl, querypendddl, districtddl, catecogyddl, timetype, fromdate, todate, dateSearchCommand);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public DataTable GetHospStatisticDetailsFillMIS(string entitycode, string entitytype, string hospcode, string calender1, string calender2, string condquery)
    {
        DataTable getDT = null;
        try
        {
            getDT = new DataTable();
            getDT = objClaimDAL.GetHospStatisticDetailsFillMIS(entitycode, entitytype, hospcode, calender1, calender2, condquery);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return getDT;
    }

    public DataTable GetHospStatisticsPreauthClaimsStatusMIS(string entitycode, string entitytype, string hospcode, string calender1, string calender2, string condquery, string type, string monthqry)
    {
        DataTable getDT = null;
        try
        {
            getDT = new DataTable();
            getDT = objClaimDAL.GetHospStatisticsPreauthClaimsStatusMIS(entitycode, entitytype, hospcode, calender1, calender2, condquery, type, monthqry);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return getDT;
    }
    #endregion

    public void GetPayerSpecialClaimType(string Entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetPayerSpecialClaimType(Entitycode);
            string cachekey = Entitycode + "_EnablePayerSpecialClaimType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = Entitycode + "_PayerSpecialClaimType";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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

    }

    #region CLAIMSMIS
    public DataTable GenerateDefaultTPAReport(string entitycode, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateDefaultTPAReport(entitycode, viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateDefaultHospReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateDefaultHospReport(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateHSReport()
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateHSReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateINSReport(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateINSReport(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string DischargeType,string subCategory, string userrole)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = objClaimDAL.SearchMISReport(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, DischargeType, subCategory, userrole);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;

    }

    public DataTable HospitalCasevolume(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.HospitalCasevolume(RequestType, dateQuery, viewname, ToDate, FromDate, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet TPACasevolume(string entitycode, string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.TPACasevolume(entitycode, RequestType, dateQuery, viewname, ToDate, FromDate, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataSet HSCasevolume(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.HSCasevolume(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataSet INSCasevolume(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.INSCasevolume(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable TPABillMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.TPABillMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable TPAMaternityMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.TPAMaternityMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable HospitalBillMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.HospitalBillMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet HSBillMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.HSBillMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataSet INSBillMIS(string entitycode, string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.INSBillMIS(entitycode, RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable HospitalMaternityMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.HospitalMaternityMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet HSMaternityMIS(string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.HSMaternityMIS(RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataSet INSMaternityMIS(string entitycode, string RequestType, string dateQuery, string viewname, string ToDate, string FromDate, string hospcode, string tpacode)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.INSMaternityMIS(entitycode, RequestType, dateQuery, viewname, ToDate, FromDate, hospcode, tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string dischargeType, string subCategory, string userrole)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.ExpandMIS(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, dischargeType,subCategory, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable SubCategoryExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string subcategory)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.SubCategoryExpandMIS(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, subcategory);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable PaqckageMIS(string entitycode, string entitytype, string tpazone, string TpaCode, string hospcode, string InsCode, string FromDate, string ToDate, string ValidDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.PaqckageMIS(entitycode, entitytype, tpazone, TpaCode, hospcode, InsCode, FromDate, ToDate, ValidDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable AccidentMIS(string entitycode, string entitytype, string str1, string str2, string tpaZone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string RequestType, string timetype, string subCategory)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.AccidentMIS(entitycode, entitytype, str1, str2, tpaZone, Age1, Age2, TAT, FamilyType, CardType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, RequestType, timetype, subCategory);                    
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable MaternityMISZoom(string entitycode, string entitytype, string TpaCode, string hospcode, string FromDate, string ToDate, string dateQuery, string reqtype)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.MaternityMISZoom(entitycode, entitytype, TpaCode, hospcode, FromDate, ToDate, dateQuery, reqtype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region TPAClaimsDetails
    public DataTable getmasterhospdetails(string hospcode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.getmasterhospdetails(hospcode);

        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public void UpdateTPADetailsClaimHistory(TPADetailsBO objTPADetailsBO, string refno)
    {
        try
        {
            objClaimDAL.UpdateTPADetailsClaimHistory(objTPADetailsBO, refno);
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    public DataTable gethospdetails(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.gethospdetails(refno);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return dt;
    }

    public void UpdateTPAClaimHistory(ClaimHistoryTableBO objClaimHistoryTableBO, string refno)
    {
        try
        {
            try
            {
                objClaimDAL.UpdateTPAClaimHistory(objClaimHistoryTableBO, refno);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }
    #endregion

    public DataTable FillEarlierRelatedClaimData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.FillEarlierRelatedClaimData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillMemberClaimOnlineAccess(string policyno)
    {

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ClaimsDAL objClaimsDAL = new ClaimsDAL();
            dt = objClaimsDAL.FillMemberClaimOnlineAccess(policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void FieldDoctorClaimUpdate(ExtendedClaimsBO objExtendedClaimsBO)
    {
        try
        {
            ClaimsDAL objClaimsDAL = new ClaimsDAL();
            objClaimsDAL.FieldDoctorClaimUpdate(objExtendedClaimsBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void FillFieldDoctorClaimData(string entitytype, string entitycode, string userRole, string userid, string searchType, string searchStr, string hospcode, string zonecode, string tpaView)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ClaimsDAL objClaimsDAL = new ClaimsDAL();
            dt = objClaimsDAL.FillFieldDoctorClaimData(entitytype, entitycode, userRole, userid, searchType, searchStr, hospcode, zonecode, tpaView);
            string cacheKey = "PayerFRClaims_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateProcessApprover(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        try
        {
            objClaimDAL.updateProcessApprover(refno, entitycode, entityname, userid, username, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateCMOProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        try
        {
            objClaimDAL.updateCMOProcess(refno, entitycode, entityname, userid, username, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateClaimHeadProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        try
        {
            objClaimDAL.updateClaimHeadProcess(refno, entitycode, entityname, userid, username, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateValidatorProcess(string refno, string entitycode, string entityname, string userid, string username, string userrole)
    {
        try
        {
            objClaimDAL.updateValidatorProcess(refno, entitycode, entityname, userid, username, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable validateRefNo(string refno, string payercode, string entitytype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.validateRefNo(refno, payercode, entitytype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable ClaimBillAmountSearch(string refno, string entitytype, string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.ClaimBillAmountSearch(refno, entitytype, payercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void UpdateClaimsBillAmount(string refno, string entitycode, string entityname, string userid, string username, string userrole, double result)
    {
        try
        {
            objClaimDAL.UpdateClaimsBillAmount(refno, entitycode, entityname, userid, username, userrole, result);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UpdateBrowser(string refno, string filetype, string filefield, string remfield, string filename, string remarks, string entitycode, string userid)
    {
        try
        {
            objClaimDAL.UpdateBrowser(refno, filetype, filefield, remfield, filename, remarks,entitycode,userid);
        }
      	catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable SelectUploadedFiles(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.SelectUploadedFiles(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable ClaimsResetTrail(string userid)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.ClaimsResetTrail(userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillResetGridView(string entitytype, string dateQuery, string fromdate, string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.FillResetGridView( entitytype, dateQuery,  fromdate,  payercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool IsValidatorValidated(string refno)
    {
        Boolean isValidated = false;
        try
        {
            isValidated = objClaimDAL.IsValidatorValidated(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return isValidated;
    }

    public bool IsClaimsHeadProcessed(string refno)
    {
        Boolean isValidated = true;
        try
        {
            isValidated = objClaimDAL.IsClaimsHeadProcessed(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return isValidated;
    }
    public DataTable GetCalimsHeadProcessedData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetCalimsHeadProcessedData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #region CLAIM RESETTLEMENTS
    public DataTable getClaimResettlementInfo(string refno, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getClaimResettlementInfo(refno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable insertClaimResettlement(ClaimsResettlementsInfoBO objClaimsResettlementsInfoBO, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string tranDate)
    {
        DataTable refid = new DataTable();
        try
        {
            refid = objClaimDAL.insertClaimResettlement(objClaimsResettlementsInfoBO, PmJayTranBO, jsonPmjay, tranDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return refid;
    }

    public DataTable FillResettlementInfo(string BtnType, string refno, string entitycode, string hospcode, string fromDate, string toDate, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.FillResettlementInfo(BtnType, refno, entitycode, hospcode, fromDate, toDate, dateQuery);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillResettlementProcessInfo(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.FillResettlementProcessInfo(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillResettlementSearchInbox(string refno, string hospcode, string entitycode, string fromDate, string toDate, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.FillResettlementSearchInbox(refno, hospcode, entitycode, fromDate, toDate, dateQuery);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #endregion

    public int GetClaimsHistoryId(string refno)
    {
        int hid = 1;
        try
        {
            hid = objClaimDAL.GetClaimsHistoryId(refno);
        }
        catch (Exception)
        {
            
            throw;
        }
        return hid;

    }

    public DataTable getClaimApprovedAmount(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getClaimApprovedAmount(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getSearchMemberDetails(string searchType, string policyno, string rationcardno, string tpacode, string memberName, string gender, string mobileNo, string district, string village, string taluk, string pincode, string isPrimary)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getSearchMemberDetails(searchType, policyno, rationcardno, tpacode, memberName, gender, mobileNo, district, village, taluk, pincode, isPrimary);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getSearchClaimsDetails(string policyno, string rationcardno, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getSearchClaimsDetails(policyno, rationcardno, tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getSearchPreauthDetails(string policyno, string rationcardno, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getSearchPreauthDetails(policyno,rationcardno, tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getSearchBsiDetails(string policyno, string rationcardno, string tpacode, string policyid)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getSearchBsiDetails(policyno, rationcardno, tpacode, policyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    
    #region Highend Procedure

    public DataTable FillHighEndTPAClaimsGridView(string btnType, string userrole, string entitycode, string tpazone, string tpavalue, string txtname, string status, string category)
    {
        int CacheExp = 10;
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objClaimDAL.FillHighEndTPAClaimsGridView(btnType, userrole, entitycode, tpazone, tpavalue, txtname, status, category);

        }
        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
        return globalDataTable;
    }

    #endregion

    public DataTable FillClaims_DischargeDetails(string URN)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objClaimDAL.FillClaims_DischargeDetails(URN);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable GetClaims_Documents(string REFNO)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objClaimDAL.GetClaims_Documents(REFNO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public void Save_M_and_M(MortalityMorbidityBO objM_and_M_BO)
    {
        try
        {
            objClaimDAL.Save_M_and_M(objM_and_M_BO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataSet Get_M_and_M_Display(string refNo, string hid)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.Get_M_and_M_Display(refNo, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return ds;
    }

    public DataTable GenerateMis_M_and_M(string TpaCode, string FromDate, string ToDate, string HospCode, string tpaZone, string moveto_mm, string screeningStatus, string mm_status, string mm_reason)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateMis_M_and_M(TpaCode, FromDate, ToDate, HospCode, tpaZone, moveto_mm, screeningStatus, mm_status, mm_reason);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetClaimsInbox_Hospital(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string claimStatus)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_Hospital(hospCode, userrole, btnType, tpaCode, refNo, patientName, claimStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }



    public DataTable GetClaimsInbox_Hospital_RTA(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string claimStatus)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_Hospital_RTA(hospCode, userrole, btnType, tpaCode, refNo, patientName, claimStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ExpandedMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.ExpandedMIS(module, entitytype, entitycode, hospCode, userrole, insurance, tpaZone, status, gender, village, district, familyType, cardType, subCategory, dischargeType, ageFrom, ageTo, dateType, tatFrom, tatTo, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateMIS(module, entitytype, entitycode, hospCode, userrole, insurance, tpaZone, status, gender, village, district, familyType, cardType, subCategory, dischargeType, ageFrom, ageTo, dateType, tatFrom, tatTo, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getMember_LGD(string searchType, string tpacode, string district_code, string taluk_code, string village_code)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.getMember_LGD(searchType, tpacode, district_code, taluk_code, village_code);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getClaimsWithEft(string refno, string reqtype)
    {
        DataTable dt = null;

        try
        {
            dt = objClaimDAL.getClaimsWithEft(refno,reqtype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getClaimsRevert(string refno)
    {
        DataTable dt = null;

        try
        {
            dt = objClaimDAL.getClaimsRevert(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable SaveClaimsRevert(string reqtype, ClaimsRevertBO objClaimsRevertBO, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string tranDate)
    {
        DataTable referrNo = new DataTable();
        try
        {
            referrNo=objClaimDAL.SaveClaimsRevert(reqtype, objClaimsRevertBO, PmJayTranBO, jsonPmjay, tranDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return referrNo;
    }

    public DataSet CasevolumeMis(string RequestType, string entitytype, string entitycode, string hospCode, string dateType, string fromDate, string toDate)
    {
        DataSet ds = null;
        try
        {
            ds = objClaimDAL.CasevolumeMis(RequestType, entitytype, entitycode, hospCode, dateType, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable GenerateHistoryMIS(string module, string entitytype, string entitycode, string userrole, string hospCode, string tpaZone, string status, string subCategory, string dateType, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GenerateHistoryMIS(module, entitytype, entitycode, userrole, hospCode, tpaZone, status, subCategory, dateType, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ExpandedHistoryMIS(string module, string entitytype, string entitycode, string userrole, string hospCode, string tpaZone, string status, string subCategory, string dateType, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.ExpandedHistoryMIS(module, entitytype, entitycode, userrole, hospCode, tpaZone, status, subCategory, dateType, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public bool isZoneGroupUser(string entityCode, string tpaZone, string userid)
    {
        bool isExists = false;
        try
        {
            isExists = objClaimDAL.isZoneGroupUser(entityCode, tpaZone, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return isExists;
    }

    public DataTable GetClaimsInbox_MandM(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_MandM(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetClaimsInboxSearch_MandM(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetClaimsInboxSearch_MandM(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public void ClaimsRevertBulkUpload(string reqtype, string entitycode, string userid, string tranDate, DataTable dt)
    {
        try
        {
            objClaimDAL.ClaimsRevertBulkUpload(reqtype, entitycode, userid, tranDate, dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetNonPreauthValidationCases(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetNonPreauthValidationCases(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataSet InwardCasesValidate(string entitycode, string module, DataTable dtRefnos)
    {
        DataSet ds = null;
        try
        {
            ds = new DataSet();
            ds = objClaimDAL.InwardCasesValidate(entitycode, module, dtRefnos);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return ds;
    }

    public void InwardCasesUpload(string entitycode, string module, string filename, string userid, string tranDate, DataTable dt)
    {
        try
        {
            objClaimDAL.InwardCasesUpload(entitycode, module, filename, userid, tranDate, dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetInwardCasesInbox(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetInwardCasesInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnno, cardno, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public int GetAllowRefnoCount(string refno)
    {
        int i = 0;
        try
        {

            i = objClaimDAL.GetAllowRefnoCount(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return i;
    }
}
