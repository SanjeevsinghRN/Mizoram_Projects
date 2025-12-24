using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Collections;


public class OPPreAuthDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperDateUI objHelperDateUI = null;
    int DateInterval = 60;
    #endregion

    #region CONSTRUCTOR
    public OPPreAuthDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public string SaveUpdatePreAuthDraft(OPPreauthDraftBO objOPPreauthDraftBO, string refnoprefix)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        // CultureInfo culture = new CultureInfo("ru-RU");
        string code = "";
        string refNo = "";
        objHelperDateUI = new HelperDateUI();
        try
        {
            cmd = new SqlCommand("UPS_OP_PPN_PREAUTHDRAFT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.AddWithValue("@FLAG", Flag);
            cmd.Parameters.AddWithValue("@vREFNO", objOPPreauthDraftBO.REFNO);
            cmd.Parameters.AddWithValue("@vDC_CODE", objOPPreauthDraftBO.DCCODE);
            cmd.Parameters.AddWithValue("@vTPA_CODE", objOPPreauthDraftBO.TPACODE);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objOPPreauthDraftBO.PATIENTNAME);
            if (objOPPreauthDraftBO.AGE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vAGE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE", objOPPreauthDraftBO.AGE);
            }
            cmd.Parameters.AddWithValue("@vAGE_TIME", objOPPreauthDraftBO.AGETIME);
            if (objOPPreauthDraftBO.DOB.Length < 10)
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objOPPreauthDraftBO.DOB);
            }
            cmd.Parameters.AddWithValue("@vGENDER", objOPPreauthDraftBO.GENDER);
            cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objOPPreauthDraftBO.FAMILYHEADNAME);
            cmd.Parameters.AddWithValue("@vPAYER_ZONE", objOPPreauthDraftBO.PAYERZONE);
            cmd.Parameters.AddWithValue("@vFAMILY_TYPE", objOPPreauthDraftBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_TYPE", objOPPreauthDraftBO.FAMILYCARDTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", objOPPreauthDraftBO.FAMILYCARDNO);
            cmd.Parameters.AddWithValue("@vCASTE", objOPPreauthDraftBO.CASTE);
            cmd.Parameters.AddWithValue("@vRELATION_WITH_HEAD", objOPPreauthDraftBO.RELATIONWITHHEAD);
            if (objOPPreauthDraftBO.CARDISSUEDATE.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPreauthDraftBO.CARDISSUEDATE);
            }
            if (objOPPreauthDraftBO.DATEREPORTINGNWH.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objOPPreauthDraftBO.DATEREPORTINGNWH);
            }
            cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objOPPreauthDraftBO.MARITALSTATUS);
            cmd.Parameters.AddWithValue("@vIS_CHILD", objOPPreauthDraftBO.ISCHILD);
            cmd.Parameters.AddWithValue("@vMOBILE", objOPPreauthDraftBO.MOBILE);
            cmd.Parameters.AddWithValue("@vEMAIL", objOPPreauthDraftBO.EMAIL);
            cmd.Parameters.AddWithValue("@vPRTPAID", objOPPreauthDraftBO.PRTPAID);
            cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objOPPreauthDraftBO.PATIENTIPNO);
            cmd.Parameters.AddWithValue("@vADDRESS", objOPPreauthDraftBO.ADDRESS);
            cmd.Parameters.AddWithValue("@vPATIENT_VILLAGE", objOPPreauthDraftBO.PATIENTVILLAGE);
            cmd.Parameters.AddWithValue("@vPATIENT_TALUK", objOPPreauthDraftBO.PATIENTTALUK);
            cmd.Parameters.AddWithValue("@vPATIENT_DISTRICT", objOPPreauthDraftBO.PATIENTDISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_STATE", objOPPreauthDraftBO.PATIENTSTATE);
            cmd.Parameters.AddWithValue("@vPATIENT_COUNTRY", objOPPreauthDraftBO.PATIENTCOUNTRY);
            cmd.Parameters.AddWithValue("@vPINCODE", objOPPreauthDraftBO.PINCODE);
            cmd.Parameters.AddWithValue("@vINSURANCE_COMP_CODE", objOPPreauthDraftBO.INSURANCECOMPCODE);
            cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objOPPreauthDraftBO.REFERALTYPE);
            if (objOPPreauthDraftBO.DATEOFREFERAL == "")
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objOPPreauthDraftBO.DATEOFREFERAL);
            }
            cmd.Parameters.AddWithValue("@vREFERAL_ID", objOPPreauthDraftBO.REFERALID);
            cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objOPPreauthDraftBO.REFERRERREMARKS);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE1", objOPPreauthDraftBO.UPLOADFILE1);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE2", objOPPreauthDraftBO.UPLOADFILE2);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE1_REMARKS", objOPPreauthDraftBO.UPLOADFILE1REMARKS);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE2_REMARKS", objOPPreauthDraftBO.UPLOADFILE2REMARKS);
            cmd.Parameters.AddWithValue("@vCREATED_BY", objOPPreauthDraftBO.CREATEDBY);
            cmd.Parameters.AddWithValue("@vREF_DOCTOR", objOPPreauthDraftBO.Ref_Doctor);
            cmd.Parameters.AddWithValue("@vDOCTORREGNO", objOPPreauthDraftBO.Ref_DoctorRegistrationNumber);
            cmd.Parameters.AddWithValue("@vREF_HOSPCODE", objOPPreauthDraftBO.ReferredHospital);
            cmd.Parameters.AddWithValue("@vREF_HOSPCODE_LOC", objOPPreauthDraftBO.Ref_HospitalLocation);
            cmd.Parameters.AddWithValue("@vREF_HOSPCODE_ADD", objOPPreauthDraftBO.Ref_HospitalAddress);
            cmd.Parameters.AddWithValue("@vREF_HOSPCODE_PHNO ", objOPPreauthDraftBO.Ref_HospitalContactNo);

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objOPPreauthDraftBO.ENROLMENTTYPE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objOPPreauthDraftBO.ENROLMENTTYPE);
            }
            //Added by Karthick Aadhar Card No on 19/01/2015
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objOPPreauthDraftBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objOPPreauthDraftBO.AADHAARSEEDING);
            cmd.Parameters.AddWithValue("@vPMJAYFLAG", objOPPreauthDraftBO.PMJAYFLAG);

            if (objOPPreauthDraftBO.CMCHIS_TYPE.Length > 0)
                cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", objOPPreauthDraftBO.CMCHIS_TYPE);
            else
                cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", DBNull.Value);
            cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPPreauthDraftBO.ReferredHospitalName);

            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoprefix);
            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            refNo = Reffno.Value.ToString();

        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return refNo;
    }

    public void SavePreAuthDraftFiles(OPPreauthDraftBO objOPPreauthDraftBO, string refno)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE OP_PREAUTH_DRAFT SET UPLOAD_FILE1=@VUPLOAD_FILE1,UPLOAD_FILE2 =@VUPLOAD_FILE2,UPLOAD_FILE1_REMARKS=@VUPLOAD_FILE1_REMARKS,UPLOAD_FILE2_REMARKS=@VUPLOAD_FILE2_REMARKS WHERE REFNO=@VREFNO";
            Cmd = new SqlCommand(SaveFilequery, conn1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objOPPreauthDraftBO.UPLOADFILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objOPPreauthDraftBO.UPLOADFILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objOPPreauthDraftBO.UPLOADFILE1REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objOPPreauthDraftBO.UPLOADFILE2REMARKS);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn1.Open();
            txn = conn1.BeginTransaction();
            Cmd.Transaction = txn;
            Cmd.ExecuteNonQuery();
            txn.Commit();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public DataTable DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT CURRENT_STATUS from OP_PREAUTH_DRAFT where REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return dt;
    }

    public DataTable FillDraftDetails(string refno, string providercode, string entitytype)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlCommand cmd1 = null;
        try
        {
            if (entitytype.Equals("T"))
            {
                string sqlqry = "select DC_CODE from OP_PREAUTH_DRAFT where REFNO=@vrefno";
                cmd1 = new SqlCommand(sqlqry, conn1);
                cmd1.Parameters.AddWithValue("@vrefno", refno);
                conn1.Open();
                providercode = Convert.ToString(cmd1.ExecuteScalar());
                conn1.Close();
            }
            string sql = "SELECT *,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME FROM OP_PREAUTH_DRAFT PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG where REFNO=@vrefno and DC_CODE=@vprovidercode";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
        }
        return dt;
    }

    //public string getinscode(string instext)
    public string FillInsuranceCompanyCode(string instext)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        string inscode = "";
        try
        {
            string sql = "SELECT ENTITYCODE FROM HSENTITY_VIEW WHERE ENTITYTYPE='I' and ENTITYNAME=@vinstext";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vinstext", instext);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                inscode = Convert.ToString(dt.Rows[0]["ENTITYCODE"]);
            }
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
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return inscode;
    }

    /*smart Card Verification*/
    //public DataTable LoadMembInfo(string Policyno)
    public DataTable FillMemberInformation(string Policyno)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM CMCHISTN..PAYER_MEMBDEMOGRAPHIC PM INNER JOIN CMCHISTN..PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join CMCHISTN..tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType left outer join CMCHISTN..Tbl_PmjayFlag f on f.PmjayFlagID = pm.PMJAYFLAG where pm.URN=@vpolicyno ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            //string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID where pp.POLICYNO=?";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vpolicyno", Policyno);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    //public DataTable LoadFamilyCardMembInfo(string familycardno)
    public DataTable FillFamilyCardMemberInformation(string familycardno)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            //string sql = "SELECT * FROM CMCHISTN_TA..PAYER_MEMBDEMOGRAPHIC PM INNER JOIN CMCHISTN_TA..PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join CMCHISTN_TA..tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType  left outer join CMCHISTN_TA..Tbl_PmjayFlag j on j.PmjayFlagID = pm.PMJAYFLAG where PM.IDCARD_NO_CLEAN=@IDCARD_NO  ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            string sql = "SELECT * FROM CMCHISTN..PAYER_MEMBDEMOGRAPHIC PM INNER JOIN CMCHISTN..PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join CMCHISTN..tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType  left outer join CMCHISTN..Tbl_PmjayFlag j on j.PmjayFlagID = pm.PMJAYFLAG where PM.IDCARD_NO_CLEAN=@IDCARD_NO  ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@IDCARD_NO", familycardno);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {

            string sql = "select PM.*,PP.POLICYNO,PP.INSCOMPNAME,PP.INSCOMPCODE,pm.RELATION_EMP,convert(varchar(15),PM.DOB,103)DATE_OF_BIRTH1,PP.INSCOMPNAME from PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID WHERE PM.MEMBERID=@MEMBERID ";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@MEMBERID", memberid);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    //

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string Btntype)
    {
        DataTable dt = null;
        string StrCondition = "";
        //string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string type = "string";
        DateTime logindate;
        CultureInfo culture = new CultureInfo("ru-RU");
        try
        {
            if (searchstr.Length > 2)
            {
                if (DateTime.TryParse(searchstr, culture, DateTimeStyles.None, out logindate))
                {
                    type = "Date";
                    //condquery = " and (PD.SUBMIT_DATE  like '%'+?+'%' OR PD.PROCESSED_TIME like '%'+?+'%' OR PD.DATE_OF_BIRTH like '%'+?+'%') ";
                    condquery = " and (PD.SUBMIT_DATE  = ? OR PD.PROCESSED_TIME = ? OR PD.DATE_OF_BIRTH = ?) ";
                }
                else
                {
                    condquery = " and (UPPER(PD.REFNO) =? OR UPPER(PD.PATIENT_NAME) =? OR UPPER(PD.PROCESSED_BY) =?) ";//remove PR_TPAID and USERID
                }
            }
            if (TpaCode.Length > 0)
            {
                StrCondition += " AND PD.TPA_CODE =? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND PD.PAYER_ZONE =? ";
            }

            if (Btntype.Equals("processed"))
            {
                StrCondition += " AND PD.PROCESSED_TIME >GETDATE() -" + DateInterval;
            }
            else if (Btntype.Equals("unprocessed"))
            {
                StrCondition += " AND PD.SUBMIT_DATE >GETDATE() -" + DateInterval;
            }
            //QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(15),pd.SUBMIT_DATE ,103)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,CONVERT(varchar(15),PD.PROCESSED_TIME,103)PROCESSED_TIME1  from PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE  where HOSP_CODE=?" + condquery + " " + StrCondition + " " + condition1;
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid from OP_PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE  where DC_CODE=?" + condquery + " " + StrCondition + " " + condition1;
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);

            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTpaCode", TpaCode);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vzone", zone);
            }
            dt = new DataTable();
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void CanclePreauthDraft(string remarks, string refno, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "Update OP_PREAUTH_DRAFT set CURRENT_STATUS=?, CREATED_BY=?,SUBMIT_DATE =sysdatetime(),CANCEL_REMARKS=? where REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("@vPROCESSEDBY", userid);
            cmd.Parameters.AddWithValue("@vCANCEL_REM", remarks);
            cmd.Parameters.AddWithValue("@vRefno", refno);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable GetReferredHospital(string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "select m.HOSPNAME,m.HOSPCODE from MASTERHOSPITAL m left outer join AFFILIATION a on m.HOSPCODE=a.HOSPCODE where a.TPACODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@TPACODE", entitycode);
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
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    //public DataTable GetAffiliatedHospDetails(string hospcode)
    //{
    //    DataTable dt = null;
    //    OleDbDataAdapter da = null;
    //    OleDbCommand cmd = null;
    //    try
    //    {
    //        string selectQry = "select LOC,HNO,PHONE1 from MASTERHOSPITAL where HOSPCODE=?";
    //        cmd = new OleDbCommand(selectQry, conn);
    //        cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
    //        da = new OleDbDataAdapter(cmd);
    //        dt = new DataTable();
    //        da.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (da != null) da.Dispose();
    //    }
    //    return dt;
    //}

    public string GetHospitalName(string hospcode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        string inscode = "";
        try
        {
            string sql = "select HOSPNAME from MASTERHOSPITAL where HOSPCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                inscode = Convert.ToString(dt.Rows[0]["HOSPNAME"]);
            }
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
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return inscode;
    }

    public DataTable FillPreauthEarlierRefno(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            //string Qry = "SELECT REFNO, RELATED_REFNO REL_REFNO FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=?)";
            string Qry = "SELECT REFNO,RELATED_RFNO REL_REFNO FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_1 AND HID=(SELECT MAX(HID) FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_2)";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@REFNO_1", refno);
            cmd.Parameters.AddWithValue("@REFNO_2", refno);
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable UpdatePreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        SqlCommand Cmd = null;
        DataTable ReferNo = new DataTable();
        ReferNo.Columns.Add("REFNO");
        SqlTransaction txn = null;
        try
        {

            Cmd = new SqlCommand("UPS_OPPPN_PREAUTH_REQUEST_NEW", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vPR_NAME", objOPPatientInfoDetailsBO.PR_NAME);
            Cmd.Parameters.AddWithValue("@vPR_SEX", objOPPatientInfoDetailsBO.PR_SEX);
            Cmd.Parameters.AddWithValue("@vPR_TPA", objOPPatientInfoDetailsBO.PR_TPA);
            Cmd.Parameters.AddWithValue("@vPR_TPAID", objOPPatientInfoDetailsBO.PR_TPAID);
            Cmd.Parameters.AddWithValue("@vPR_MOBILE", objOPPatientInfoDetailsBO.PR_MOBILE);
            if (objOPPatientInfoDetailsBO.PR_POLTYPE != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            if (objOPPatientInfoDetailsBO.PR_POLNO != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            Cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objOPPatientInfoDetailsBO.PATIENT_IP_NO);
            Cmd.Parameters.AddWithValue("@vUSERID", objOPPatientInfoDetailsBO.USERID);
            Cmd.Parameters.AddWithValue("@vDATETIME1", objOPPatientInfoDetailsBO.DATETIME1);
            Cmd.Parameters.AddWithValue("@vPR_ADD", objOPPatientInfoDetailsBO.PR_ADD);
            Cmd.Parameters.AddWithValue("@vPR_MAILID", objOPPatientInfoDetailsBO.PR_MAILID);
            Cmd.Parameters.AddWithValue("@vRELATION", objOPPatientInfoDetailsBO.RELATION);
            Cmd.Parameters.AddWithValue("@vTPACODE", objOPPatientInfoDetailsBO.TPACODE);
            Cmd.Parameters.AddWithValue("@vPR_AGE", objOPPatientInfoDetailsBO.PR_AGE);
            Cmd.Parameters.AddWithValue("@vCITY", objOPPatientInfoDetailsBO.CITY);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objOPPatientInfoDetailsBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vPOSTCODE", objOPPatientInfoDetailsBO.POSTCODE);
            Cmd.Parameters.AddWithValue("@vTPAZONE", objOPPatientInfoDetailsBO.TPAZONE);
            //Cmd.Parameters.AddWithValue("@vINSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            if (objOPPatientInfoDetailsBO.PR_INSCOMP != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", DBNull.Value);
            }
            if (objOPPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objOPPatientInfoDetailsBO.DATE_REPORTING_NWH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objOPPatientInfoDetailsBO.MARITAL_STATUS);
            Cmd.Parameters.AddWithValue("@vIS_CHILD", objOPPatientInfoDetailsBO.IS_CHILD);
            if (objOPPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objOPPatientInfoDetailsBO.DATE_OF_BIRTH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objOPPatientInfoDetailsBO.REFERAL_TYPE);
            if (objOPPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objOPPatientInfoDetailsBO.DATE_OF_REFERAL);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objOPPatientInfoDetailsBO.REFERRER_REMARKS);
            Cmd.Parameters.AddWithValue("@vREFERRER_ID", objOPPatientInfoDetailsBO.REFERRER_ID);
            Cmd.Parameters.AddWithValue("@vREF_DOCTOR", objOPPatientInfoDetailsBO.REF_DOCTOR);
            Cmd.Parameters.AddWithValue("@vDOCTORREGNO", objOPPatientInfoDetailsBO.DOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE", objOPPatientInfoDetailsBO.REF_HOSPCODE);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_LOC", objOPPatientInfoDetailsBO.REF_HOSPCODE_LOC);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_ADD", objOPPatientInfoDetailsBO.REF_HOSPCODE_ADD);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_PHNO", objOPPatientInfoDetailsBO.REF_HOSPCODE_PHNO);
            Cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objOPPatientInfoDetailsBO.FAMILY_HEADNAME);
            if (objOPPatientInfoDetailsBO.CARD_ISSUDEDATE.Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vADAILMENT", objOPPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objOPPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objOPPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objOPPatientMedicalDetailBO.RELAVENTCLINFIND);
            Cmd.Parameters.AddWithValue("@vICD1", objOPPatientMedicalDetailBO.ICD1);
            Cmd.Parameters.AddWithValue("@vICD2", objOPPatientMedicalDetailBO.ICD2);
            Cmd.Parameters.AddWithValue("@vICD3", objOPPatientMedicalDetailBO.ICD3);
            Cmd.Parameters.AddWithValue("@vICD4", objOPPatientMedicalDetailBO.ICD4);

            Cmd.Parameters.AddWithValue("@vADATE", objOPHospitalDetailsBO.ADATE);
            Cmd.Parameters.AddWithValue("@vPATIENTID", objOPHospitalDetailsBO.PATIENTID);
            if (objOPHospitalDetailsBO.TREATDOCTOR.Length > 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vTREATDOCTORREGNO", objOPHospitalDetailsBO.TREATDOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objOPHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objOPHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPHospitalDetailsBO.REF_HOSPNAME);
            Cmd.Parameters.AddWithValue("@vDCNAME", objOPHospitalDetailsBO.DCNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objOPHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TABLE_SIZE", objOPHospitalDetailsBO.HIST_TABLE_SIZE);
            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objOPHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objOPHospitalDetailsBO.PACKAGE_RATE);
            Cmd.Parameters.AddWithValue("@vPROVIDER_REMARKS", objOPHospitalDetailsBO.PROVIDER_REMARKS);

            Cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", objOPTPADetailsBO.PREAUTHSTATUS);
            if (IsDouble(objOPTPADetailsBO.APPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.APPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vDCCODE", objOPTPADetailsBO.DCCODE);
            Cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objOPTPADetailsBO.CLAIMSTATUS);

            if (IsDouble(objOPTPADetailsBO.TOTALAPPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.TOTALAPPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vDISTRICT", objOPPPNPatientAdditionalInfoBO.DISTRICT);
            Cmd.Parameters.AddWithValue("@vSTATE", objOPPPNPatientAdditionalInfoBO.STATE);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vREFERRER_REM", objOPPPNPatientAdditionalInfoBO.REFERRER_REM);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objOPPPNPatientAdditionalInfoBO.VILLAGE);
            Cmd.Parameters.AddWithValue("@vHOSPREQUEST", objOPHospitalDetailsBO.HOSPREQUEST);
            Cmd.Parameters.AddWithValue("@vCASTE", objOPPPNPatientAdditionalInfoBO.CASTE);


            if (objOPPatientMedicalDetailBO.REFNO != null)
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", objOPPatientMedicalDetailBO.REFNO);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", "SENT");
            }
            else
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", DBNull.Value);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", DBNull.Value);
            }

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objOPPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objOPPatientInfoDetailsBO.ENROLMENTTYPE);
            }

            //Added by Karthick Aadhar Card No on 19/01/2015
            Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objOPPatientInfoDetailsBO.AADHARCARDNO);
            Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objOPPatientInfoDetailsBO.AADHAARSEEDING);
            Cmd.Parameters.AddWithValue("@vPMJAYFLAG", objOPPatientInfoDetailsBO.PMJAYFLAG);

            if (objOPPatientInfoDetailsBO.CMCHIS_TYPE.Length > 0)
                Cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", objOPPatientInfoDetailsBO.CMCHIS_TYPE);
            else
                Cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", DBNull.Value);

            Cmd.Parameters.AddWithValue("@vFirstPreAuthSubmit", objOPPatientInfoDetailsBO.trnEventDate);
            Cmd.Parameters.AddWithValue("@JSON", jsonPmjay);            

            Cmd.Parameters.Add("@REFF_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
            Cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            txn = conn1.BeginTransaction();
            Cmd.Transaction = txn;
            Cmd.ExecuteNonQuery();

            txn.Commit();
            conn1.Close();

            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objOPPatientMedicalDetailBO.REFNO, "1", dtRelRefNo);
                }
            }
            //ReferNo = Cmd.Parameters["@REFF_NO_OUTPUT"].Value.ToString();

            if (!String.IsNullOrEmpty(Cmd.Parameters["@REFF_NO_OUTPUT"].Value.ToString()))
            {
                DataRow dr = ReferNo.NewRow();
                dr["REFNO"] = Cmd.Parameters["@REFF_NO_OUTPUT"].Value.ToString();
                ReferNo.Rows.Add(dr);

                dr = ReferNo.NewRow();
                dr["REFNO"] = Cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();
                ReferNo.Rows.Add(dr);
            }

        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }

        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd != null) { Cmd.Dispose(); }
        }
        return ReferNo;

    }

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    private void InsertEarlierRefno(string refno, string hid, DataTable dtRelRefNo)
    {
        SqlCommand Cmd = null;
        try
        {

            Cmd = new SqlCommand("USP_OP_PREAUTH_RELATED_REFNO", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@hid", hid);
            SqlParameter param = Cmd.Parameters.AddWithValue("@ARR_PREAUTH_RELATED_REFNO", SqlDbType.Structured);
            param.Value = dtRelRefNo;
            conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void UpdateBrowseDetails(OPBrowserBO objOPBrowserBO)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd1 = null;
        SqlCommand Cmd2 = null;
        string sql = "";
        try
        {
            sql = "Update OP_BROWSER set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6 where REFNO=@vrefno";
            Cmd1 = new SqlCommand(sql, conn1);
            Cmd1.Parameters.AddWithValue("@vfile1", objOPBrowserBO.FILE1);
            Cmd1.Parameters.AddWithValue("@vfile2", objOPBrowserBO.FILE2);
            Cmd1.Parameters.AddWithValue("@vfile3", objOPBrowserBO.FILE3);
            Cmd1.Parameters.AddWithValue("@vfile4", objOPBrowserBO.FILE4);
            Cmd1.Parameters.AddWithValue("@vfile5", objOPBrowserBO.FILE5);
            Cmd1.Parameters.AddWithValue("@vfile6", objOPBrowserBO.FILE6);
            Cmd1.Parameters.AddWithValue("@vremarks1", objOPBrowserBO.REMARKS1);
            Cmd1.Parameters.AddWithValue("@vremarks2", objOPBrowserBO.REMARKS2);
            Cmd1.Parameters.AddWithValue("@vremarks3", objOPBrowserBO.REMARKS3);
            Cmd1.Parameters.AddWithValue("@vremarks4", objOPBrowserBO.REMARKS4);
            Cmd1.Parameters.AddWithValue("@vremarks5", objOPBrowserBO.REMARKS5);
            Cmd1.Parameters.AddWithValue("@vremarks6", objOPBrowserBO.REMARKS6);
            Cmd1.Parameters.AddWithValue("@vrefno", objOPBrowserBO.REFNO);
            //conn.Open();
            //Cmd1.ExecuteNonQuery();
            //conn.Close();
            sql = "Update OP_HISTORYTABLE set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6 where REFNO=@vrefno ";
            Cmd2 = new SqlCommand(sql, conn1);
            Cmd2.Parameters.AddWithValue("@vfile1", objOPBrowserBO.FILE1);
            Cmd2.Parameters.AddWithValue("@vfile2", objOPBrowserBO.FILE2);
            Cmd2.Parameters.AddWithValue("@vfile3", objOPBrowserBO.FILE3);
            Cmd2.Parameters.AddWithValue("@vfile4", objOPBrowserBO.FILE4);
            Cmd2.Parameters.AddWithValue("@vfile5", objOPBrowserBO.FILE5);
            Cmd2.Parameters.AddWithValue("@vfile6", objOPBrowserBO.FILE6);
            Cmd2.Parameters.AddWithValue("@vremarks1", objOPBrowserBO.REMARKS1);
            Cmd2.Parameters.AddWithValue("@vremarks2", objOPBrowserBO.REMARKS2);
            Cmd2.Parameters.AddWithValue("@vremarks3", objOPBrowserBO.REMARKS3);
            Cmd2.Parameters.AddWithValue("@vremarks4", objOPBrowserBO.REMARKS4);
            Cmd2.Parameters.AddWithValue("@vremarks5", objOPBrowserBO.REMARKS5);
            Cmd2.Parameters.AddWithValue("@vremarks6", objOPBrowserBO.REMARKS6);
            Cmd2.Parameters.AddWithValue("@vrefno", objOPBrowserBO.REFNO);
            //conn.Open();
            //Cmd2.ExecuteNonQuery();
            //conn.Close();

            conn1.Open();
            txn = conn1.BeginTransaction();
            Cmd1.Transaction = txn;
            Cmd2.Transaction = txn;
            Cmd1.ExecuteNonQuery();
            Cmd2.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }

        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Cmd2 != null) { Cmd2.Dispose(); }
            if (Cmd1 != null) { Cmd1.Dispose(); }
        }

    }

    public string InsertReRequestPreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd = null;
        string ReferNo = string.Empty;
        try
        {
            Cmd = new SqlCommand("USP_OPPPN_PREAUTH_RE_REQUEST_NEW", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vREFNO", objOPPatientInfoDetailsBO.REFNO);
            Cmd.Parameters.AddWithValue("@vPR_NAME", objOPPatientInfoDetailsBO.PR_NAME);
            Cmd.Parameters.AddWithValue("@vPR_SEX", objOPPatientInfoDetailsBO.PR_SEX);
            Cmd.Parameters.AddWithValue("@vPR_TPA", objOPPatientInfoDetailsBO.PR_TPA);
            Cmd.Parameters.AddWithValue("@vPR_TPAID", objOPPatientInfoDetailsBO.PR_TPAID);
            Cmd.Parameters.AddWithValue("@vPR_MOBILE", objOPPatientInfoDetailsBO.PR_MOBILE);
            if (objOPPatientInfoDetailsBO.PR_POLTYPE != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLTYPE", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objOPPatientInfoDetailsBO.PR_POLTYPE);
            if (objOPPatientInfoDetailsBO.PR_POLNO != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_POLNO", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vPR_POLNO", objOPPatientInfoDetailsBO.PR_POLNO);
            Cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objOPPatientInfoDetailsBO.PATIENT_IP_NO);
            Cmd.Parameters.AddWithValue("@vUSERID", objOPPatientInfoDetailsBO.USERID);
            Cmd.Parameters.AddWithValue("@vDATETIME1", objOPPatientInfoDetailsBO.DATETIME1);
            Cmd.Parameters.AddWithValue("@vPR_ADD", objOPPatientInfoDetailsBO.PR_ADD);
            Cmd.Parameters.AddWithValue("@vPR_MAILID", objOPPatientInfoDetailsBO.PR_MAILID);
            Cmd.Parameters.AddWithValue("@vRELATION", objOPPatientInfoDetailsBO.RELATION);
            Cmd.Parameters.AddWithValue("@vTPACODE", objOPPatientInfoDetailsBO.TPACODE);
            Cmd.Parameters.AddWithValue("@vPR_AGE", objOPPatientInfoDetailsBO.PR_AGE);
            Cmd.Parameters.AddWithValue("@vCITY", objOPPatientInfoDetailsBO.CITY);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objOPPatientInfoDetailsBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vPOSTCODE", objOPPatientInfoDetailsBO.POSTCODE);
            Cmd.Parameters.AddWithValue("@vTPAZONE", objOPPatientInfoDetailsBO.TPAZONE);
            //Cmd.Parameters.AddWithValue("@vINSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            if (objOPPatientInfoDetailsBO.PR_INSCOMP != "")
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", objOPPatientInfoDetailsBO.PR_INSCOMP);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPR_INSCOMP", DBNull.Value);
            }
            if (objOPPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objOPPatientInfoDetailsBO.DATE_REPORTING_NWH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objOPPatientInfoDetailsBO.MARITAL_STATUS);
            Cmd.Parameters.AddWithValue("@vIS_CHILD", objOPPatientInfoDetailsBO.IS_CHILD);
            if (objOPPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objOPPatientInfoDetailsBO.DATE_OF_BIRTH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objOPPatientInfoDetailsBO.REFERAL_TYPE);
            if (objOPPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objOPPatientInfoDetailsBO.DATE_OF_REFERAL);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objOPPatientInfoDetailsBO.REFERRER_REMARKS);
            Cmd.Parameters.AddWithValue("@vREFERRER_ID", objOPPatientInfoDetailsBO.REFERRER_ID);
            Cmd.Parameters.AddWithValue("@vREF_DOCTOR", objOPPatientInfoDetailsBO.REF_DOCTOR);
            Cmd.Parameters.AddWithValue("@vDOCTORREGNO", objOPPatientInfoDetailsBO.DOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE", objOPPatientInfoDetailsBO.REF_HOSPCODE);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_LOC", objOPPatientInfoDetailsBO.REF_HOSPCODE_LOC);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_ADD", objOPPatientInfoDetailsBO.REF_HOSPCODE_ADD);
            Cmd.Parameters.AddWithValue("@vREF_HOSPCODE_PHNO", objOPPatientInfoDetailsBO.REF_HOSPCODE_PHNO);
            Cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objOPPatientInfoDetailsBO.FAMILY_HEADNAME);
            //Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);
            if (objOPPatientInfoDetailsBO.CARD_ISSUDEDATE.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vADAILMENT", objOPPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objOPPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objOPPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objOPPatientMedicalDetailBO.RELAVENTCLINFIND);
            Cmd.Parameters.AddWithValue("@vICD1", objOPPatientMedicalDetailBO.ICD1);
            Cmd.Parameters.AddWithValue("@vICD2", objOPPatientMedicalDetailBO.ICD2);
            Cmd.Parameters.AddWithValue("@vICD3", objOPPatientMedicalDetailBO.ICD3);
            Cmd.Parameters.AddWithValue("@vICD4", objOPPatientMedicalDetailBO.ICD4);

            Cmd.Parameters.AddWithValue("@vPATIENTID", objOPHospitalDetailsBO.PATIENTID);
            if (objOPHospitalDetailsBO.TREATDOCTOR.Length > 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vTREATDOCTORREGNO", objOPHospitalDetailsBO.TREATDOCTORREGNO);
            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objOPHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objOPHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPHospitalDetailsBO.REF_HOSPNAME);
            Cmd.Parameters.AddWithValue("@vDCNAME", objOPHospitalDetailsBO.DCNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objOPHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TABLE_SIZE", objOPHospitalDetailsBO.HIST_TABLE_SIZE);
            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objOPHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objOPHospitalDetailsBO.PACKAGE_RATE);
            Cmd.Parameters.AddWithValue("@vPROVIDER_REMARKS", objOPHospitalDetailsBO.PROVIDER_REMARKS);
            Cmd.Parameters.AddWithValue("@vADATE", objOPHospitalDetailsBO.ADATE);

            Cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", objOPTPADetailsBO.PREAUTHSTATUS);
            if (IsDouble(objOPTPADetailsBO.APPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.APPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vDCCODE", objOPTPADetailsBO.DCCODE);
            Cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objOPTPADetailsBO.CLAIMSTATUS);

            //if (IsDouble(objOPTPADetailsBO.TOTALAPPAMOUNT))
            //{
            //    Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", Convert.ToDouble(objOPTPADetailsBO.TOTALAPPAMOUNT));
            //}
            //else
            //{
            //    Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", DBNull.Value);
            //}

            Cmd.Parameters.AddWithValue("@vDISTRICT", objOPPPNPatientAdditionalInfoBO.DISTRICT);
            Cmd.Parameters.AddWithValue("@vSTATE", objOPPPNPatientAdditionalInfoBO.STATE);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE4);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            //Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE5);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC6);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE6);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC7);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE7);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC8);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE8);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC9);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE9);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objOPPPNPatientAdditionalInfoBO.PACKAGE_PROC10);

            if (objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10 != "")
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objOPPPNPatientAdditionalInfoBO.PACKAGE_RATE10);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vREFERRER_REM", objOPPPNPatientAdditionalInfoBO.REFERRER_REM);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objOPPPNPatientAdditionalInfoBO.VILLAGE);
            Cmd.Parameters.AddWithValue("@vHOSPREQUEST", objOPHospitalDetailsBO.HOSPREQUEST);
            Cmd.Parameters.AddWithValue("@vTPARESPONSE", DBNull.Value);
            Cmd.Parameters.AddWithValue("@vCASTE", objOPPPNPatientAdditionalInfoBO.CASTE);

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objOPPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objOPPatientInfoDetailsBO.ENROLMENTTYPE);
            }
            Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objOPPatientInfoDetailsBO.AADHAARSEEDING);
            Cmd.Parameters.AddWithValue("@vPMJAYFLAG", objOPPatientInfoDetailsBO.PMJAYFLAG);

            if (objOPPatientInfoDetailsBO.CMCHIS_TYPE.Length > 0)
                Cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", objOPPatientInfoDetailsBO.CMCHIS_TYPE);
            else
                Cmd.Parameters.AddWithValue("@vCMCHIS_TYPE", DBNull.Value);
            
            Cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            Cmd.Parameters.AddWithValue("@vPreAuthSubmit", objOPPatientInfoDetailsBO.trnEventDate);
            Cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();            
            txn = conn1.BeginTransaction();
            Cmd.Transaction = txn;
            Cmd.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();

            ReferNo = Cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();

            string hid = GetCurrentPreauthHistoryId(objOPPatientInfoDetailsBO.REFNO);
            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objOPPatientInfoDetailsBO.REFNO, hid, dtRelRefNo);
                }
            }

        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }

        finally
        {
            if (Cmd != null) { Cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return ReferNo;
    }

    public DataTable FillReRequestDetails(string DCCode, string refno, string IsDcPreauthEnable,string entitytype)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        SqlCommand cmd1 = null;
        try
        {
            if (entitytype.Equals("T"))
            {
                string sqlqry = "select DC_CODE from OP_PREAUTH_DRAFT where REFNO=@vrefno";
                cmd1 = new SqlCommand(sqlqry, conn1);
                cmd1.Parameters.AddWithValue("@vrefno", refno);
                conn1.Open();
                DCCode = Convert.ToString(cmd1.ExecuteScalar());
                conn1.Close();
            }
            if (IsDcPreauthEnable.Equals("NO"))
            {
                sql = "SELECT a.*,b.*,f.*,c.*,d.*,e.*,CONVERT(varchar(10),a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,CONVERT(varchar(10),a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1,CONVERT(varchar(10),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,a.REFERRER_ID REFERRER_ID,CONVERT(varchar(10),a.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10),a.CARD_ISSUE_DATE ,103)CARD_ISSUE_DATE1, CONVERT(varchar(10),c.ADATE ,103)ADATE1,ec.BILLTOT,t.*,j.*,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1  FROM OP_PATIENTINFODETAILS a WITH (NOLOCK) left outer join tbl_enrolmentType t WITH (NOLOCK) on t.EnrolmentTypeID = a.EnrolmentType left outer join Tbl_PmjayFlag j WITH (NOLOCK) on j.PmjayFlagID = a.PMJAYFLAG,OP_PATIENTMEDIDETAIL b WITH (NOLOCK),OP_BROWSER f,OP_HOSPDETAILS c WITH (NOLOCK),OP_TPADETAILS d WITH (NOLOCK) LEFT OUTER JOIN OP_PPN_PATADDINFO e WITH (NOLOCK) ON (d.refno=e.refno) left join OP_EXTENDED_CLAIMS ec WITH (NOLOCK) on (d.REFNO=ec.REFNO  and ec.HID='1')  where a.refno=b.refno AND a.refno=c.refno AND a.refno=f.refno AND a.refno=d.refno AND DCCODE=@vHospCode and a.refno =@vrefno";
            }
            else
            {
                sql = "SELECT a.*,b.*,f.*,c.*,d.*,e.*,CONVERT(varchar(10),a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,CONVERT(varchar(10),a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1,CONVERT(varchar(10),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,a.REFERRER_ID REFERRER_ID,CONVERT(varchar(10),a.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10),a.CARD_ISSUE_DATE ,103)CARD_ISSUE_DATE1, CONVERT(varchar(10),c.ADATE ,103)ADATE1,t.*,j.*,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1  FROM OP_PATIENTINFODETAILS a WITH (NOLOCK) left outer join tbl_enrolmentType t WITH (NOLOCK) on t.EnrolmentTypeID = a.EnrolmentType left outer join Tbl_PmjayFlag j WITH (NOLOCK) on j.PmjayFlagID = a.PMJAYFLAG,OP_PATIENTMEDIDETAIL b WITH (NOLOCK),OP_BROWSER f WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK),OP_TPADETAILS d WITH (NOLOCK) LEFT OUTER JOIN OP_PPN_PATADDINFO e WITH (NOLOCK) ON (d.refno=e.refno)  where a.refno=b.refno AND a.refno=c.refno AND a.refno=f.refno AND a.refno=d.refno AND DCCODE=@vHospCode and a.refno =@vrefno";
            }
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vHospCode", DCCode);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }
    public DataTable getLastApprovedPackages(string refno)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            string HistoryQuery = @"select a.HISTORYID,a.PACKAGE_PRO,b.PACKAGE_PROC2,b.PACKAGE_PROC3,b.PACKAGE_RATE3,b.PACKAGE_PROC4,b.PACKAGE_RATE4,b.PACKAGE_PROC5
                    FROM  OP_HISTORYTABLE a LEFT OUTER JOIN OP_PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) 
                    LEFT OUTER JOIN OP_PREAUTH_DRAFT PD ON a.REFNO=PD.REFNO  
                    WHERE a.refno=? 
                    AND a.historyid=(select max(cast(HISTORYID as int)) from OP_historytable where TPARESPONSE in ('APPROVED' ,'ENHANCED') and refno=?)";
            cmd2 = new OleDbCommand(HistoryQuery, conn);
            cmd2.Parameters.AddWithValue("@vrefno", refno);
            cmd2.Parameters.AddWithValue("@vhistoryid", refno);
            da = new OleDbDataAdapter(cmd2);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd2 != null)
            {
                cmd2.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    private string GetCurrentPreauthHistoryId(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string cur_hid = "";
        try
        {
            string Qry = "SELECT OP_HOSPDETAILS.HIST_TABLE_SIZE FROM OP_HOSPDETAILS WHERE OP_HOSPDETAILS.REFNO =? ";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                cur_hid = dt.Rows[0]["HIST_TABLE_SIZE"].ToString();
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
        return cur_hid;
    }

    public DataTable GetBrowserDataByRefNo(String RefNo)
    {
        OleDbDataAdapter adpt = null;
        DataTable filedt = null;
        OleDbCommand cmd = null;
        try
        {
            //string checkQuery = "select * from OP_BROWSER where refNo   = '" + RefNo + "'";
            string checkQuery = "select * from OP_BROWSER where refNo   = ?";
            cmd = new OleDbCommand(checkQuery, conn);
            cmd.Parameters.AddWithValue("vRefNo", RefNo);
            adpt = new OleDbDataAdapter(cmd);
            filedt = new DataTable();
            adpt.Fill(filedt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return (filedt);
    }

    public void UpdatePreauthBrowserHistoryFiles(String updateQuery, String updateHistQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks, string hid)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        SqlCommand Histcmd = null;
        try
        {
            DataTable dtFile = GetBrowserDataByRefNo(refNo);
            if (dtFile.Rows.Count > 0)
            {
                cmd = new SqlCommand(updateQuery, conn1);
                Histcmd = new SqlCommand(updateHistQuery, conn1);
                for (int i = 0; i < 8; i++)
                {
                    if ((filerow[i+3].ToString().Length < 3) && (fnArr[i].ToString().Length > 3))
                    {
                        cmd.Parameters.AddWithValue("@vfiles" + (i + 3).ToString(), fnArr[i].ToString());
                        cmd.Parameters.AddWithValue("@vremarks" + (i + 3).ToString(), fileremarks[i].Trim());

                        Histcmd.Parameters.AddWithValue("@vfiles" + (i + 3).ToString(), fnArr[i].ToString());
                        Histcmd.Parameters.AddWithValue("@vremarks" + (i + 3).ToString(), fileremarks[i].Trim());
                    }
                }
                cmd.Parameters.AddWithValue("@refno", refNo);

                Histcmd.Parameters.AddWithValue("@refno", refNo);
                Histcmd.Parameters.AddWithValue("@vHid", Convert.ToInt32(hid) + 1);

                conn1.Open();

                txn = conn1.BeginTransaction();
                cmd.Transaction = txn;
                Histcmd.Transaction = txn;
                cmd.ExecuteNonQuery();
                Histcmd.ExecuteNonQuery();
                txn.Commit();                
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            txn.Rollback();
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Histcmd != null) Histcmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetTPAHospitalPatientDetails(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery, string dateQuery)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string query_main = "";
            if (isvalREnable)
            {
                if (userrole.ToLower().Contains("validator"))
                {
                    query_main = @"SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,a.datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                                   CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                   a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,
                                   c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse,d.HIST_TABLE_SIZE, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  FROM OP_TPADETAILS c with (nolock) inner join OP_PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO inner join OP_HOSPDETAILS d with (nolock) on d.REFNO = a.REFNO inner join OP_PPN_PATADDINFO e with (nolock) on d.REFNO= e.REFNO 
                                   left outer join OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) on (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=@tpacode";
                }
                else
                {
                    query_main = @"SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,a.datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                                   CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                   a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,
                                   c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse,d.HIST_TABLE_SIZE, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  FROM OP_TPADETAILS c with (nolock) inner join OP_PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO inner join OP_HOSPDETAILS d with (nolock) on d.REFNO = a.REFNO inner join OP_PPN_PATADDINFO e with (nolock) on d.REFNO= e.REFNO 
                                   left outer join OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) on (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=@tpacode";
                }
            }
            else
            {
                query_main = @" SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,a.datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                                CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,
                                c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse,d.HIST_TABLE_SIZE, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  FROM OP_TPADETAILS c with (nolock) inner join OP_PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO inner join OP_HOSPDETAILS d with (nolock) on d.REFNO = a.REFNO inner join OP_PPN_PATADDINFO e with (nolock) on d.REFNO= e.REFNO
                                left outer join OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) on (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=@tpacode";
            }

            if (userrole.ToLower().Equals("govt viewer"))
            {
                query_main = query_main + " AND m.OWNERTYPE='Government' ";
            }
            if (userrole.ToLower().Equals("govt viewer dme"))
            {
                query_main = query_main + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
            }
            if (userrole.ToLower().Equals("govt viewer dms"))
            {
                query_main = query_main + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
            }
            if (userrole.ToLower().Equals("govt viewer dph"))
            {
                query_main = query_main + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
            }

            if (tpaZone.Length > 0)
            {
                query_main = query_main + " AND a.tpaZONE=@vtpazone ";
            }
            query_main = query_main + dateQuery + searchQuery + selectQuery;
            cmd = new SqlCommand(query_main, conn1);
            cmd.Parameters.AddWithValue("@tpacode", entitycode);
            //cmd.Parameters.AddWithValue("@vtpacode1", entitycode);              
            if (tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpazone", tpaZone);
            }
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable SearchPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery, string userrole)
    {
        DataTable globalDataTable = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string commonquery = @"SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,a.datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                                   CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                                   a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,
                                   c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse,d.HIST_TABLE_SIZE, e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  FROM OP_TPADETAILS c WITH (NOLOCK) inner join MASTERHOSPITAL m WITH (NOLOCK) on m.HOSPCODE=c.HOSPODE inner join OP_PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO inner join OP_HOSPDETAILS d with (nolock) on d.REFNO = a.REFNO inner join OP_PPN_PATADDINFO e with (nolock) on d.REFNO= e.REFNO
                                   left outer join OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) on (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode=? ";

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                commonquery = commonquery + " AND a.TPAZONE=? ";
            }
            if (userName.Trim().Length > 2)
            {
                commonquery = commonquery + " and(a.pr_name LIKE '%'+?+'%' OR a.refno LIKE '%'+?+'%' OR a.pr_polno LIKE '%'+?+'%' OR a.pr_tpaid LIKE ? + '%' ) ";
            }
            if (ddlTpaStr.Length > 0)
            {
                commonquery = commonquery + " and d.dccode =? ";
            }

            if (userrole.ToLower().Equals("govt viewer"))
            {
                commonquery = commonquery + " AND m.OWNERTYPE='Government' ";
            }
            if (userrole.ToLower().Equals("govt viewer dme"))
            {
                commonquery = commonquery + " and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
            }
            if (userrole.ToLower().Equals("govt viewer dms"))
            {
                commonquery = commonquery + " and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
            }
            if (userrole.ToLower().Equals("govt viewer dph"))
            {
                commonquery = commonquery + " and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
            }

            commonquery = commonquery + searchQuery + " Order By datetime_new desc";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@vtpacode", entitycode);
            //cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTPAZONE", tpaZone);
            }
            if (userName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vuserName", userName);
                cmd.Parameters.AddWithValue("@vrefno", userName);
                cmd.Parameters.AddWithValue("@pr_polno", userName);
                cmd.Parameters.AddWithValue("@pr_tpaid", userName);
            }
            if (ddlTpaStr.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhospcode", ddlTpaStr);
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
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

    public DataTable FillHositalPreauthInbox(string searchQuery, string selectQuery, string dateQuery, string provoider, int ProvoiderIndex, string name, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            sql = @"SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,a.datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                    CONVERT(varchar(6),DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,d.FirstPreAuthSubmit,GETDATE()) % 60), 2) TOTAGING , 
                    a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,
                    a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse,d.HIST_TABLE_SIZE,e.INT_MSG_LASTPOSTEDBY, e.INT_MSG_STATUS  FROM OP_TPADETAILS c with (nolock) inner join OP_PATIENTINFODETAILS a with (nolock) on a.REFNO=c.REFNO inner join OP_HOSPDETAILS d with (nolock) on d.REFNO=a.REFNO inner join OP_PPN_PATADDINFO e on e.REFNO= d.REFNO WHERE d.DCCODE=@vDCCODE  ";
            sql = sql + dateQuery + searchQuery + selectQuery;


            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vDCCODE", entitycode);    // newly added
            //if (ProvoiderIndex > 0)
            //{
            //    cmd.Parameters.Add("vTPACODE", provoider);
            //}

            if (searchQuery.Length > 3)
            {
                if (ProvoiderIndex > 0)
                {
                    cmd.Parameters.AddWithValue("@vTPACODE", provoider);
                }
                cmd.Parameters.AddWithValue("@vuserName", name);
                cmd.Parameters.AddWithValue("@vrefno", name);
                cmd.Parameters.AddWithValue("@vPR_POLNO", name);
            }
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public DataTable FillHospitalTPAHistoryGrid(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT historyid,refno,hosprequest,tparesponse ,preauthstatus,convert(varchar(10),convert(date, AUTHORIZEDTIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, AUTHORIZEDTIME_NEW,101),100),7) authorizedtime,CEILING(APPAMOUNT) appamount,approvedby FROM OP_HISTORYTABLE WHERE REFNO=@vREFNO ORDER BY cast(HISTORYID as int) ASC";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public DataTable GetPreauthHistoryView(string refno, string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = @"SELECT a.*,b.*,c.*,CEILING(d.APPAMOUNT) APPAMOUNT,d.*,d.REMARKS REMARKSP,a.DATETIME_NEW SUBMISSIONTIME,e.*,(CONVERT(VARCHAR,cast(datetime_new as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( datetime_new as DATETIME),100),7))datetime3,
                           authorizedtime_new authorizedtime1,DATETIME_NEW SUBMISSIONTIME,m.HNO,m.LOC,m.STREET,m.AREACODE,m.PHONE1,m.PHONE2,CONVERT(varchar(10), a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1, CONVERT(varchar(10),a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,
                           CONVERT(varchar(10),a.DATE_OF_REFERAL,103) DATE_OF_REFERAL1,(CONVERT(VARCHAR,cast(CARD_ISSUE_DATE as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( CARD_ISSUE_DATE as DATETIME),100),7))CARD_ISSUE_DATE1,(CONVERT(VARCHAR,cast(DATETIME_NEW as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( DATETIME_NEW as DATETIME),100),7))SUBMISSIONTIME1,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( AUTHORIZEDTIME as DATETIME),100),7))processtime 
                           FROM OP_TPADETAILS d WITH (NOLOCK),OP_HOSPDETAILS b WITH (NOLOCK),OP_PATIENTMEDIDETAIL c WITH (NOLOCK),MASTERDCLAB m WITH (NOLOCK),OP_PATIENTINFODETAILS a WITH (NOLOCK) LEFT OUTER JOIN OP_PPN_PATADDINFO e WITH (NOLOCK) ON 
                           a.REFNO=e.REFNO WHERE d.HOSPODE=m.DCLABCODE AND a.REFNO=b.REFNO AND a.REFNO=c.REFNO AND a.REFNO=d.REFNO AND a.REFNO=? AND a.TPACODE=?";
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vREFNO", refno);
            cmd.Parameters.AddWithValue("vTPACODE", payercode);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    //public string GetHospitalName(string hospcode)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter da = null;
    //    DataTable dt = null;
    //    string hospname = "";
    //    try
    //    {
    //        string Qry = "select HOSPNAME,HOSPCODE from MASTERHOSPITAL where HOSPCODE = ? ";
    //        cmd = new OleDbCommand(Qry, conn);
    //        cmd.Parameters.AddWithValue("vHOSPCODE", hospcode);
    //        da = new OleDbDataAdapter(cmd);
    //        dt = new DataTable();
    //        da.Fill(dt);
    //        if (dt.Rows.Count > 0)
    //        {
    //            hospname = dt.Rows[0]["HOSPNAME"].ToString();
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (da != null) da.Dispose();
    //        if (dt != null) dt.Dispose();
    //    }
    //    return hospname;
    //}

    public DataTable FillReportsGrid(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT * FROM OP_BROWSER WHERE REFNO=@vREFNO";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }
    public DataTable FillReportsGridAutomove(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT FILE3,FILE4,FILE5,FILE6,REMARKS3,REMARKS4,REMARKS5,REMARKS6 FROM OP_BROWSER WHERE REFNO=@vREFNO";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }
    
    public DataTable FillHistoryReportGridView(string refno, string historyid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "select REFNO, FILE1, FILE2 ,FILE3 ,FILE4 ,FILE5 ,FILE6 ,FILE7 ,FILE8 ,FILE9 ,FILE10 ,REMARKS1 ,REMARKS2 ,REMARKS3 ,REMARKS4 ,REMARKS5 ,REMARKS6 ,REMARKS7 ,REMARKS8 ,REMARKS9 ,REMARKS10 from OP_HISTORYTABLE WHERE REFNO=@vREFNO and HISTORYID =@vHISTORYID ";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHISTORYID", historyid);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public DataTable GetRefNOValidatorID(string refno, string hid)
    {
        DataTable DT = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand selcmd = null;
        DataTable dt = null;
        try
        {
            string updatequery = "select REFNO,VID from OP_CGHS_PREAUTH_VALID where REFNO=? and HID=?";
            selcmd = new OleDbCommand(updatequery, conn);
            selcmd.Parameters.AddWithValue("@refno", refno);
            selcmd.Parameters.AddWithValue("@HID", hid);
            adpt = new OleDbDataAdapter(selcmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (selcmd != null) selcmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateInsertCGHSPreauthValidation(string userid, string valRemarks, string refno, string hid, string isexist, string cancellationType)
    {
        OleDbCommand Cmd = null;
        string updatequery = "";
        try
        {
            if (isexist.Trim().Equals("yes"))
            {
                updatequery = "UPDATE OP_CGHS_PREAUTH_VALID SET VID=?,VTIME=GETDATE(),VREMARKS=?,VCANCELLATIONTYPE=? WHERE REFNO=? AND HID=?";
            }
            else
            {
                updatequery = "INSERT INTO OP_CGHS_PREAUTH_VALID(VID,VTIME,VREMARKS,VCANCELLATIONTYPE,REFNO,HID) VALUES(?,GETDATE(),?,?,?,?)";
            }
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@VID", userid);
            Cmd.Parameters.AddWithValue("@VREMARKS", valRemarks);
            Cmd.Parameters.AddWithValue("@VCANCELLATIONTYPE", cancellationType);
            Cmd.Parameters.AddWithValue("@REFNO", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            conn.Open();
            Cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            //Condition if (isexist.Trim().Equals("yes")) is not working, so following code is written. 
            //Later need to remove the below code. 
            updatequery = "UPDATE OP_CGHS_PREAUTH_VALID SET VID=?,VTIME=GETDATE(),VREMARKS=?,VCANCELLATIONTYPE=? WHERE REFNO=? AND HID=?";
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@VID", userid);
            Cmd.Parameters.AddWithValue("@VREMARKS", valRemarks);
            Cmd.Parameters.AddWithValue("@VCANCELLATIONTYPE", cancellationType);
            Cmd.Parameters.AddWithValue("@REFNO", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            Cmd.ExecuteNonQuery();
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateInsertTPADetailsHistoryTable(string preauth_status, string refno, string hid, string cancellationType)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        OleDbCommand Cmd2 = null;
        string updatequery = "";
        string updatequery1 = "";
        string updatequery2 = "";
        OleDbTransaction txn = null;
        try
        {
            updatequery = "UPDATE OP_TPADETAILS SET PREAUTHSTATUS=?  WHERE REFNO=?";
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
            Cmd.Parameters.AddWithValue("@REFNO", refno);
           
            updatequery1 = "UPDATE OP_HISTORYTABLE SET PREAUTHSTATUS=?  WHERE REFNO=? AND HISTORYID=?";
            Cmd1 = new OleDbCommand(updatequery1, conn);
            Cmd1.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
            Cmd1.Parameters.AddWithValue("@REFNO", refno);
            Cmd1.Parameters.AddWithValue("@HISTORYID", hid);
           
            updatequery2 = "UPDATE OP_HOSPDETAILS SET VCANCELLATIONTYPE=?  WHERE REFNO=?";
            Cmd2 = new OleDbCommand(updatequery2, conn);
            Cmd2.Parameters.AddWithValue("@VCANCELLATIONTYPE", cancellationType);
            Cmd2.Parameters.AddWithValue("@REFNO", refno);

            conn.Open();
            txn = conn.BeginTransaction();

            Cmd.Transaction = txn;
            Cmd1.Transaction = txn;
            Cmd2.Transaction = txn;

            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
            Cmd2.ExecuteNonQuery();

            txn.Commit();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Cmd1 != null) Cmd1.Dispose();
            if (Cmd2 != null) Cmd2.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillTpaInformation(string refno, string hid)
    {
        DataTable DT = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand selcmd = null;
        DataTable dt = null;
        try
        {
            string updatequery = "SELECT VID,convert(varchar(10),convert(date, VTIME,101),103)+' '+RIGHT(convert(varchar, convert(datetime, VTIME,101),100),7) VTIME,VREMARKS,SE_VID,(CONVERT(VARCHAR,cast(SE_VTIME as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( SE_VTIME as DATETIME),100),7))SE_VTIME,SE_VREMARKS,SE_VSTATUS FROM OP_CGHS_PREAUTH_VALID WHERE REFNO=? AND HID=?";
            selcmd = new OleDbCommand(updatequery, conn);
            selcmd.Parameters.AddWithValue("vrefno", refno);
            selcmd.Parameters.AddWithValue("vHID", hid);
            adpt = new OleDbDataAdapter(selcmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (selcmd != null) selcmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPreAuthResponseAmount(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string tparesponseQuery = "select TPARESPONSE,PREAUTHSTATUS,totalappamount,CLAIMSTATUS from OP_TPADETAILS where refno=@REFNO ";
            cmd = new SqlCommand(tparesponseQuery, conn1);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string TPAResponseNew(string entitycode, string authno, string payerremarks, string ddl, string appAmt, string appinwords, string userID, string totalAmt, string refno, string polno, string inscomp_code, string Claimno, string verifyFirstPreauthSubmit, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string trnDate)
    {
        SqlTransaction ot = null;
        SqlCommand cmd = null;
        string referNo = string.Empty;
        try
        {
            cmd = new SqlCommand("USP_OP_RESPONSE_AT_TPA_NEW", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            string timeNow = DateTime.Now.ToString();

            if (authno.Length > 25)
            {
                authno = authno.Substring(0, 25);
            }
            cmd.Parameters.AddWithValue("@vAUTHRIZATIONNO", authno);
            cmd.Parameters.AddWithValue("@vtparesponse", ddl);
            cmd.Parameters.AddWithValue("@vpreauthstatus", ddl);
            if (IsDouble(appAmt))
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(appAmt));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@vAPPAMOUNTWORDS", appinwords);
            cmd.Parameters.AddWithValue("@vAPPROVEDBY", userID);
            cmd.Parameters.AddWithValue("@vREMARKS", payerremarks);
            cmd.Parameters.AddWithValue("@vAUTHORIZEDTIME", timeNow);
            if (IsDouble(totalAmt))
            {
                cmd.Parameters.AddWithValue("@vtotalappamount", Convert.ToDouble(totalAmt));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vtotalappamount", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vRefNo", refno);
            cmd.Parameters.AddWithValue("@vCLAIMNO", Claimno);
            //cmd.Parameters.AddWithValue("vPOLICYNO", polno);
            cmd.Parameters.AddWithValue("@vPR_INSCOMP", inscomp_code);
            cmd.Parameters.AddWithValue("@vVerifyFirstPreauthSubmit", verifyFirstPreauthSubmit);

            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@vPreAuthSubmit ", trnDate);
            cmd.Parameters.Add("PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            ot = conn1.BeginTransaction();
            cmd.Transaction = ot;
            cmd.ExecuteNonQuery();

            //if (isfound)
            //{
            //    string zoneupd = "UPDATE PATIENTINFODETAILS SET TPAZONE=? WHERE refno=?";
            //    updateCommand = new OleDbCommand(zoneupd, conn);
            //    updateCommand.Transaction = ot;
            //    updateCommand.Parameters.AddWithValue("vTPAZONE", cghszone);
            //    updateCommand.Parameters.AddWithValue("vrefno", refno);
            //    updateCommand.ExecuteNonQuery();
            //    string zoneupd1 = "UPDATE HISTORYTABLE SET TPAZONE=? WHERE refno=?";
            //    updateCommand = new OleDbCommand(zoneupd, conn);
            //    updateCommand.Transaction = ot;
            //    updateCommand.Parameters.AddWithValue("vTPAZONE", cghszone);
            //    updateCommand.Parameters.AddWithValue("vrefno", refno);
            //    updateCommand.ExecuteNonQuery();
            //}

            ot.Commit();

            referNo = cmd.Parameters["PMJAY_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
            ot.Rollback();
            throw ex;
        }
        finally
        {
            if (ot != null) ot.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return referNo;
    }

    public void CancelPreauth(string refno, decimal appamt, string userid, string remarks, string strCancelFiles, string cancellationtype)
    {
        SqlCommand cmd = null;
        SqlTransaction txn = null;
        try
        {
            cmd = new SqlCommand("OP_PPN_PREAUTHCANCEL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vAPPAMOUNT", appamt);
            cmd.Parameters.AddWithValue("@vAPPAMTINWORDS", "Zero Only");
            cmd.Parameters.AddWithValue("@vTPARESPONSE", "");
            cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", "CANCEL");
            cmd.Parameters.AddWithValue("@vAPPROVEDBY", userid);
            cmd.Parameters.AddWithValue("@vREMARKS", remarks);
            cmd.Parameters.AddWithValue("@vCANCELFILE", strCancelFiles); 
            cmd.Parameters.AddWithValue("@vCANCELTYPE", cancellationtype);

            conn1.Open();
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();

            txn.Commit();
            conn1.Close();

        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }
    public string GetTpaCode(string refno)
    {
        string tpacode = "";
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "select TPACODE from OP_PATIENTINFODETAILS WITH (NOLOCK) where REFNO = @vrefno";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                tpacode = Convert.ToString(dt.Rows[0]["TPACODE"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return tpacode;
    }

    public string GetDccode(string refno)
    {
        string Dccode = "";
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "select DCCODE from OP_HOSPDETAILS where REFNO =@vrefno";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                Dccode = Convert.ToString(dt.Rows[0]["DCCODE"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return Dccode;
    }

    public DataTable FillTpaSearchInbox(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string commonquery = @"SELECT (case  when c.tparesponse  IS  null then CONVERT(varchar(6),DATEDIFF(second,datetime_new,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,datetime_new,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,datetime_new,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,datetime_new,GETDATE()) % 60), 2) else ' ' end)AGING, 
                                        CONVERT(varchar(6),DATEDIFF(second,H.DATETIME1,GETDATE())/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,H.DATETIME1,GETDATE()) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,H.DATETIME1,GETDATE()) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,H.DATETIME1,GETDATE()) % 60), 2) TOTAGING , 
                                        a.refno,a.PR_NAME,a.PR_TPA tpaname,convert(varchar(10),cast( c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) authorizedtime,convert(varchar(10), cast(c.AUTHORIZEDTIME as datetime),103)+' '+RIGHT(convert(varchar, cast(c.AUTHORIZEDTIME as datetime),100),7) dateorder,
                                        c.PREAUTHSTATUS,convert(varchar(10),convert(date, a.DATETIME_NEW,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.DATETIME_NEW,101),100),7)Adate,a.PR_POLNO,a.TPAZONE,d.DCNAME hospname,c.PREAUTHSTATUS status,FLOOR(c.TOTALAPPAMOUNT)TOTALAPPAMOUNT,a.mailstatus,a.lastpostedby,c.HOSPODE HOSPCODE,a.DATETIME_NEW,d.PACKAGE_PRO,c.tparesponse  
                                        FROM OP_TPADETAILS c WITH (NOLOCK), OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_HOSPDETAILS d WITH (NOLOCK) left outer join OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) on (d.REFNO=b.REFNO AND d.HIST_TABLE_SIZE=b.HID) left outer join OP_HISTORYTABLE H WITH (NOLOCK) on (d.REFNO= H.REFNO and H.HISTORYID='1') WHERE a.refno=c.refno AND a.refno=d.refno AND a.tpacode='demotpa' and a.refno is not null";
            if (tpaZone == ddlTpaZoneStr && tpaZone.Length>0)
            {
                commonquery = commonquery + " AND a.TPAZONE=? ";
            }
            if (userName.Trim().Length > 2)
            {
                commonquery = commonquery + " and(UPPER(a.pr_name) LIKE '%'+?+'%' OR UPPER(a.refno) LIKE '%'+?+'%' OR UPPER(a.pr_polno) LIKE '%'+?+'%' OR UPPER(a.pr_tpaid) LIKE ? + '%' ) ";
            }
            if (ddlTpaStr.Length > 0)
            {
                commonquery = commonquery + " and c.hospcode =? ";
            }

            commonquery = commonquery + searchQuery + " Order By datetime_new desc";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);

            if (tpaZone == ddlTpaZoneStr && tpaZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTPAZONE", tpaZone);
            }
            if (userName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vuserName", userName);
                cmd.Parameters.AddWithValue("@vrefno", userName);
                cmd.Parameters.AddWithValue("@pr_polno", userName);
                cmd.Parameters.AddWithValue("@pr_tpaid", userName);
            }
            if (ddlTpaStr.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vhospcode", ddlTpaStr);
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

    public DataTable GetHistoryInformation(string refno, string historyid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
//            string sql = @"SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.authorizedtime as DATETIME),100),7))authorizedtime1,
//                          (CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2 ,CONVERT(varchar(10),a.DATE_OF_REFERAL,103) DATE_OF_REFERAL,
//                          CONVERT(VARCHAR(10), a.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH, a.MARITAL_STATUS,a.IS_CHILD,CONVERT(VARCHAR(10),a.DATE_OF_BIRTH,103)DATE_OF_BIRTH  
//                          FROM  OP_HISTORYTABLE a LEFT OUTER JOIN OP_PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) WHERE a.refno=? AND a.historyid=?";
            string sql = @"SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.datetime_new as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.datetime_new as DATETIME),100),7))datetime3,CONVERT(varchar(10), a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1, 
                          CONVERT(varchar(10),a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,CONVERT(varchar(10),a.DATE_OF_REFERAL,103) DATE_OF_REFERAL1,(CONVERT(VARCHAR,cast(a.CARD_ISSUE_DATE as DATETIME),103))CARD_ISSUE_DATE1,
                          (CONVERT(VARCHAR,cast(a.AUTHORIZEDTIME as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.AUTHORIZEDTIME as DATETIME),100),7))processtime,approvedby,convert(varchar(10),convert(date, VTIME,101),103)+' '+RIGHT(convert(varchar, convert(datetime, VTIME,101),100),7) VTIME,VID,b.VILLAGE,a.MARITAL_STATUS,a.IS_CHILD,CEILING(a.APPAMOUNT) APPAMOUNT,
                           a.AUTHORIZEDTIME_NEW authorizedtime1,(CONVERT(VARCHAR,cast(a.DATETIME_NEW as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.DATETIME_NEW as DATETIME),100),7))SUBMISSIONTIME1,c.VREMARKS,c.VTIME,CONVERT(varchar(10),a.ADATE,103)ADATE1,p.EnrolmentType,t.*,p.AadhaarSeeding, convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1, convert(varchar(10),pd.SUBMIT_DATE,103) + ' ' + RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7) DraftSubmit1 FROM  
                          OP_HISTORYTABLE a WITH (NOLOCK) inner join OP_PATIENTINFODETAILS p WITH (NOLOCK) on p.REFNO=a.REFNO inner join OP_HOSPDETAILS h WITH (NOLOCK) on h.REFNO=a.REFNO inner join OP_PREAUTH_DRAFT pd WITH (NOLOCK) on pd.REFNO=a.REFNO left outer join Tbl_EnrolmentType t WITH (NOLOCK) on t.EnrolmentTypeID=p.EnrolmentType LEFT OUTER JOIN OP_PPN_PATADDINFO_HIST b WITH (NOLOCK) ON(a.refno=b.refno and a.HISTORYID=b.HID) left outer join OP_CGHS_PREAUTH_VALID c WITH (NOLOCK) on (a.REFNO = c.REFNO and a.HISTORYID=c.HID) WHERE a.refno=@vREFNO AND a.historyid=@vHISTORYID";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHISTORYID", historyid);
            Da = new SqlDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }

    public DataTable GetBrowserFiles(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10 FROM OP_BROWSER WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return dt;
    }

    public DataSet GetBalanceSumAssured(string refno, string entitycode, string isPISEnable)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("USP_OP_PPN_GETBALANCESUMASSURED", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vPISENABLE", isPISEnable);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataSet();
            da.Fill(preauthData);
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
        return preauthData;

    }

    public string[] DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
    {
        OleDbDataReader odr = null;
        OleDbDataReader odr1 = null;
        OleDbDataReader odr2 = null;
        OleDbDataReader odr3 = null;
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        OleDbCommand Cmd2 = null;
        OleDbCommand Cmd3 = null;
        string[] strSumValue = new string[4];
        string Qry = "";
        try
        {
            conn.Open();
            if (strRcardno.Trim().Length > 2)
            {
                Qry = @"SELECT TOTALAPPAMOUNT = ISNULL(aa.TOTALAPPAMOUNT, 0) + ISNULL(bb.TOTALAPPAMOUNT, 0) from 
                        (SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM PATIENTINFODETAILS P
	                    INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=? 
	                    AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                        OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%'))aa,
                        (SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM OP_PATIENTINFODETAILS P WITH (NOLOCK)
                        INNER JOIN OP_TPADETAILS T WITH (NOLOCK) ON P.REFNO=T.REFNO WHERE TPACODE=?
                        AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                        OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%')) bb";
                Cmd = new OleDbCommand(Qry, conn);
                Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd.Parameters.AddWithValue("@Rcardno1", strRcardno);
                Cmd.Parameters.AddWithValue("@Rcardno2", strRcardno);
                Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd.Parameters.AddWithValue("@Rcardno1", strRcardno);
                Cmd.Parameters.AddWithValue("@Rcardno2", strRcardno);

                odr = Cmd.ExecuteReader();
                if (odr.Read())
                {
                    strSumValue[0] = Convert.ToString(odr["TOTALAPPAMOUNT"].ToString());
                }
                else
                {
                    strSumValue[0] = "0";
                }
            }
            else
            {
                strSumValue[0] = "0";
            }

            if (strURN.Trim().Length > 2)
            {
                Qry = @"SELECT TOTALAPPAMOUNT = ISNULL(aa.TOTALAPPAMOUNT, 0) + ISNULL(bb.TOTALAPPAMOUNT, 0) from 
                        (SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM PATIENTINFODETAILS P
	                    INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=? 
	                    AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                        OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%'))aa,
                        (SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM OP_PATIENTINFODETAILS P WITH (NOLOCK)
                        INNER JOIN OP_TPADETAILS T WITH (NOLOCK) ON P.REFNO=T.REFNO WHERE TPACODE=?
                        AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                        OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%')) bb";

                Cmd1 = new OleDbCommand(Qry, conn);
                Cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd1.Parameters.AddWithValue("@URN", strURN);
                Cmd1.Parameters.AddWithValue("@URN", strURN);
                Cmd1.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd1.Parameters.AddWithValue("@URN", strURN);
                Cmd1.Parameters.AddWithValue("@URN", strURN);
                odr1 = Cmd1.ExecuteReader();
                if (odr1.Read())
                {
                    strSumValue[1] = Convert.ToString(odr1["TOTALAPPAMOUNT"].ToString());
                }
                else
                {
                    strSumValue[1] = "0";
                }
            }
            else
            {
                strSumValue[1] = "0";
            }

            Qry = @"SELECT ISNULL(P.POLSUM_ASSURED,0)POLSUM_ASSURED FROM PAYER_MEMBPOLICY P WITH (NOLOCK) INNER JOIN PAYER_MEMBDEMOGRAPHIC D WITH (NOLOCK) ON P.MEMBERID=D.MEMBERID
                    where D.ENTITYCODE=? and p.MEMBERID=?";
            Cmd2 = new OleDbCommand(Qry, conn);
            Cmd2.Parameters.AddWithValue("@entitycode", entitycode);
            Cmd2.Parameters.AddWithValue("@URN", strURN);
            //conn.Open();
            odr2 = Cmd2.ExecuteReader();
            if (odr2.Read())
            {
                strSumValue[2] = Convert.ToString(odr2["POLSUM_ASSURED"].ToString());
            }
            else
            {
                strSumValue[2] = "0";
            }


            Qry = @"SELECT ISNULL(P.POLSUM_ASSURED,0)POLSUM_ASSURED FROM PAYER_MEMBPOLICY P INNER JOIN PAYER_MEMBDEMOGRAPHIC D ON P.MEMBERID=D.MEMBERID
	                where D.ENTITYCODE=? and IDCARD_NO=?";
            Cmd3 = new OleDbCommand(Qry, conn);
            Cmd3.Parameters.AddWithValue("@entitycode", entitycode);
            Cmd3.Parameters.AddWithValue("@URN", strRcardno);
            odr3 = Cmd3.ExecuteReader();
            if (odr3.Read())
            {
                strSumValue[3] = Convert.ToString(odr3["POLSUM_ASSURED"].ToString());
            }
            else
            {
                strSumValue[3] = "0";
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (odr != null) odr.Dispose();
            if (Cmd1 != null) Cmd1.Dispose();
            if (odr1 != null) odr1.Dispose();
            if (Cmd2 != null) Cmd2.Dispose();
            if (odr2 != null) odr2.Dispose();
            if (Cmd3 != null) Cmd3.Dispose();
            if (odr3 != null) odr3.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strSumValue;
    }

    

    #region Previous claims
    public DataTable FillPreviousPreAuth(string entitycode, string membid, string cardno)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
			if ((membid.Length > 3) && (cardno.Length > 3))
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7))  PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and (UPPER(pr_tpaid)=? OR UPPER(pr_polno)=? OR UPPER(pr_tpaid)=? OR UPPER(pr_polno)=?) order by CONVERT(VARCHAR,AUTHORIZEDTIME,103) desc";
                sql = @"select 
		                         a.REFNO
		                        ,PR_NAME
		                        ,PR_TPAID
		                        ,PR_POLNO
		                        ,DCNAME
		                        ,PREAUTHSTATUS status
		                        ,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7))  PROCESSTIME
		                        ,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT 
                        From OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                        Where a.REFNO=b.REFNO And a.REFNO=c.REFNO And TPACODE=?
                        And (PR_TPAID_Clean=? OR PR_POLNO_Clean=? OR PR_TPAID_Clean=? OR PR_POLNO_Clean=?) 
                        Order By CONVERT(VARCHAR,AUTHORIZEDTIME,103) Desc";
            }
            else if (membid.Length > 3)
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME  AS DATETIME),100),7)) PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and ( UPPER(pr_tpaid)=? OR (UPPER(pr_polno)=? )) order by CONVERT(VARCHAR, AUTHORIZEDTIME,103) desc";
                sql = @"select   a.REFNO
		                        ,PR_NAME
		                        ,pr_tpaid
		                        ,pr_polno
		                        ,DCNAME
		                        ,preauthstatus status
		                        ,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME  AS DATETIME),100),7)) PROCESSTIME
		                        ,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT 
                        From OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                        Where a.REFNO=b.REFNO 
                        and a.REFNO=c.REFNO 
                        and TPACODE=? 
                        and ( PR_TPAID_Clean=? OR (PR_POLNO_Clean=? )) 
                        Order By CONVERT(VARCHAR, AUTHORIZEDTIME,103) Desc";
            }
            else if (cardno.Length > 3)
            {
                //sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,DCNAME,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and ( UPPER(pr_tpaid)=? OR UPPER(pr_polno)=? ) order by CONVERT(VARCHAR,AUTHORIZEDTIME,103) desc";
                sql = @"select a.REFNO
		                    ,PR_NAME
		                    ,pr_tpaid
		                    ,pr_polno
		                    ,DCNAME
		                    ,preauthstatus status
		                    ,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME
		                    ,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT 
                    From OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) 
                    Where a.REFNO=b.REFNO and a.REFNO=c.REFNO and TPACODE=? 
                    And  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) 
                    And ( PR_TPAID_Clean=? OR PR_POLNO_Clean=? ) 
                    Order By CONVERT(VARCHAR,AUTHORIZEDTIME,103) Desc";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("entitycode", entitycode);

            if ((membid.Length > 3) && (cardno.Length > 3))
            {
                cmd.Parameters.AddWithValue("param1", membid);
                cmd.Parameters.AddWithValue("param2", membid);
                cmd.Parameters.AddWithValue("param3", cardno);
                cmd.Parameters.AddWithValue("param4", cardno);
            }
            else if (membid.Length > 3)
            {
                cmd.Parameters.AddWithValue("param1", membid);
                cmd.Parameters.AddWithValue("param2", membid);
            }
            else if (cardno.Length > 3)
            {
                cmd.Parameters.AddWithValue("param1", cardno);
                cmd.Parameters.AddWithValue("param2", cardno);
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
    #endregion

    #region Earlier Related Preauth
    public DataTable FillEarlierRelatedPreauthData(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string Qry = @"SELECT PR.RELATED_RFNO REFNO, PD.PR_NAME,PD.PR_TPAID,PD.PR_POLNO,HD.DCNAME,TD.PREAUTHSTATUS STATUS,TD.AUTHORIZEDTIME PROCESSTIME,TD.APPAMOUNT TOTALAPPAMOUNT
                         FROM (SELECT * FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_1 AND HID=(SELECT MAX(HID) FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_2)) PR 
                         LEFT OUTER JOIN OP_PATIENTINFODETAILS PD WITH (NOLOCK) ON PR.RELATED_RFNO =PD.REFNO LEFT OUTER JOIN OP_HOSPDETAILS HD WITH (NOLOCK) ON PR.RELATED_RFNO=HD.REFNO 
                         LEFT OUTER JOIN OP_TPADETAILS TD WITH (NOLOCK) ON PR.RELATED_RFNO=TD.REFNO";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@REFNO_1", refno);
            cmd.Parameters.AddWithValue("@REFNO_2", refno);
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion

    #region MessageBox
    public string[] mailstatus(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string[] strArr = new string[2];
        try
        {
            string statusquery = "select mailstatus,lastpostedby from OP_PATIENTINFODETAILS WITH (NOLOCK) where refno=?";
            cmd = new OleDbCommand(statusquery, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);

            strArr[0] = Dt.Rows[0]["mailstatus"].ToString();
            strArr[1] = Dt.Rows[0]["lastpostedby"].ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strArr;
    }

    public void Updatepatientinfodetails(string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "Update OP_PATIENTINFODETAILS set mailstatus='old' where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
        }

    }

    public string[] Patientinfodetails(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string[] strArr = new string[5];
        try
        {
            string query_head = "select a.REFNO,DCNAME,pr_tpa,pr_name ,pr_tpaid from OP_PATIENTINFODETAILS a WITH (NOLOCK) left outer join OP_HOSPDETAILS b WITH (NOLOCK) on a.REFNO=b.REFNO where a.REFNO=?";
            cmd = new OleDbCommand(query_head, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
            strArr[0] = Dt.Rows[0]["pr_name"].ToString();
            strArr[1] = Dt.Rows[0]["DCNAME"].ToString();
            strArr[2] = Dt.Rows[0]["pr_tpa"].ToString();
            strArr[3] = Dt.Rows[0]["pr_tpaid"].ToString();
            strArr[4] = Dt.Rows[0]["refno"].ToString();
        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strArr;
    }

    public DataTable messagebox(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "select MSGID, MESSAGE, REFNO,convert(varchar(10), POSTEDON,103)+' '+RIGHT(convert(varchar, POSTEDON,100),7) POSTEDON, POSTEDBY from messagebox where refno=? order by postedon asc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void InsertMessageboxDetails(string refno, string message, string Username)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataReader odr_msgid = null;
        string query_msgid = "";
        int msgid;
        try
        {
            query_msgid = "select max(msgid) from messagebox";
            cmd = new OleDbCommand(query_msgid, conn);
            conn.Open();
            odr_msgid = cmd.ExecuteReader();
            odr_msgid.Read();

            if (!Convert.IsDBNull(odr_msgid[0]))
            {
                msgid = Convert.ToInt32(odr_msgid[0].ToString());
                msgid += 1;
            }
            else
            {
                msgid = 1;
            }
           //conn.Close();
            odr_msgid.Dispose();

            query_msgid = "Insert into messagebox values(?,?,?,sysdatetime(),?)";
            cmd1 = new OleDbCommand(query_msgid, conn);
            cmd1.Parameters.AddWithValue("vmsgid", msgid);
            cmd1.Parameters.AddWithValue("vmessage", message);
            cmd1.Parameters.AddWithValue("vrefno", refno);
            cmd1.Parameters.AddWithValue("vUsername", Username);
           //conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
        }

    }
    #endregion

    #region TPA Internal Messages
    public DataTable GetPPNMsgStatus(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adapter = null;
        DataTable Dt = null;
        try
        {
            string query = "select INT_MSG_STATUS,INT_MSG_LASTPOSTEDBY from OP_PPN_PATADDINFO  where refno=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            Dt = new DataTable();
            adapter = new OleDbDataAdapter(cmd);
            adapter.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adapter != null) adapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void UpdatePPNPatMsgStatus(string refno)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("Update OP_PPN_PATADDINFO set INT_MSG_STATUS='N' where refno=?", conn);
            cmd.Parameters.AddWithValue("@refno", refno);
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

    public void UpdateInsertPPNInternalMessage(string refno, string entitycode, string hid, string subject, string message, string userrole, string userid, string msgtype)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        try
        {

            string query_save_msg = "Insert into PPN_INTERNAL_MESSAGES(MSGID,REFNO,ENTITYCODE,HISTORYID,SUBJECT,MESSAGE,USERROLE,POSTEDON,POSTEDBY,MSGTYPE) VALUES((SELECT ISNULL(MAX(MSGID),0)+1 FROM PPN_INTERNAL_MESSAGES WHERE REFNO=?),?,?,?,?,?,?,GETDATE(),?,?)";
            cmd1 = new OleDbCommand(query_save_msg, conn);
            cmd1.Parameters.AddWithValue("@REFNO1", refno);
            cmd1.Parameters.AddWithValue("@REFNO2", refno);
            cmd1.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd1.Parameters.AddWithValue("@HISTORYID", hid);
            cmd1.Parameters.AddWithValue("@SUBJECT", subject);
            cmd1.Parameters.AddWithValue("@MESSAGE", message);
            cmd1.Parameters.AddWithValue("@USERROLE", userrole);
            cmd1.Parameters.AddWithValue("@POSTEDBY", userid);
            cmd1.Parameters.AddWithValue("@MSGTYPE", msgtype);

            query_save_msg = "Update OP_PPN_PATADDINFO set INT_MSG_STATUS='Y',INT_MSG_LASTPOSTEDBY=? where refno=?";
            cmd2 = new OleDbCommand(query_save_msg, conn);
            cmd2.Parameters.AddWithValue("@INT_MSG_LASTPOSTEDBY", userid);
            cmd2.Parameters.AddWithValue("@refno", refno);

            conn.Open();
            cmd1.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd1 != null) cmd1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetPPNInternalMessage(string refno, string entitycode, string type)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adapter = null;
        DataTable Dt = null;
        try
        {
            string query = "select a.*, convert(varchar(10), a.postedon,103)+' '+RIGHT(convert(varchar, a.postedon,100),7) POSTEDON1 from PPN_INTERNAL_MESSAGES a where refno=? and entitycode=? and msgtype=? order by a.postedon desc";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@type", type);
            adapter = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            adapter.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adapter != null) adapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }
    #endregion

    #region  Authorization Letter
    public DataTable ViewLBApprovalLetter(string refno, string historyId)
    {
        DataTable dt = null;
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            string getTPAresponse = "SELECT TPARESPONSE,TPACODE FROM OP_HISTORYTABLE WHERE REFNO = @vrefno and historyid=@vhistoryId ";
            cmd = new SqlCommand(getTPAresponse, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vhistoryId", historyId);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion

    #region OPMIS
    //public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string DCCODE, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    {

        DataTable globalDataTable = null;
        string condition = "";
        string conditon1 = "";

        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;

        try
        {
            string commonquery = "";
            string dateSearchCommand = ValidDate;

            switch (entitytype)
            {
                case "D":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND tpazone =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,DCNAME,pr_tpa,tpazone,'' IP_OPNO , convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,claimstatus status,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,hospcode,tpacode,claimsubtime dateorder,claimprotime dateorder1,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,FLOOR(CLAIMAPPAMOUNT) TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM patientinfodetails a,tpadetails e,hospdetails c,TPACLAIMSINFO b WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and hospcode=? " + condition + " " + dateSearchCommand + ") ss where refno is not null " + conditon1 + "  order by dateorder desc";
                    }
                    else
                    {
                        commonquery = @"select * from (select a.refno,pr_name,pr_sex,pr_age,pr_tpa,DCNAME ,tpazone,'' IP_OPNO ,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,CONVERT(DATETIME,DATETIME_NEW,103) dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) where a.refno=b.refno and a.refno=c.refno and DCCODE=? " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc ";
                    }
                    break;

                case "T":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP =? ";
                    }
                    if (DCCODE.Length > 3)
                    {
                        condition += " AND  DCCODE =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }
                    if (Village.Length > 3)
                    {
                        condition += " AND x.village =? ";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND x.district =?";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND x.FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND x.FAMILYTYPE  =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        conditon1 += " AND z.AGENTCODE  =? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,tpazone,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2),DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,claimstatus status,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,hospcode,tpacode,claimsubtime dateorder,claimprotime dateorder1,b.vtime dateorder2,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,CONVERT(varchar(6),DATEDIFF(second,b.vtime,claimsubtime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,claimsubtime) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,a.DDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,a.DDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,a.DDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,a.DDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName FROM " + viewname + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                        }
                        else
                        {
                            commonquery = "select q.*,z.AGENTNAME   from (SELECT a.refno,pr_name,pr_sex,pr_age,a.PR_TPAID,hospname,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.familytype,convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=?  " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID) where refno is not null " + conditon1 + " order by dateorder desc";
                        }
                    }
                    else
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "select * from (SELECT a.refno,pr_name,pr_sex,pr_age ,DCNAME,pr_tpa,TPAZONE,convert(varchar(10), DATETIME_NEW,103)+' '+RIGHT(convert(varchar, DATETIME_NEW,100),7)DATETIME ,convert(varchar(10), CONVERT(DATETIME,authorizedtime,101),103)+' '+RIGHT(convert(varchar, CONVERT(DATETIME,authorizedtime,101),100),7)AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1 ,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,claimsubtime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,claimsubtime) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                        }
                        else
                        {
                            commonquery = "select  q.*,z.AGENTNAME,z.AGENTCODE  from (SELECT a.refno,pr_name,pr_sex,pr_age ,a.PR_TPAID,DCNAME,pr_tpa,TPAZONE,x.FAMILYCARDTYPE,x.village,x.district,x.FAMILYTYPE,CONVERT(VARCHAR,DATETIME_NEW,103) + ' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+ ' '+ RIGHT(CONVERT(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from OP_PATIENTINFODETAILS a WITH (NOLOCK),OP_TPADETAILS b WITH (NOLOCK),OP_HOSPDETAILS c WITH (NOLOCK) left outer join OP_PPN_PATADDINFO x WITH (NOLOCK)  on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=?  " + condition + " " + dateSearchCommand + " )q LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=q.PR_TPAID)  where refno is not null  " + conditon1 + " order by dateorder desc";
                        }
                    }
                    break;


                case "HS":

                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
                    }
                    if (DCCODE.Length > 3)
                    {
                        condition += " AND DCCODE =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND tpazone=? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,tpazone, convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + '' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,claimstatus status,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,hospcode,tpacode,claimsubtime dateorder,claimprotime dateorder1,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM patientinfodetails a,tpadetails e,hospdetails c,TPACLAIMSINFO b WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                    }
                    else
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,tpazone, ISNULL( Convert(VARCHAR,DATETIME_NEW,103)+' '+Right(Convert(VARCHAR,DATETIME_NEW,100),7),'Not Applicable') datetime ,Convert(VARCHAR,CONVERT(DATETIME,authorizedtime,101),103)+' '+Right(Convert(VARCHAR,CONVERT(DATETIME,authorizedtime,101),100),7) authorizedtime,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,preauthstatus status,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,hospcode,tpacode,DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1 ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno  " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc ";
                    }

                    break;

                case "I":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
                    }
                    if (DCCODE.Length > 3)
                    {
                        condition += " AND DCCODE =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and  CLAIMSTATUS =? ";
                        }
                        else
                        {
                            condition += " and  preauthstatus =? ";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND tpazone =? ";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 0 && Age2.Length > 0)
                    {
                        conditon1 += " AND agegroup between ? and ? ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,hospname,pr_tpa,tpazone, convert(varchar(10), claimsubtime,103)+' '+RIGHT(convert(varchar, claimsubtime,100),7) datetime ,convert(varchar(10), claimprotime,103)+' '+RIGHT(convert(varchar, claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,claimstatus status,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT)*24,0) timediff2,hospcode,tpacode,claimsubtime dateorder,claimprotime dateorder1,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName FROM patientinfodetails a,tpadetails e,hospdetails c,TPACLAIMSINFO b WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and PR_INSCOMP =? " + condition + " " + dateSearchCommand + ")q where refno is not null " + conditon1 + " order by dateorder desc ";
                    }
                    else
                    {
                        commonquery = "select * from (SELECT  a.refno,pr_name,pr_sex,pr_age,hospname,preauthstatus ,pr_tpa,tpazone, ISNULL( Convert(VARCHAR,DATETIME_NEW,103)+' '+Right(Convert(VARCHAR,DATETIME_NEW,100),7),'Not Applicable') datetime ,Convert(VARCHAR,authorizedtime,103)+' '+Right(Convert(VARCHAR,authorizedtime,100),7) authorizedtime,CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,preauthstatus status,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,hospcode,tpacode,CONVERT(DATETIME,DATETIME_NEW,103) dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1 ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,'' district,'' village,'' FAMILYTYPE,'' FamilyCardType,'' AgentName from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and a.refno IS  NOT NULL and PR_INSCOMP =? " + condition + " " + dateSearchCommand + " )q where refno is not null " + conditon1 + " order by dateorder desc";
                    }

                    break;
                case "H":
                    break;
                case "C":
                    break;
                case "P":
                    break;
                case "B":
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            switch (entitytype)
            {
                case "T":
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    }
                    break;
                case "D":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    break;
            }
            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpacode", TpaCode);
            }
            if (DCCODE.Length > 3)
            //if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DCCODE", DCCODE);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@tpazone", tpazone);
            }
            if (Village.Length > 3)
            {
                cmd.Parameters.AddWithValue("@village", Village);
            }
            if (District.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", District);
            }

            if (CardType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@cardtype", CardType);
            }

            if (FamilyType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Familytype", FamilyType);
            }

            if (Gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vprsex", Gender);
            }
            if (TAT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@str1", str1);
                cmd.Parameters.AddWithValue("@str2", str2);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (Age1.Length > 0 && Age2.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vage1", Age1);
                cmd.Parameters.AddWithValue("@vage2", Age2);
            }
            if (AgentCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@agent", AgentCode);
            }
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable HospitalCasevolume(string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (RequestType.Equals("Claims"))
            {
                //sql = "SELECT ab.Tpa,ab.tpacode,ab.total,bc.processed FROM(SELECT  MAX(pr_tpa)Tpa,tpacode,COUNT(refno )total  FROM  " + viewname + " WHERE claimstatus<>'UNSUBMITTED' and pr_tpa NOT IN ('Select Tpa') " + dateQuery + " GROUP BY tpacode) ab LEFT OUTER JOIN(SELECT  MAX(pr_tpa)Tpa,tpacode,COUNT(refno )processed  FROM   " + viewname + " WHERE claimstatus<>'UNSUBMITTED' AND claimprotime IS NOT NULL and pr_tpa NOT IN ('Select Tpa') " + dateQuery + " GROUP BY tpacode) bc ON(ab.tpacode=bc.tpacode) order by Tpa asc";
            }
            else
            {
                //dateQuery = "CONVERT(VARCHAR,b.DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103)";
                sql = "SELECT ab.Tpa,ab.tpacode,ab.total,bc.processed FROM(SELECT  MAX(b.PR_TPA)Tpa,COUNT(b.REFNO) Total,b.TPACODE FROM  OP_TPADETAILS a left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join  OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO WHERE b.REFNO IS  NOT NULL and b.PR_TPA NOT IN ('Select Tpa')  " + dateQuery + "  GROUP BY b.TPACODE) ab LEFT OUTER JOIN(SELECT  MAX(pr_tpa)Tpa,COUNT(b.REFNO) processed,tpacode FROM OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join  OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO WHERE authorizedtime IS NOT NULL and pr_tpa NOT IN ('Select Tpa')  " + dateQuery + " GROUP BY b.tpacode) bc ON(ab.tpacode=bc.tpacode) order by Tpa asc";
            }
            cmd = new OleDbCommand(sql, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }

            }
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

    public DataSet TPACasevolume(string entitycode, string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da1 = null;
        OleDbCommand cmd2 = null;
        OleDbDataAdapter da2 = null;
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
        DataSet ds = null;
        string sql = "";
        string sql1 = "";
        string sql2 = "";
        string sql3 = "";
        try
        {
            if (RequestType.Equals("Claims"))
            {
                //sql = "SELECT ab.hospname,ab.hospcode,ab.total,bc.processed FROM(SELECT  MAX(hospname)hospname,hospcode,COUNT(refno )total  FROM  " + viewname + " WHERE claimstatus<>'UNSUBMITTED' " + dateQuery + " GROUP BY hospcode) ab LEFT OUTER JOIN(SELECT  MAX(hospname)hospname,hospcode,COUNT(refno )processed  FROM  " + viewname + " WHERE claimstatus<>'UNSUBMITTED' AND claimprotime IS NOT NULL  " + dateQuery + " GROUP BY hospcode) bc ON(ab.hospcode=bc.hospcode)order by hospname asc";
                //sql1 = "SELECT claimapprover,COUNT(refno) FROM " + viewname + " WHERE claimrespstatus IS NOT NULL and  CLAIMSTATUS<>'UNSUBMITTED' " + dateQuery + "   GROUP BY claimapprover";
                //sql2 = "SELECT vid,COUNT(a.refno)COUNT FROM " + viewname + " a,CGHS_PREAUTH_VALID b WHERE a.REFNO=b.REFNO and  a.HIST_TABLE_SIZE=b.HID AND VREMARKS IS NOT NULL " + dateQuery + " GROUP BY vid";
            }
            else
            {
                //dateQuery = "and  CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103)";
                sql = "SELECT ab.dcname,ab.DCCODE,ab.total,bc.processed FROM(SELECT  MAX(e.DCNAME)dcname,COUNT(a.REFNO) total,e.DCCODE FROM  OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO WHERE a.REFNO IS  NOT NULL   " + dateQuery + "  GROUP BY e.DCCODE) ab LEFT OUTER JOIN(SELECT  MAX(e.DCNAME)dcname,COUNT(a.REFNO) processed,e.DCCODE FROM OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e on a.REFNO=e.REFNO WHERE authorizedtime IS NOT NULL   " + dateQuery + "  GROUP BY e.DCCODE) bc ON(ab.DCCODE=bc.DCCODE) order by dcname asc ";
                sql1 = "SELECT a.APPROVEDBY,COUNT(a.REFNO) FROM  OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO  WHERE a.TPARESPONSE IS NOT NULL  " + dateQuery + "  GROUP BY a.APPROVEDBY";
            }
            cmd = new OleDbCommand(sql, conn);
            if (timetype != "ST" && timetype != "AT")
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                cmd.Parameters.AddWithValue("@tillparam1", ToDate);

                cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                cmd.Parameters.AddWithValue("@tillparam3", ToDate);

            }
            else
            {
                cmd.Parameters.AddWithValue("@fromparam", FromDate);
                cmd.Parameters.AddWithValue("@tillparam", ToDate);
                cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                cmd.Parameters.AddWithValue("@tillparam1", ToDate);
            }
            cmd1 = new OleDbCommand(sql1, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd1.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd1.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd1.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (sql2.Length > 3)
            {
                cmd2 = new OleDbCommand(sql2, conn);
                if ((FromDate.Length == 10) && (ToDate.Length == 10))
                {
                    if (timetype != "ST" && timetype != "AT")
                    {
                        cmd2.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam", ToDate);
                        cmd2.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam1", ToDate);
                    }
                    else
                    {
                        cmd2.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd2.Parameters.AddWithValue("@tillparam", ToDate);
                    }
                }
            }
            da = new OleDbDataAdapter(cmd);
            da1 = new OleDbDataAdapter(cmd1);
            da2 = new OleDbDataAdapter(cmd2);
            dt = new DataTable("dt");
            dt1 = new DataTable("dt1");
            dt2 = new DataTable("dt2");
            ds = new DataSet();

            if (sql.Length > 3)
                da.Fill(dt);
            ds.Tables.Add(dt);

            if (sql1.Length > 3)
                da1.Fill(dt1);
            ds.Tables.Add(dt1);

            if (sql2.Length > 3)
                da2.Fill(dt2);
            ds.Tables.Add(dt2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (da1 != null) da1.Dispose();
            if (cmd2 != null) cmd2.Dispose();
            if (da2 != null) da2.Dispose();
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
            if (dt2 != null) dt2.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return ds;
    }

    public DataTable TPABillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string sql = "";

        try
        {
            if (RequestType.Equals("Claims"))
            {
                if (hospcode.Length > 3)
                {
                    //sql = "SELECT  CONVERT(VARCHAR,claimsubtime,103)DAY,SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,claimsubtime,120)orderdata FROM " + viewname + " a left outer join EXTENDED_CLAIMS E on (a.REFNO=e.REFNO) WHERE claimstatus<>'UNSUBMITTED'  and hospcode=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,claimsubtime,103),CONVERT(VARCHAR,claimsubtime,120) order by orderdata desc";
                }
                else
                {
                    //sql = "SELECT MAX(hospname)hospname, SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,hospcode FROM  " + viewname + "  a left outer join EXTENDED_CLAIMS E on (a.REFNO=e.REFNO) WHERE claimstatus<>'UNSUBMITTED' " + dateQuery + " GROUP BY hospcode order by hospname asc";
                }
            }
            else
            {
                if (hospcode.Length > 3)
                {
                    //sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120)orderdata FROM " + viewname + " WHERE refno IS  NOT NULL and hospcode=? " + dateQuery + "  GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120) order by orderdata desc";
                    sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120)orderdata FROM OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO  WHERE a.REFNO IS  NOT NULL and e.DCCODE=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120) order by orderdata desc";
                }
                else
                {
                    //dateQuery = "and  CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103)  ";
                    //sql = "SELECT MAX(hospname)hospname,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,hospcode FROM " + viewname + " WHERE refno IS  NOT NULL " + dateQuery + "   GROUP BY hospcode order by hospname";
                    sql = "SELECT MAX(e.DCNAME)DCNAME,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,e.DCCODE FROM OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO WHERE a.REFNO IS  NOT NULL " + dateQuery + " GROUP BY DCCODE order by DCNAME";
                }
            }

            cmd = new OleDbCommand(sql, conn);
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospcodeparm", hospcode);
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }

            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable HospitalBillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable dt = null;
        int totalsize = 15;
        string sql = "";

        try
        {
            if (RequestType.Equals("Claims"))
            {
                if (tpacode.Length > 3)
                {
                    //sql = "SELECT  CONVERT(VARCHAR,claimsubtime,103)DAY,SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,claimsubtime,120) orderdata FROM " + viewname + " a left outer join EXTENDED_CLAIMS E on (a.REFNO=e.REFNO) WHERE claimstatus<>'UNSUBMITTED' and tpacode=? " + dateQuery + " GROUP BY CONVERT(VARCHAR,claimsubtime,103),CONVERT(VARCHAR,claimsubtime,120) order by orderdata desc";
                }
                else
                {
                    //sql = "SELECT MAX(pr_tpa)Tpa, SUM(CAST(ISNULL(BILLTOT ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(CLAIMAPPAMOUNT ,0)as FLOAT))appamt,tpacode FROM " + viewname + " a left outer join EXTENDED_CLAIMS E on (a.REFNO=e.REFNO) WHERE claimstatus<>'UNSUBMITTED' and pr_tpa NOT IN ('Select Tpa') " + dateQuery + " GROUP BY tpacode order by Tpa ASC";
                }
            }
            else
            {
                if (tpacode.Length > 3)
                {
                    //dateQuery = "and CONVERT(VARCHAR,DATETIME_NEW,103)=CONVERT(VARCHAR,GETDATE(),103) ";
                    sql = "SELECT CONVERT(VARCHAR,DATETIME_NEW,103)DAY,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,CONVERT(VARCHAR,DATETIME_NEW,120) orderdata FROM OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO  WHERE a.REFNO IS  NOT NULL and TPACODE=?  " + dateQuery + "  GROUP BY CONVERT(VARCHAR,DATETIME_NEW,103),CONVERT(VARCHAR,DATETIME_NEW,120)  order by orderdata desc ";
                }
                else
                {
                    sql = "select MAX(PR_TPA)Tpa,SUM(CAST(ISNULL(treatmentcost ,0)as FLOAT))reqamt,SUM(CAST(ISNULL(TOTALAPPAMOUNT ,0)as FLOAT))appamt,tpacode from  OP_TPADETAILS a WITH (NOLOCK) left outer join OP_PATIENTINFODETAILS b WITH (NOLOCK) on a.REFNO = b.REFNO left outer join  OP_PATIENTMEDIDETAIL c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join OP_PPN_PATADDINFO d WITH (NOLOCK) on a.REFNO = d.REFNO left outer join OP_HOSPDETAILS e WITH (NOLOCK) on a.REFNO=e.REFNO   WHERE a.REFNO IS  NOT NULL and pr_tpa NOT IN ('Select Tpa')  " + dateQuery + "  group by tpacode order by Tpa ASC";
                }
            }
            cmd = new OleDbCommand(sql, conn);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {

                if (tpacode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@hospcodeparm", tpacode);
                }
                if (timetype != "ST" && timetype != "AT")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }

            else
            {
                if (tpacode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@hospcodeparm", tpacode);
                }
            }

            dataAdapter = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            dataAdapter.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable PaqckageMIS(string entitycode, string entitytype, string tpazone, string TpaCode, string hospcode, string InsCode, string FromDate, string ToDate, string ValidDate)
    {
        DataTable dt = null;
        string condition = "";
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;

        try
        {

            string DateCondition = ValidDate;
            switch (entitytype)
            {
                case "T":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND DCCODE=?";
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =? ";
                    }
                    sql = "SELECT PACKAGE_PRO,COUNT(refno)volume,SUM(CAST(PACKAGE_RATE as float))totpackagerate,SUM(CAST(reqamt AS float)) reqamt,SUM(CAST(appamt as float)) appamt,? as fromdate,? as todate FROM(SELECT PACKAGE_PRO,PACKAGE_RATE,a.refno,DBO.Translate(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CONVERT(INTEGER,TOTALAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno  AND PACKAGE_PRO IS NOT NULL AND  PACKAGE_PRO NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                            "UNION SELECT PACKAGE_PROC2 PACKAGE_PRO,PACKAGE_RATE2 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CONVERT(INTEGER,TOTALAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC2 IS NOT NULL AND PACKAGE_RATE2 IS NOT NULL AND  PACKAGE_RATE2 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                            "UNION SELECT  PACKAGE_PROC3 PACKAGE_PRO,PACKAGE_RATE3 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CONVERT(INTEGER,TOTALAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC3 IS NOT NULL AND PACKAGE_RATE3 IS NOT NULL AND  PACKAGE_RATE3 NOT IN('Select') AND a.tpacode=?  " + condition + " " + DateCondition + " " +
                            "UNION SELECT PACKAGE_PROC4 PACKAGE_PRO,PACKAGE_RATE4 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CONVERT(INTEGER,TOTALAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC4 IS NOT NULL AND PACKAGE_RATE4 IS NOT NULL AND  PACKAGE_RATE4 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + " " +
                            "UNION SELECT PACKAGE_PROC5 PACKAGE_PRO,PACKAGE_RATE5 PACKAGE_RATE,a.refno,DBO.TRANSLATE(UPPER(treatmentcost),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')reqamt,DBO.Translate(UPPER(CONVERT(INTEGER,TOTALAPPAMOUNT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')appamt FROM OP_PATIENTINFODETAILS a,OP_TPADETAILS b,OP_HOSPDETAILS c,OP_PPN_PATADDINFO d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno AND PACKAGE_PROC5 IS NOT NULL AND PACKAGE_RATE5 IS NOT NULL AND  PACKAGE_RATE5 NOT IN('Select') AND a.tpacode=? " + condition + " " + DateCondition + ")r GROUP BY PACKAGE_PRO order by volume desc ";
                    break;
                case "HS":
                    break;
                case "I":
                    break;//done
            }
            cmd = new OleDbCommand(sql, conn);

            switch (entitytype)
            {
                case "T":
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {

                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode1", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode1", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE1", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode2", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode2", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE2", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode3", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode3", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE3", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode4", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode4", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode4", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE4", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam4", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam4", ToDate);
                    }
                    break;
                case "HS":
                    //cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }

                    // cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode1", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode1", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE1", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    }

                    //cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode2", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode2", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE2", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    }

                    // cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode3", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode3", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE3", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                    }

                    //cmd.Parameters.AddWithValue("@ventitycode4", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode4", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode4", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE4", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam4", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam4", ToDate);
                    }
                    break;
                case "I":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode1", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode1", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE1", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode2", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode2", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE2", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam2", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam2", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode3", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode3", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE3", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam3", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam3", ToDate);
                    }

                    cmd.Parameters.AddWithValue("@ventitycode4", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode4", TpaCode);
                    }
                    if (hospcode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@hospcode4", hospcode);
                    }
                    if (tpazone.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@TPAZONE4", tpazone);
                    }
                    if ((FromDate.Length == 10) && (ToDate.Length == 10))
                    {
                        cmd.Parameters.AddWithValue("@fromparam4", FromDate);
                        cmd.Parameters.AddWithValue("@tillparam4", ToDate);
                    }
                    break;
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            if (sql.Length > 3)
            {
                da.Fill(dt);
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    {
        DataTable globalDataTable = null;
        string condition = "";
        string condition1 = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter dataAdapter = null;
        String str = "";    //shyjith
        string strPar = "";
        try
        {
            string commonquery = "";
            string dateSearchCommand = ValidDate;
            switch (entitytype)
            {
                case "D":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND tpacode =? ";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND preauthstatus =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND TPAZONE =?";
                    }

                    if (Gender.Length > 3)
                    {
                        condition += " AND pr_sex =? ";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                        }
                        else
                        {
                            condition += " and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(authorizedtime AS datetime)-cast(DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition1 += " AND agegroup between ? and ? ";
                    }

                    if (reqtype.Contains("Claims"))//need to check
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,pr_tpa,TPAZONE,pr_corp,adate,ddate,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,PREAUTHAMT,billamt,'' fstsubtime,hospcode,''hospadd,pr_add,ip_opno,PDIAGNOSIS1,agegroup FROM( SELECT a.refno,pr_name,pr_sex,PR_AGE, pr_tpa,hospname,TPAZONE,adate,ddate,convert(VARCHAR, claimsubtime,103)+' '+RIGHT(convert(VARCHAR, claimsubtime,100),7) datetime ,convert(VARCHAR, claimprotime,103)+' '+RIGHT(convert(VARCHAR, claimprotime,100),7) authorizedtime ,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status,claimsubtime dateorder,claimprotime dateorder1,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,hospcode,pr_corp,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS e,HOSPDETAILS c,TPACLAIMSINFO b,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND CLAIMSTATUS<>'UNSUBMITTED' AND hospcode=? " + condition + " " + dateSearchCommand + "  )r1 where refno is not null  " + condition1 + " ";
                    }
                    else
                    {
                        commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,pr_tpa,TPAZONE,pr_corp,adate,ddate,convert(VARCHAR, CAST(  DATETIME AS DATETIME),103)+' '+RIGHT(convert(VARCHAR, CAST(  DATETIME AS DATETIME),100),7) DATETIME,convert(VARCHAR,CAST( authorizedtime AS DATETIME),103)+' '+RIGHT(convert(VARCHAR,CAST(  authorizedtime AS DATETIME),100),7) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,TOTALAPPAMOUNT,pr_polno,POLTYPE,billamt,fstsubtime,hospcode,''hospadd,pr_add,ip_opno,PDIAGNOSIS1 FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT a.refno,pr_name,pr_sex,PR_AGE, pr_tpa,hospname ,TPAZONE,pr_corp,adate,ddate,DATETIME1 DATETIME ,authorizedtime AUTHORIZEDTIME ,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,authorizedtime,101),claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,DATETIME1,101),CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME1 AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status,CONVERT(DATETIME,DATETIME1,101)dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,hospcode,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno  AND a.refno IS NOT NULL AND hospcode=? " + condition + " " + dateSearchCommand + ")c LEFT OUTER JOIN(SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno) where c.refno is not null  " + condition1 + "   )r1 ORDER BY dateorder DESC ";
                    }
                    break;

                case "T":
                    if (TpaCode.Length > 3)
                    {
                        condition += " AND a.PR_INSCOMP=?";
                    }
                    if (hospcode.Length > 3)
                    {
                        condition += " AND c.DCCODE=?";
                    }
                    if (status.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            condition += " AND e.CLAIMSTATUS =?";
                        }
                        else
                        {
                            condition += " AND b.PREAUTHSTATUS =?";
                        }
                    }
                    if (tpazone.Length > 3)
                    {
                        condition += " AND a.TPAZONE =? ";
                    }

                    if (Village.Length > 3)
                    {
                        condition += " AND x.VILLAGE =?";
                    }

                    if (District.Length > 3)
                    {
                        condition += " AND x.DISTRICT =? ";
                    }

                    if (CardType.Length > 3)
                    {
                        condition += " AND x.FAMILYCARDTYPE =? ";
                    }

                    if (FamilyType.Length > 3)
                    {
                        condition += " AND x.FAMILYTYPE = ?";
                    }
                    if (Gender.Length > 3)
                    {
                        condition += " AND a.PR_SEX =?";
                    }
                    if (TAT.Length > 3)
                    {
                        if (reqtype.Contains("Claims"))
                        {
                            if (timetype.Equals("FST"))
                            {
                                condition += " and CAST( CAST(e.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(e.claimprotime as DATETIME)-CAST(ch.claimsubtime AS DATETIME) AS INT)<? ";
                                str = " AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) "; //sj

                            }
                            else
                            {
                                condition += " and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)>=? and CAST( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME) AS INT)<? ";
                                str = " AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) "; //sj
                            }
                        }
                        else
                        {
                            condition += " AND (cast(CAST(b.authorizedtime AS datetime)-cast(a.DATETIME_NEW as datetime) as INT)*24)>=? and (cast(CAST(b.authorizedtime AS datetime)-cast(a.DATETIME_NEW as datetime) as INT)*24)<? ";
                        }
                    }
                    if (Age1.Length > 3 && Age2.Length > 3)
                    {
                        condition += " AND a.PR_AGE between ? and ? ";
                    }
                    if (AgentCode.Length > 3)
                    {
                        //condition1 += " AND z.AGENTCODE  = ? ";
                        condition += " AND z.AGENTNAME  = ? ";
                    }
                    if (msssg.Equals("Select Claims TAT") || msssg.Equals("0-7"))
                    {
                        msssg = "0";
                        strPar = "";
                    }
                    else
                    {
                        strPar = ")";
                        msssg = " SUBSTRING(TATI ,0,2) ";
                    }
                    if (reqtype.Contains("Claims"))
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "SELECT a.*,CONVERT(VARCHAR,b.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.CLAIMSUBTIME,100),7)FirstDATE,''hospadd FROM ( SELECT a.refno,pr_name,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2 ,CONVERT(varchar(6),DATEDIFF(second,b.vtime,claimsubtime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,claimsubtime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,claimsubtime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,claimsubtime) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,c.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,(CASE WHEN claimrespstatus  IS  NULL THEN ''  ELSE claim_remarks END)payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) LEFT OUTER JOIN  TPACLAIMSINFO c ON(c.REFNO=a.refno)WHERE CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateSearchCommand + ")a ,CLAIMSHISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and  a.refno is not null " + condition1 + " ORDER BY dateorder DESC ";
                        }
                        else
                        {
                            if (timetype.Equals("FST"))
                            {
                                // commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?                            " + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                                commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [ClaimsHead ID],REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM  (SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,ch.CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,ch.CLAIMSUBTIME,100),7) DATETIME ,e.CLAIMPROTIME AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,e.CLAIMPROTIME) % 60), 2) timediff,(ROUND(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(e.CLAIMPROTIME as DATETIME)-CAST(ch.CLAIMSUBTIME AS DATETIME)) AS INT),0) timediff2,e.CLAIMSTATUS status, ch.CLAIMSUBTIME dateorder,e.CLAIMPROTIME dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,ch.CLAIMSUBTIME,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,e.CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,ex.CMO_STATUS ,ex.CMO_BY,ex.CLAIMHEAD_BY,ex.CLAIMHEAD_STATUS FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) left outer join CLAIMSHISTORYTABLE ch on(a.REFNO=ch.REFNO and HISTORYID='1') ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno)  WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND TPACODE=?                            " + condition + " " + dateSearchCommand + ")g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";
                            }
                            else
                            {
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,fstsubtime,datetime,AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,CONVERT(VARCHAR,claimprotime,103)+' '+RIGHT(CONVERT(VARCHAR,claimprotime,100),7) AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0) timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2) TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST(SUBSTRING(TATI ,0,2)as int)+ 1)  WHERE refno IS NOT NULL AND ( ISNULL(CAST(SUBSTRING(TATI ,0,2)as int)+1,0) BETWEEN ISNULL(cast(DELAYSTARTRANGE AS INT),0) AND ISNULL(cast(NEXT_TS_START AS INT),1000) " + condition1 + " ))ss ORDER BY dateorder DESC";
                                //commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT  ,REMARKS FROM(SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP)                                                                               ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //sj
                                commonquery = "SELECT  dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID , ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT ,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,PREAUTHAMT,billamt,BILLTOT,APVR_AMT,(CASE CMO_AMT when NULL then NULL else (CMO_AMT - APVR_AMT) end ) CMODIFF_AMT,CMO_AMT,(CASE CLAIMHEAD_AMT when NULL then NULL else (CLAIMHEAD_AMT - APVR_AMT) end )CLAIMHEADDIFF_AMT,CLAIMHEAD_AMT,TOTALAPPAMOUNT ,  DELAYSTARTRANGE ,PENALTY ,(TOTALAPPAMOUNT * (PENALTY / 100)) PENALTYAMT  ,(TOTALAPPAMOUNT - (TOTALAPPAMOUNT * (PENALTY / 100))) NETPAYAMT,APVR_BY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],CLAIMHEAD_STATUS [ClaimsHead Status],CLAIMHEAD_BY [Claimhead ID],REMARKS FROM (SELECT k.*, g.*,h.hospadd,h.city,''fstsubtime,z.agentcode,z.agentname FROM ( SELECT ex.APVR_AMT,ex.CMO_AMT,ex.CLAIMHEAD_AMT,x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,mc.INSCOMPNAME PR_INSCOMP,pr_sex,PR_AGE,hospname,hospcode,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,CLAIMSUBTIME,103)+' '+RIGHT(CONVERT(VARCHAR,CLAIMSUBTIME,100),7) DATETIME ,claimprotime AUTHORIZEDTIME,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,claimprotime)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,claimprotime) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,claimprotime) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,claimprotime) % 60), 2) timediff,(ROUND(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(claimprotime as DATETIME)-CAST(claimsubtime AS DATETIME)) AS INT),0)                                       timediff2,claimstatus status, claimsubtime dateorder,claimprotime dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,claimsubtime,CONVERT(DATETIME,b.DISCHARGEDATE,103)) % 60), 2)                    TATI,CLAIMAPPAMOUNT TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,TOTALAPPAMOUNT Preauthamt,'' billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup ,SUBSTRING(A.RELATION,CHARINDEX('|',A.RELATION)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT, ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment,e.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,ex.BILLTOT,ex.APVR_BY,a.REFERAL_TYPE,a.REFERRER_ID,a.DATE_OF_REFERAL,ex.CMO_STATUS,ex.CMO_BY,ex.CLAIMHEAD_STATUS,ex.CLAIMHEAD_BY FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP)                                                                               ,TPADETAILS e,HOSPDETAILS c,EXTENDED_CLAIMS ex,TPACLAIMSINFO b,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=e.refno AND a.refno=d.refno AND a.refno=ex.refno AND c.CLAIM_HIST_TABLE_SZ=ex.HID AND CLAIMSTATUS<>'UNSUBMITTED' AND tpacode=? " + condition + " " + dateSearchCommand + " )g  LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  LEFT OUTER JOIN( SELECT * FROM(  select   p.DELAYSTARTRANGE DELAYSTARTRANGE,CAST(p.PENALTY as int)PENALTY,q.DEL NEXT_TS_START from(select  b.DELAYSTARTRANGE,b.ENTITYCODE,b.POLICYID,b.PENALTY,b.rank,ROW_NUMBER()over(order by b.rank) row from(SELECT  DELAYSTARTRANGE ,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank  FROM MASTERPENALTY)b)p,(select  a.DEL,a.ENTITYCODE,a.POLICYID,a.PENALTY,a.rank ,ROW_NUMBER()over(order by a.rank) row from(SELECT  DELAYSTARTRANGE DEL,ENTITYCODE,POLICYID,PENALTY,RANK() OVER (ORDER BY DELAYSTARTRANGE) rank,row_number() OVER (ORDER BY DELAYSTARTRANGE)row1   FROM MASTERPENALTY)a where a.row1>1 )q where p.row =q.row and p.ENTITYCODE=? AND p.POLICYID='0' )r)k ON  (k.DELAYSTARTRANGE < CAST( " + msssg + " as int)+ 1)  WHERE refno IS NOT NULL " + str + condition1 + strPar + " )ss ORDER BY dateorder DESC";  //amit
                            }
                        }
                    }
                    else
                    {
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            commonquery = "SELECT a.*,CONVERT(VARCHAR,b.datetime1,103)+' '+ RIGHT(CONVERT(VARCHAR,b.DATETIME1,100),7) FirstDATE,''hospadd FROM ( SELECT a.refno,pr_name,hospname,pr_tpa,TPAZONE,pr_corp,adate,ddate,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,CONVERT(VARCHAR,authorizedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,authorizedtime,100),7) AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2) timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,round(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT)*24,0) timediff2,preauthstatus status, DATETIME_NEW dateorder,CONVERT(DATETIME,authorizedtime,101) dateorder1,CONVERT(VARCHAR,b.VTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.VTIME,100),7) VALID_TIME,b.vtime dateorder2,CONVERT(varchar(6),DATEDIFF(second,b.vtime,DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,b.vtime,DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,b.vtime,DATETIME_NEW) % 60), 2) TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,b.VREMARKS Validator_remarks,CASE WHEN tparesponse  IS  NULL THEN ''  ELSE REMARKSP END payer_remarks,vid,pr_add,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup FROM " + viewname + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE a.refno IS NOT NULL " + condition + " " + dateSearchCommand + " )a ,HISTORYTABLE b WHERE a.REFNO=b.REFNO AND b.historyid='1' and a.refno is not null  " + condition1 + " ORDER BY dateorder DESC ";
                        }
                        else
                        {
                            if (timetype.Equals("FST"))
                            {
                                // commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?" + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                                commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date],REMARKS FROM(SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM( SELECT c.*,d.fstsubtime fstsubtime FROM (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL  FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?" + condition + " AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL " + dateSearchCommand + " " + condition1 + " )r1  ORDER BY dateorder DESC";
                            }
                            else
                            {
                                //commonquery = "SELECT dateorder,refno,pr_name,pr_sex,PR_AGE,TPAZONE,hospname,hospadd,city,TREATDOCTOR ,PATIENTID,ip_opno,MEMBCATEGORY,PR_INSCOMP,pr_corp,EMPLOYER_VILLAGE ,EMPLOYER_TALUK ,EMPLOYER_DISTRICT,pr_polno,PR_TPAID,POLTYPE,PREM_RECIEPTNO,pr_add,village,district,FAMILYCARDTYPE,familytype,agentname,EMPLOYEENAME ,RELATION ,EMP_OCCUPATION ,adate,ddate,ROOMTYPE,(CONVERT(VARCHAR,cast(fstsubtime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( fstsubtime as datetime),100),7)) fstsubtime,datetime,(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,TIMEDIFF,STATUS,TATI,hospcode,ADAILMENT,PDIAGNOSIS1,ProposedLineTreatment,PACKAGE_PRO,PACKAGE_RATE,billamt,TOTALAPPAMOUNT,APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],REMARKS,REFERAL_TYPE [Referal Type] ,REFERRER_ID [Referal ID],DATE_OF_REFERAL [Referal Date] FROM (SELECT g.*,h.hospadd,h.city ,z.agentcode,z.agentname FROM ( SELECT c.*,d.fstsubtime fstsubtime FROM  (SELECT x.district,x.FAMILYCARDTYPE,x.village,x.familytype,a.refno,PR_TPAID,pr_name,pr_sex,mc.INSCOMPNAME PR_INSCOMP,PR_AGE,hospname,hospcode ,TPAZONE,pr_corp,adate,DDATE,CONVERT(VARCHAR,DATETIME_NEW,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME_NEW,100),7) DATETIME ,AUTHORIZEDTIME, CONVERT(varchar(6),DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,DATETIME_NEW,CONVERT(DATETIME,authorizedtime,101)) % 60), 2)timediff,(ROUND(CAST(( CAST(authorizedtime as DATETIME)-CAST(DATETIME_NEW AS DATETIME)) AS INT )*1440,3)) timediff1,'' timediff2,preauthstatus status, DATETIME_NEW dateorder ,CONVERT(DATETIME,authorizedtime,101) dateorder1,'' VALID_TIME,'' TAT_V,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,adate,103),DATETIME_NEW) % 60), 2) TATI,TOTALAPPAMOUNT,pr_polno,pr_poltype poltype,treatmentcost billamt,pr_add,TPACODE,ip_opno,PDIAGNOSIS1,(CASE WHEN CHARINDEX('Years',pr_age,1)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age,1) ='0' THEN '0' END END END)agegroup,SUBSTRING(A.RELATION,CAST(CHARINDEX(A.RELATION,'|')AS int)+1,30) RELATION ,C.ROOMTYPE ,C.ROOMRENT ,x.MEMBCATEGORY ,x.PREM_RECIEPTNO ,x.EMP_OCCUPATION ,x.EMPLOYER_VILLAGE ,x.EMPLOYER_TALUK ,x.EMPLOYER_DISTRICT , ((CASE d.INVESTIGATION when NULL then '' else 'Investigations: ' + d.INVESTIGATION + '; ' end)  +  (CASE d.INTENSIVECARE when NULL then '' else 'Intensive Care: ' + d.INTENSIVECARE + '; ' end)   +   (CASE d.MEDICALMANGEMENT when NULL then '' else 'Medical Management: ' + d.MEDICALMANGEMENT + '; ' end) + (CASE d.SURGICALMANAGEMENT when NULL then '' ELSE 'Surgical Management: ' + d.SURGICALMANAGEMENT + '; ' end )   +  (CASE d.PROPOSEDOTHERS when NULL then '' else 'Other Treatments: ' + d.PROPOSEDOTHERS + ';' end) ) ProposedLineTreatment, b.REMARKS,c.PACKAGE_PRO,c.PACKAGE_RATE ,a.EMPLOYEENAME ,d.ADAILMENT ,c.TREATDOCTOR ,c.PATIENTID,b.APPROVEDBY  ,x.CMO_STATUS,x.CMO_BY ,a.REFERAL_TYPE ,a.REFERRER_ID  ,CONVERT(VARCHAR ,a.DATE_OF_REFERAL ,103)DATE_OF_REFERAL  FROM PATIENTINFODETAILS a LEFT OUTER JOIN MASTERINSURANCECOMPANY mc ON(mc.INSCOMPCODE=a.PR_INSCOMP) ,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d LEFT OUTER JOIN PPN_PATADDINFO x ON(d.refno=x.refno) WHERE  a.refno=b.refno AND a.refno=c.refno  AND a.refno=d.refno AND a.tpacode=?" + condition + " " + dateSearchCommand + "  AND a.refno IS NOT NULL )c LEFT OUTER JOIN(SELECT refno,DATETIME1  fstsubtime FROM HISTORYTABLE WHERE historyid='1')d ON(c.refno=d.refno))g LEFT OUTER JOIN(SELECT hospcode,(CAST(hno as varchar) + ' ' + CAST(street as varchar) + ' ' + CAST(loc as varchar) + ' ' + CAST(areacode as varchar))hospadd,LOC city FROM MASTERHOSPITAL)h ON (g.hospcode=h.hospcode) LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z ON (z.memberid=g.PR_TPAID)  WHERE refno IS NOT NULL  " + condition1 + " )r1  ORDER BY dateorder DESC";
                                commonquery = @"select a.DATETIME_NEW dateorder,a.REFNO,a.PR_NAME,a.PR_SEX,a.PR_AGE,a.TPAZONE,c.DCNAME,mdc.HNO dcaddress,mdc.LOC city ,c.TREATDOCTOR,a.PATIENT_IP_NO,x.MEMBCATEGORY,a.PR_INSCOMP,a.PR_POLNO,a.PR_TPAID,a.PR_ADD,x.VILLAGE,
                                                x.DISTRICT,x.FAMILYCARDTYPE,x.FAMILYTYPE,z.AGENTNAME,a.FAMILY_HEAD_NAME EMPLOYEENAME,a.RELATION,CONVERT(VARCHAR,cast(c.ADATE as datetime),103)ADATE,(CONVERT(VARCHAR,cast(e.DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( e.DATETIME1 as datetime),100),7)) fstsubtime,
                                                (CONVERT(VARCHAR,cast(a.DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( a.DATETIME1 as datetime),100),7)) DATETIME1,(CONVERT(VARCHAR,cast(b.AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,CAST( b.AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,
                                                CONVERT(varchar(6),DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,b.AUTHORIZEDTIME,101))/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,b.AUTHORIZEDTIME,101)) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,b.AUTHORIZEDTIME,101)) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,a.DATETIME_NEW,CONVERT(DATETIME,b.AUTHORIZEDTIME,101)) % 60), 2)timediff,
                                                b.PREAUTHSTATUS STATUS,CONVERT(varchar(6),DATEDIFF(second,CONVERT(DATETIME,c.ADATE,103),a.DATETIME_NEW)/86400) + ' ' + RIGHT('0' + CONVERT(varchar(6),(DATEDIFF(second,CONVERT(DATETIME,c.ADATE,103),a.DATETIME_NEW) % 86400)/3600),2) + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second,CONVERT(DATETIME,c.ADATE,103),a.DATETIME_NEW) % 86400)%3600) / 60), 2) + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second,CONVERT(DATETIME,c.ADATE,103),a.DATETIME_NEW) % 60), 2) TATI,
                                                c.DCCODE,d.EARHISOFAILMENT,c.PACKAGE_PRO,c.PACKAGE_RATE,c.TREATMENTCOST billamt,b.TOTALAPPAMOUNT,b.APPROVEDBY [Approved By],CMO_STATUS [CMO Status],CMO_BY [CMO ID],b.REMARKS [REMARKS],a.REFERAL_TYPE [Referal Type] ,a.REFERRER_ID [Referal ID] ,CONVERT(VARCHAR,cast(a.DATE_OF_REFERAL as datetime),103)[Referal Date] from OP_PATIENTINFODETAILS a WITH (NOLOCK) left outer join OP_TPADETAILS b WITH (NOLOCK) on a.REFNO=b.REFNO left outer join OP_HOSPDETAILS c WITH (NOLOCK) on a.REFNO=c.REFNO
                                                left outer join OP_PATIENTMEDIDETAIL d WITH (NOLOCK) on a.REFNO = d.REFNO LEFT OUTER JOIN OP_PPN_PATADDINFO x WITH (NOLOCK)  ON a.refno=x.refno left outer join OP_HISTORYTABLE e WITH (NOLOCK) on (a.REFNO=e.REFNO and e.HISTORYID ='1') LEFT OUTER JOIN MASTERINSURANCECOMPANY mc WITH (NOLOCK)  ON(mc.INSCOMPNAME=a.PR_INSCOMP) left outer join MASTERDCLAB mdc WITH (NOLOCK) on mdc.DCLABCODE = c.DCCODE LEFT OUTER JOIN PAYER_MEMBDEMOGRAPHIC z WITH (NOLOCK) ON (z.memberid=a.PR_TPAID)  WHERE a.REFNO IS NOT NULL   and a.TPACODE=? " + condition + " " + dateSearchCommand + " ORDER BY dateorder DESC";
                            }
                        }
                    }
                    break;
                case "HS":
                    break;
                case "I":
                    break;
            }
            cmd = new OleDbCommand(commonquery, conn);
            switch (entitytype)
            {
                case "H":
                    cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                    if (TpaCode.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                    }
                    break;

                case "T":
                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        if (hospcode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@hospcode", hospcode);
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                        if (TpaCode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@tpacode", TpaCode);
                        }
                        if (hospcode.Length > 3)
                        {
                            cmd.Parameters.AddWithValue("@hospcode", hospcode);
                        }
                    }
                    break;
                case "HS":
                    break;
                case "I":
                    break;
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TPAZONE", tpazone);
            }

            if (entitytype == "T")
            {
                if (Village.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@village", Village);
                }
                if (District.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@district", District);
                }
                if (CardType.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@cardtype", CardType);
                }

                if (FamilyType.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@familytype", FamilyType);
                }
            }

            if (Gender.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vprsex", Gender);
            }
            if (TAT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@str1", str1);
                cmd.Parameters.AddWithValue("@str2", str2);
            }
            if (entitytype == "T")
            {
                if (AgentCode.Length > 3)
                {
                    cmd.Parameters.AddWithValue("@agent", AgentCode);
                }
            }
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                if (timetype != "ST" && timetype != "AT" && timetype != "FST")
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);

                    cmd.Parameters.AddWithValue("@fromparam1", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam1", ToDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@fromparam", FromDate);
                    cmd.Parameters.AddWithValue("@tillparam", ToDate);
                }
            }
            if (reqtype == "Claims")
            {
                if (entitytype.Contains("T"))
                {
                    if (!(entitycode.Contains("CGHS")) && !(entitycode.Contains("ECHS")))
                    {
                        cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
                    }
                }
            }
            //if (Age1.Length > 3 && Age2.Length > 3)
            //{
            //    cmd.Parameters.AddWithValue("@vage1", Age1);
            //    cmd.Parameters.AddWithValue("@vage2", Age2);
            //}

            
            dataAdapter = new OleDbDataAdapter(cmd);
            globalDataTable = new DataTable();
            dataAdapter.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (dataAdapter != null)
                dataAdapter.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }
    #endregion

    # region Transaction Trial
    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch, string userrole)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string searchQuery = "";
            string datequery = "";
            if (username.Length > 2)
            {
                searchQuery = @" and UPPER(a.PR_NAME) LIKE '%'+ ? +'%'";

            }
            if (tpaname.Length > 0)
            {
                searchQuery = searchQuery + @" and c.HOSPODE = ? ";
            }
            if (userrole.ToLower().Equals("govt viewer"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' ";
            }
            if (userrole.ToLower().Equals("govt viewer dme"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DME' ";
            }
            if (userrole.ToLower().Equals("govt viewer dms"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DMS' ";
            }
            if (userrole.ToLower().Equals("govt viewer dph"))
            {
                searchQuery = searchQuery + @" and m.OWNERTYPE='Government' and m.SERVICETYPE='DPH' ";
            }
            dt = new DataTable();
            string query_main = "";
            if (issearch)
            {
                datequery = " ORDER BY CONVERT(varchar,a.datetime1,113) DESC";
            }
            else
            {
                datequery = " AND convert(varchar,a.datetime1,113)>GETDATE()-60 ORDER BY convert(varchar,a.datetime1,113) DESC";
            }
            query_main = "select 'P' TYPE,a.REFNO,a.PR_NAME,b.DCNAME DCNAME, a.USERID,c.APPROVEDBY,c.PREAUTHSTATUS status from OP_PATIENTINFODETAILS a WITH (NOLOCK) left outer join OP_HOSPDETAILS b WITH (NOLOCK) on a.REFNO=b.REFNO left outer join OP_TPADETAILS c WITH (NOLOCK) on a.REFNO = c.REFNO left outer join MASTERHOSPITAL m WITH (NOLOCK) on m.HOSPCODE=c.HOSPODE left outer join OP_PATIENTMEDIDETAIL d WITH (NOLOCK) on a.REFNO=d.REFNO left outer join OP_PPN_PATADDINFO e WITH (NOLOCK) on a.REFNO=e.REFNO where a.REFNO is not null  ";
            query_main = query_main + searchQuery + datequery;
            cmd = new OleDbCommand(query_main, conn);
            if (username.Length > 2)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (tpaname.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", tpaname);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetail(string refno)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string query = "SELECT PR_NAME,PR_TPA,DCNAME,a.historyid,a.HOSPREQUEST,a.userid,(CONVERT(VARCHAR(25),CAST(a.datetime1 AS DATETIME),103)+' '+CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),108))datetime1,a.TPARESPONSE,a.approvedby,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103) +' '+CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),108))authorizedtime,a.appamount,b.VID,(CONVERT(VARCHAR,b.VTIME,103)+' '+CONVERT(VARCHAR,b.VTIME,108)) VTIME FROM OP_HISTORYTABLE a WITH (NOLOCK) LEFT OUTER JOIN OP_CGHS_PREAUTH_VALID b WITH (NOLOCK) ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.REFNO=? order by a.HISTORYID asc";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@refno", refno);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
        return dt;
    }

    public DataTable GetDCPreauth_Documents(string REFNO)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string strQry = string.Empty;

        try
        {
            dt = new DataTable();
            strQry = "SELECT distinct a.REFNO,   x.Files  " 
                    + " from OP_PREAUTH_DRAFT a WITH (NOLOCK) " 
                    + "inner join OP_HOSPDETAILS b WITH (NOLOCK) on a.REFNO=b.REFNO  " 
                    + "inner join OP_BROWSER c WITH (NOLOCK) on b.REFNO=c.REFNO  " 
                    + "CROSS APPLY  " 
                    + "(    VALUES " 
                    + "       ('File1', FILE1),('File2', FILE2),('File3', FILE3),('File4', FILE4),('File5', FILE5),('File6', FILE6), " 
                    + "       ('File7', FILE7),('File8', FILE8),('File9', FILE9),('File10', FILE10),('UPLOAD_FILE1', UPLOAD_FILE1), " 
                    + "        ('UPLOAD_FILE2', UPLOAD_FILE2)  " 
                    + " ) x (Col, Files) "
                    + " where len(x.Files)>0 and a.REFNO=@vRefno " 
                    + "order by x.Files";
            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@vRefno", REFNO);
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    #endregion

    public void Preauth_SaveBy_Validator(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_OP_PREAUTH_SAVEBY_VALIDATOR", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@valRemarks", valRemarks);
            cmd.Parameters.AddWithValue("@vCancellationType", cancellationType);
            cmd.Parameters.AddWithValue("@preauthStatus", preauthStatus);
            cmd.Parameters.AddWithValue("@isExist", isexist.ToLower());
            conn1.Open();
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetPeratuhInbox_Hospital(string hospCode, string btnType, string entitycode, string inwardType, string rtpcrType,string tpaname)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_OP_PREAUTH_INBOX_HOSPITAL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HospCode", hospCode);
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);

            if (entitycode.Length == 0 || entitycode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            if (tpaname.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", tpaname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    public DataTable GetPeratuhInboxSearch_Hospital(string hospCode, string refno, string name, string urnno, string cardno, string entitycode, string inwardType, string rtpcrType, string ddlTpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_OP_PREAUTH_INBOX_HOSPITAL_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HospCode", hospCode);

            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (entitycode.Length == 0 || entitycode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            if (ddlTpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", ddlTpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetPeratuhInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType,string TpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 7;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_OP_PREAUTH_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);
            cmd.Parameters.AddWithValue("@CaseType", caseType.ToLower());

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Category", category);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Category", DBNull.Value);
            }

            if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@SubCategory", subcategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SubCategory", DBNull.Value);
            }

            if (TpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", TpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetPeratuhInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType,string ddlTpaName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_PREAUTH_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@CaseType", caseType.ToLower());

            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (category.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Category", category);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Category", DBNull.Value);
            }

            if (subcategory.Length > 3)
            {
                cmd.Parameters.AddWithValue("@SubCategory", subcategory);
            }
            else
            {
                cmd.Parameters.AddWithValue("@SubCategory", DBNull.Value);
            }

            if (ddlTpaName.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaName", ddlTpaName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaName", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@inwardType", inwardType);
            cmd.Parameters.AddWithValue("@rtpcrType", rtpcrType);
            cmd.Parameters.AddWithValue("@NoOfDays", "7");

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void PreauthDraftBulkUpload(string entitycode, string hospcode, string userid, string tranDate, DataTable dt)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_OP_DRAFT_BULK_UPLOAD", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vHospCode", hospcode);
            cmd.Parameters.AddWithValue("@CREATEDBY", userid);
            cmd.Parameters.AddWithValue("@CREATEDON", tranDate);
            SqlParameter param3 = cmd.Parameters.AddWithValue("@ARR_DRAFTCASES", SqlDbType.Structured);
            param3.Value = dt;

            conn1.Open();
            cmd.CommandTimeout = 1000;
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void PreauthDraftBulkImport(string entitycode, string hospcode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_OP_DRAFT_IMPORT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vHospCode", hospcode);
          

            conn1.Open();
            cmd.CommandTimeout = 1000;
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable GenerateMis_UnsentDraft(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_OP_UNSENT_DRAFT_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpaCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpaCode", DBNull.Value);
            }

            if (FromDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            if (HospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospCode", HospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            da = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;

    }
    public int GetPackageForAutoApproval(string package)
    {
        SqlCommand cmd = null;
        int flag = 0;
        try
        {
            string query = "select COUNT(*) from OP_package_Autoapprove where package in (" + package + ")";
            conn1.Open();
            cmd = new SqlCommand(query, conn1);
            flag = Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch(Exception ex)
        {
            flag = 0;
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();            
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return flag;
    }
    #endregion
}
