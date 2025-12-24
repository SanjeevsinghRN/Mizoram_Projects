using System;
using System.Data;

public class OPClaimsBAL
{
    #region PRIVATE FIELDS
    OPClaimsDAL objClaimDAL = new OPClaimsDAL();
    #endregion

    #region constructor
    public OPClaimsBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    #region Previous Claims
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
    #endregion

    #region Earlier Refno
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
    #endregion

    # region Transaction Trial
    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch, string userrole)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetailClaims(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.FillHsTransactionTrailDetailClaims(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        //finally
        //{
        //    objClaimDAL = null;
        //}
        return dt;
    }
    # endregion

    public DataTable FillTPAClaimsGridView(string btnType, string userrole, string entitycode, string tpazone, string tpavalue, string txtname)
    {        
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objClaimDAL.FillTPAClaimsGridView(btnType, userrole, entitycode, tpazone, tpavalue, txtname);

        }
        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
        return globalDataTable;
    }

    public DataTable FillClaimsDCGridView(string btnType, string tpaName, string userName, string entitycode)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objClaimDAL.FillClaimsDCGridView(btnType, tpaName, userName, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return globalDataTable;
    }

    public string[] SelectClaimStatus(string refno)
    {
        try
        {
            string[] ClaimStatus = objClaimDAL.SelectClaimStatus(refno);
            return ClaimStatus;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
       
    }


    /*DC*/
    public DataTable getDisplayData(string refno,int HID)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimPatienrtInfo(refno, HID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public int GetHid(string refno)
    {
        int HID = 0;
        try
        {
            HID = objClaimDAL.GetHid(refno);
           
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return HID;
    }

    public DataTable getClaimInfo(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.getClaimInfo(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string SaveClaimSubmissionDetails(string refno, OP_ClaimsBrowserBO ClaimsBrowserBO, string Remarks, string status, string adate, string CliamBillAmount, string userid, string entitycode, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referNo = string.Empty;
        try
        {
            referNo = objClaimDAL.SaveClaimSubmissionDetails(refno, ClaimsBrowserBO, Remarks, status, adate,CliamBillAmount, userid, entitycode, trnDate, PmJayTranBO, jsonPmjay);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referNo;
    }

    public int GetOPClaimsMaxHID(string refno)
    {
        int hid = 0;
        try
        {
            hid = objClaimDAL.GetOPClaimsMaxHID(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public DataTable GetOPClaimSubmissionUploadFiles(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetOPClaimSubmissionUploadFiles(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetAllClaimsBrowserFile(string REFNO)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetAllClaimsBrowserFile(REFNO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetOPClaimHistory(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetOPClaimHistory(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetReRequestData(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetReRequestData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    /*-------Validator-------------------*/

    public DataTable GetOPClaimTPACGHSCLAIMVALID(string refno, int hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetOPClaimTPACGHSCLAIMVALID(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }


    public void OPClaimUpdateInsertCGHSCLAIMVALID(string isexist, string userid, string valRemarks, string refno, int hid)
    {
        try
        {
            objClaimDAL.OPClaimUpdateInsertCGHSCLAIMVALID(isexist,userid,valRemarks,refno,hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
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

    public string OPClaimTPAInsert(OPTPADetailsBO objTPADetailsBO,string valRemarks, string refno, string isEnable_flag, string policyno, string entitycode, string Verify_FirstPreAuthSubmit_APVR, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referNo = string.Empty;
        try
        {
            referNo = objClaimDAL.OPClaimTPAInsert(objTPADetailsBO, valRemarks, refno, isEnable_flag, policyno, entitycode, Verify_FirstPreAuthSubmit_APVR, trnDate, PmJayTranBO, jsonPmjay);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referNo;
    }
    
    
    /*-------Rerequest-------------------*/
    public string InsertClaimsRerequest(OPPatientInfoDetailsBO objPatientInfoDetailsBO, OP_ClaimsBrowserBO objClaimsBrowserBO, OP_TpaClaimInfoBO objTpaClaimInfoBO, OP_ExtendedClaimsBO objExtendedClaimsBO, OPHospitalDetailsBO objHospitalDetailsBO, string memberId, string status, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        try
        {

            referrNo= objClaimDAL.InsertClaimsRerequest(objPatientInfoDetailsBO,objClaimsBrowserBO,objTpaClaimInfoBO,objExtendedClaimsBO,objHospitalDetailsBO,memberId,status, PmJayTranBO, jsonPmjay);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    
    /*-------CMO/Head-------------------*/
    public string ClaimsCMOHeaderResponse(OP_ExtendedClaimsBO objExtendedClaimsBO, OPTPADetailsBO ObjOPTPADetailsBO, OP_TpaClaimInfoBO objTpaClaimInfoBO, string userrole, string pisEnable_flag, string POLICYNO, string ENTITYCODE, string trnDate, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        try
        {
            referrNo=objClaimDAL.ClaimsCMOHeaderResponse(objExtendedClaimsBO, ObjOPTPADetailsBO , objTpaClaimInfoBO, userrole, pisEnable_flag, POLICYNO, ENTITYCODE, trnDate, PmJayTranBO, jsonPmjay);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    /*-------Advance Search-------------------*/
    public DataTable FillAdvancePreAuthSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {        
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            if (entitytype.Equals("D"))
            {
                dt = objClaimDAL.FillAdvancePreAuthSearch(Dccode, status, username, refno, calender1, calender2, package, entitytype,entitycode);
            }
            else if (entitytype.Equals("T"))
            {
                dt = objClaimDAL.FillOPTPAAdvancePreAuthSearch(Dccode, status, username, refno, calender1, calender2, package, entitytype, entitycode);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    public DataTable FillAdvanceClaimSearch(string Dccode, string status, string username, string refno, string calender1, string calender2, string package, string entitytype, string entitycode)
    {       
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                dt = objClaimDAL.FillAdvanceClaimSearch(Dccode, status, username, refno, calender1, calender2, package, entitytype,entitycode);
            }
            else if (entitytype.Equals("T"))
            {
                dt = objClaimDAL.FillOPTPAAdvanceClaimSearch(Dccode, status, username, refno, calender1, calender2, package, entitytype, entitycode);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    /*------preauth Disable--------------*/
    public string UpdatePreAuthClaimdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, string provoiderRemarks, string status, string adate, string CliamBillAmount, string refno)
    {
        string Reffno = "";
        try
        {
            Reffno = objClaimDAL.UpdatePreAuthClaimdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo, provoiderRemarks, status, adate, CliamBillAmount, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        //finally
        //{
        //    if (objClaimDAL != null)
        //    {
        //        objClaimDAL = null;
        //    }
        //}
        return Reffno;
    }

    public void UpdateBrowseDetailsClaims(OP_ClaimsBrowserBO objOPClaimsBrowserBO)
    {
        string Reffno = "";
        objClaimDAL = new OPClaimsDAL();
        try
        {
            objClaimDAL.UpdateBrowseDetailsClaims(objOPClaimsBrowserBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        //finally
        //{
        //    if (objClaimDAL != null)
        //    {
        //        objClaimDAL = null;
        //    }
        //}
    }

public void UpdateBrowser(string refno, string filetype, string filefield, string remfield, string filename, string remarks,string entitycode, string userid)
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

    public DataTable GetDCClaims_Documents(string REFNO)
    {
        DataTable dtTable = null;

        try
        {
            dtTable = new DataTable();
            dtTable = objClaimDAL.GetDCClaims_Documents(REFNO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }

    public DataTable GetRettlementInbox(string entitycode, string userrole, string btnType, string tpaZone, string hospCode, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetRettlementInbox(entitycode, userrole, btnType, tpaZone, hospCode, fromDate, toDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetRettlementInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetRettlementInboxSearch(entitycode, userrole, refno, name, urnno, cardno, tpaZone, hospCode, fromDate, toDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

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
    public DataTable insertClaimResettlement(OPClaimsResettlementsInfoBO objClaimsResettlementsInfoBO, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string tranDate)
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

    public DataTable FillResetGridView(string entitytype, string dateQuery, string fromdate, string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.FillResetGridView(entitytype, dateQuery, fromdate, payercode);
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

    public DataTable GetClaimsInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, inwardType, rtpcrType, ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetClaimsInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            dt = objClaimDAL.GetClaimsInboxSearch(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, inwardType, rtpcrType, ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetClaimsInbox_Hospital(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string urnno, string cardno, string claimStatus, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimDAL.GetClaimsInbox_Hospital(hospCode, userrole, btnType, tpaCode, refNo, patientName, urnno, cardno, claimStatus, inwardType, rtpcrType, ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    #endregion
}
