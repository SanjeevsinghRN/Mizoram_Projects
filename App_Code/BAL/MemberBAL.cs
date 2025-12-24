using System;
using System.Data;
using System.Data.OleDb;

public class MemberBAL
{
    #region PRIVATE FIELDS
    MemberDAL objMembDAL = new MemberDAL();
    #endregion

    #region PUBLIC METHODS
    public MemberBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable selectMemberDetails(String condquery, String entitycode, String entitytype, String searchKey, String zone)
    {
        try
        {
            DataTable dtMemb = objMembDAL.fillMemberDetails(condquery, entitycode, entitytype, searchKey, zone);
            return dtMemb;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillAdvanceMemberDeatails(String condquery, String entitycode, string URNno, string RationCardNo, string MembName, string Gender, string Mobile, string District, string Village, string Taluk, string Pin )
    {
        try
        {
            DataTable dtMemb = objMembDAL.FillAdvanceMemberDeatails(condquery, entitycode, URNno, RationCardNo, MembName, Gender, Mobile, District, Village, Taluk, Pin);
            return dtMemb;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable selectMemberSMS(String entitycode)
    {
        try
        {
            entitycode = entitycode.ToUpper();
            DataTable dtMemb = objMembDAL.selectSms(entitycode);
            return dtMemb;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable SMSReminderCache(String entitycode)
    {
        try
        {
            entitycode = entitycode.ToUpper();
            DataTable dtMemb = objMembDAL.SMSReminderCache(entitycode);
            return dtMemb;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void selectMemberSMSReader(String entitycode)
    {
        try
        {
            objMembDAL.selectSMSReader(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void insertUpdateSmsReminder(String entitycode, string strQry)
    {
        try
        {
            objMembDAL.insertUpdateSmsReminder(entitycode, strQry);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateMembDismis(Payer_MembdemographicBO objPmBO)
    {
        try
        {
            objMembDAL.updateMembDismis(objPmBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable fillMemberDetails(string memberid, string entitycode)
    {
        DataTable dtMemb = null;
        try
        {
            dtMemb = new DataTable();
            dtMemb = objMembDAL.fillMemberDetailsInfo(memberid, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtMemb;
    }

    public DataTable SelectPolicyMemberTabData(string policyNo, string entitycode)
    {
        DataTable dtMemb = null;
        try
        {
            dtMemb = new DataTable();
            dtMemb = objMembDAL.SelectPolicyMemberTabData(policyNo, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtMemb;
    }

    public void InsertMemberStatusAuditTrail(string memberid, string loginstatus, string remarks, string entryisby)
    {
        try
        {
            objMembDAL.InsertMemberStatusAuditTrail(memberid, loginstatus, remarks, entryisby);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UpdatePolicyMemberTabData(string policyno, string entitycode)
    {
        objMembDAL.UpdatePolicyMemberTabData(policyno, entitycode);
    }

    public DataTable FillMemberDeatails(string memberid)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            dtTable = objMembDAL.fillMembers(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void memberDemogrphicUpdate(Payer_MembdemographicBO objPmBO, MemberDetailsBo objMemberDetailsBo)
    {
        try
        {
            objMembDAL.memberDemogrphicUpdate(objPmBO, objMemberDetailsBo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UpdateMemberDemogStatus(string memberid, string status)
    {
        try
        {
            objMembDAL.UpdateMemberDemogStatus(memberid, status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void updateMemberPhoto(string memberid, string memberPhoto)
    {
        try
        {
            objMembDAL.updateMemberPhoto(memberid, memberPhoto);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillMemberMedicalDeatails(string memberid)
    {
        DataTable MembDt = new DataTable();
        try
        {
            MembDt = objMembDAL.FillMemberMedicalDeatails(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return MembDt;
    }

    public void PayerMemberMedicalUpdates(PayerMembMedicalBO objMedicalBO)
    {
        try
        {
            objMembDAL.PayerMemberMedicalUpdates(objMedicalBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void PayerNomineeDepentUpdate(PayerMembNomineeBO objNomineeBO, int flag)
    {
        try
        {
            objMembDAL.PayerNomineeDepentUpdate(objNomineeBO, flag);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillNominee(string memberid)
    {
        DataTable dt = null;

        try
        {
            dt = objMembDAL.FillNominee(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void PayerNomineeDepentUpdate(PayerMembDependantBO objDependBO, int flag)
    {
        try
        {
            objMembDAL.PayerNomineeDepentUpdate(objDependBO, flag);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillDependants(string memberid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objMembDAL.FillDependants(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable getPolicyMembers(string policyno, string entitycode)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.getPolicyMembers(policyno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillGroupMemData(string memberid)
    {
        DataTable dt = null;

        try
        {
            memberid = memberid.ToUpper();
            dt = new DataTable();
            dt = objMembDAL.FillGroupMemData(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;

    }

    public void NewMemberInsert(Payer_MembdemographicBO objMembdemoBO, PayerMembPolicyBO objMembPolBO, PayerMembDependantBO objMembDepBO, PayerMembMedicalBO objMedicalBO, PayerMembNomineeBO objNomineeBO, PolicyMemberPremiumBO objPremiumBO, MemberDetailsBo objMemberDetailsBo)
    {
        try
        {
            objMembDAL.NewMemberInsert(objMembdemoBO, objMembPolBO, objMembDepBO, objMedicalBO, objNomineeBO, objPremiumBO, objMemberDetailsBo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void PayerMembMedicalFile(string FileNameStr, string RemarkStr, string memberid)
    {
        try
        {
            objMembDAL.PayerMembMedicalFile(FileNameStr, RemarkStr, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillMemberDemographicMedicalDeatails(string memberid)
    {
        DataTable MembDt = null;
        try
        {
            MembDt = new DataTable();
            MembDt = objMembDAL.FillMemberDeatails(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return MembDt;
    }

    public DataTable GenerateRelationMIS(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable dtTable = new DataTable();
        try
        {
            dtTable = objMembDAL.GenerateRelationMIS(entitycode, entitytype, Age1, Age2, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, InsCode, AgentCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable GenerateRetailMIS(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable dtTable = new DataTable();
        try
        {
            dtTable = objMembDAL.GenerateRetailMIS(entitycode, entitytype, Age1, Age2, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, InsCode, AgentCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable GetMemberDetails(String MemberID, String EntityCode)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GetMemberDetails(MemberID, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GetReRequestMemberDetails(String RefNo, String EntityCode)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GetReRequestMemberDetails(RefNo, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public String GetEmployeeName(String PolicyNo)
    {
        String EmpName = String.Empty;

        try
        {
            EmpName = objMembDAL.GetEmployeeName(PolicyNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return EmpName;
    }

    public DataTable GetPatientHistory(string refno, string historyid)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.GetPatientHistory(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string[] CalculateSumAssured(string policy, string memberid, string entitycode, string submittime)
    {
        try
        {
            string[] retvalue1 = objMembDAL.CalculateSumAssured(policy, memberid, entitycode, submittime);
            return retvalue1;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public string PolicyMemberCardData(string policyno, string entitycode)
    {
        string memmberids = "";
        try
        {
            memmberids = objMembDAL.PolicyMemberCardData(policyno, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return memmberids;

    }

    public string GetMemberName(string memberId)
    {
        string strMemberId = null;
        try
        {
            strMemberId = objMembDAL.GetMemberName(memberId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return strMemberId;
    }

    public DataTable GetMemberPrintCardData(string memberid, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.GetMemberPrintCardData(memberid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #region PEDSTATISTICSMIS
    public DataTable GeneratePEDMemberMIS(string sqlmain, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2, int ddlGenderIndex, int ddlAgeIndex)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDMemberMIS(sqlmain, EntityCode, Gender, FromDate, ToDate, age1, age2, ddlGenderIndex, ddlAgeIndex);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDPatientMIS(string sqlmain, string EntityType, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2, int ddlGenderIndex, int ddlAgeIndex)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDPatientMIS(sqlmain, EntityType, EntityCode, Gender, FromDate, ToDate, age1, age2, ddlGenderIndex, ddlAgeIndex);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDPatientMIS1(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDPatientMIS1(condition, condition1, dateQuery, EntityCode, Gender, FromDate, ToDate, age1, age2);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDPatientMIS2(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDPatientMIS2(condition, condition1, dateQuery, EntityCode, Gender, FromDate, ToDate, age1, age2);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDPatientMIS3(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDPatientMIS3(condition, condition1, dateQuery, EntityCode, Gender, FromDate, ToDate, age1, age2);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDPatient(string pedname)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDPatient(pedname);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable GeneratePEDMember(string pedname)
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objMembDAL.GeneratePEDMember(pedname);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    #endregion

    public DataTable FillMemberReImbursementDetails(string memberId, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.FillMemberReImbursementDetails(memberId, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillPolicyMemberInfo(string policyno)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.FillPolicyMemberInfo(policyno);
        }
        catch (Exception)
        {
            throw;
        }
        return dt;
    }
    public DataTable FillMemberOnlineAccess(string memberid, string policyno, string dob, string tpacode)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.FillMemberOnlineAccess(memberid, policyno, dob, tpacode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpadteCardPrintDate(string memberid, string userid)
    {
        try
        {
            objMembDAL.UpadteCardPrintDate(memberid, userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void InsertPayerECardTrail(string memberid, string userid, string tpacode, string trialtype)
    {
        try
        {
            objMembDAL.InsertPayerECardTrail(memberid, userid, tpacode, trialtype);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable SelectMemberInfoSMS(string memberid)
    {
        DataTable dt = null;
        try
        {
            dt = objMembDAL.SelectMemberInfoSMS(memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void UpdateMemberdemographicSMS(string userid, string memberid)
    {
        try
        {
            objMembDAL.UpdateMemberdemographicSMS(userid, memberid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UpadteQR_Image(string memberid, string QrImage)
    {
        try
        {
            objMembDAL.UpadteQR_Image(memberid, QrImage);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    public int getDependentCountByCount(string urn)
    {
        int cnt = 0;
        try
        {
            cnt = objMembDAL.getDependentCountByCount(urn);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return cnt;
    }
    public void InsertPayerECard(string urnNo,string entitycode)
    {
        try
        {
            objMembDAL.InsertPayerECard(urnNo, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion
}
