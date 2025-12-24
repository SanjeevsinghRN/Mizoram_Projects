using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PreauthDraftDAL
/// </summary>
public class PreauthDraftDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
	static OleDbConnection connStatic = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperDateUI objHelperDateUI = null;
    int DateInterval = 60;
    #endregion

    #region CONSTRUCTOR
    public PreauthDraftDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public string SaveUpdatePreAuthDraft(PreauthDraftBO objPreauthDraftBO, string refnoprefix)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        // CultureInfo culture = new CultureInfo("ru-RU");
        string code = "";
        string refNo = "";
        objHelperDateUI = new HelperDateUI();
        try
        {
            cmd = new SqlCommand("PPN_PREAUTHDRAFT_SAST", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.AddWithValue("@FLAG", Flag);
            cmd.Parameters.AddWithValue("@vREFNO", objPreauthDraftBO.REFNO);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", objPreauthDraftBO.HOSPCODE);
            cmd.Parameters.AddWithValue("@vTPA_CODE", objPreauthDraftBO.TPACODE);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objPreauthDraftBO.PATIENTNAME);
            if (objPreauthDraftBO.AGE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vAGE",DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE", objPreauthDraftBO.AGE);
            }
            cmd.Parameters.AddWithValue("@vAGE_TIME", objPreauthDraftBO.AGETIME);
            if (objPreauthDraftBO.DOB.Length < 10)
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objPreauthDraftBO.DOB);
            }
            cmd.Parameters.AddWithValue("@vGENDER", objPreauthDraftBO.GENDER);
            cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objPreauthDraftBO.FAMILYHEADNAME);
            cmd.Parameters.AddWithValue("@vPAYER_ZONE", objPreauthDraftBO.PAYERZONE);
            cmd.Parameters.AddWithValue("@vFAMILY_TYPE", objPreauthDraftBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_TYPE", objPreauthDraftBO.FAMILYCARDTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", objPreauthDraftBO.FAMILYCARDNO);
            cmd.Parameters.AddWithValue("@vCASTE", objPreauthDraftBO.CASTE);
            cmd.Parameters.AddWithValue("@vRELATION_WITH_HEAD", objPreauthDraftBO.RELATIONWITHHEAD);
            if (objPreauthDraftBO.CARDISSUEDATE.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objPreauthDraftBO.CARDISSUEDATE);
            }
            if (objPreauthDraftBO.DATEREPORTINGNWH.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objPreauthDraftBO.DATEREPORTINGNWH);
            }
            cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objPreauthDraftBO.MARITALSTATUS);
            cmd.Parameters.AddWithValue("@vIS_CHILD", objPreauthDraftBO.ISCHILD);
            cmd.Parameters.AddWithValue("@vMOBILE", objPreauthDraftBO.MOBILE);
            cmd.Parameters.AddWithValue("@vEMAIL", objPreauthDraftBO.EMAIL);
            cmd.Parameters.AddWithValue("@vPRTPAID", objPreauthDraftBO.PRTPAID);
            cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objPreauthDraftBO.PATIENTIPNO);
            cmd.Parameters.AddWithValue("@vADDRESS", objPreauthDraftBO.ADDRESS);
            cmd.Parameters.AddWithValue("@vPATIENT_VILLAGE", objPreauthDraftBO.PATIENTVILLAGE);
            cmd.Parameters.AddWithValue("@vPATIENT_TALUK", objPreauthDraftBO.PATIENTTALUK);
            cmd.Parameters.AddWithValue("@vPATIENT_DISTRICT", objPreauthDraftBO.PATIENTDISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_STATE", objPreauthDraftBO.PATIENTSTATE);
            cmd.Parameters.AddWithValue("@vPATIENT_COUNTRY", objPreauthDraftBO.PATIENTCOUNTRY);
            cmd.Parameters.AddWithValue("@vPINCODE", objPreauthDraftBO.PINCODE);
            cmd.Parameters.AddWithValue("@vINSURANCE_COMP_CODE", objPreauthDraftBO.INSURANCECOMPCODE);
            cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objPreauthDraftBO.REFERALTYPE);
            if (objPreauthDraftBO.DATEOFREFERAL == "")
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objPreauthDraftBO.DATEOFREFERAL);
            }
            cmd.Parameters.AddWithValue("@vREFERAL_ID", objPreauthDraftBO.REFERALID);
            cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objPreauthDraftBO.REFERRERREMARKS);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE1", objPreauthDraftBO.UPLOADFILE1);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE2", objPreauthDraftBO.UPLOADFILE2);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE1_REMARKS", objPreauthDraftBO.UPLOADFILE1REMARKS);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE2_REMARKS", objPreauthDraftBO.UPLOADFILE2REMARKS);
            cmd.Parameters.AddWithValue("@vCREATED_BY", objPreauthDraftBO.CREATEDBY);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoprefix);

            //Added by Nithya on 22-04-2014 : Health Camp
            cmd.Parameters.AddWithValue("@vattendeeID", objPreauthDraftBO.ATTENDEEID);
            cmd.Parameters.AddWithValue("@ATTENDEEHOSP", objPreauthDraftBO.ATTENDEEHOSP);
            cmd.Parameters.AddWithValue("@ATTENDEENAME", objPreauthDraftBO.ATTENDEENAME);
            cmd.Parameters.AddWithValue("@ATTENDEEVILAGE", objPreauthDraftBO.ATTENDEEVILAGE);
            //End
            
            //Added by Nithya on 02/02/2015 - entrolment type
            if (objPreauthDraftBO.ENROLMENTTYPE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objPreauthDraftBO.ENROLMENTTYPE);
            }
            //Added by Karthick Aadhar Card No on 19/01/2015
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objPreauthDraftBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vIsAadharValidated", objPreauthDraftBO.IsAadharValidated);
            cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objPreauthDraftBO.AADHAARSEEDING);
            cmd.Parameters.AddWithValue("@vPMJAYFLAG", objPreauthDraftBO.PMJAYFLAG);

/*            cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_FLAG", objPreauthDraftBO.AADHAAR_VALIDATION_FLAG);
            if (objPreauthDraftBO.AADHAAR_VALIDATION_REMARKS.Length>0)
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_REMARKS", objPreauthDraftBO.AADHAAR_VALIDATION_REMARKS);
            else
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_REMARKS", DBNull.Value);

            cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_IPADDRESS", objPreauthDraftBO.AADHAAR_VALIDATION_IPADDRESS);

            if (objPreauthDraftBO.AADHAAR_VALIDATION_FLAG.ToLower().Equals("y"))
            {                
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_SERIALNO", objPreauthDraftBO.AADHAAR_VALIDATION_SERIALNO);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_ERRORCODE", objPreauthDraftBO.AADHAAR_RESPONSE_ERRORCODE);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_STATUS", objPreauthDraftBO.AADHAAR_RESPONSE_STATUS);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_XML", objPreauthDraftBO.AADHAAR_RESPONSE_XML);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_SERIALNO", DBNull.Value);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_ERRORCODE", DBNull.Value);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_STATUS", DBNull.Value);
                cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_XML", DBNull.Value);
            }                
*/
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

    public void SavePreAuthDraftFiles(PreauthDraftBO objPreauthDraftBO, string refno)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE PREAUTH_DRAFT SET UPLOAD_FILE1=@VUPLOAD_FILE1,UPLOAD_FILE2 =@VUPLOAD_FILE2,UPLOAD_FILE1_REMARKS=@VUPLOAD_FILE1_REMARKS,UPLOAD_FILE2_REMARKS=@VUPLOAD_FILE2_REMARKS WHERE REFNO=@VREFNO";
            Cmd = new SqlCommand(SaveFilequery, conn1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objPreauthDraftBO.UPLOADFILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objPreauthDraftBO.UPLOADFILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objPreauthDraftBO.UPLOADFILE1REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objPreauthDraftBO.UPLOADFILE2REMARKS);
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
                    condquery = " and (PD.SUBMIT_DATE  like '%'+?+'%' OR PD.PROCESSED_TIME like '%'+?+'%' OR PD.DATE_OF_BIRTH like '%'+?+'%') ";
                }
                else
                {
                    condquery = " and (PD.REFNO like '%'+?+'%' OR PD.PATIENT_NAME like '%'+?+'%' OR PD.PROCESSED_BY like '%'+?+'%') ";//remove PR_TPAID and USERID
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
                StrCondition += "and pd.CURRENT_STATUS <>'EMERGENCY' AND PD.PROCESSED_TIME >GETDATE() -" + DateInterval;
            }
            else if (Btntype.Equals("unprocessed"))
            {
                StrCondition += "and pd.CURRENT_STATUS <>'EMERGENCY' AND PD.SUBMIT_DATE >GETDATE() -" + DateInterval;
            }
            else
            {                
            }
            //QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(15),pd.SUBMIT_DATE ,103)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,CONVERT(varchar(15),PD.PROCESSED_TIME,103)PROCESSED_TIME1  from PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE  where HOSP_CODE=?" + condquery + " " + StrCondition + " " + condition1;
            //QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid,IsEmergency from PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE  where HOSP_CODE=? and pd.CURRENT_STATUS <>'EMERGENCY'" + condquery + " " + StrCondition + " " + condition1;
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid,IsEmergency from PREAUTH_DRAFT PD with (nolock) left outer join MASTERTPA MT with (nolock) on pd.TPA_CODE=mt.TPACODE  where HOSP_CODE=? " + condquery + " " + StrCondition + " " + condition1;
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

    public string getinscode(string instext)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        string inscode = "";
        try
        {
            string sql = "SELECT ENTITYCODE FROM HSENTITY_VIEW WHERE ENTITYTYPE='I' and ENTITYNAME=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vinstext", instext);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if(dt.Rows.Count>0)
            inscode =Convert.ToString(dt.Rows[0]["ENTITYCODE"]);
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

    public DataTable FillDraftDetails(string refno, string providercode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "SELECT *,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME FROM PREAUTH_DRAFT PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG where REFNO=? and HOSP_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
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
        return dt;
    }

    public void CanclePreauthDraft(string remarks, string refno, string userid, string CancelationType)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "Update PREAUTH_DRAFT set CURRENT_STATUS=?, CREATED_BY=?,SUBMIT_DATE =sysdatetime(),CANCEL_REMARKS=?,CancellationType=? where REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("@vPROCESSEDBY", userid);
            cmd.Parameters.AddWithValue("@vCANCEL_REM", remarks);
            cmd.Parameters.AddWithValue("@vCancellationType", CancelationType);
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

    public DataTable DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "SELECT CURRENT_STATUS from PREAUTH_DRAFT where REFNO=?";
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

    /*smart Card Verification*/
    public DataTable LoadAadhaarMembInfo(string AadhaarId)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType where pm.AADHARNO=? ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAadhaarId", AadhaarId);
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
        return dt;
    }
    //

    public DataTable LoadMembInfo(string Policyno)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pm.PMJAYFLAG where pm.URN=@vpolicyno ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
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

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            //string sql = "SELECT * FROM CMCHISTN_TA..PAYER_MEMBDEMOGRAPHIC PM INNER JOIN CMCHISTN_TA..PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join CMCHISTN_TA..tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType left outer join CMCHISTN_TA..Tbl_PmjayFlag f on f.PmjayFlagID = pm.PMJAYFLAG where PM.IDCARD_NO_CLEAN=@IDCARD_NO ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID left outer join tbl_enrolmentType e on e.EnrolmentTypeID = pm.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pm.PMJAYFLAG where PM.IDCARD_NO_CLEAN=@IDCARD_NO ORDER BY pm.ISPRIMARY DESC,pm.AGE desc";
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

    public string  LoadEntitycode(string memberid)
    {
        OleDbDataAdapter adpt = null;
        string entitycode = "";
        OleDbCommand cmd = null;
        try
        {
            string sql = "select ENTITYCODE from PAYER_MEMBDEMOGRAPHIC where  MEMBERID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MEMBERID", memberid);
            conn.Open();
            entitycode =Convert.ToString(cmd.ExecuteScalar());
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
        }
        return entitycode;
    }

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "select PM.*,PP.POLICYNO,PP.INSCOMPNAME,PP.INSCOMPCODE,pm.RELATION_EMP,convert(varchar(15),PM.DOB,103)DATE_OF_BIRTH1,PP.INSCOMPNAME from PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID WHERE PM.MEMBERID=? ";
            //AND POLICYNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MEMBERID", memberid);
            //cmd.Parameters.AddWithValue("@vpolicyno", Policyno);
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
        return dt;
    }
    
	 public static DataTable getPatientDemographicInfo(string refno, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string query = @"SELECT REFNO,HOSP_CODE,TPA_CODE,PR_TPAID,CURRENT_STATUS[DRAFT STATUS],
                            PATIENT_NAME,AGE,DATE_OF_BIRTH,GENDER,FAMILY_HEAD_NAME,
                            PAYER_ZONE,FAMILY_TYPE,FAMILY_CARD_TYPE,FAMILY_CARD_NO,
                            CASTE,RELATION_WITH_HEAD,MARITAL_STATUS,IS_CHILD,PATIENT_DISTRICT,
                            PATIENT_STATE,PATIENT_TALUK,PATIENT_VILLAGE,PINCODE,
                            PATIENT_COUNTRY,MOBILE,EMAIL,ADDRESS,pd.EnrolmentType,pd.AADHAR_CARD_NO,pd.AADHAARSEEDING ,t.*,f.* FROM PREAUTH_DRAFT pd 
                            left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG
                            WHERE TPA_CODE=? AND REFNO=?";

            cmd = new OleDbCommand(query, connStatic);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vREFNO", refno);            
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (connStatic.State != ConnectionState.Closed)
            {
                connStatic.Close();
            }
        }
        return dt;
    }

    public static void EditPatientDemographicInfo(PreauthDraftBO ObPreauthDraftBO , object[] DraftAuditTrail)
    {
       
        OleDbCommand Cmd = null;
        connStatic.Open();
        using (OleDbTransaction tran = connStatic.BeginTransaction())
        {
            try
            {
               
                Cmd = new OleDbCommand("Usp_PreAuthEdit", connStatic, tran);
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.AddWithValue("@VPRTPAID", ObPreauthDraftBO.PRTPAID);
                Cmd.Parameters.AddWithValue("@VFAMILYCARD_NO", ObPreauthDraftBO.FAMILYCARDNO);
                Cmd.Parameters.AddWithValue("@VGENDER", ObPreauthDraftBO.GENDER);
                Cmd.Parameters.AddWithValue("@VFAMILYCARD_TYPE", ObPreauthDraftBO.FAMILYCARDTYPE);
                Cmd.Parameters.AddWithValue("@VPAYERZONE", ObPreauthDraftBO.PAYERZONE);

                Cmd.Parameters.AddWithValue("@vRefNo", Convert.ToString(DraftAuditTrail[0].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@vTPACODE", Convert.ToString(DraftAuditTrail[1]));
                Cmd.Parameters.AddWithValue("@vPR_TPAID", Convert.ToString(DraftAuditTrail[2].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@VFamilyCardNo", Convert.ToString(DraftAuditTrail[3].ToString().Trim()));
                Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", Convert.ToString(DraftAuditTrail[4]));
                Cmd.Parameters.AddWithValue("@vPR_SEX", Convert.ToString(DraftAuditTrail[5]));
                Cmd.Parameters.AddWithValue("@vVPAYERZONE", Convert.ToString(DraftAuditTrail[6]));
                Cmd.Parameters.AddWithValue("@VUpdateBy", Convert.ToString(DraftAuditTrail[7]));
                Cmd.Parameters.AddWithValue("@vDraft_status", Convert.ToString(DraftAuditTrail[8]));
                Cmd.Parameters.AddWithValue("@UserRole", Convert.ToString(DraftAuditTrail[9]));

                //Added by Nithya on 25/11/2014 - entrolment type
                if (ObPreauthDraftBO.ENROLMENTTYPE.Equals(0))
                {
                    Cmd.Parameters.AddWithValue("@ENROLMENTTYPE", DBNull.Value);
                }
                else
                {
                    Cmd.Parameters.AddWithValue("@ENROLMENTTYPE", ObPreauthDraftBO.ENROLMENTTYPE);
                }
                //Added by Karthick Aadhar Card No on 19/01/2015
                Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", ObPreauthDraftBO.AADHARCARDNO);
                Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", ObPreauthDraftBO.AADHAARSEEDING);
                Cmd.Parameters.AddWithValue("@vPMJAYFLAG", ObPreauthDraftBO.PMJAYFLAG);

                Cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            finally
            {
                if (connStatic.State == ConnectionState.Open)
                    connStatic.Close();

                if (ObPreauthDraftBO != null)
                    ObPreauthDraftBO = null;

                if (DraftAuditTrail != null)
                    DraftAuditTrail = null;
                if (Cmd != null)
                {
                    Cmd.Dispose();
                }
            }
         }
     
    }

    public static DataTable getAllPatientDemographicInfoTrail(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string query = @"select REFNO ,HID,PayerZone, URN,CardType,FamilyCardNo,Gender,
                             UpdateBy,UpdatedOn From PatientDemogrphicEditTrail 
                             where Entitycode = ? Order By UpdatedOn desc";

            cmd = new OleDbCommand(query, connStatic);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (connStatic.State != ConnectionState.Closed)
            {
                connStatic.Close();
            }

        }
        return dt;

    }

    public static DataTable getPatientDemographicInfoTrail(string searchKey, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {

             string query = @"select REFNO ,HID,PayerZone, URN,CardType,FamilyCardNo,Gender,UpdateBy,
                             UpdatedOn from PatientDemogrphicEditTrail where  Entitycode = ? and
                             REFNO =? Or URN =? OR FamilyCardNo =? Order  By UpdatedOn desc";

            cmd = new OleDbCommand(query, connStatic);
            cmd.Parameters.AddWithValue("@vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("@vREFNO", searchKey);
            cmd.Parameters.AddWithValue("@vURN", searchKey);
            cmd.Parameters.AddWithValue("@vFamilyCardNo", searchKey);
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (connStatic.State != ConnectionState.Closed)
            {
                connStatic.Close();
            }

        }
        return dt;
    }

    public DataTable getHealthCampDetailsByRationCardNo(string rationcardNo)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            string query = @"Select HealthcampID,CARD_NO,TPA_ID,ATTENDENAME, convert(varchar,HEALTHCAMPREFERRALDATE,103)HEALTHCAMPREFERRALDATE ,REFERRED_HOSP,VILLAGE ,HS.HEALTH_CAMP_TYPE,HEALTHCAMP_REFFERDATTENDI_SLNO
                            from HEALTHCAMP_REFFERDATTENDI HR INNER JOIN HC_SCHEDULE HS ON HR.HEALTHCAMPID = HS.REFNO
                            Where CARD_NO=@vFamilyCardNo Order by HEALTHCAMPREFERRALDATE desc";

            cmd = new SqlCommand(query, conn1);
            cmd.Parameters.AddWithValue("@vFamilyCardNo", rationcardNo);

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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }

        }
        return dt;
    }

    public DataTable getHealthCampDetailsByURN(string urn)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            string query = @"Select HealthcampID,CARD_NO,TPA_ID,ATTENDENAME,convert(varchar,HEALTHCAMPREFERRALDATE,103)HEALTHCAMPREFERRALDATE,REFERRED_HOSP,VILLAGE ,HS.HEALTH_CAMP_TYPE,HEALTHCAMP_REFFERDATTENDI_SLNO
                            from HEALTHCAMP_REFFERDATTENDI HR INNER JOIN HC_SCHEDULE HS ON HR.HEALTHCAMPID = HS.REFNO
                            Where TPA_ID=@vFamilyCardNo Order by HEALTHCAMPREFERRALDATE desc";

            cmd = new SqlCommand(query, conn1);            
            cmd.Parameters.AddWithValue("@vFamilyCardNo", Convert.ToString(urn).Trim());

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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }

        }
        return dt;
    }    

    public DataTable GetPreatuhDraftInbox(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_PREAUTH_DRAFT_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HospCode", hospCode);
            cmd.Parameters.AddWithValue("@UserRole", userrole);
            cmd.Parameters.AddWithValue("@Mode", btnType);
            cmd.Parameters.AddWithValue("@NoOfDays", DateInterval);

            if (tpaCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaCode", tpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaCode", DBNull.Value);
            }

            if (tpaZone.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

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

    public DataTable GetPreatuhDraftInboxRTA(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_PREAUTH_DRAFT_INBOX_RTA", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@HospCode", hospCode);
            cmd.Parameters.AddWithValue("@UserRole", userrole);
            cmd.Parameters.AddWithValue("@Mode", btnType);
            cmd.Parameters.AddWithValue("@NoOfDays", DateInterval);

            if (tpaCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaCode", tpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaCode", DBNull.Value);
            }

            if (tpaZone.Length > 2)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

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

    public DataTable GetAadhaarAuthInfo()
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        try
        {
            sql = @"Select * From AADHAAR_AUTH_INFO";
            cmd = new SqlCommand(sql, conn1);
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
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetAadhaarAuthErrorCodes()
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        try
        {
            sql = @"Select * From AADHAAR_AUTH_ERROR_CODES";
            cmd = new SqlCommand(sql, conn1);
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
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return dt;

    }

    public void SaveAadhaarAuthDeviceTesting(string HOSPCODE, string USERID, string FLAG, string REMARKS, string IPADDRESS, string SERIALNO, string RESPONSE_ERRORCODE, string RESPONSE_STATUS, string RESPONSE_XML, string ENTITYCODE, String AADHAAR_NO)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_SAVE_AADHAAR_AUTH_DEVICE_TESTING", conn1);
            cmd.CommandType = CommandType.StoredProcedure;           
            cmd.Parameters.AddWithValue("@vHOSPCODE", HOSPCODE);
            cmd.Parameters.AddWithValue("@vUSERID", USERID);
            cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_FLAG", FLAG);
            if (REMARKS.Length > 0)
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_REMARKS", REMARKS);
            else
                cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_REMARKS", DBNull.Value);

            cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_IPADDRESS", IPADDRESS);
            cmd.Parameters.AddWithValue("@vAADHAAR_VALIDATION_SERIALNO", SERIALNO);
            cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_ERRORCODE", RESPONSE_ERRORCODE);
            cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_STATUS", RESPONSE_STATUS);
            cmd.Parameters.AddWithValue("@vAADHAAR_RESPONSE_XML", RESPONSE_XML);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@vAADHAAR_NO", AADHAAR_NO);

            conn1.Open();
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    #endregion
    public DataTable GetDemographicDistrict(string statecode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = @"	select * from ABDM_DIST_MASTER ";
            cmd = new SqlCommand(sql, conn1);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }

    public DataTable GetDemographicDetails(string AadharCardNo)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = @"	select * from payer_membdemographic with(nolock) where AADHARNO='" + AadharCardNo + "' ";
            cmd = new SqlCommand(sql, conn1);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }


    public void UpdateABHA_Details(string ABHAID, string abhaAddress, string aadno)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd = null;
        string SaveAbhaquery = "";
        try
        {
            SaveAbhaquery = @"UPDATE PAYER_MEMBDEMOGRAPHIC SET ABHA_ID=@VABHAID,ABHA_AADRESS=@VabhaAddress WHERE AADHARNO=@Vaadno";
            Cmd = new SqlCommand(SaveAbhaquery, conn1);
            Cmd.Parameters.AddWithValue("@VABHAID", ABHAID);
            Cmd.Parameters.AddWithValue("@VabhaAddress", abhaAddress);
            Cmd.Parameters.AddWithValue("@Vaadno", aadno);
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
}
