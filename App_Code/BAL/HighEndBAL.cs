using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for HighEndBAL
/// </summary>
public class HighEndBAL         
{
    HighEndDAL objHighEndDAL = null;
	public HighEndBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable getHighEndPackagesByHospCode(string payercode, string providercode, string meetingHeldAtNo)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.getHighEndPackagesByHospCode(payercode, providercode, meetingHeldAtNo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public void getHighEndPackages(string payercode, string providercode)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.getHighEndPackages(payercode, providercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetUsersByUserRole(string entitycode, string userrole)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetUsersByUserRole(entitycode, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable getMeetingHeldAt(string refno)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.getMeetingHeldAt(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEndPackages(string mode, string entitycode, string refno)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEndPackages(mode, entitycode, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable getHighEndLastHistory(string refno)
    {
        DataTable dt = new DataTable();
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.getHighEndLastHistory(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public string SaveHighEndDraft(HighEndDraftBO objHighEndBO, string refnoPrefix)
    {
        string refid = string.Empty;
        try
        {
            objHighEndDAL = new HighEndDAL();
            refid = objHighEndDAL.SaveHighEndDraft(objHighEndBO, refnoPrefix);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return refid;
    }


    public void SaveHighEndInvestigation(string refno, string hid, DataTable dtInvestigation)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndInvestigation(refno, hid, dtInvestigation);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public void SaveHighEndDraftFiles(HighEndDraftBO objHighEndBO, string refno)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndDraftFiles(objHighEndBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }


    //public void SaveHighEndByValidator(string refno, string hid, string userid, string valRemarks)
    //{
    //    try
    //    {
    //        objHighEndDAL = new HighEndDAL();
    //        objHighEndDAL.SaveHighEndByValidator(refno, hid, userid, valRemarks);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        objHighEndDAL = null;
    //    }
    //}

    public void SaveHighEndByUserRole(string userrole, string userid, string status, string remarks, Int64 appAmount, HighEndDraftBO objHighEndDraftBO, string diagnosis)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndByUserRole(userrole, userid, status, remarks, appAmount, objHighEndDraftBO, diagnosis);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetHighEndInbox(Int16 noofdays, string entitycode, string userrole, string BtnType, string hospcode, string tpazone, string refno, string status, string userid)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEndInbox(noofdays, entitycode, userrole, BtnType, hospcode, tpazone, refno, status, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEndCorpusAmount(Int16 noofdays,  string entitycode, string userrole, string BtnType, string hospcode, string tpazone, string refno, string package, string userid)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEndCorpusAmount(noofdays, entitycode,  userrole, BtnType, hospcode, tpazone, refno, package, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEndInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEndInboxSearch(entitycode, userrole,  refno, name, urnno, cardno, tpaZone, hospCode, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEndCorpusAmountInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string package)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEndCorpusAmountInboxSearch(entitycode, userrole, refno, name, urnno, cardno, tpaZone, hospCode, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataSet GetHighEndDisplay(string refNo, string hid)
    {
        DataSet ds = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            ds = objHighEndDAL.GetHighEndDisplay(refNo, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return ds;
    }


    public DataTable GetPackageInvestigation(string entitycode, string patient_type, string procedure, string refno, string hid)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetPackageInvestigation(entitycode, patient_type, procedure, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }


    public string SaveHighEnd_Committee_Meeting(string tpaCode, string meetingdate, string meetingHeldAt, string submitBy, DataTable dtProc, string refno, string refnoprefix)
    {
        string refid = "";
        try
        {
            objHighEndDAL = new HighEndDAL();
            refid=objHighEndDAL.SaveHighEnd_Committee_Meeting(tpaCode, meetingdate, meetingHeldAt, submitBy, dtProc, refno, refnoprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return refid;
    }


    public DataTable GetAllHighEndPackages(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetAllHighEndPackages(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEnd_MeetingInbox(string inboxType, Int16 noofdays, string entitycode, string userrole, string userid, string BtnType, string package)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_MeetingInbox(inboxType,noofdays, entitycode, userrole, userid, BtnType, package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEnd_MeetingInboxSearch(string inboxType, string entitycode, string userrole, string userid, string package, string meetingDate, string meetingHeldAt)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_MeetingInboxSearch(inboxType,entitycode, userrole, userid, package, meetingDate, meetingHeldAt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEnd_MeetingList(string meetingId, string reportType, string pdApprovedDate, string userrole, string userid, string entitycode, string hospcode)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_MeetingList(meetingId, reportType, pdApprovedDate, userrole, userid, entitycode, hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public void SaveHighEnd_Meeting_Patient_Approve(string TPACODE, string USERROLE, string SUBMITTED_BY, DataTable dtProc)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEnd_Meeting_Patient_Approve(TPACODE, USERROLE, SUBMITTED_BY, dtProc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetHighEnd_LetterFormat(string entitycode, string letterType, string meetingId, string hospCode)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_LetterFormat(entitycode, letterType, meetingId, hospCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public void SaveHighEnd_Meeting_Letter(string userrole, HighEndMeetingBO objMeetingBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEnd_Meeting_Letter(userrole, objMeetingBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetMeetingHeldAt(string payercode, string meetingDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetMeetingHeldAt(payercode, meetingDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetMeeting_HeldAt(string entitycode, string committeeDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetMeeting_HeldAt(entitycode, committeeDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public void SaveHighEnd_Meeting_HeldAt(string mode, string MeetingHeldId,  string entitycode, string committeeDate, string heldAt, string submitBy)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEnd_Meeting_HeldAt(mode, MeetingHeldId, entitycode, committeeDate, heldAt, submitBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetPackageInvestigationSetting(string entitycode, string procedure)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetPackageInvestigationSetting(entitycode, procedure);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GetHighEnd_Followup_Inbox(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string claimStatus)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_Followup_Inbox(hospCode, userrole, btnType, tpaCode, refNo, patientName, claimStatus);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }


    public string SaveHighEndFollowup(HighEndFollowupBO objHighEndBO, string refnoPrefix, DataTable dtFiles)
    {
        string refid = string.Empty;
        try
        {
            objHighEndDAL = new HighEndDAL();
            refid = objHighEndDAL.SaveHighEndFollowup(objHighEndBO, refnoPrefix, dtFiles);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return refid;
    }

    public void SaveHighEndFollowupFiles(HighEndFollowupBO objHighEndFollowupBO, string refno)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndFollowupFiles(objHighEndFollowupBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataSet GetHighEndFollowupDisplay(string refNo, string hid)
    {
        DataSet ds = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            ds = objHighEndDAL.GetHighEndFollowupDisplay(refNo, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return ds;
    }


    public DataSet GetHighEndCorpusDisplay(string refNo, string hid)
    {
        DataSet ds = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            ds = objHighEndDAL.GetHighEndCorpusDisplay(refNo, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return ds;
    }

    public ListItem[] GetUiicPMStatus()
    {
        ListItem[] LiDisType = new ListItem[3];
        LiDisType[0] = new ListItem("Select Status", "0");
        LiDisType[1] = new ListItem("Document Pending");
        LiDisType[2] = new ListItem("Document InOrder");
        return LiDisType;
    }

    public ListItem[] GetDcmoStatus()
    {
        ListItem[] LiDisType = new ListItem[3];
        LiDisType[0] = new ListItem("Select Status", "0");
        LiDisType[1] = new ListItem("Yes");
        LiDisType[2] = new ListItem("No");
        return LiDisType;
    }

    public ListItem[] GetMOStatus()
    {
        ListItem[] LiDisType = new ListItem[2];
        LiDisType[0] = new ListItem("Select Status", "0");
        LiDisType[1] = new ListItem("Approved");
        return LiDisType;
    }

    public void SaveHighEndFollowupByUiicPM(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndFollowupByUiicPM(userrole, objHighEndFollowupBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }


    public void SaveHighEndCorpusByMO(HighEndCorpusBO objHighEndCorpusBO, string userrole )
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndCorpusByMO(objHighEndCorpusBO, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public void SaveHighEndFollowupByDCMO(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndFollowupByDCMO(userrole, objHighEndFollowupBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public void SaveHighEndFollowupByMO(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEndFollowupByMO(userrole, objHighEndFollowupBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GenerateHighEndFollowup_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GenerateHighEndFollowup_Mis(userrole,TpaCode, HospCode, FromDate, ToDate);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GenerateHighEndcorpus_Mis(string userrole, string TpaCode,  string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GenerateHighEndcorpus_Mis(userrole, TpaCode,FromDate, ToDate);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }
    public void SaveHighEnd_LetterTemplate(string userrole, HighEndMeetingBO objMeetingBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighEnd_LetterTemplate(userrole, objMeetingBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable GetHighEnd_LetterTemplate(string entitycode, string letterType, string package)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GetHighEnd_LetterTemplate(entitycode, letterType, package);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GenerateHighEnd_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GenerateHighEnd_Mis(userrole, TpaCode, HospCode, FromDate, ToDate);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable isHighEndExists(string PAYERCODE, string PR_TPAID, string PATIENT_NAME, string REFNO, string meetingDate)
    {
        objHighEndDAL = new HighEndDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHighEndDAL.isHighEndExists(PAYERCODE, PR_TPAID, PATIENT_NAME, REFNO, meetingDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable GenerateHighEndPackageClaims_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        DataTable dt = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            dt = objHighEndDAL.GenerateHighEndPackageClaims_Mis(userrole, TpaCode, HospCode, FromDate, ToDate);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable getHighEndDMOEmailID(string tpaCode)
    {
        objHighEndDAL = new HighEndDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHighEndDAL.getHighEndDMOEmailID(tpaCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataTable getHighEndInvestigationSettings(string tpaCode,DataTable dtProc)
    {
        objHighEndDAL = new HighEndDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHighEndDAL.getHighEndInvestigationSettings(tpaCode, dtProc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public DataSet GetHighendSetting_Investigation(string entitycode, string package)
    {
        DataSet ds = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            ds = objHighEndDAL.GetHighendSetting_Investigation(entitycode, package);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return ds;
    }

    public void AddHighendSetting_Investigation(string userrole, HighEndInvestigationBO objMeetingBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.AddHighendSetting_Investigation(userrole, objMeetingBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public void UpdateHighendSetting_Investigation(string entitycode, string userid, DataTable dtInvestigation)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.UpdateHighendSetting_Investigation(entitycode, userid, dtInvestigation);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public void SaveHighendSetting_Investigation(string userrole, HighEndInvestigationSettingBO objMeetingBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighendSetting_Investigation(userrole, objMeetingBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataSet GetHighendSetting_Followup(string entitycode, string package)
    {
        DataSet ds = null;
        try
        {
            objHighEndDAL = new HighEndDAL();
            ds = objHighEndDAL.GetHighendSetting_Followup(entitycode, package);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return ds;
    }

    public void SaveHighendSetting_Followup(string userrole, HighEndFollowupSettingBO objMeetingBO)
    {
        try
        {
            objHighEndDAL = new HighEndDAL();
            objHighEndDAL.SaveHighendSetting_Followup(userrole, objMeetingBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
    }

    public DataTable get_highEndNoFiles(string module, string entitycode, string refnoPrefix, string refno, string eftFileId, string userrole, string userid)
    {
        DataTable dt = new DataTable();
        objHighEndDAL = new HighEndDAL();
        try
        {
            dt = objHighEndDAL.get_highEndNoFiles(module, entitycode, refnoPrefix, refno, eftFileId, userrole, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return dt;
    }

    public bool delete_highendDraft(string module, string entitycode, string refno, string historyid)
    {
        bool flag = false;
        objHighEndDAL = new HighEndDAL();
        try
        {
            flag = objHighEndDAL.delete_highendDraft(module, entitycode, refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return flag;
    }

    public bool move_highendDraftFiles(string module, string entitycode, string refno, string historyid_from, string historyid_to)
    {
        bool flag = false;
        objHighEndDAL = new HighEndDAL();
        try
        {
            flag = objHighEndDAL.move_highendDraftFiles(module, entitycode, refno, historyid_from, historyid_to);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return flag;
    }

    public bool create_highendDraftFiles(string module, string entitycode, string refno, string hid, string procedure)
    {
        bool flag = false;
        objHighEndDAL = new HighEndDAL();
        try
        {
            flag = objHighEndDAL.create_highendDraftFiles(module, entitycode, refno, hid, procedure);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHighEndDAL = null;
        }
        return flag;
    }
}