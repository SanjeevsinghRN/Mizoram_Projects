using System;
using System.Web;
using System.Data;
using System.Web.UI.WebControls;
using System.Web.Caching;

public class PreAuthBAL
{
    PreAuthDAL objPreAuthDAL = null;
    public PreAuthBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable getPreAuthInfo(string policyno, string entitycode)
    {

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            policyno = policyno.ToUpper();
            entitycode = entitycode.ToUpper();
            dt = objPreAuthDAL.getPreAuthInfo(policyno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.FillPreAuth(memberid, entitycode, status, claimsubmit, claimhistory);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dtTable;
    }

    public DataTable FillSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2, calender3, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public String SendPreAuthRequest(PatientInfoDetailsBO patientInfoDetailsBO, PatientMedicalDetailBO patientMedicalDetailBO, HospitalDetailsBO hospitalDetailsBO, TPADetailsBO TPADetailBO, PPNPatientAdditionalInfoBO PPNPatientAddInfoBO)
    {
        String RefNo = String.Empty;


        try
        {
            objPreAuthDAL = new PreAuthDAL();
            RefNo = objPreAuthDAL.SendPreAuthRequest(patientInfoDetailsBO, patientMedicalDetailBO, hospitalDetailsBO, TPADetailBO, PPNPatientAddInfoBO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        return (RefNo);
    }

    public void SendPreAuthReRequest(PatientInfoDetailsBO patientInfoDetailsBO, PatientMedicalDetailBO patientMedicalDetailBO, HospitalDetailsBO hospitalDetailsBO, TPADetailsBO TPADetailBO, PPNPatientAdditionalInfoBO PPNPatientAddInfoBO)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.SendPreAuthReRequest(patientInfoDetailsBO, patientMedicalDetailBO, hospitalDetailsBO, TPADetailBO, PPNPatientAddInfoBO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

    }

    public void UpdateBrowser(BrowserBO objBrowserBO)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateBrowser(objBrowserBO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

    }

    public void UpdateBrowserHistory(BrowserBO objBrowserBO)
    {
        try
        {
            objPreAuthDAL.UpdateBrowserHistory(objBrowserBO);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable GetBrowserDataByRefNo(String RefNo)
    {
        DataTable browserData = null;

        try
        {
            browserData = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            browserData = objPreAuthDAL.GetBrowserDataByRefNo(RefNo);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        return (browserData);
    }

    public void UpdateBrowserData(String updateQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks)
    {
        try
        {
            objPreAuthDAL.UpdateBrowserData(updateQuery, refNo, filerow, fnArr, fileremarks);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

    }

    #region TPAPREAUTH
    public string GetTpaResponse(string refno, string historyId)
    {
        string tparesponse = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            tparesponse = objPreAuthDAL.GetTpaResponse(refno, historyId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return tparesponse;

    }

    public DataTable getHistory(string refno, string historyId)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.getHistory(refno, historyId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetTPAHistory(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetTPAHistory(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPreauthValidation(string refno, string historyid)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPreauthValidation(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillReportGridView(string refno, string historyid)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.FillReportGridView(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetBrowserFiles(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetBrowserFiles(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpdateInsertCGHSPreauthValidation(string userid, string valRemarks, string refno, string hid, string isexist, string cancellationType)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateInsertCGHSPreauthValidation(userid, valRemarks, refno, hid, isexist, cancellationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateInsertTPADetailsHistoryTable(string preauth_status, string refno, string hid, string cancellationType)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateInsertTPADetailsHistoryTable(preauth_status, refno, hid, cancellationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Preauth_SaveBy_Validator(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.Preauth_SaveBy_Validator(refno, hid, userid, valRemarks, preauthStatus, cancellationType, isexist);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void Preauth_SaveBy_Validator_RTA(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist, string hospStatus)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.Preauth_SaveBy_Validator_RTA(refno, hid, userid, valRemarks, preauthStatus, cancellationType, isexist, hospStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public int checkrefvalid(string refno, string Hid2)
    {
        int i = 0;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            i = objPreAuthDAL.checkrefvalid(refno, Hid2);
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return i;
    }

    public DataTable GetNewsForTPA()
    {
        DataTable dt = null; ;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetNewsForTPA();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPPNInternalMessage(string refno, string entitycode, string msgtype)
    {
        DataTable dt = null; ;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPPNInternalMessage(refno, entitycode, msgtype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPPNInternalMessageMIS(string entitycode, string msgtype,string fromdt,string enddt,string zone)
    {
        DataTable dt = null; ;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPPNInternalMessageMIS( entitycode, msgtype,fromdt,enddt,zone);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpdatePPNPatAddInfo(PPNPatientAdditionalInfoBO BO, string HID)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdatePPNPatAddInfo(BO, HID);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateFieldDoctorInfo(string updatefile, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateFieldDoctorInfo(updatefile, objPPNPatientAdditionalInfoBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable GetPPNMsgStatus(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPPNMsgStatus(refno);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void fillFieldDoctorPreauth(string entitytype, string entitycode, string userRole, string searchType, string userid, string searchStr, string hospcode, string tpazone)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.fillFieldDoctorPreauth(entitytype, entitycode, userRole, searchType, userid, searchStr, hospcode, tpazone);
            string cacheKey = "Fieldpreauth_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    public void UpdatePPNPatMsgStatus(string refno)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdatePPNPatMsgStatus(refno);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateInsertPPNInternalMessage(string refno, string entitycode, string hid, string subject, string message, string userrole, string userid, string msgtype)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateInsertPPNInternalMessage(refno, entitycode, hid, subject, message, userrole, userid, msgtype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable GetEmergencyData(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetEmergencyData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    public DataSet GetPreAuthData(string refno, string entitycode, string isPISEnable)
    {
        DataSet ds = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            ds = objPreAuthDAL.GetPreAuthData(refno, entitycode, isPISEnable);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return ds;
    }

    public DataTable GetPreAuthHospStatus(string refno,string hid)
    {
        DataTable ds = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            ds = objPreAuthDAL.GetPreAuthHospStatus(refno, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return ds;
    }

	public string getCommeteeApprvd(string refno, string entitycode)
    {
        string commteeApr = string.Empty;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            commteeApr = objPreAuthDAL.getCommeteeApprvd(refno, entitycode);

             
        }
        catch(Exception ex)
        {
            throw ex;

        }
        return commteeApr;
    }
    #endregion

    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch);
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
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.FillHOSPClaimsGridView(entitycode, tablename, username, tpaname, issearch);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPreviousPreAuth(string entitycode, string membid, string cardno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = new DataTable();
            dt = objPreAuthDAL.FillPreviousPreAuth(entitycode, membid, cardno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;

    }

    #region Hospital
    public DataTable ViewLBApprovalLetter(string refno, string historyId)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.ViewLBApprovalLetter(refno, historyId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHistoryGridView(string refno)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHistoryGridView(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public void CGHSAdmitIntimation(string isexist, string userid, string hid, string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.CGHSAdmitIntimation(isexist, userid, hid, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
    }

public string CancelPreauth(string refno, decimal appamt, string userid, string remarks, string strCancelFile, string cancellationtype, string tpacode, string jsonPmjay, string tranDate, string jsonPmjayNew)
    {
        string referrNo = string.Empty;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            //objPreAuthDAL.CancelPreauth(refno, appamt, userid, remarks);
            referrNo = objPreAuthDAL.CancelPreauth(refno, appamt, userid, remarks, strCancelFile, cancellationtype, tpacode, jsonPmjay, tranDate, jsonPmjayNew);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return referrNo;
    }

    public DataTable PreAuthDisplay(string entitycode, string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.PreAuthDisplay(entitycode, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable PreAuthValid(string refno, string histid)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.PreAuthValid(refno, histid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable PreAuthHistoryData(string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.PreAuthHistoryData(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable PreAuthHistoryDisplay(string refno, string historyid)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.PreAuthHistoryDisplay(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable getLastApprovedPackages(string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.getLastApprovedPackages(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }

    public string GetApprovalForm(string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        string TPACode = "";
        try
        {
            TPACode = objPreAuthDAL.GetApprovalForm(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return TPACode;
    }

    public DataTable FillHistoryGridView1(string refno, string historyid)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHistoryGridView1(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }


    #endregion

    #region Remedinet
    #region HSInbox and History
    public DataTable PreAuthHSDisplay(string refno, string historyid)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.PreAuthHSDisplay(refno, historyid);
            //da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHSGridView(string hospcode, string userName, int ddltpaIndex)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHSGridView(hospcode, userName, ddltpaIndex);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetHSSearchDetail(string hospcode, string userName, string ddltpavalue, string searchQuery, int ddltpaIndex)
    {
        DataTable globalDataTable = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objPreAuthDAL.GetHSSearchDetail(hospcode, userName, ddltpavalue, searchQuery, ddltpaIndex);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return globalDataTable;
    }

    public DataTable FillHSReportGridView(string refno, string historyid)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHSReportGridView(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
                objPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    #region HSAdvancedSearch
    public DataTable FillHSPreAuthSearchGridView(string Hospital, string DdlTPA, string userName, string refno, string status, string calender1, string calender2)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHSPreAuthSearchGridView(Hospital, DdlTPA, userName, refno, status, calender1, calender2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    #region HSTransactionTrail
    public DataTable FillTransactionTrailGridView(string userName, string hospcode, string tpacode, string viewSearch)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillTransactionTrailGridView(userName, hospcode, tpacode, viewSearch);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetail(string refno)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHsTransactionTrailDetail(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    #endregion
    #endregion

    public DataTable FillProcessUnprocessPreAuth(String SearchQuery, String SelectQuery, String EntityCode, String TPAZone, String HospitalCode)
    {
        DataTable globalDataTable = null;

        try
        {
            globalDataTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            globalDataTable = objPreAuthDAL.FillProcessUnprocessPreAuth(SearchQuery, SelectQuery, EntityCode, TPAZone, HospitalCode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        return (globalDataTable);
    }

    public DataTable FillSearchPreAuthGridView(String SearchQuery, String UserName, String EntityCode, String TPAZone, String HospitalCode)
    {
        DataTable globalDataTable = null;

        try
        {
            globalDataTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            globalDataTable = objPreAuthDAL.FillSearchPreAuthGridView(SearchQuery, UserName, EntityCode, TPAZone, HospitalCode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        return (globalDataTable);
    }

    #region PRE AUTH

    public DataTable FillPreAuthGridView(string getview, string datequery, string searchQuery, string selectQuery, string provoider, int ProvoiderIndex, string name)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillPreAuthGridView(getview, datequery, searchQuery, selectQuery, provoider, ProvoiderIndex, name);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public DataTable GetPeratuhInbox(string hospCode, string btnType, string entityCode)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetPeratuhInbox(hospCode, btnType, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public DataTable GetOwnerTypeBAL( string entityCode)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetOwnerTypeDAL(entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }
    
     public DataTable GetPeratuhInbox_RTA(string hospCode, string btnType, string entityCode, string tpazone)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetPeratuhInbox_RTA(hospCode, btnType, entityCode, tpazone);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }


    public DataTable GetTPAOwnerTypeBAL(string entityCode)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetTPAOwnerTypeDAL(entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public DataTable GetPeratuhInboxSearch(string hospCode, string refno, string name, string urnno, string cardno, string entityCode)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetPeratuhInboxSearch(hospCode, refno, name, urnno, cardno, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }


    public DataTable GetPeratuhInboxSearch_RTA(string hospCode, string refno, string name, string urnno, string cardno, string entityCode, string tapzone)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.GetPeratuhInboxSearch_RTA(hospCode, refno, name, urnno, cardno, entityCode, tapzone);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public string[] mailstatus(string getview, string refno)
    {
        string[] strArr = new string[2];
        objPreAuthDAL = new PreAuthDAL();
        try
        {

            strArr = objPreAuthDAL.mailstatus(getview, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return strArr;
    }

    public void Updatepatientinfodetails(string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.Updatepatientinfodetails(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
    }

    public string[] Patientinfodetails(string getview, string refno)
    {
        string[] strArr = new string[5];
        objPreAuthDAL = new PreAuthDAL();
        try
        {

            strArr = objPreAuthDAL.Patientinfodetails(getview, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return strArr;
    }

    public DataTable messagebox(string refno)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.messagebox(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public void InsertMessageboxDetails(string refno, string message, string Username)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.InsertMessageboxDetails(refno, message, Username);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
    }

    public void UpdateMessageboxDetails(string lastpostedby, string refno)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.UpdateMessageboxDetails(lastpostedby, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
    }
    #endregion

    #region NEW PREAUTH
    public DataTable FillPatientDetails(string Patientid, string entitycode)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillPatientDetails(Patientid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public string[] RoomDeatils(string Patientid, string entitycode)
    {
        string[] strArr = new string[3];
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            strArr = objPreAuthDAL.RoomDeatils(Patientid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return strArr;
    }

    public string InsertReRequestPreAuthdetails(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string Reffno = "";
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            Reffno=objPreAuthDAL.InsertReRequestPreAuthdetails(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return Reffno;
    }

    public string InsertReRequestPreAuthdetails_RTA(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        string Reffno = "";
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            Reffno = objPreAuthDAL.InsertReRequestPreAuthdetails_RTA(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return Reffno;
    }


    public DataTable UpdatePreAuthdetails(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        DataTable Reffno = new DataTable();
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            Reffno = objPreAuthDAL.UpdatePreAuthdetails(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return Reffno;
    }

    public DataTable UpdatePreAuthdetails_RTA(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        DataTable Reffno = new DataTable();
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            Reffno = objPreAuthDAL.UpdatePreAuthdetails_RTA(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return Reffno;
    }

    public void UpdateBrowseDetails(BrowserBO objBrowserBO)
    {
        string Reffno = "";
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.UpdateBrowseDetails(objBrowserBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
    }

    public void UpdateBrowserVideo(BrowserBO objBrowserBO, int historyId)
    {
        //Added by Nithya on 28/3/2014 - upload video files
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateBrowserVideo(objBrowserBO, historyId);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable FillReRequestDetails(string HospCode, string refno)
    {
        DataTable dt = null;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillReRequestDetails(HospCode, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return dt;
    }

    public string FillBrowseDetails(string refno, string[] fnArr, TextBox[] fileremarks, int Hid)
    {
        string StrArray = "";
        objPreAuthDAL = new PreAuthDAL();
        try
        {

            StrArray = objPreAuthDAL.FillBrowseDetails(refno, fnArr, fileremarks, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objPreAuthDAL != null)
            {
                objPreAuthDAL = null;
            }
        }
        return StrArray;
    }

    public string[] GetPPNInt()
    {
        string[] tpacode = { "UHCTPA", "DEMOTPA", "MEDIBNG" };
        return tpacode;
    }
    #endregion

    public DataTable FillHospitalSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillHospitalSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2, calender3, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string TPAResponseNew(string entitycode, string authno, string payerremarks, string iscopayment, string copaymenttype, string ddl, string appAmt, string appinwords, string userID, string rrent, string dfee, string others, string main, string totalAmt, string refno, string Dispensary, string AdvisedBy, string Claimno, string FileNo, string ICUCap, string AsstSurgeonCAP, string AnesthesiaCAP, string expenCAP, string medicine, string icharge, string SurgeonChargesCAP, string OTPackageCAP, string DurationCAP, string CopayPercent, string HidAbsValue, string copayremarks, string pisEnable_flag, string polno, string treatmentplan, string roomtype_tpa, string icd10_tpa, string inscomp_code, string cghszone, bool isfound, string strIsPackageBuffer, double COMMTAPPAMOUNT, string userrole, string verifyFirstPreauthSubmit, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string trnDate, string jsonPmjayNew)
    {
        string Reffno = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            Reffno=objPreAuthDAL.TPAResponseNew(entitycode, authno, payerremarks, iscopayment, copaymenttype, ddl, appAmt, appinwords, userID, rrent, dfee, others, main, totalAmt, refno, Dispensary, AdvisedBy, Claimno, FileNo, ICUCap, AsstSurgeonCAP, AnesthesiaCAP, expenCAP, medicine, icharge, SurgeonChargesCAP, OTPackageCAP, DurationCAP, CopayPercent, HidAbsValue, copayremarks, pisEnable_flag, polno, treatmentplan, roomtype_tpa, icd10_tpa, inscomp_code, cghszone, isfound, strIsPackageBuffer, COMMTAPPAMOUNT, userrole, verifyFirstPreauthSubmit, PmJayTranBO, jsonPmjay, trnDate, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return Reffno;
    }

    public DataTable GetPreAuthResponseAmount(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPreAuthResponseAmount(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPatientName(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPatientName(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    public DataTable PreauthLiasonOfficerInfo(string refno, bool IsEmergency)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.PreauthLiasonOfficerInfo(refno, IsEmergency);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void UpdateDischargeDate(string refno, DateTime ExpdateSurgery)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateDischargeDate(refno, ExpdateSurgery);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateUploadMedicalFiles(string refno, string filename)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.updateUploadMedicalFiles(refno, filename);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #region PreathFinalDischargeDate
    public void InsertPreauthFinalDischargeDate(string refno, string DischargeDate, string CreatedBy, string userrole)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertPreauthFinalDischargeDate(refno, DischargeDate, CreatedBy, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillPreauthFinalDDateGrid(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.FillPreauthFinalDDateGrid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable checkOTNotesUploadStatus(string refno)
    {
        DataTable dt = null;

        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.checkOTNotesUploadStatus(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    #endregion

    public void InsertUploadOTNotesFile(string refno, int hid, string filename, string createdBy, DateTime createdOn)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertUploadOTNotesFile(refno, hid, filename, createdBy, createdOn);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void InsertUploadDischargeNotesFile(string refno, int hid, string filename, string createdBy, DateTime createdOn)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertUploadDischargeNotesFile(refno, hid, filename, createdBy, createdOn);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetUploadOtNotesData(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.GetUploadOtNotesData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable GetUploadDischargeNotes(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.GetUploadDischargeNotes(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public int GetUploadOTNotesMaxHid(string refno)
    {
        int hid;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            hid = objPreAuthDAL.GetUploadOTNotesMaxHid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }
    public int GetUploadDischargeMaxHid(string refno)
    {
        int hid;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            hid = objPreAuthDAL.GetUploadDischargeMaxHid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public DataTable FillPreauthEarlierRefno(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.FillPreauthEarlierRefno(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable FillEarlierRelatedPreauthData(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.FillEarlierRelatedPreauthData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void UpdatePreauthBrowserHistoryFiles(String updateQuery, String updateHistQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks, string hid)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refNo, filerow, fnArr, fileremarks, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetMemberPreauthOnlineAccess(string policyno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetMemberPreauthOnlineAccess(policyno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public Boolean isPayerCoordinatorInfo(string refno)
    {
        Boolean isPayerCoordinator = false;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            isPayerCoordinator = objPreAuthDAL.isPayerCoordinatorInfo(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return isPayerCoordinator;
    }

    public string CancelPreauthCMO(string refno, decimal appamt, string userid, string remarks, string preauthstatus, string entitycode, string jsonPmjay, string tranDate, string jsonPmjayNew)
    {
        string referrNo = string.Empty;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            referrNo=objPreAuthDAL.CancelPreauthCMO(refno, appamt, userid, remarks, preauthstatus, entitycode, jsonPmjay, tranDate, jsonPmjayNew);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return referrNo;
    }

    public void GetTreatingDoctor(string entitycode)
    {
        DataTable dt = new DataTable();
        PreAuthDAL objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = objPreAuthDAL.GetTreatingDoctor(entitycode);
            string cachekey = entitycode + "EnableTreatingDoctor";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public DataTable fillpackagegridview(string tpacode, string packagename)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.fillpackagegridview(tpacode, packagename);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void SavePackagePrePostOperative(string reff_no, string packagename, DataTable dtpackage)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.SavePackagePrePostOperative(reff_no, packagename, dtpackage);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public void SavePackageRerequestPrePostOperative(string reff_no, string hid, string packagename, DataTable dtpackage)
    {
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            objPreAuthDAL.SavePackageRerequestPrePostOperative(reff_no, hid, packagename, dtpackage);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public DataTable GetPrePostOperativeCharges(string reff_no, string hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetPrePostOperativeCharges(reff_no, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetReRequestPrePostOperativeCharges(string reff_no, string hid, string packagename)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetReRequestPrePostOperativeCharges(reff_no, hid, packagename);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable fillcategory(string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.fillcategory(tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    /*---------------Delibrate Lockin for TN CMCHISTN------------------*/

    #region Lock
    public DataTable CheckLockEnable(string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objPreAuthDAL = new PreAuthDAL();
            dtTable = objPreAuthDAL.CheckLockEnable(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void InsertLockDetails(string refno, string entitycode, string lockedBy, string lockedRemarks, string processtype, string btnType)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertLockDetails(refno, entitycode, lockedBy, lockedRemarks, processtype, btnType);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void upadteLockDetails(string refno, string UnlockedBy, string UnlockedRemarks)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.upadteLockDetails(refno, UnlockedBy, UnlockedRemarks);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable CheckLock(string entitycode, string SrchStr, string btnType)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.CheckLock(entitycode, SrchStr, btnType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public int ChkMaxHid(string refno)
    {
        int hid = 0;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            hid = objPreAuthDAL.ChkMaxHid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public DataTable CheckRefNoExists(string Refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.CheckRefNoExists(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public DataTable CheckRefNoExistsDC(string Refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.CheckRefNoExistsDC(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable RefNoExists(string Refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.RefNoExists(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable CaseWithHeldExists(string Refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.CaseWithHeldExists(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable CaseWithHeldHistory(string Refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.CaseWithHeldHistory(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string CheckEftFileExists(string Refno)
    {
        string EftFile = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            EftFile = objPreAuthDAL.CheckEftFileExists(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return EftFile;
    }
    public string CheckEftFileExistsDC(string Refno)
    {
        string EftFile = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            EftFile = objPreAuthDAL.CheckEftFileExistsDC(Refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return EftFile;
    }

    #endregion

    #region PreathFFollowUp

    public void InsertPreauthfollowUpDetails(string refno, string DischargeDate, string advice, string CreatedBy)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertPreauthfollowUpDetails(refno, DischargeDate, advice, CreatedBy);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable PreauthfollowUpGrid(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.PreauthfollowUpGrid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    //public DataTable checkOTNotesUploadStatus(string refno)
    //{
    //    DataTable dt = null;

    //    try
    //    {
    //        objPreAuthDAL = new PreAuthDAL();
    //        dt = objPreAuthDAL.checkOTNotesUploadStatus(refno);
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    return dt;
    //}

    #endregion

    #region Senior
    public void UpdateSeniorValidatorDetails(string userid, string valRemarks, string status, string refno, string hid, string cancellationType)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateSeniorValidatorDetails(userid, valRemarks, status, refno, hid, cancellationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateSeniorResponseValidatorDetails(string preauth_status, string userid, string refno, string hid)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateSeniorResponseValidatorDetails(preauth_status, userid, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion

    public DataTable BalanceSumInsuredWithBuffer(string entitycode, string refno, string strRcardno, string strURN, string PolicyId, string ModuleType, string isMemberEnabled, string userrole)
    {
        DataTable dt = new DataTable();
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            if (strRcardno.Contains("\\"))
            {
                strRcardno = strRcardno.Replace("\\", "");
            }
            if (strRcardno.Contains("/"))
            {
                strRcardno = strRcardno.Replace("/", "");
            }
            if (strRcardno.Contains(" "))
            {
                strRcardno = strRcardno.Replace(" ", "");
            }
            if (strRcardno.Contains("-"))
            {
                strRcardno = strRcardno.Replace("-", "");
            }

            if (strURN.Contains("\\"))
            {
                strURN = strURN.Replace("\\", "");
            }
            if (strURN.Contains("/"))
            {
                strURN = strURN.Replace("/", "");
            }
            if (strURN.Contains(" "))
            {
                strURN = strURN.Replace(" ", "");
            }
            if (strURN.Contains("-"))
            {
                strURN = strURN.Replace("-", "");
            }
            dt = objPreAuthDAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, ModuleType, isMemberEnabled, userrole);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public string DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
    {
        string[] strSumValue = new string[2];
        string strTotalAppAmount = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            double TotalRcardAppAmount = 0;
            double TotalURNAppAmount = 0;
            double RcardPolicySum = 0;
            double URNPolicySum = 0;

            double TotalAppAmount = 0;
            double PolicySum = 0;

            if (strRcardno.Contains("\\"))
            {
                strRcardno = strRcardno.Replace("\\", "");
            }
            if (strRcardno.Contains("/"))
            {
                strRcardno = strRcardno.Replace("/", "");
            }
            if (strRcardno.Contains(" "))
            {
                strRcardno = strRcardno.Replace(" ", "");
            }
            if (strRcardno.Contains("-"))
            {
                strRcardno = strRcardno.Replace("-", "");
            }

            if (strURN.Contains("\\"))
            {
                strURN = strURN.Replace("\\", "");
            }
            if (strURN.Contains("/"))
            {
                strURN = strURN.Replace("/", "");
            }
            if (strURN.Contains(" "))
            {
                strURN = strURN.Replace(" ", "");
            }
            if (strURN.Contains("-"))
            {
                strURN = strURN.Replace("-", "");
            }

            strSumValue = objPreAuthDAL.DisplayBalanceSumInsured(entitycode, strRcardno, strURN);

            string strTotalRcardAppAmount = strSumValue[0];
            string strTotalURNAppAmount = strSumValue[1];
            string strRcardPolicySum = strSumValue[2];
            string strURNPolicySum = strSumValue[3];


            if (Double.TryParse(strTotalRcardAppAmount, out TotalRcardAppAmount))
            {
                TotalRcardAppAmount = Convert.ToDouble(strTotalRcardAppAmount);
            }
            if (Double.TryParse(strTotalURNAppAmount, out TotalURNAppAmount))
            {
                TotalURNAppAmount = Convert.ToDouble(strTotalURNAppAmount);
            }

            if (Double.TryParse(strRcardPolicySum, out RcardPolicySum))
            {
                RcardPolicySum = Convert.ToDouble(strRcardPolicySum);
            }
            if (Double.TryParse(strURNPolicySum, out RcardPolicySum))
            {
                URNPolicySum = Convert.ToDouble(strURNPolicySum);
            }


            if (TotalRcardAppAmount > TotalURNAppAmount)
            {
                TotalAppAmount = TotalRcardAppAmount;
            }
            else
            {
                TotalAppAmount = TotalURNAppAmount;
            }

            if (RcardPolicySum > URNPolicySum)
            {
                PolicySum = RcardPolicySum;
            }
            else
            {
                PolicySum = URNPolicySum;
            }
            if (PolicySum == 0)
            {
                strTotalAppAmount = "Total Claimed Amount is : " + TotalAppAmount;
            }
            else
            {
                strTotalAppAmount = "Remaining Sum Assured is : ";
                strTotalAppAmount = strTotalAppAmount + Convert.ToString(PolicySum - TotalAppAmount);
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return strTotalAppAmount;
    }

public DataTable FillAdvanceSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        objPreAuthDAL = new PreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthDAL.FillAdvanceSearchGridView(hospcode, tablename, status, username, refno, calender1, calender2, calender3, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    //Added By Raj Sharma on 18-10-2013
    //For Committee Approver Amount
    //Get High End Package
    public string getHighEndPackage(string tpacode, string policyID, string refno)
    {  
        string str = "";
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            str = objPreAuthDAL.getHighEndPackage(tpacode, policyID,refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return str;
    }
    //End

    public DataTable GetPreauth_Documents(string REFNO)
    {
        DataTable dtTable = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dtTable = new DataTable();
            dtTable = objPreAuthDAL.GetPreauth_Documents(REFNO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return dtTable;
    }
    public DataTable GetHospital_IP_Update(string tpaCode, string hospCode, string entryDate)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetHospital_IP_Update(tpaCode, hospCode, entryDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public void SaveHospital_IP_Update(string HOSPITAL_IP_ID, string HOSPITAL_IP_DATE, string TPACODE, string HOSPCODE, int NONSCHEME_MALE, int NONSCHEME_FEMALE, string SUBMITTED_BY)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.SaveHospital_IP_Update(HOSPITAL_IP_ID, HOSPITAL_IP_DATE, TPACODE, HOSPCODE, NONSCHEME_MALE, NONSCHEME_FEMALE, SUBMITTED_BY);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public DataTable GenerateMis_Hospital_IP_Update(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_Hospital_IP_Update(TpaCode, FromDate, ToDate, HospCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetNotifiableDisease(string mode, string tpaCode, string hospCode, string entryDate)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetNotifiableDisease(mode, tpaCode, hospCode, entryDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public void SaveNotifiable_Disease_Report(string TPACODE, string HOSPCODE, string REPORT_DATE,  string available, string REPORTING_BY, DataTable dtDisease)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.SaveNotifiable_Disease_Report(TPACODE, HOSPCODE, REPORT_DATE, available,  REPORTING_BY, dtDisease);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public string SaveNotifiable_Disease_Patient(NotifiableDiseasePatientBO objNDPatientBO, string refnoPrefix)
    {
        string refid = string.Empty;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            refid= objPreAuthDAL.SaveNotifiable_Disease_Patient(objNDPatientBO, refnoPrefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return refid;
    }

    public void SaveNotifiable_DiseaseDraftFiles(NotifiableDiseasePatientBO objHighEndBO, string refno)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.SaveNotifiable_DiseaseDraftFiles(objHighEndBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
    }

    public DataTable GetNotifiableDiseasePatient(string tpaCode, string hospCode, string reportDate)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetNotifiableDiseasePatient(tpaCode, hospCode, reportDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetNotifiableDiseasePatient(string refno, string hid)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GetNotifiableDiseasePatient(refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GenerateMis_NotifiableDisease(string TpaCode, string FromDate, string ToDate, string HospCode, string diseaseId)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_NotifiableDisease(TpaCode, FromDate, ToDate, HospCode, diseaseId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GenerateMis_NotifiableDiseaseHosp(string TpaCode, string FromDate, string ToDate, string HospCode, string available, string dataSubmitted)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_NotifiableDiseaseHosp(TpaCode, FromDate, ToDate, HospCode, available, dataSubmitted);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public int SumAssuredExhausted(string Urnno, string entitycode)
    {
        int IsExhausted = 0;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            IsExhausted = objPreAuthDAL.SumAssuredExhausted(Urnno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return IsExhausted;
    }

    public string Trigger_Validation(string triggerType, string module, string userrole, string entitycode, string refno, string procedure, string urnNo, string rationCard, string hospCode)
    {
        string triggerMsg = string.Empty;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            triggerMsg = objPreAuthDAL.Trigger_Validation(triggerType, module, userrole, entitycode, refno, procedure, urnNo, rationCard, hospCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return triggerMsg;
    }

    public DataTable GenerateMis_TreatmentType(string TpaCode, string HospCode)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_TreatmentType(TpaCode, HospCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GenerateMis_MultiSpeciality(string TpaCode, string FromDate, string ToDate, string HospCode, string pkg_CategoryId)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_MultiSpeciality(TpaCode, FromDate, ToDate, HospCode, pkg_CategoryId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GenerateMis_FollowupDate(string TpaCode, string FromDate, string ToDate, string HospCode, string procedureName)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_FollowupDate(TpaCode, FromDate, ToDate, HospCode, procedureName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataSet getPreviousClaims(string entitycode, string urnNo, string cardNo)
    {
        DataSet ds = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            ds = new DataSet();
            ds = objPreAuthDAL.getPreviousClaims(entitycode, urnNo, cardNo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return ds;
    }

    public DataTable GenerateMis_UnsentDraft(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GenerateMis_UnsentDraft(TpaCode, FromDate, ToDate, HospCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public void UpdateInsertINOUT_PATIENTDETAILS(string ENTRY_DATE, string HOSPCODE, string IPADMITTED, string IPDISCHARGED, string OPADMITTED, string OPDISCHARGED, string TPACODE, string SUBMIT_BY)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.UpdateInsertINOUT_PATIENTDETAILS(ENTRY_DATE,HOSPCODE,IPADMITTED,IPDISCHARGED,OPADMITTED,OPDISCHARGED,TPACODE,SUBMIT_BY);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GePatientInOutSum(string entitycode, string entitytype, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GePatientInOutSum(entitycode, entitytype, FromDate, ToDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GePatientInOutDetails(string entitycode, string entitytype, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GePatientInOutDetails(entitycode, entitytype, FromDate, ToDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GePatientInOutInbox(string entitycode, string entitytype, int NoofDays)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.GePatientInOutInbox(entitycode, entitytype, NoofDays);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillSuspiciousGrid(string refno)
    {
        DataTable dt = null;
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            dt = objPreAuthDAL.FillSuspiciousGrid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public void InsertSuspicious(SuspiciousBO BO, string userrole)
    {
        try
        {
            objPreAuthDAL = new PreAuthDAL();
            objPreAuthDAL.InsertSuspicious(BO, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable get_LO_Cancelled_Mis(string module, string entitycode, string refnoPrefix, string refno, string userrole, string userid)
    {
        DataTable dt = new DataTable();
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = objPreAuthDAL.get_LO_Cancelled_Mis(module, entitycode, refnoPrefix, refno, userrole, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    public DataTable GetHISPatientDetails(string refno)
    {
        DataTable dt = new DataTable();
        objPreAuthDAL = new PreAuthDAL();
        try
        {
           //  dt = objPreAuthDAL.GetHISPatientDetails(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    public DataTable HISINFOSUBMITTEDDATA(string refno)
    {
        DataTable dt = new DataTable();
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            dt = objPreAuthDAL.HISINFOSUBMITTEDDATA(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return dt;
    }
    public string GetHISfilename(string refno)
    {
        string hisfilename = string.Empty;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
            hisfilename = objPreAuthDAL.GetHISfilename(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return hisfilename;
    }
    public int GetUpdateRefNoHISCount(string refno)
    {
        int Count = 0;
        objPreAuthDAL = new PreAuthDAL();
        try
        {
           // Count = objPreAuthDAL.GetUpdateRefNoHISCount(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreAuthDAL = null;
        }
        return Count;
    }
}
