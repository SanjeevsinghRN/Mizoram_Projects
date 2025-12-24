using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;

public class MemberDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLConn2"].ConnectionString);
    double dblVal = 0;
    #endregion

    #region PUBLIC METHODS
    public MemberDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable fillMemberDetails(String condquery, String entitycode, String entitytype, String searchKey, String zone)
    {
        long result;
        DataTable MembDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        String strQry = "";
        try
        {
            switch (entitytype)
            {
                case "I":
                    strQry = " SELECT * FROM(SELECT ab.*,floor(bc.TOTALCLAIMAMT)CLAIMAMT FROM (SELECT a.ENTITYCODE,a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,tpaname,INSCOMPname,a.BRANCHZONE,a.AGENTNAME,d.POLICYNAME POLICYTYPE,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS,b.POLICYNO,a.APPLICANTNAME_V FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY d,MASTERTPA e WHERE b.POLICYTYPE=d.POLICYID AND a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=e.TPACODE AND b.INSCOMPCODE=? ) ab LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO bc ON(ab.POLICYNO=bc.POLICYNO AND ab.ENTITYCODE=bc.ENTITYCODE)) aa where memberid is not null " + condquery + "  ORDER BY MEMBERNAME ASC  ";
                    break;
                case "T":
                    //strQry = "  SELECT * FROM(SELECT ab.*,floor(bc.TOTALCLAIMAMT) CLAIMAMT FROM (SELECT a.ENTITYCODE,a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,tpaname,INSCOMPname,a.BRANCHZONE,a.AGENTNAME,d.POLICYNAME POLICYTYPE,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS ,b.POLICYNO,a.APPLICANTNAME_V FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b ,PAYER_POLICY d,MASTERTPA e WHERE b.POLICYTYPE=d.POLICYID AND a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=e.TPACODE AND a.ENTITYCODE=?  ) ab LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO bc ON(ab.POLICYNO=bc.POLICYNO AND ab.ENTITYCODE=bc.ENTITYCODE)) aa where memberid is not null " + condquery + "  ORDER BY MEMBERNAME ASC  ";
                    strQry = @" SELECT * FROM
                                 (
	                                SELECT ab.*,floor(bc.TOTALCLAIMAMT) CLAIMAMT FROM 
		                                (
			                                SELECT a.ENTITYCODE,a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,tpaname,INSCOMPname,a.BRANCHZONE,a.AGENTNAME
			                                ,'' POLICYTYPE,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS ,b.POLICYNO,a.APPLICANTNAME_V 
			                                FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b ,MASTERTPA e 
			                                WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=e.TPACODE AND a.ENTITYCODE=? 
			                                ) ab LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO bc ON(ab.POLICYNO=bc.POLICYNO AND ab.ENTITYCODE=bc.ENTITYCODE)
                                 ) aa where memberid is not null  
                                 and (  POLICYNO =? )   ORDER BY MEMBERNAME ASC  ";
                    break;
            }
            MembDt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);

            cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
            if (Int64.TryParse(searchKey, out result))
            {
                cmd.Parameters.AddWithValue("@param1", searchKey);
                cmd.Parameters.AddWithValue("@param2", searchKey);
                //cmd.Parameters.AddWithValue("@param3", searchKey);
            }
            else
            {
                //cmd.Parameters.AddWithValue("@param1", searchKey);
                //cmd.Parameters.AddWithValue("@param2", searchKey);
                cmd.Parameters.AddWithValue("@param3", searchKey);
            }
            if (zone != "")
            {
                cmd.Parameters.AddWithValue("@branchZone", zone);
            }
            if (strQry.Length > 10)
            {
                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(MembDt);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable FillAdvanceMemberDeatails(String condquery, String entitycode, string URNno, string RationCardNo, string MembName, string Gender, string Mobile, string District, string Village, string Taluk, string Pin)
    {
        long result;
        DataTable MembDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        String strQry = "";
        try
        {
//            strQry = @" SELECT * FROM
//                         (
//                            SELECT ab.*,floor(bc.TOTALCLAIMAMT) CLAIMAMT FROM 
//                            (
//                                SELECT a.ENTITYCODE,a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,tpaname,INSCOMPname,a.BRANCHZONE,a.AGENTNAME
//                                ,'' POLICYTYPE,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS ,b.POLICYNO,a.APPLICANTNAME_V 
//                                FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b ,MASTERTPA e 
//                                WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=e.TPACODE AND a.ENTITYCODE=?" + condquery +
//                           @"  ) ab LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO bc ON(ab.POLICYNO=bc.POLICYNO AND ab.ENTITYCODE=bc.ENTITYCODE)
//                         ) aa where memberid is not null  ";
            strQry = @" SELECT * FROM
                                     (
                                            SELECT a.ENTITYCODE,a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,tpaname,INSCOMPname,a.BRANCHZONE,a.AGENTNAME
                                            ,'' POLICYTYPE,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS ,b.POLICYNO,a.APPLICANTNAME_V 
                                            FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b ,MASTERTPA e 
                                            WHERE a.MEMBERID=b.MEMBERID  AND a.ENTITYCODE=e.TPACODE AND a.ENTITYCODE=?" + condquery + " ) aa where memberid is not null  ";

            MembDt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);

            cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
            if (URNno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@URNno", URNno);
            }
            if (RationCardNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@RationCardNo", RationCardNo);
            }

            if (MembName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MembName",  "%" + MembName + "%");
            }

            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Gender", Gender);
            }

            if (Mobile.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Mobile", Mobile);
            }

            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@District", District);
            }

            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Village", Village);
            }

            if (Taluk.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Taluk", Taluk);
            }

            if (Pin.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Pin", Pin);
            }
            if (strQry.Length > 10)
            {
                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(MembDt);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable SMSReminderCache(String entitycode)
    {
        DataTable dtMob = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dtMob = new DataTable();
            conn.Open();
            string strQry = "select CONVERT(VARCHAR(10),SMSDATE,103) from PAYER_SMSREMINDER where UPPER(ENTITYCODE) = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtMob);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtMob;
    }

    public DataTable selectSms(String entitycode)
    {
        DataTable dtMob = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dtMob = new DataTable();
            string strQry = "SELECT MEMB_MOB,PREM_DUEDATE,PREM_DATE,POLICYNO,POLICYPREMIUM,SUBSTRING(PREM_DUEDATE,((LEN(PREM_AMT)-LEN(REPLACE(PREM_AMT,'|',''))+1)*11)+1,10) NEXTDUEDATE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_MEMBPREMIUM c WHERE a.MEMBERID=b.MEMBERID AND b.MEMBERID=c.MEMBERID AND a.MEMBERID=c.MEMBERID AND UPPER(a.ENTITYCODE)=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtMob);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtMob;
    }

    public void selectSMSReader(String entitycode)
    {
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        string strQry = string.Empty;
        try
        {
            strQry = "select * from PAYER_SMSREMINDER where entitycode=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                strQry = "UPDATE PAYER_SMSREMINDER set SMSDATE=GETDATE() where entitycode=?";
                this.insertUpdateSmsReminder(entitycode, strQry);
            }
            else
            {
                strQry = "INSERT INTO PAYER_SMSREMINDER(SMSDATE,entitycode) values(GETDATE(),?)";
                this.insertUpdateSmsReminder(entitycode, strQry);
            }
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
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public void insertUpdateSmsReminder(String entitycode, string strQry)
    {
        OleDbCommand cmd = null;
        try
        {
            conn.Open();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void updateMembDismis(Payer_MembdemographicBO objPmgBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "UPDATE PAYER_MEMBDEMOGRAPHIC SET EN_DIS_REM=?,EN_DIS_BY=?,STATUS=?,EN_DIS_DATE=GETDATE() where UPPER(MEMBERID)=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vEN_DIS_REM", objPmgBO.EN_DIS_REM);
            cmd.Parameters.AddWithValue("@vEN_DIS_BY", objPmgBO.EN_DIS_BY);
            cmd.Parameters.AddWithValue("@vSTATUS", objPmgBO.STATUS);
            cmd.Parameters.AddWithValue("@vMEMBERID", objPmgBO.MEMBERID.ToUpper());
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable fillMemberDetailsInfo(string memberid, string entitycode)
    {
        DataTable MembDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {

            //string strQry = " SELECT a.MEMBERID,a.FATHER,a.MEMB_PHOTO,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,a.BRANCHZONE,CONVERT(VARCHAR(10),a.DOB,103) DOB,a.GENDER,(a.IDCARD_TYPE +'-'+ a.IDCARD_NO)IDCARD_TYPE,a.AGENTNAME,c.POLICYNAME,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS,b.POLICY_SDATE,b.FIRST_PREMDATE,b.POLICYNO,SUMASSURED,TOTALCLAIMAMT, REMAMT, ISNULL(MEMBERIDS,0)MEMBERIDS, CLAIMEDAMT,ISNULL(PREAUTH,0)PREAUTH,ISNULL(PREAUTHOPEN,0)PREAUTHOPEN,ISNULL(TOTALPREAUTH,0)TOTALPREAUTH,ISNULL(TOTALPREAUTHOPEN,0)TOTALPREAUTHOPEN,ISNULL(CLAIM,0)CLAIM,ISNULL(CLAIMOPEN,0)CLAIMOPEN,ISNULL(TOTALCLAIM,0)TOTALCLAIM,ISNULL(TOTALCLAIMOPEN,0)TOTALCLAIMOPEN,ISNULL(REIMBURSE,0)REIMBURSE,ISNULL(REIMBURSEOPEN,0)REIMBURSEOPEN,ISNULL(TOTALREIMBURSE,0)TOTALREIMBURSE,ISNULL(TOTALREIMBURSEOPEN,0)TOTALREIMBURSEOPEN,d.UPDATETIME,FAMILYTYPE,a.CARDTYPE,ISNULL(TOTALASKAMT,0) TOTALASKAMT,ISNULL(ASKAMT,0) ASKAMT ,e.INSCOMPNAME,NPS_NO,f.GRADE,CORPORATE,a.APPLICANTNAME_V,a.ADDRESS1_V, a.AADHARNO, a.GRP_MEMB_CNT , a.BOARDNAME, a.EID, a.DEPENDANTS_NO, a.IS_SPECAIL_ENROLMENT, a.EID, a.OTHERS FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_POLICY c, PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO d ON(b.POLICYNO=d.POLICYNO AND d.ENTITYCODE=?) LEFT OUTER JOIN MASTERINSURANCECOMPANY e ON(e.INSCOMPCODE=b.INSCOMPCODE) LEFT OUTER JOIN PAYER_GRADE_MST f ON(f.GRADEID=d.GRADE) WHERE b.POLICYTYPE=c.POLICYID  AND a.MEMBERID=b.MEMBERID AND a.MEMBERID=?";
            string strQry = @" SELECT a.MEMBERID,a.FATHER,a.MEMB_PHOTO,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,a.BRANCHZONE,CONVERT(VARCHAR(10),a.DOB,103) DOB
	                             ,a.GENDER,(a.IDCARD_TYPE +'-'+ a.IDCARD_NO)IDCARD_TYPE,a.AGENTNAME,'' POLICYNAME,b.POLICYPREMIUM,b.POLSUM_ASSURED,a.STATUS,b.POLICY_SDATE
	                             ,b.FIRST_PREMDATE,b.POLICYNO
	                             ,SUMASSURED,TOTALCLAIMAMT, REMAMT, ISNULL(MEMBERIDS,0)MEMBERIDS, CLAIMEDAMT,ISNULL(PREAUTH,0)PREAUTH,ISNULL(PREAUTHOPEN,0)PREAUTHOPEN
	                             ,ISNULL(TOTALPREAUTH,0)TOTALPREAUTH,ISNULL(TOTALPREAUTHOPEN,0)TOTALPREAUTHOPEN,ISNULL(CLAIM,0)CLAIM,ISNULL(CLAIMOPEN,0)CLAIMOPEN
	                             ,ISNULL(TOTALCLAIM,0)TOTALCLAIM,ISNULL(TOTALCLAIMOPEN,0)TOTALCLAIMOPEN,ISNULL(REIMBURSE,0)REIMBURSE,ISNULL(REIMBURSEOPEN,0)REIMBURSEOPEN
	                             ,ISNULL(TOTALREIMBURSE,0)TOTALREIMBURSE,ISNULL(TOTALREIMBURSEOPEN,0)TOTALREIMBURSEOPEN,d.UPDATETIME,FAMILYTYPE,a.CARDTYPE
	                             ,ISNULL(TOTALASKAMT,0) TOTALASKAMT,ISNULL(ASKAMT,0) ASKAMT ,e.INSCOMPNAME,NPS_NO,f.GRADE,CORPORATE,a.APPLICANTNAME_V,a.ADDRESS1_V
	                             , a.AADHARNO, a.GRP_MEMB_CNT , a.BOARDNAME, a.EID, a.DEPENDANTS_NO, a.IS_SPECAIL_ENROLMENT, a.EID, a.OTHERS 
                             FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b 
                             LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO d ON(b.POLICYNO=d.POLICYNO AND d.ENTITYCODE=?) 
                             LEFT OUTER JOIN MASTERINSURANCECOMPANY e ON(e.INSCOMPCODE=b.INSCOMPCODE) 
                             LEFT OUTER JOIN PAYER_GRADE_MST f ON(f.GRADEID=d.GRADE) WHERE a.MEMBERID=b.MEMBERID AND a.MEMBERID=?";
            MembDt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable SelectPolicyMemberTabData(string policyNo, string entitycode)
    {
        DataTable MembDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "SELECT SUM (CASECNT) FROM (SELECT COUNT(a.REFNO) CASECNT FROM PATIENTINFODETAILS a,PAYER_MEMEBRPOLICY_INFO c WHERE a.PR_POLNO=c.POLICYNO AND c.UPDATETIME<a.DATETIME_NEW AND a.PR_POLNO=? UNION ALL SELECT COUNT(a.REFNO) CASECNT FROM PATIENTINFODETAILS a,HOSPDETAILS b,PAYER_MEMEBRPOLICY_INFO c WHERE a.REFNO=b.REFNO AND a.PR_POLNO=c.POLICYNO AND c.UPDATETIME<b.CLAIMSUBTIME AND a.PR_POLNO=? UNION ALL SELECT COUNT(a.REFNO) CASECNT FROM CLAIM_REIMBURSE a,PAYER_MEMEBRPOLICY_INFO c WHERE a.PR_POLNO=c.POLICYNO AND c.UPDATETIME<a.DATETIME1 AND a.PR_POLNO=? UNION ALL SELECT CASE WHEN COUNT(POLICYNO)=0 THEN 1 ELSE 0 END CASECNT FROM PAYER_MEMEBRPOLICY_INFO WHERE (UPDATETIME IS NOT NULL) AND ENTITYCODE=? AND POLICYNO=? ) AA";
        try
        {
            MembDt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyNo);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return MembDt;
    }

    public void InsertMemberStatusAuditTrail(string memberid, string loginstatus, string remarks, string entryisby)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "INSERT INTO MEMBERSTATUS_AUDITTRAIL(MEMBERID,ACTION,REMARKS,ENTRYBY,ENTRYDATE) VALUES(?,?,?,?,GETDATE())";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            cmd.Parameters.AddWithValue("@vACTION", loginstatus);
            cmd.Parameters.AddWithValue("@vREMARKS", remarks);
            cmd.Parameters.AddWithValue("@vENTRYBY", entryisby);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void UpdatePolicyMemberTabData(string policyNo, string entitycode)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Payer_Membpolicydata_Tabupdate";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPOLICYNO", policyNo);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable fillMembers(string memberid)
    {
        DataTable dtTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "SELECT a.*,CONVERT(VARCHAR(10),DOB,103) DOB1,v.VILLAGE_CODE FROM PAYER_MEMBDEMOGRAPHIC a left outer join MASTERVILLAGETYPE v on v.VILLAGENAME = a.MEMB_VILLAGE where MEMBERID=? ";
        try
        {
            dtTable = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vMemberId", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public void memberDemogrphicUpdate(Payer_MembdemographicBO objPaMdBO, MemberDetailsBo objMemberDetailsBo)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "PayermemberDemographic_update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vMEMBERID", objPaMdBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vMEMBERNAME", objPaMdBO.MemberName);
            cmd.Parameters.AddWithValue("@vENTTITYCODE", objPaMdBO.entitycode);
            cmd.Parameters.AddWithValue("@vBRANCHCODE", objPaMdBO.BranchCode);

            cmd.Parameters.AddWithValue("@vBRANCHNAME", objPaMdBO.BranchName);
            cmd.Parameters.AddWithValue("@vBRANCHZONE", objPaMdBO.BranchZone);
            cmd.Parameters.AddWithValue("@vAGENTCODE", objPaMdBO.AgentCode);
            cmd.Parameters.AddWithValue("@vAGENTNAME", objPaMdBO.AgentName);

            cmd.Parameters.AddWithValue("@vAGENT_MOB", objPaMdBO.AgentMob);
            cmd.Parameters.AddWithValue("@vMEMB_MOB", objPaMdBO.MembMob);
            cmd.Parameters.AddWithValue("@vAGE", objPaMdBO.Age);
            cmd.Parameters.AddWithValue("@vDOB", objPaMdBO.Dob);

            cmd.Parameters.AddWithValue("@vGENDER", objPaMdBO.Gender);
            cmd.Parameters.AddWithValue("@vIDCARD_TYPE", objPaMdBO.IdCardType);
            cmd.Parameters.AddWithValue("@vIDCARD_NO", objPaMdBO.IdCardNo);
            cmd.Parameters.AddWithValue("@vMARITALSTATAUS", objPaMdBO.MaritalStatus);

            cmd.Parameters.AddWithValue("@vADDRESS", objPaMdBO.Address);
            cmd.Parameters.AddWithValue("@vCITY", objPaMdBO.City);
            if (objPaMdBO.Pincode != 0)
            {
                cmd.Parameters.AddWithValue("@vPINCODE", objPaMdBO.Pincode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPINCODE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vSTATE", objPaMdBO.State);

            cmd.Parameters.AddWithValue("@vCOUNTRY", objPaMdBO.Country);
            cmd.Parameters.AddWithValue("@vPHONE", objPaMdBO.Phone);
            cmd.Parameters.AddWithValue("@vFAX", objPaMdBO.Fax);
            cmd.Parameters.AddWithValue("@vEMAIL", objPaMdBO.Email);

            cmd.Parameters.AddWithValue("@vWEBSITE", objPaMdBO.WebSite);
            cmd.Parameters.AddWithValue("@vCREATEBY", objPaMdBO.CreatedBy);
            cmd.Parameters.AddWithValue("@vMEMB_BANK", objPaMdBO.MembBank);
            cmd.Parameters.AddWithValue("@vBANK_CITY", objPaMdBO.BankCity);

            cmd.Parameters.AddWithValue("@vBANK_MICR", objPaMdBO.BankMicr);
            cmd.Parameters.AddWithValue("@vMEMB_ACCNO", objPaMdBO.MembAccno);
            cmd.Parameters.AddWithValue("@vFATHER", objPaMdBO.Father);
            cmd.Parameters.AddWithValue("@vMOTHER", objPaMdBO.Mother);

            cmd.Parameters.AddWithValue("@vHUSBAND", objPaMdBO.Husband);
            cmd.Parameters.AddWithValue("@vvillage", objPaMdBO.Village);
            cmd.Parameters.AddWithValue("@vdistrict", objPaMdBO.District);

            cmd.Parameters.AddWithValue("@vAADHARNO", objMemberDetailsBo.AADHARNO);
            cmd.Parameters.AddWithValue("@vBOARDNAME", objMemberDetailsBo.BOARDNAME);
            cmd.Parameters.AddWithValue("@vTALUK", objMemberDetailsBo.TALUK);
            cmd.Parameters.AddWithValue("@VIS_VALIDATED_AADHAR", objMemberDetailsBo.IS_VALIDATED_AADHAR);
            cmd.Parameters.AddWithValue("@vAPPLICANTNAME_V", objMemberDetailsBo.APPLICANTNAME_V);
            cmd.Parameters.AddWithValue("@vADDRESS1_V", objMemberDetailsBo.ADDRESS1_V);

            cmd.Parameters.AddWithValue("@vEID", objMemberDetailsBo.EID);
            cmd.Parameters.AddWithValue("@vOTHERS", objMemberDetailsBo.OTHERS);
            cmd.Parameters.AddWithValue("@vIS_SPECIAL", objMemberDetailsBo.IS_SPECIAL);

            cmd.Parameters.AddWithValue("@vRELATIONID_EMP", objPaMdBO.RELATIONID_EMP);
            cmd.Parameters.AddWithValue("@vRELATION_EMP", objPaMdBO.RELATION_EMP);
            cmd.Parameters.AddWithValue("@vISPRIMARY", objPaMdBO.ISPRIMARY);

            cmd.Parameters.AddWithValue("@vDistrictCode", objMemberDetailsBo.District_Code);
            cmd.Parameters.AddWithValue("@vTalukId", objMemberDetailsBo.TALUK_Code);
            cmd.Parameters.AddWithValue("@vVillageCode", objMemberDetailsBo.Village_Code);
            if (objMemberDetailsBo.BOARD_CODE.Length == 0)
            {
                cmd.Parameters.AddWithValue("@vBOARD_CODE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vBOARD_CODE", objMemberDetailsBo.BOARD_CODE);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateMemberDemogStatus(string memberid, string status)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "UPDATE PAYER_MEMBDEMOGRAPHIC SET STATUS=? WHERE MEMBERID=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void updateMemberPhoto(string memberid, string memberPhoto)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;        
        try
        {
            string strQry = "UPDATE PAYER_MEMBDEMOGRAPHIC SET MEMB_PHOTO=? WHERE MEMBERID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vMEMB_PHOTO", memberPhoto);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            
            string strQry1 = "UPDATE PAYER_MEMBDEMOGRAPHIC_HIST SET MEMB_PHOTO=? WHERE MEMBERID=? and HID = (select max(h.HID) FROM PAYER_MEMBDEMOGRAPHIC_HIST h WHERE h.MEMBERID = ?)";
            cmd1 = new OleDbCommand(strQry1, conn);
            cmd1.Parameters.AddWithValue("@vMEMB_PHOTO", memberPhoto);
            cmd1.Parameters.AddWithValue("@vMEMBERID", memberid);
            cmd1.Parameters.AddWithValue("@vvMEMBERID", memberid);
            
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillMemberMedicalDeatails(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = new DataTable();
        string strSql = "SELECT *  FROM PAYER_MEMBMEDICAL  WHERE MEMBERID=?";
        try
        {
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public void PayerMemberMedicalUpdates(PayerMembMedicalBO objMedicalBO)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand();
            cmd = conn.CreateCommand();
            cmd.CommandText = "Payermembmedical_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vMEMBERID", objMedicalBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vHT", objMedicalBO.HT);
            cmd.Parameters.AddWithValue("@vDIABETIC", objMedicalBO.DIABETIC);
            cmd.Parameters.AddWithValue("@vHEART", objMedicalBO.HEART);
            cmd.Parameters.AddWithValue("@vCOPD", objMedicalBO.COPD);
            cmd.Parameters.AddWithValue("@vSTD", objMedicalBO.STD);
            cmd.Parameters.AddWithValue("@vASTHMA", objMedicalBO.ASTHMA);
            cmd.Parameters.AddWithValue("@vOTHERDIS", objMedicalBO.OTHERDIS);
            cmd.Parameters.AddWithValue("@vALCOHOLDRUG", objMedicalBO.ALCOHOLDRUG);
            cmd.Parameters.AddWithValue("@vSPECIAL_REM", objMedicalBO.SPECIAL_REM);
            cmd.Parameters.AddWithValue("@vRadEpilepsy", objMedicalBO.EPILEPSY);
            cmd.Parameters.AddWithValue("@vCancer", objMedicalBO.CANCER);
            cmd.Parameters.AddWithValue("@vArthritis", objMedicalBO.ARTHRITIS);
            cmd.Parameters.AddWithValue("@vCONGDISEASE ", objMedicalBO.CONGDISEASE);
            cmd.Parameters.AddWithValue("@vCONSANGMARRIAGE ", objMedicalBO.CONSANGMARRIAGE);
            cmd.Parameters.AddWithValue("@vSmoking ", objMedicalBO.SMOKING);
            cmd.Parameters.AddWithValue("@vBLOODGROUP ", objMedicalBO.BLOODGROUP);
            cmd.Parameters.AddWithValue("@vINDENTIFICATION_MARK", objMedicalBO.INDENTIFICATION_MARK);
            cmd.Parameters.AddWithValue("@vALERGIES_MED", objMedicalBO.ALERGIES_MED);
            cmd.Parameters.AddWithValue("@vALERGIES_ENV", objMedicalBO.ALERGIES_ENV);
            cmd.Parameters.AddWithValue("@vALERGIES_FOOD", objMedicalBO.ALERGIES_FOOD);
            cmd.Parameters.AddWithValue("@vHTDATE", objMedicalBO.HTDATE);
            cmd.Parameters.AddWithValue("@vDIABETICDATE", objMedicalBO.DIABETICDATE);
            cmd.Parameters.AddWithValue("@vHEARTDATE", objMedicalBO.HEARTDATE);
            cmd.Parameters.AddWithValue("@vCOPDDATE", objMedicalBO.COPDDATE);
            cmd.Parameters.AddWithValue("@vSTDDATE", objMedicalBO.STDDATE);
            cmd.Parameters.AddWithValue("@vASTHMADATE", objMedicalBO.ASTHMADATE);
            cmd.Parameters.AddWithValue("@vOTHERDISDATE", objMedicalBO.OTHERDISDATE);
            cmd.Parameters.AddWithValue("@vALCOHOLDRUGDATE", objMedicalBO.ALCOHOLDRUGDATE);
            cmd.Parameters.AddWithValue("@vEPILEPSYDATE", objMedicalBO.EPILEPSYDATE);
            cmd.Parameters.AddWithValue("@vCANCERDATE", objMedicalBO.CANCERDATE);
            cmd.Parameters.AddWithValue("@vARTHRITISDATE", objMedicalBO.ARTHRITISDATE);
            cmd.Parameters.AddWithValue("@vSMOKINGDATE", objMedicalBO.SMOKINGDATE);
            cmd.Parameters.AddWithValue("@vREPORTFILE", objMedicalBO.REPORTFILE);
            cmd.Parameters.AddWithValue("@vFILEREM", objMedicalBO.FILEREM);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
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

    public void PayerNomineeDepentUpdate(PayerMembNomineeBO objNomineeBO, int flag)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Payer_Nom_Dep_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFLAG", flag);
            cmd.Parameters.AddWithValue("@vMEMBERID", objNomineeBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vNAME", objNomineeBO.NOMINEE);
            cmd.Parameters.AddWithValue("@vRELATION", objNomineeBO.NOM_RELATION);
            cmd.Parameters.AddWithValue("@vAGE", objNomineeBO.NOM_AGE);
            cmd.Parameters.AddWithValue("@vIDCARD", objNomineeBO.NOM_IDCARD);
            cmd.Parameters.AddWithValue("@vPHONE", objNomineeBO.NOM_PHONE);
            cmd.Parameters.AddWithValue("@vADDRESS", objNomineeBO.NOM_ADDRESS);
            cmd.Parameters.AddWithValue("@vGUARDIAN", objNomineeBO.NOM_GUARDIAN);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable FillNominee(string memberid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            string strQry = "SELECT NOMINEE,NOM_RELATION,NOM_AGE,NOM_IDCARD,NOM_PHONE,'' ADDRESS,NOM_ADDRESS,NOM_GUARDIAN FROM PAYER_MEMBNOMINEE WHERE MEMBERID=?";
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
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

    public void PayerNomineeDepentUpdate(PayerMembDependantBO objDependBO, int flag)
    {
        OleDbCommand cmd = null;

        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Payer_Nom_Dep_Update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFLAG", flag);
            cmd.Parameters.AddWithValue("@vMEMBERID", objDependBO.MEMBERID);
            cmd.Parameters.AddWithValue("@vNAME", objDependBO.DEPENDANT);
            cmd.Parameters.AddWithValue("@vRELATION", objDependBO.DEP_RELATION);
            cmd.Parameters.AddWithValue("@vAGE", objDependBO.DEP_AGE);
            cmd.Parameters.AddWithValue("@vIDCARD", objDependBO.DEP_IDCARD);
            cmd.Parameters.AddWithValue("@vPHONE", objDependBO.DEP_PHONE);
            cmd.Parameters.AddWithValue("@vADDRESS", objDependBO.DEP_ADDRESS);
            cmd.Parameters.AddWithValue("@vGUARDIAN", objDependBO.DEP_GUARDIAN);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable FillDependants(string memberid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;

        try
        {
            string strQry = "SELECT DEPENDANT,DEP_RELATION,DEP_AGE,DEP_IDCARD,DEP_PHONE,'' ADDRESS,DEP_ADDRESS,DEP_GUARDIAN FROM PAYER_MEMBDEPENDANT WHERE MEMBERID=?";
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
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

    public DataTable getPolicyMembers(string policyno, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("USP_POLICYMEMBERS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@POLICYNO", policyno);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable FillGroupMemData(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            string query = "SELECT APPNO,CONVERT(VARCHAR(10),APPDATE,103) APPDATE,POLICYNO,POLICYPREMIUM,POLICYTYPE,POLSUM_ASSURED,MEMBTYPE,CORPORATE,CONVERT(VARCHAR(10),POLICY_SDATE,103) POLICY_SDATE,CONVERT(VARCHAR(10),POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,CONVERT(VARCHAR(10),FIRST_PREMDATE,103) FIRST_PREMDATE,PREM_FREQUENCY,POLICY_REMARKS,INSCOMPCODE,EMP_NO FROM PAYER_MEMBPOLICY WHERE upper(MEMBERID)=? ";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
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

    public void NewMemberInsert(Payer_MembdemographicBO objMembdemoBO, PayerMembPolicyBO objMembPolBO, PayerMembDependantBO objMembDepBO, PayerMembMedicalBO objMedicalBO, PayerMembNomineeBO objNomineeBO, PolicyMemberPremiumBO objPremiumBO, MemberDetailsBo objMemberDetailsBo)
    {
        OleDbCommand cmd = null;

        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "PAYERMEMBER_INSERT";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@vMEMBERNAME", objMembdemoBO.MemberName);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objMembdemoBO.entitycode);
            cmd.Parameters.AddWithValue("@vINSCOMPCODE", objMembPolBO.INSCOMPCODE);
            cmd.Parameters.AddWithValue("@vINSCOMPNAME", objMembPolBO.INSCOMPNAME);

            cmd.Parameters.AddWithValue("@vEMP_NO", objMembPolBO.EMP_NO);
            cmd.Parameters.AddWithValue("@vRELATIONID_EMP", objMembdemoBO.RELATIONID_EMP);
            cmd.Parameters.AddWithValue("@vRELATION_EMP", objMembdemoBO.RELATION_EMP);
            cmd.Parameters.AddWithValue("@vISPRIMARY", objMembdemoBO.ISPRIMARY);

            cmd.Parameters.AddWithValue("@vBRANCHCODE", objMembdemoBO.BranchCode);
            cmd.Parameters.AddWithValue("@vBRANCHNAME", objMembdemoBO.BranchName);
            cmd.Parameters.AddWithValue("@vBRANCHZONE", objMembdemoBO.BranchZone);
            cmd.Parameters.AddWithValue("@vAGENTCODE", objMembdemoBO.AgentCode);

            cmd.Parameters.AddWithValue("@vAGENTNAME", objMembdemoBO.AgentName);
            if (objMembdemoBO.AgentMob == dblVal)
            {
                cmd.Parameters.AddWithValue("@vAGENT_MOB", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGENT_MOB", objMembdemoBO.AgentMob);
            }
            if (objMembdemoBO.MembMob == dblVal)
            {
                cmd.Parameters.AddWithValue("@vMEMB_MOB", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vMEMB_MOB", objMembdemoBO.MembMob);
            }

            cmd.Parameters.AddWithValue("@vAGE", objMembdemoBO.Age);

            cmd.Parameters.AddWithValue("@vDOB", objMembdemoBO.Dob);
            cmd.Parameters.AddWithValue("@vGENDER", objMembdemoBO.Gender);
            cmd.Parameters.AddWithValue("@vIDCARD_TYPE", objMembdemoBO.IdCardType);
            cmd.Parameters.AddWithValue("@vIDCARD_NO", objMembdemoBO.IdCardNo);

            cmd.Parameters.AddWithValue("@vMARITALSTATAUS", objMembdemoBO.MaritalStatus);
            cmd.Parameters.AddWithValue("@vADDRESS", objMembdemoBO.Address);
            cmd.Parameters.AddWithValue("@vCITY", objMembdemoBO.City);
            if (objMembdemoBO.Pincode == dblVal)
            {
                cmd.Parameters.AddWithValue("@vPINCODE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPINCODE", objMembdemoBO.Pincode);
            }

            cmd.Parameters.AddWithValue("@vSTATE", objMembdemoBO.State);
            cmd.Parameters.AddWithValue("@vCOUNTRY", objMembdemoBO.Country);
            cmd.Parameters.AddWithValue("@vPHONE", objMembdemoBO.Phone);
            cmd.Parameters.AddWithValue("@vFAX", objMembdemoBO.Fax);

            cmd.Parameters.AddWithValue("@vEMAIL", objMembdemoBO.Email);
            cmd.Parameters.AddWithValue("@vWEBSITE", objMembdemoBO.WebSite);
            cmd.Parameters.AddWithValue("@vCREATEBY", objMembdemoBO.CREATEBY);
            cmd.Parameters.AddWithValue("@vAPPNO", objMembPolBO.APPNO);

            cmd.Parameters.AddWithValue("@vAPPDATE", objMembPolBO.APPDATE);
            cmd.Parameters.AddWithValue("@vPOLICYNO", objMembPolBO.POLICYNO);
            if (objMembPolBO.POLICYPREMIUM == dblVal)
            {
                cmd.Parameters.AddWithValue("@vPOLICYPREMIUM", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPOLICYPREMIUM", objMembPolBO.POLICYPREMIUM);
            }
            cmd.Parameters.AddWithValue("@vPOLICYTYPE", objMembPolBO.POLICYTYPE);

            if (objMembPolBO.POLSUMASSURED == dblVal)
            {
                cmd.Parameters.AddWithValue("@vPOLSUM_ASSURED", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPOLSUM_ASSURED", objMembPolBO.POLSUMASSURED);
            }
            cmd.Parameters.AddWithValue("@vMEMBTYPE", objMembPolBO.MEMBTYPE);
            cmd.Parameters.AddWithValue("@vCORPORATE", objMembPolBO.CORPORATE);
            cmd.Parameters.AddWithValue("@vPOLICY_SDATE", objMembPolBO.POLICYSDATE);

            cmd.Parameters.AddWithValue("@vPOLICY_CLOSEDATE", objMembPolBO.POLICYCLOSEDATE);
            cmd.Parameters.AddWithValue("@vFIRST_PREMDATE", objMembPolBO.FIRSTPREMDATE);
            cmd.Parameters.AddWithValue("@vPREM_FREQUENCY", objMembPolBO.PREM_FREQUENCY);
            cmd.Parameters.AddWithValue("@vPOLICY_REMARKS", objMembPolBO.POLICY_REMARKS);

            cmd.Parameters.AddWithValue("@vHT", objMedicalBO.HT);
            cmd.Parameters.AddWithValue("@vDIABETIC", objMedicalBO.DIABETIC);
            cmd.Parameters.AddWithValue("@vHEART", objMedicalBO.HEART);
            cmd.Parameters.AddWithValue("@vCOPD", objMedicalBO.COPD);

            cmd.Parameters.AddWithValue("@vSTD", objMedicalBO.STD);
            cmd.Parameters.AddWithValue("@vASTHMA", objMedicalBO.ASTHMA);
            cmd.Parameters.AddWithValue("@vOTHERDIS", objMedicalBO.OTHERDIS);
            cmd.Parameters.AddWithValue("@vALCOHOLDRUG", objMedicalBO.ALCOHOLDRUG);

            cmd.Parameters.AddWithValue("@vNOMINEE", objNomineeBO.NOMINEE);
            cmd.Parameters.AddWithValue("@vNOM_RELATION", objNomineeBO.NOM_RELATION);
            cmd.Parameters.AddWithValue("@vNOM_AGE", objNomineeBO.NOM_AGE);
            cmd.Parameters.AddWithValue("@vNOM_IDCARD", objNomineeBO.NOM_IDCARD);

            cmd.Parameters.AddWithValue("@vNOM_PHONE", objNomineeBO.NOM_PHONE);
            cmd.Parameters.AddWithValue("@vNOM_ADDRESS", objNomineeBO.NOM_ADDRESS);
            cmd.Parameters.AddWithValue("@vNOM_GUARDIAN", objNomineeBO.NOM_GUARDIAN);
            cmd.Parameters.AddWithValue("@vDEPENDANT", objMembDepBO.DEPENDANT);

            cmd.Parameters.AddWithValue("@vDEP_RELATION", objMembDepBO.DEP_RELATION);
            cmd.Parameters.AddWithValue("@vDEP_AGE", objMembDepBO.DEP_AGE);
            cmd.Parameters.AddWithValue("@vDEP_IDCARD", objMembDepBO.DEP_IDCARD);
            cmd.Parameters.AddWithValue("@vDEP_PHONE", objMembDepBO.DEP_PHONE);

            cmd.Parameters.AddWithValue("@vDEP_ADDRESS", objMembDepBO.DEP_ADDRESS);
            cmd.Parameters.AddWithValue("@vDEP_GUARDIAN", objMembDepBO.DEP_GUARDIAN);
            cmd.Parameters.AddWithValue("@vPREM_DUEDATE", objPremiumBO.PREM_DUEDATE);
            cmd.Parameters.AddWithValue("@vvillage", objMembdemoBO.MEMB_VILLAGE);

            cmd.Parameters.AddWithValue("@vdistrict", objMembdemoBO.MEMB_DISTRICT);
            cmd.Parameters.AddWithValue("@vepilepsy", objMedicalBO.EPILEPSY);
            cmd.Parameters.AddWithValue("@vcancer", objMedicalBO.CANCER);
            cmd.Parameters.AddWithValue("@varthritis", objMedicalBO.ARTHRITIS);

            cmd.Parameters.AddWithValue("@vCONGDISEASE ", objMedicalBO.CONGDISEASE);
            cmd.Parameters.AddWithValue("@vCONSANGMARRIAGE ", objMedicalBO.CONSANGMARRIAGE);
            cmd.Parameters.AddWithValue("@vSmoking", objMedicalBO.SMOKING);
            cmd.Parameters.AddWithValue("@vBLOODGROUP ", objMedicalBO.BLOODGROUP);

            cmd.Parameters.AddWithValue("@vINDENTIFICATION_MARK", objMedicalBO.INDENTIFICATION_MARK);
            cmd.Parameters.AddWithValue("@vALERGIES_MED", objMedicalBO.ALERGIES_MED);
            cmd.Parameters.AddWithValue("@vALERGIES_ENV", objMedicalBO.ALERGIES_ENV);
            cmd.Parameters.AddWithValue("@vALERGIES_FOOD", objMedicalBO.ALERGIES_FOOD);

            cmd.Parameters.AddWithValue("@vHTDATE", objMedicalBO.HTDATE);
            cmd.Parameters.AddWithValue("@vDIABETICDATE", objMedicalBO.DIABETICDATE);
            cmd.Parameters.AddWithValue("@vHEARTDATE", objMedicalBO.HEARTDATE);
            cmd.Parameters.AddWithValue("@vCOPDDATE", objMedicalBO.COPDDATE);

            cmd.Parameters.AddWithValue("@vSTDDATE", objMedicalBO.STDDATE);
            cmd.Parameters.AddWithValue("@vASTHMADATE", objMedicalBO.ASTHMADATE);
            cmd.Parameters.AddWithValue("@vOTHERDISDATE", objMedicalBO.OTHERDISDATE);
            cmd.Parameters.AddWithValue("@vALCOHOLDRUGDATE", objMedicalBO.ALCOHOLDRUGDATE);

            cmd.Parameters.AddWithValue("@vEPILEPSYDATE", objMedicalBO.EPILEPSYDATE);
            cmd.Parameters.AddWithValue("@vCANCERDATE", objMedicalBO.CANCERDATE);
            cmd.Parameters.AddWithValue("@vARTHRITISDATE", objMedicalBO.ARTHRITISDATE);
            cmd.Parameters.AddWithValue("@vSMOKINGDATE", objMedicalBO.SMOKINGDATE);

            cmd.Parameters.AddWithValue("@vAPPLICANTNAME_V", objMemberDetailsBo.APPLICANTNAME_V);
            cmd.Parameters.AddWithValue("@vFATHER", objMemberDetailsBo.FATHER);
            cmd.Parameters.AddWithValue("@vNo_Dependat", objMemberDetailsBo.No_Dependat);
            cmd.Parameters.AddWithValue("@vADDRESS1_V", objMemberDetailsBo.ADDRESS1_V);

            cmd.Parameters.AddWithValue("@vAADHARNO", objMemberDetailsBo.AADHARNO);
            cmd.Parameters.AddWithValue("@vEID", objMemberDetailsBo.EID);
            cmd.Parameters.AddWithValue("@vOTHERS", objMemberDetailsBo.OTHERS);
            cmd.Parameters.AddWithValue("@vIS_SPECIAL", objMemberDetailsBo.IS_SPECIAL);

            cmd.Parameters.AddWithValue("@vBOARDNAME", objMemberDetailsBo.BOARDNAME);
            cmd.Parameters.AddWithValue("@vIS_VALIDATED_AADHAR", objMemberDetailsBo.IS_VALIDATED_AADHAR);
            cmd.Parameters.AddWithValue("@vTALUK", objMemberDetailsBo.TALUK);

            cmd.Parameters.AddWithValue("@vDistrictCode", objMemberDetailsBo.District_Code);
            cmd.Parameters.AddWithValue("@vTalukId", objMemberDetailsBo.TALUK_Code);
            cmd.Parameters.AddWithValue("@vVillageCode", objMemberDetailsBo.Village_Code);
            
            if (objMemberDetailsBo.BOARD_CODE.Length==0)
            {
                cmd.Parameters.AddWithValue("@vBOARD_CODE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vBOARD_CODE", objMemberDetailsBo.BOARD_CODE);
            }

            OleDbParameter MEMBERID = new OleDbParameter("@vMEMBERID", OleDbType.VarChar);
            MEMBERID.Direction = ParameterDirection.InputOutput;
            MEMBERID.Size = 30;
            MEMBERID.Value = objMembdemoBO.MEMBERID;
            cmd.Parameters.Add(MEMBERID);

            OleDbParameter IS_CARD_EXIST = new OleDbParameter("@vIS_CARD_EXIST", OleDbType.Integer);
            IS_CARD_EXIST.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(IS_CARD_EXIST);

            conn.Open();
            cmd.ExecuteNonQuery();
            objMembdemoBO.MEMBERID = MEMBERID.Value.ToString();
            objMemberDetailsBo.IS_CARD_EXIST = Convert.ToInt32(IS_CARD_EXIST.Value);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void PayerMembMedicalFile(string FileNameStr, string RemarkStr, string memberid)
    {
        OleDbCommand UpdateCmd = null;
        OleDbCommand UpdateCmd1 = null;
        try
        {
            string FileQuery = "Update PAYER_MEMBMEDICAL SET REPORTFILE=?,FILEREM=? WHERE MEMBERID=? ";
            UpdateCmd = new OleDbCommand(FileQuery, conn);
            UpdateCmd.Parameters.AddWithValue("@vREPORTFILE", FileNameStr);
            UpdateCmd.Parameters.AddWithValue("@vFILEREM", RemarkStr);
            UpdateCmd.Parameters.AddWithValue("@vMEMBERID", memberid);

            string FileQuery1 = "UPDATE PAYER_MEMBMEDICAL_HIST SET REPORTFILE=?,FILEREM=? WHERE MEMBERID=? ";
            UpdateCmd1 = new OleDbCommand(FileQuery1, conn);
            UpdateCmd1.Parameters.AddWithValue("@vREPORTFILE", FileNameStr);
            UpdateCmd1.Parameters.AddWithValue("@vFILEREM", RemarkStr);
            UpdateCmd1.Parameters.AddWithValue("@vMEMBERID", memberid);

            conn.Open();
            UpdateCmd.ExecuteScalar();
            UpdateCmd1.ExecuteScalar();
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
            if (UpdateCmd != null) UpdateCmd.Dispose();
            if (UpdateCmd1 != null) UpdateCmd1.Dispose();
        }
    }

    public DataTable FillMemberDeatails(string memberid)
    {
        DataTable MembDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            MembDt = new DataTable();
            //string sql = "SELECT *  FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBMEDICAL b  WHERE a.MEMBERID=b.MEMBERID  AND a.MEMBERID=?  ";
            string sql = "SELECT * FROM PAYER_MEMBMEDICAL b  WHERE b.MEMBERID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vmember", memberid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable GenerateRelationMIS(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string condition1 = "";
            string commonquery = "";
            string sqlrelation = "";

            if (BranchZone.Length > 0)
            {
                condition += " AND BRANCHZONE=?";
            }
            if (BranchCode.Length > 0)
            {
                condition += " AND BRANCHCODE=?";
            }
            if (PolicyType.Length > 0)
            {
                condition += " AND POLICYTYPE=?";
            }
            if (Corporate.Length > 0)
            {
                condition += " AND CORPORATE=?";
            }
            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }
            if (status.Length > 0)
            {
                condition += " AND a.STATUS=?";
            }
            if (Village.Length > 0)
            {
                condition += " AND MEMB_VILLAGE=?";
            }
            if (District.Length > 0)
            {
                condition += " AND MEMB_DISTRICT=?";
            }
            if (Gender.Length > 0)
            {
                condition += " AND GENDER =? ";
            }
            if (entitycode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =? ";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =? ";
            }
            if (AgentCode.Length > 0)
            {
                condition += " AND AGENTCODE=?";
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                condition1 += " AND (CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) between ''+?+'' and ''+?+'' ";
            }
            if (FamilyType.Length > 0)
            {
                condition1 += " AND y.familytype=? ";
            }
            if (CardType.Length > 0)
            {
                condition1 += " AND y.cardtype=? ";
            }

            switch (entitytype)
            {
                case "T":

                    sqlrelation = "SELECT RELATION_EMP RELATION,(ActiveMEM + InActiveMEM)TOTAL,ActiveMEM,InActiveMEM FROM(SELECT RELATION_EMP,SUM(cast(ActiveMEM as int)) ActiveMEM,SUM(cast(InActiveMEM as int)) InActiveMEM FROM(SELECT x.*,y.familytype,y.cardtype FROM (SELECT a.MEMBERID,a.MEMBERNAME,RELATIONID_EMP,RELATION_EMP,b.MEMBTYPE,(case a.status when 'Active' then 1 else 0 end)ActiveMEM,(case a.status when'Inactive' then 1 else 0 end)InActiveMEM ,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,convert(varchar ,b.POLICY_CLOSEDATE,103)POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_VILLAGE,MEMB_DISTRICT,GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + " )x  LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON( x.entitycode=y.entitycode AND x.POLICYNO=y.POLICYNO ) WHERE memberid IS NOT NULL  " + condition1 + ") r2 WHERE memberid IS NOT NULL and RELATION_EMP is not null GROUP BY RELATION_EMP)r1  ORDER BY RELATION ";

                    break;
                case "I":
                    sqlrelation = "SELECT RELATION_EMP RELATION,(ActiveMEM + InActiveMEM)TOTAL,ActiveMEM,InActiveMEM FROM(SELECT RELATION_EMP,SUM(cast(ActiveMEM as int)) ActiveMEM,SUM(cast(InActiveMEM as int)) InActiveMEM FROM(SELECT x.*,y.familytype,y.cardtype FROM (SELECT a.MEMBERID,a.MEMBERNAME,RELATIONID_EMP,RELATION_EMP,b.MEMBTYPE,(case a.status when 'Active' then 1 else 0 end)ActiveMEM,(case a.status when'Inactive' then 1 else 0 end)InActiveMEM ,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,INSCOMPCODE,convert(varchar ,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_VILLAGE,MEMB_DISTRICT,GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND INSCOMPCODE=? " + condition + " )x LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON( x.INSCOMPCODE=y.entitycode AND x.POLICYNO=y.POLICYNO ) WHERE memberid IS NOT NULL  " + condition1 + ")r2 WHERE memberid IS NOT NULL and RELATION_EMP is not null GROUP BY RELATION_EMP)r1 ORDER BY RELATION ";
                    break;
            }

            globalDataTable = new DataTable();
            cmd = new OleDbCommand(sqlrelation, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS", status);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT", District);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGENDER", Gender);
            }
            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode", InsCode);
            }
            if (AgentCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vAGENTCODE", AgentCode);
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (FamilyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", FamilyType);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CARDTYPE", CardType);
            }

            adpt = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            adpt.Fill(globalDataTable);
            cmd.CommandTimeout = 600;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable GenerateRetailMIS(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string condition1 = "";
            string sqlrelation = "";

            if (BranchZone.Length > 0)
            {
                condition += " AND BRANCHZONE=?";
            }
            if (BranchCode.Length > 0)
            {
                condition += " AND BRANCHCODE=?";
            }
            if (PolicyType.Length > 0)
            {
                condition += " AND POLICYTYPE=?";
            }
            if (Corporate.Length > 0)
            {
                condition += " AND CORPORATE=?";
            }
            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }
            if (status.Length > 0)
            {
                condition += " AND a.STATUS=?";
            }
            if (Village.Length > 0)
            {
                condition += " AND MEMB_VILLAGE=?";
            }
            if (District.Length > 0)
            {
                condition += " AND MEMB_DISTRICT=?";
            }
            if (Gender.Length > 0)
            {
                condition += " AND GENDER =? ";
            }
            if (entitycode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =? ";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =? ";
            }
            if (AgentCode.Length > 0)
            {
                condition += " AND AGENTCODE=?";
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                condition1 += " AND (CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) between ''+?+'' and ''+?+'' ";
            }
            if (FamilyType.Length > 0)
            {
                condition1 += " AND b.familytype=? ";
            }
            if (CardType.Length > 0)
            {
                condition1 += " AND b.cardtype=? ";
            }
            if (GroupID.Length > 0)
            {
                condition1 += " AND b.GROUPID=?";
            }
            switch (entitytype)
            {
                case "T":
                    sqlrelation = @"SELECT xy.CORPORATE,(Active+Inactive)COUNT, Active active,Inactive inactive,POLICYPREMIUM policypremium, ISNULL(claimamount,'0')claimamt FROM (SELECT CORPORATE,MAX(MEMBERID)MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,ISNULL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,SUM(cast(Active as int))Active,SUM(cast(Inactive as int))Inactive FROM (  SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM( SELECT Branchzone CORPORATE,a.MEMBERID,POLICYNO,entitycode,(case status when 'Active' then POLICYPREMIUM else '0' end)POLICYPREMIUM,(case status when 'Active' then '1' else '0' end)Active,(case status when 'Inactive' then '1' else '0' end)Inactive,GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND membtype='Retail' AND a.ENTITYCODE=? " + condition + " )a LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO )WHERE a.MEMBERID IS NOT NULL " + condition1 + ")r2 GROUP BY CORPORATE)xy  LEFT OUTER JOIN (SELECT SUM(cast(claimamount as int))claimamount,MAX(tpacode) tpacode,BRANCHZONE  FROM ( SELECT a.MEMBERID,ENTITYCODE,BRANCHZONE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND membtype='Retail' AND ENTITYCODE=? " + condition + ") mv LEFT OUTER JOIN ((SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=?  GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  GROUP BY PR_TPAID)r1  GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY BRANCHZONE)yz ON(xy.CORPORATE=yz.BRANCHZONE) ORDER BY corporate ASC ";
                    break;
                case "I":
                    sqlrelation = @"SELECT xy.CORPORATE,(Active+Inactive)COUNT, Active active,Inactive inactive,POLICYPREMIUM policypremium, ISNULL(claimamount,'0')claimamt FROM (SELECT CORPORATE,MAX(MEMBERID)MEMBERID,MAX(POLICYNO)POLICYNO,MAX(entitycode)entitycode,ISNULL(SUM(POLICYPREMIUM),'0')POLICYPREMIUM,SUM(cast(Active as int))Active,SUM(cast(Inactive as int))Inactive FROM (SELECT a.*,b.familytype,b.cardtype,b.groupid,b.groupname FROM(SELECT Branchzone CORPORATE,a.MEMBERID,POLICYNO,entitycode,INSCOMPCODE,(case status when 'Active' then POLICYPREMIUM else '0' end)POLICYPREMIUM,(case status when 'Active' then '1' else '0' end)Active,(case status when 'Inactive' then '1' else '0' end)Inactive,GENDER,AGE,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID  AND membtype='Retail' AND INSCOMPCODE=? " + condition + " )a LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO b ON( a.entitycode=b.entitycode AND a.POLICYNO=b.POLICYNO )WHERE a.MEMBERID IS NOT NULL " + condition1 + ")r2 GROUP BY CORPORATE)xy LEFT OUTER JOIN (SELECT SUM(cast(claimamount as int))claimamount,MAX(tpacode) tpacode,BRANCHZONE  FROM ( SELECT a.MEMBERID,ENTITYCODE,INSCOMPCODE,BRANCHZONE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND membtype='Retail' AND INSCOMPCODE=?   " + condition + ") mv LEFT OUTER JOIN ((SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=?   GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  GROUP BY PR_TPAID)r1  GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY BRANCHZONE )yz ON(xy.CORPORATE=yz.BRANCHZONE) ORDER BY corporate ASC ";
                    break;
            }

            globalDataTable = new DataTable();
            cmd = new OleDbCommand(sqlrelation, conn);
            cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS", status);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT", District);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGENDER", Gender);
            }
            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode", InsCode);
            }
            if (AgentCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vAGENTCODE", AgentCode);
            }

            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (FamilyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", FamilyType);
            }
            if (CardType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CARDTYPE", CardType);
            }
            if (GroupID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGROUPID", GroupID);
            }

            cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE1", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE1", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE1", PolicyType);
            }
            if (Corporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPORATE1", Corporate);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE1", MembType);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS1", status);
            }
            if (Village.Length > 0)
            {
                cmd.Parameters.AddWithValue("@VILLAGE1", Village);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DISTRICT1", District);
            }
            if (Gender.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vGENDER1", Gender);
            }
            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@ventitycode4", entitycode);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode1", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode1", InsCode);
            }
            if (AgentCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vAGENTCODE1", AgentCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode5", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            adpt.Fill(globalDataTable);
            cmd.CommandTimeout = 600;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable GetMemberDetails(String MemberID, String EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = null;

        try
        {
            string sql = "SELECT a.*,b.*,c.*,d.POLICYNAME,e.FAMILYTYPE,e.CARDTYPE,e.INSURANCE, CONVERT(VARCHAR(10), b.POLICY_CLOSEDATE, 103) POLICY_CLOSEDATE1  FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBMEDICAL c,PAYER_POLICY d,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO e ON(e.POLICYNO=b.POLICYNO AND e.ENTITYCODE=?) WHERE b.POLICYTYPE=d.POLICYID AND a.MEMBERID= b.MEMBERID AND a.MEMBERID=c.MEMBERID AND a.ENTITYCODE=? AND a.MEMBERID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            cmd.Parameters.AddWithValue("@vMEMBERID", MemberID);
            adpt = new OleDbDataAdapter(cmd);
            MembDt = new DataTable();
            adpt.Fill(MembDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable GetReRequestMemberDetails(String RefNo, String EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = null;

        try
        {
            string sql = "SELECT a.*,b.*,f.*,c.*,d.*,e.*,c.OTHERS OTHERSHOSP FROM PATIENTINFODETAILS a,PATIENTMEDIDETAIL b,browser f,HOSPDETAILS c,TPADETAILS d LEFT OUTER JOIN PPN_PATADDINFO e ON (d.refno=e.refno) where a.refno=b.refno AND a.refno=c.refno AND a.refno=f.refno AND a.refno=d.refno AND tpacode=? and a.refno =?  ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            cmd.Parameters.AddWithValue("@vrefno", RefNo);
            adpt = new OleDbDataAdapter(cmd);
            MembDt = new DataTable();
            adpt.Fill(MembDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return MembDt;
    }

    public String GetEmployeeName(String PolicyNo)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;
        String EmployeeName = "";

        try
        {
            string query = "SELECT  MEMBERNAME FROM PAYER_MEMBDEMOGRAPHIC D, PAYER_MEMBPOLICY P WHERE  D.MEMBERID = P.MEMBERID AND ISPRIMARY = 'Y' AND P.POLICYNO = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vPOLICYNO", PolicyNo);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                EmployeeName = (Odr["MEMBERNAME"] == DBNull.Value ? "" : Odr["MEMBERNAME"].ToString());
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EmployeeName;
    }

    public string[] CalculateSumAssured(string policy, string memberid, string entitycode, string submittime)
    {


        OleDbDataAdapter da1 = null;
        OleDbCommand cmd1 = null;
        DataTable dt1 = null;
        decimal[] retvalue = new decimal[3] { 0, 0, 0 };
        string[] retvalue1 = new string[6] { "", "0", "0", "0", "0", "0" };
        try
        {
            string strQry = " SELECT c.SUMASSURED,TOTALCLAIMAMT,REMAMT,c.MEMBERIDS, a.policyno,b.STATUS,a.POLICY_SDATE,a.POLICY_CLOSEDATE,TOTALPREAUTHOPEN,TOTALCLAIMOPEN FROM  PAYER_MEMBDEMOGRAPHIC b,PAYER_MEMBPOLICY a,PAYER_MEMEBRPOLICY_INFO c WHERE a.MEMBERID=b.MEMBERID AND b.entitycode=c.entitycode AND c.policyno=a.policyno AND b.entitycode=? AND (c.policyno=? OR b.memberid=?)";
            if (strQry.Length > 10)
            {
                cmd1 = new OleDbCommand(strQry, conn);
                cmd1.Parameters.Add("ventitycode", entitycode);
                cmd1.Parameters.Add("vpolicy", policy);
                cmd1.Parameters.Add("vmemberid", memberid);

                da1 = new OleDbDataAdapter(cmd1);
                dt1 = new DataTable();

                da1.Fill(dt1);
                decimal Pol_SummAssured = 0;
                decimal Rem_Amt = 0;
                decimal total_claimAmt = 0;
                string isvalidmember = "No";

                string status = "";
                string policy_start = "";
                string policy_end = "";
                string preauthopen = "";
                string claimopen = "";

                if (dt1.Rows.Count > 0)
                {
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(0)), out Pol_SummAssured);
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(1)), out total_claimAmt);
                    decimal.TryParse(Convert.ToString(dt1.Rows[0].ItemArray.GetValue(2)), out Rem_Amt);

                    status = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(5));
                    policy_start = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(6));
                    policy_end = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(7));
                    preauthopen = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(8));
                    claimopen = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(9));
                    string[] memberlist = Convert.ToString(dt1.Rows[0].ItemArray.GetValue(3)).Split('|');
                    for (int i = 0; i < memberlist.Length; i++)
                    {
                        if (memberlist[i] == memberid)
                        {
                            if (status == "Active")
                            {
                                CultureInfo objcul = new CultureInfo("ru-RU");
                                DateTime subtime = new DateTime();
                                DateTime polstartdate = new DateTime();
                                DateTime polenddate = new DateTime();

                                //DateTime.TryParse(submittime, out subtime);
                                try
                                {
                                    subtime = DateTime.Parse(submittime, objcul);
                                }
                                catch (Exception ex)
                                {
                                    DateTime.TryParse(submittime, out subtime);
                                }

                                DateTime.TryParse(policy_start, out polstartdate);
                                DateTime.TryParse(policy_end, out polenddate);

                                if (subtime >= polstartdate && subtime <= polenddate.AddDays(1))
                                {
                                    isvalidmember = "Yes" + " - " + "Live";
                                }
                                else
                                {
                                    isvalidmember = "Yes" + " - " + "Expired(" + polenddate.ToString("dd/MM/yyyy") + ")";
                                }
                            }
                            break;
                        }
                    }
                }

                retvalue1[0] = isvalidmember;
                retvalue1[1] = Convert.ToString(Pol_SummAssured);
                retvalue1[2] = Convert.ToString(total_claimAmt);
                retvalue1[3] = Convert.ToString(Pol_SummAssured - total_claimAmt);
                retvalue1[4] = preauthopen;
                retvalue1[5] = claimopen;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd1 != null) cmd1.Dispose();
            if (da1 != null) da1.Dispose();
            if (dt1 != null) dt1.Dispose();
        }
        return retvalue1;
    }

    public string PolicyMemberCardData(string policyno, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string memmberids = "";
        try
        {
            string query = "SELECT MEMBERIDS FROM PAYER_MEMEBRPOLICY_INFO where policyno=?  AND entitycode=? ";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("vpolicy", policyno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                memmberids = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
            }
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
        return memmberids;
    }

    public string GetMemberName(string memberId)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        string strMemberId = null;
        try
        {
            string query = "SELECT MEMBERNAME FROM PAYER_MEMBDEMOGRAPHIC WHERE URN = ?";
            conn.Open();
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@memberId", memberId);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                strMemberId = (dr["MEMBERNAME"] != null ? dr["MEMBERNAME"].ToString() : "");
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strMemberId;
    }

    public DataTable GetMemberPrintCardData(string urnno,string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = null;
        try
        {
            //string sql = "SELECT * FROM (SELECT a.ENTITYCODE,memberid,membername,convert(varchar(10), DOB,103) DOB,FATHER,MEMB_PHOTO,b.LOGO FROM PAYER_MEMBDEMOGRAPHIC a LEFT OUTER JOIN ENTITY_LOGO b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.memberid=?) ab LEFT OUTER JOIN (SELECT TPACODE ENTITYCODE,TPANAME entityname FROM MASTERTPA UNION SELECT INSCOMPCODE ENTITYCODE,INSCOMPNAME entityname FROM MASTERINSURANCECOMPANY) bc ON(ab.ENTITYCODE=bc.ENTITYCODE)";
//            string sql = @"SELECT A.ADDRESS1_V, A.APPLICANTNAME_V, A.MEMB_PHOTO ,B.POLICYNO
//                            , A.QRCODE_NAME, A.MEMB_DISTRICT, A.MEMBERNAME  FROM PAYER_MEMBDEMOGRAPHIC A 
//                            INNER JOIN PAYER_MEMBPOLICY B ON A.MEMBERID=B.MEMBERID
//                            WHERE A.MEMBERID = ? ";
//            string sql = @"SELECT A.ADDRESS1_V, A.APPLICANTNAME_V, A.MEMB_PHOTO ,B.POLICYNO
//                            , A.QRCODE_NAME, A.MEMB_DISTRICT, A.MEMBERNAME, RELATION_EMP, ISNULL( MP.URN, 0) PHOTO_URN
//                            FROM PAYER_MEMBDEMOGRAPHIC A 
//                            INNER JOIN PAYER_MEMBPOLICY B ON A.MEMBERID=B.MEMBERID
//                            Left Outer Join Member_Photo MP On MP.URN = a.URN
//                            WHERE a.URN=? And a.RELATIONID_EMP='M' and a.ENTITYCODE=?";

            string sql = @"SELECT A.ADDRESS1_V, A.APPLICANTNAME_V, A.MEMB_PHOTO ,A.URN POLICYNO
                            , A.QRCODE_NAME, A.MEMB_DISTRICT, A.MEMBERNAME, RELATION_EMP, ISNULL( MP.URN, 0) PHOTO_URN
                            FROM PAYER_MEMBDEMOGRAPHIC A 
                            Left Outer Join Member_Photo MP On MP.URN = a.URN
                            WHERE a.URN=? And a.ISPRIMARY='Y' and a.ENTITYCODE=?";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vurnno", urnno);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            MembDt = new DataTable();
            adpt.Fill(MembDt);
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    #region TPAPREAUTH
    public DataTable GetPatientHistory(string refno, string historyid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string historyQuery = "SELECT a.*,CONVERT(VARCHAR,a.datetime1,113)datetime1,CONVERT(VARCHAR,a.authorizedtime,113)authorizedtime1,b.*,c.CITY,c.POSTCODE,c.REFERAL_TYPE,c.REFERRER_ID,c.REFERRER_REMARKS,CONVERT(VARCHAR(10), c.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(VARCHAR(10), a.EXPECTED_DATE_SURGERY,103)EXPECTED_DATE_SURGERY1,c.IS_CHILD,c.EnrolmentType,c.AADHAR_CARD_NO,c.AadhaarSeeding,t.*,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1,convert(varchar(10),pd.SUBMIT_DATE,103) + ' ' + RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7) DraftSubmit1   FROM  PATIENTINFODETAILS c inner join HOSPDETAILS h on h.REFNO=c.REFNO inner join PREAUTH_DRAFT pd on pd.REFNO=c.REFNO left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=c.EnrolmentType,HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.refno=c.refno AND a.refno=? AND a.historyid=? ";
            cmd = new OleDbCommand(historyQuery, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vhistoryid", historyid);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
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
    #endregion

    #region PEDSTATISTICSMIS
    public DataTable GeneratePEDMemberMIS(string sqlmain, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2, int ddlGenderIndex, int ddlAgeIndex)
    {
        OleDbCommand cmd1 = null;
        string cachekey = "";
        OleDbDataAdapter oda = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        DataTable Dt1 = null;
        try
        {
            oda = new OleDbDataAdapter("SELECT * FROM PEDMASTER ORDER BY PED ", conn);
            dt = new DataTable();
            oda.Fill(dt);
            cmd1 = new OleDbCommand(sqlmain, conn);
            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToString(dr["MEMBERSHIPPED"]).Length > 1)
                {
                    cmd1.Parameters.AddWithValue("ventitycode", EntityCode);
                    if (ddlGenderIndex > 0)
                    {
                        cmd1.Parameters.AddWithValue("@vGender", Gender);
                    }
                    if ((FromDate.Length == 10) && (FromDate.Length == 10))
                    {
                        cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                    }
                    cmd1.Parameters.AddWithValue("ventitycode", EntityCode);
                    if (ddlAgeIndex > 0)
                    {
                        cmd1.Parameters.AddWithValue("@vage1", age1);
                        cmd1.Parameters.AddWithValue("@vage2", age2);
                    }
                }
            }
            Da = new OleDbDataAdapter(cmd1);
            Dt1 = new DataTable();
            Da.Fill(Dt1);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (Da != null) Da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt1;
    }

    public DataTable GeneratePEDPatientMIS(string sqlmain, string entitytype, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2, int ddlGenderIndex, int ddlAgeIndex)
    {
        OleDbCommand cmd1 = null;
        string cachekey = "";
        OleDbDataAdapter oda = null;
        OleDbDataAdapter Da = null;
        DataTable dt = null;
        DataTable Dt1 = null;
        try
        {
            oda = new OleDbDataAdapter("SELECT * FROM PEDMASTER ORDER BY PED ", conn);
            dt = new DataTable();
            oda.Fill(dt);
            cmd1 = new OleDbCommand(sqlmain, conn);
            foreach (DataRow dr in dt.Rows)
            {
                if (Convert.ToString(dr["CLAIMSPED"]).Length > 1)
                {
                    if (entitytype.Equals("H") || entitytype.Equals("T"))
                    {
                        cmd1.Parameters.AddWithValue("ventitycode", EntityCode);
                        if (ddlGenderIndex > 0)
                        {
                            cmd1.Parameters.AddWithValue("@vGender", Gender);
                        }
                        if ((FromDate.Length == 10) && (ToDate.Length == 10))
                        {
                            cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                            cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                        }
                    }
                    else
                    {
                        if (ddlGenderIndex > 0)
                        {
                            cmd1.Parameters.AddWithValue("@vGender", Gender);
                        }
                        if ((FromDate.Length == 10) && (ToDate.Length == 10))
                        {
                            cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                            cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                        }
                    }
                }
            }
            if (ddlAgeIndex > 0)
            {
                cmd1.Parameters.AddWithValue("@vage1", age1);
                cmd1.Parameters.AddWithValue("@vage2", age2);
            }
            Da = new OleDbDataAdapter(cmd1);
            Dt1 = new DataTable();
            Da.Fill(Dt1);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (Da != null) Da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt1;
    }

    public DataTable GeneratePEDPatientMIS1(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT pr_tpa AS tpaname,tpacode,(Male+Female) TOTAL,Male,Female,Billamt,Appamt FROM(SELECT MAX(kz.pr_tpa) pr_tpa,kz.tpacode,SUM(kz.Male) Male,SUM(kz.Female) Female,SUM(CAST(kz.Billamt as int)) Billamt,SUM(CAST(kz.Appamt as int)) Appamt FROM (SELECT az.pr_tpa,az.tpacode,(CASE az.pr_sex WHEN 'Male' THEN 1 ELSE 0 END) Male,(CASE az.pr_sex WHEN 'Female' THEN 1 ELSE 0 END) Female,ISNULL(az.reqamt,0) Billamt,ISNULL(az.appamt,0) Appamt,az.agegroup FROM (SELECT pr_tpa,tpacode,pr_sex,treatmentcost reqamt,TOTALAPPAMOUNT appamt,(CASE WHEN CHARINDEX('Years',pr_age)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='0' THEN '0' END END END) agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND hospcode=? " + condition + "  " + dateQuery + " )az ) kz WHERE  tpacode IS NOT NULL " + condition1 + "  GROUP BY kz.tpacode )de ORDER BY pr_tpa ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            if (Gender != "Select Gender")
            {
                cmd.Parameters.AddWithValue("@gender", Gender);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (IsDate(FromDate, ToDate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (age1.Length > 0 && age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", age1);
                cmd.Parameters.AddWithValue("@vage2", age2);
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable GeneratePEDPatientMIS2(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT hospname as hospname,hospcode,(Male+Female) TOTAL,Male,Female,Billamt,Appamt FROM(SELECT MAX(kj.hospname) hospname,kj.hospcode,SUM(kj.Male) Male,SUM(kj.Female) Female,SUM(CAST(kj.Billamt as int)) Billamt,SUM(CAST(kj.Appamt as int)) Appamt FROM (SELECT az.hospname,az.hospcode,(CASE az.pr_sex WHEN 'Male'THEN 1 ELSE 0 END) Male,(CASE az.pr_sex WHEN 'Female' THEN 1 ELSE 0 END) Female,ISNULL(az.reqamt,0) Billamt,ISNULL(az.appamt,0) Appamt,az.agegroup FROM (SELECT hospname,hospcode,pr_sex,treatmentcost reqamt,TOTALAPPAMOUNT appamt,(CASE WHEN CHARINDEX('Years',pr_age)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='0' THEN '0' END END END) agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND a.tpacode=?  " + condition + "  " + dateQuery + " ) az )kj WHERE  hospcode IS NOT NULL " + condition1 + "  GROUP BY kj.hospcode)de order by hospname ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            if (Gender != "Select Gender")
            {
                cmd.Parameters.AddWithValue("@gender", Gender);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (IsDate(FromDate, ToDate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (age1.Length > 0 && age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", age1);
                cmd.Parameters.AddWithValue("@vage2", age2);
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable GeneratePEDPatientMIS3(string condition, string condition1, string dateQuery, string EntityCode, string Gender, string FromDate, string ToDate, string age1, string age2)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT POLICY_SDATE,(Male + Female) TOTAL,Male,Female,Billamt,Appamt FROM(SELECT POLICY_SDATE,MAX(orderdata) orderdata,SUM(Male) Male,SUM(Female) Female,SUM(ISNULL(POLICYPREMIUM,0)) Billamt,SUM(ISNULL(claimamount,0)) Appamt FROM (SELECT ab.MEMBERID,CONVERT(varchar,ab.POLICY_SDATE,103) POLICY_SDATE ,CONVERT(varchar,ab.POLICY_SDATE,103) orderdata,ab.entitycode,ab.GENDER,ab.Male,ab.Female,ab.POLICYPREMIUM,ab.agegroup,bc.claimamount FROM(SELECT a.MEMBERID,b.POLICY_SDATE,a.entitycode,GENDER,(CASE GENDER WHEN 'Male' THEN 1 ELSE 0 END) Male,(CASE GENDER WHEN 'Female'THEN 1 ELSE 0 END ) Female,POLICYPREMIUM,(CASE WHEN CHARINDEX('Years', age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=?  " + dateQuery + ")ab  LEFT OUTER JOIN(SELECT am.PR_TPAID,ISNULL(SUM(am.claimamount),0)claimamount,MAX(am.tpacode) tpacode FROM(SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)am GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID) WHERE ab.MEMBERID IS NOT NULL " + condition1 + " ) a LEFT OUTER JOIN PAYER_MEMBMEDICAL b ON(a.MEMBERID=b.MEMBERID) where a.MEMBERID is not null " + condition + " GROUP BY POLICY_SDATE )av ORDER BY orderdata DESC ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);

            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (IsDate(FromDate, ToDate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            if (Gender != "Select Gender")
            {
                cmd.Parameters.AddWithValue("@gender", Gender);
            }
            if (age1.Length > 0 && age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", age1);
                cmd.Parameters.AddWithValue("@vage2", age2);
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public static bool IsDate(string calender1, string calender2)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime dt;
        if ((DateTime.TryParse(calender1, culture, DateTimeStyles.None, out dt)) && (DateTime.TryParse(calender2, culture, DateTimeStyles.None, out dt)))
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public DataTable GeneratePEDPatient(string pedname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "select * from pedmaster where claimsped=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vclaimsped", pedname);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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
    public DataTable GeneratePEDMember(string pedname)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "select * from pedmaster where membershipped=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vmembershipped", pedname);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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


    #endregion

    public DataTable FillMemberReImbursementDetails(string memberId, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable MembDt = null;
        try
        {
            MembDt = new DataTable();
            string sql = @"SELECT a.*,b.INSCOMPNAME CORPORATENAME FROM (SELECT a.MEMBERID,MEMBERNAME,MEMB_MOB,BRANCHCODE,BRANCHNAME,BRANCHZONE,
                    AGENTCODE,AGENTNAME,AGE,DOB,GENDER,ADDRESS,CITY,PINCODE,STATE,COUNTRY,PHONE,FAX,EMAIL,MEMB_BANK,BANK_CITY,BANK_MICR,
                    MEMB_ACCNO,MEMB_VILLAGE,RELATIONID_EMP,RELATION_EMP,HT,DIABETIC,HEART,COPD,STD,ASTHMA,OTHERDIS,ALCOHOLDRUG,EPILEPSY,
                    CANCER,ARTHRITIS,SMOKING,CONGDISEASE,CONSANGMARRIAGE,MEM_GENDER,b.POLICYNO,EMP_NO,b.CORPORATE,POLICYNAME,
                    CONVERT(VARCHAR(10),b.POLICY_CLOSEDATE,103) CARDVALIDITY,FAMILYTYPE,CARDTYPE,INSURANCE,ISPRIMARY FROM
                    PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBMEDICAL c ,PAYER_POLICY d, PAYER_MEMBPOLICY b LEFT OUTER JOIN 
                    PAYER_MEMEBRPOLICY_INFO e ON(b.POLICYNO=e.POLICYNO AND e.ENTITYCODE=? ) WHERE b.POLICYTYPE=d.POLICYID AND 
                    a.MEMBERID= b.MEMBERID AND a.MEMBERID=c.MEMBERID AND a.ENTITYCODE=? AND a.MEMBERID=?)a LEFT OUTER JOIN 
                    MASTERINSURANCECOMPANY b ON a.CORPORATE=b.INSCOMPCODE";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberId);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(MembDt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MembDt;
    }

    public DataTable FillPolicyMemberInfo(string policyno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("USP_POLICYMEMBERS_MEMBER_ONLINE_ACCESS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@POLICYNO", policyno);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable FillMemberOnlineAccess(string memberid, string policyno, string dob, string tpacode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        try
        {
            string qry = @"SELECT a.MEMBERID,a.MEMBERNAME,b.MEMBTYPE,a.BRANCHNAME,a.MEMB_MOB,a.BRANCHZONE,CONVERT(VARCHAR(10),a.DOB,103) DOB,a.GENDER,(a.IDCARD_TYPE +'-'+ a.IDCARD_NO)IDCARD_TYPE,c.POLICYNAME,b.POLICYPREMIUM,b.POLSUM_ASSURED,
                     a.STATUS,b.POLICY_SDATE,b.FIRST_PREMDATE,b.POLICYNO,SUMASSURED,TOTALCLAIMAMT,REMAMT,MEMBERIDS,CLAIMEDAMT,PREAUTH,PREAUTHOPEN,TOTALPREAUTH,TOTALPREAUTHOPEN,CLAIM,CLAIMOPEN,TOTALCLAIM,TOTALCLAIMOPEN,
                     REIMBURSE,REIMBURSEOPEN,TOTALREIMBURSE,TOTALREIMBURSEOPEN,UPDATETIME,FAMILYTYPE,CARDTYPE,TOTALASKAMT,ASKAMT,((CASE WHEN ECARDDATE IS NOT NULL THEN 'SENT' ELSE '' END)+' '+ (CONVERT(VARCHAR(10),ECARDDATE,103)+' '+RIGHT(CONVERT(VARCHAR(10),ECARDDATE,100),7))) ECARDDATE ,
                     ((CASE WHEN CARDPRINTDATE IS NOT NULL THEN 'SENT' ELSE '' END)+' '+ (CONVERT(VARCHAR(10),CARDPRINTDATE,103)+' '+RIGHT(CONVERT(VARCHAR(10),CARDPRINTDATE,100),7)))
                     CARDPRINTDATE FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_POLICY c, PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO d ON(b.POLICYNO=d.POLICYNO ) WHERE b.POLICYTYPE=c.POLICYID  AND a.MEMBERID=b.MEMBERID  AND a.MEMBERID=? AND b.POLICYNO=? AND 
                     CONVERT(VARCHAR(10),DOB,103)=CONVERT(VARCHAR(10), ?,103) AND a.ENTITYCODE = ? AND a.ENTITYCODE = d.ENTITYCODE";
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("vMEMBERID", memberid);
            cmd.Parameters.AddWithValue("vPOLICYNO", policyno);
            cmd.Parameters.AddWithValue("vDOB", dob);
            cmd.Parameters.AddWithValue("vTPACode", tpacode);

            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Gdt;
    }

    public void UpadteCardPrintDate(string memberid, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            string Qry = "UPDATE PAYER_MEMBDEMOGRAPHIC SET CARDPRINTDATE=GETDATE(),PRINTBY=? WHERE MEMBERID=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vSENDBY", userid);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public void InsertPayerECardTrail(string memberid, string userid, string tpacode, string trialtype)
    {
        OleDbCommand cmd = null;
        try
        {
            string Qry = "INSERT INTO PAYER_ECARDTRAIL(MEMBERID,ENTITYCODE,TRAILTYPE,ENTRYDATE,ENTRYBY ) VALUES (?,?,?,GETDATE(),?)";
            cmd = new OleDbCommand(Qry, conn);

            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            cmd.Parameters.AddWithValue("@vTPACODE", tpacode);
            cmd.Parameters.AddWithValue("@vTRAILTYPE", trialtype);
            cmd.Parameters.AddWithValue("@vSENDBY", userid);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public DataTable SelectMemberInfoSMS(string memberid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable carddt = null;
        try
        {
            string sql = @" SELECT * FROM (SELECT a.ENTITYCODE,a.MEMB_MOB,memberid,membername,CONVERT(VARCHAR(10),DOB,103) DOB 
                     FROM PAYER_MEMBDEMOGRAPHIC a LEFT OUTER JOIN ENTITY_LOGO b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.memberid=?) ab 
                     LEFT OUTER JOIN (SELECT TPACODE ENTITYCODE,TPANAME entityname FROM MASTERTPA UNION SELECT INSCOMPCODE ENTITYCODE,
                     INSCOMPNAME ENTITYNAME FROM MASTERINSURANCECOMPANY) bc ON(ab.ENTITYCODE=bc.ENTITYCODE)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vmemberid", memberid);
            adpt = new OleDbDataAdapter(cmd);
            carddt = new DataTable();
            adpt.Fill(carddt);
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
            if (adpt != null) adpt.Dispose();
        }
        return carddt;
    }

    public void UpdateMemberdemographicSMS(string userid, string memberid)
    {
        OleDbCommand cmd = null;
        try
        {
            string Qry = "UPDATE PAYER_MEMBDEMOGRAPHIC SET SMSDATE=getdate(),SMSBY=? WHERE MEMBERID=? ";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vSENDBY", userid);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            //if (adpt != null) adpt.Dispose();
        }
    }

    public void MemberPreauthUpdate(PatientInfoDetailsBO objPatientInfoDetailsBO, PPNClaimResetTrailBO objPPNClaimResetTrailBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO)
    {
        OleDbCommand InsCmd = null;
        OleDbCommand InsCmd1 = null;
        OleDbCommand cmd3 = null;
        try
        {
            string sql1 = "UPDATE PATIENTINFODETAILS set PR_NAME=?,PR_SEX=?,PR_CORP=?,PR_CORPID=?,PR_TPAID=?,PR_MOBILE=?,PR_POLTYPE=?,PR_POLNO=?,PR_ADD=?,PR_MAILID=?,EMPLOYEENAME=?,RELATION=?,PR_AGE=?,CITY=?,COUNTRY=?,POSTCODE=?,TPAZONE=?,PR_INSCOMP=?,TOKEN_VAL=? where REFNO=?";
            string sql2 = "UPDATE PPN_PATADDINFO SET MEMBCATEGORY=?,EMPCATEGORY=?,DISTRICT=?,STATE=?,REFERRER_TYPE=?,REFERRER_REM=? where REFNO=?";

            string sql3 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";
            InsCmd = new OleDbCommand(sql1, conn);
            InsCmd1 = new OleDbCommand(sql2, conn);
            cmd3 = new OleDbCommand(sql3, conn);

            InsCmd.Parameters.AddWithValue("vPR_NAME", objPatientInfoDetailsBO.PR_NAME);
            InsCmd.Parameters.AddWithValue("vPR_SEX", objPatientInfoDetailsBO.PR_SEX);
            InsCmd.Parameters.AddWithValue("vPR_CORP", objPatientInfoDetailsBO.PR_CORP);
            InsCmd.Parameters.AddWithValue("vPR_CORPID", objPatientInfoDetailsBO.PR_CORPID);
            InsCmd.Parameters.AddWithValue("vPR_TPAID", objPatientInfoDetailsBO.PR_TPAID);
            InsCmd.Parameters.AddWithValue("vPR_MOBILE", objPatientInfoDetailsBO.PR_MOBILE);
            InsCmd.Parameters.AddWithValue("vPR_POLTYPE", objPatientInfoDetailsBO.PR_POLTYPE);
            InsCmd.Parameters.AddWithValue("vPR_POLNO", objPatientInfoDetailsBO.PR_POLNO);
            InsCmd.Parameters.AddWithValue("vPR_ADD", objPatientInfoDetailsBO.PR_ADD);
            InsCmd.Parameters.AddWithValue("vPR_MAILID", objPatientInfoDetailsBO.PR_MAILID);
            InsCmd.Parameters.AddWithValue("vEMPLOYEENAME", objPatientInfoDetailsBO.EMPLOYEENAME);
            InsCmd.Parameters.AddWithValue("vRELATION", objPatientInfoDetailsBO.RELATION);
            InsCmd.Parameters.AddWithValue("vPR_AGE", objPatientInfoDetailsBO.PR_AGE);
            InsCmd.Parameters.AddWithValue("vCITY", objPatientInfoDetailsBO.CITY);
            InsCmd.Parameters.AddWithValue("vCOUNTRY", objPatientInfoDetailsBO.COUNTRY);
            InsCmd.Parameters.AddWithValue("vPOSTCODE", objPatientInfoDetailsBO.POSTCODE);
            InsCmd.Parameters.AddWithValue("vTPAZONE", objPatientInfoDetailsBO.TPAZONE);
            InsCmd.Parameters.AddWithValue("vINSCOMP", objPatientInfoDetailsBO.PR_INSCOMP);
            InsCmd.Parameters.AddWithValue("vTOKEN_VAL", objPatientInfoDetailsBO.TOKEN_VAL);
            InsCmd.Parameters.AddWithValue("vREFNO", objPatientInfoDetailsBO.REFNO);

            InsCmd1.Parameters.AddWithValue("vMEMBCATEGORY", objPPNPatientAdditionalInfoBO.MEMBCATEGORY);
            InsCmd1.Parameters.AddWithValue("vEMPCATEGORY", objPPNPatientAdditionalInfoBO.EMPCATEGORY);
            InsCmd1.Parameters.AddWithValue("vDISTRICT", objPPNPatientAdditionalInfoBO.DISTRICT);
            InsCmd1.Parameters.AddWithValue("vSTATE", objPPNPatientAdditionalInfoBO.STATE);
            InsCmd1.Parameters.AddWithValue("vreferertype", objPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            InsCmd1.Parameters.AddWithValue("vRefererrem", objPPNPatientAdditionalInfoBO.REFERRER_REM);
            InsCmd1.Parameters.AddWithValue("vREFNO", objPPNPatientAdditionalInfoBO.REFNO);

            cmd3.Parameters.AddWithValue("@vREFNO", objPPNClaimResetTrailBO.RefNo);
            cmd3.Parameters.AddWithValue("@vENTITYCODE", objPPNClaimResetTrailBO.EntityCode);
            cmd3.Parameters.AddWithValue("@vENTITYNAME", objPPNClaimResetTrailBO.EntityName);
            cmd3.Parameters.AddWithValue("@vUSERID", objPPNClaimResetTrailBO.UserId);
            cmd3.Parameters.AddWithValue("@vUSERNAME", objPPNClaimResetTrailBO.UserName);
            cmd3.Parameters.AddWithValue("@vUSERROLE", objPPNClaimResetTrailBO.UserRole);
            cmd3.Parameters.AddWithValue("@vRESETTYPE", objPPNClaimResetTrailBO.ResetType);

            conn.Open();
            InsCmd.ExecuteNonQuery();
            InsCmd1.ExecuteNonQuery();
            cmd3.ExecuteNonQuery();

            conn.Close();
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
            if (cmd3 != null) cmd3.Dispose();
            if (InsCmd != null) InsCmd.Dispose();
            if (InsCmd1 != null) InsCmd1.Dispose();
        }
    }

    public DataTable SelectMemberClaimReset(string entitytype, string refno, string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT a.REFNO,PR_NAME,PR_SEX,PR_CORP,PR_CORPID,PR_TPA,PR_TPAID,PR_MOBILE ,PR_POLTYPE,PR_POLNO,PR_ADD,PR_MAILID,EMPLOYEENAME,RELATION,TPACODE,PR_AGE,TPAZONE ,b.MEMBCATEGORY,EMPCATEGORY,DISTRICT,STATE,CITY,POSTCODE,TOKEN_VAL,REFERRER_TYPE,REFERRER_REM  FROM patientinfodetails a LEFT OUTER JOIN PPN_PATADDINFO b ON(a.refno=b.refno) WHERE a.refno=? ";
            if (entitytype != "HS")
            {
                sql += " AND TPACODE=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            if (entitytype != "HS")
            {
                cmd.Parameters.AddWithValue("@vTPACODE", payercode);
            }
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);


        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable SelectTpacodeRefno(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string sql = "SELECT REFNO from PATIENTINFODETAILS where TPACODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vTPACODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpadteQR_Image(string memberid, string QrImage)
    {
        OleDbCommand cmd = null;
        try
        {
            string Qry = "Update PAYER_MEMBDEMOGRAPHIC Set QRCODE_NAME=? WHERE MEMBERID = ?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@QrImage", QrImage);
            cmd.Parameters.AddWithValue("@vMEMBERID", memberid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
    public int getDependentCountByCount(string urn)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        int cnt = 0;
        try
        {
            string query = "SELECT count(*) cnt FROM PAYER_MEMBDEMOGRAPHIC WHERE isprimary<>'Y' and URN = ?";
            conn.Open();
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@URN", urn);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                cnt = (dr["cnt"] != null ? Convert.ToInt32(dr["cnt"].ToString()) : 0);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return cnt;
    }
    //public DataTable GetAdvanceSearch()
    //{
    //    try
    //    {

    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //}

    public void InsertPayerECard( string urnNo,string entitycode)
    {
        OleDbCommand cmd = null;
        try
        {
            string Qry = "INSERT INTO PAYER_MEMBER_ECARD(ENTITYCODE,URN) VALUES (?,?)";
            cmd = new OleDbCommand(Qry, conn);

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vUrnNo", urnNo);            

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
    #endregion
}
