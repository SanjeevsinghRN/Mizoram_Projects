using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Collections;

public class OPPreauthDraftDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperDateUI objHelperDateUI = null;
    int DateInterval = 60;
    #endregion

    #region CONSTRUCTOR
    public OPPreauthDraftDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public string SaveUpdatePreAuthDraft(OPPreauthDraftBO objOPPreauthDraftBO)
    {
        OleDbCommand cmd = null;
        // CultureInfo culture = new CultureInfo("ru-RU");
        string code = "";
        string refNo = "";
        objHelperDateUI = new HelperDateUI();
        try
        {
            cmd = new OleDbCommand("UPS_OP_PPN_PREAUTHDRAFT", conn);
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
            cmd.Parameters.AddWithValue("@vAge_Time", objOPPreauthDraftBO.AGETIME);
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

            OleDbParameter Reffno = null;
            Reffno = new OleDbParameter("@REFF_NO", OleDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();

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
        return refNo;
    }

    public void SavePreAuthDraftFiles(OPPreauthDraftBO objOPPreauthDraftBO, string refno)
    {
        OleDbCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE OP_PREAUTH_DRAFT SET UPLOAD_FILE1=?,UPLOAD_FILE2 =?,UPLOAD_FILE1_REMARKS=?,UPLOAD_FILE2_REMARKS=? WHERE REFNO=?";
            Cmd = new OleDbCommand(SaveFilequery, conn);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objOPPreauthDraftBO.UPLOADFILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objOPPreauthDraftBO.UPLOADFILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objOPPreauthDraftBO.UPLOADFILE1REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objOPPreauthDraftBO.UPLOADFILE2REMARKS);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public DataTable DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "SELECT CURRENT_STATUS from OP_PREAUTH_DRAFT where REFNO=@vrefno";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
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
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return dt;
    }

    public DataTable FillDraftDetails(string refno, string providercode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "SELECT *,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME FROM OP_PREAUTH_DRAFT PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE  where REFNO=? and DC_CODE=?";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return inscode;
    }

    /*smart Card Verification*/
    public DataTable LoadMembInfo(string Policyno)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID where pp.POLICYNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpolicyno", Policyno);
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

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID where PM.IDCARD_NO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IDCARD_NO", familycardno);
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

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "select PM.*,PP.POLICYNO,PP.INSCOMPNAME,PP.INSCOMPCODE,pm.RELATION_EMP,convert(varchar(15),PM.DOB,103)DATE_OF_BIRTH1,PP.INSCOMPNAME from PAYER_MEMBDEMOGRAPHIC PM INNER JOIN PAYER_MEMBPOLICY PP ON PM.MEMBERID=PP.MEMBERID WHERE PM.MEMBERID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MEMBERID", memberid);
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

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string Btntype)
    {
        DataTable dt = null;
        string StrCondition = "";
        //string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
        SqlCommand cmd = null;
        SqlDataAdapter Adpt = null;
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
                    condquery = " and (PD.SUBMIT_DATE  like '%'+@searchkey1+'%' OR PD.PROCESSED_TIME like '%'+@searchkey2+'%' OR PD.DATE_OF_BIRTH like '%'+@searchkey3+'%') ";
                }
                else
                {
                    condquery = " and (PD.REFNO like '%'+@searchkey1+'%' OR PD.PATIENT_NAME like '%'+@searchkey2+'%' OR PD.PROCESSED_BY like '%'+@searchkey3+'%') ";//remove PR_TPAID and USERID
                }
            }
            if (TpaCode.Length > 0)
            {
                StrCondition += " AND PD.TPA_CODE =@vTpaCode ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND PD.PAYER_ZONE =@vzone ";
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
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid,pd.DC_CODE from OP_PREAUTH_DRAFT PD WITH (NOLOCK) left outer join MASTERTPA MT WITH (NOLOCK) on pd.TPA_CODE=mt.TPACODE  where DC_CODE=@PAYERCODE" + condquery + " " + StrCondition + " " + condition1;
            cmd = new SqlCommand(QuriesStr, conn1);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);

            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey1", searchstr);
                cmd.Parameters.AddWithValue("@searchkey2", searchstr);
                cmd.Parameters.AddWithValue("@searchkey3", searchstr);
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
            Adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void CanclePreauthDraft(string remarks, string refno, string userid)
    {
        SqlCommand cmd = null;
        try
        {
            string sql = "Update OP_PREAUTH_DRAFT set CURRENT_STATUS=@vSTATUS, CREATED_BY=@vPROCESSEDBY,SUBMIT_DATE =sysdatetime(),CANCEL_REMARKS=@vCANCEL_REM where REFNO=@vRefno";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("@vPROCESSEDBY", userid);
            cmd.Parameters.AddWithValue("@vCANCEL_REM", remarks);
            cmd.Parameters.AddWithValue("@vRefno", refno);

            conn1.Open();
            cmd.ExecuteNonQuery();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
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

    public DataTable GetAffiliatedHospDetails(string hospcode)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "select LOC,HNO,PHONE1 from MASTERHOSPITAL where HOSPCODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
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
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string Qry = "SELECT REFNO, RELATED_REFNO REL_REFNO FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM OP_PREAUTH_RELATED_REFNO WHERE REFNO=?)";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO_1", refno);
            cmd.Parameters.AddWithValue("@REFNO_2", refno);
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

    public string UpdatePreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        string ReferNo = "";
        OleDbTransaction txn = null;
        try
        {

            Cmd = new OleDbCommand("UPS_OPPPN_PREAUTH_REQUEST_NEW", conn);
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
            Cmd.Parameters.AddWithValue("@vDATETIME", objOPPatientInfoDetailsBO.DATETIME1);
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
            Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);


            Cmd.Parameters.AddWithValue("@vADAILMENT", objOPPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objOPPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objOPPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objOPPatientMedicalDetailBO.RELAVENTCLINFIND);

            Cmd.Parameters.AddWithValue("@vPATIENTID", objOPHospitalDetailsBO.PATIENTID);
            if (objOPHospitalDetailsBO.TREATDOCTOR.Length>3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objOPHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objOPHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPHospitalDetailsBO.REF_HOSPNAME);
            Cmd.Parameters.AddWithValue("@vDCNAME", objOPHospitalDetailsBO.DCNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objOPHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TAB_SIZE", objOPHospitalDetailsBO.HIST_TABLE_SIZE);
            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objOPHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objOPHospitalDetailsBO.PACKAGE_RATE);
            Cmd.Parameters.AddWithValue("@vPROVIDER_REMARKS", objOPHospitalDetailsBO.PROVIDER_REMARKS);

            Cmd.Parameters.AddWithValue("@vpreauthstatus", objOPTPADetailsBO.PREAUTHSTATUS);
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

            Cmd.Parameters.AddWithValue("@vreferertype", objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vRefererrem", objOPPPNPatientAdditionalInfoBO.REFERRER_REM);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objOPPPNPatientAdditionalInfoBO.VILLAGE);

            if (objOPPatientMedicalDetailBO.REFNO != null)   
            {
                Cmd.Parameters.AddWithValue("@vREFNO", objOPPatientMedicalDetailBO.REFNO);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", "SENT");
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", DBNull.Value);
            }

            Cmd.Parameters.Add("@REFF_NO_OUTPUT", OleDbType.VarChar, 50).Direction = ParameterDirection.Output;


            conn.Open();
            txn = conn.BeginTransaction();
            Cmd.Transaction = txn;
            Cmd.ExecuteNonQuery();

            txn.Commit();
            conn.Close();

            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objOPPatientMedicalDetailBO.REFNO, "1", dtRelRefNo);
                }
            }
            ReferNo = Cmd.Parameters["@REFF_NO_OUTPUT"].Value.ToString();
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
        OleDbCommand Cmd1 = null;
        OleDbCommand Cmd2 = null;
        string sql = "";
        try
        {
            sql = "Update OP_BROWSER set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=?";
            Cmd1 = new OleDbCommand(sql, conn);
            Cmd1.Parameters.AddWithValue("vfile1", objOPBrowserBO.FILE1);
            Cmd1.Parameters.AddWithValue("vfile2", objOPBrowserBO.FILE2);
            Cmd1.Parameters.AddWithValue("vfile3", objOPBrowserBO.FILE3);
            Cmd1.Parameters.AddWithValue("vfile4", objOPBrowserBO.FILE4);
            Cmd1.Parameters.AddWithValue("vremarks1", objOPBrowserBO.REMARKS1);
            Cmd1.Parameters.AddWithValue("vremarks2", objOPBrowserBO.REMARKS2);
            Cmd1.Parameters.AddWithValue("vremarks3", objOPBrowserBO.REMARKS3);
            Cmd1.Parameters.AddWithValue("vremarks4", objOPBrowserBO.REMARKS4);
            Cmd1.Parameters.AddWithValue("vrefno", objOPBrowserBO.REFNO);
            conn.Open();
            Cmd1.ExecuteNonQuery();
            //conn.Close();
            sql = "Update OP_HISTORYTABLE set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=? ";
            Cmd2 = new OleDbCommand(sql, conn);
            Cmd2.Parameters.AddWithValue("vfile1", objOPBrowserBO.FILE1);
            Cmd2.Parameters.AddWithValue("vfile2", objOPBrowserBO.FILE2);
            Cmd2.Parameters.AddWithValue("vfile3", objOPBrowserBO.FILE3);
            Cmd2.Parameters.AddWithValue("vfile4", objOPBrowserBO.FILE4);
            Cmd2.Parameters.AddWithValue("vremarks1", objOPBrowserBO.REMARKS1);
            Cmd2.Parameters.AddWithValue("vremarks2", objOPBrowserBO.REMARKS2);
            Cmd2.Parameters.AddWithValue("vremarks3", objOPBrowserBO.REMARKS3);
            Cmd2.Parameters.AddWithValue("vremarks4", objOPBrowserBO.REMARKS4);
            Cmd2.Parameters.AddWithValue("vrefno", objOPBrowserBO.REFNO);
            //conn.Open();
            Cmd2.ExecuteNonQuery();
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
            if (Cmd2 != null) { Cmd2.Dispose(); }
            if (Cmd1 != null) { Cmd1.Dispose(); }
        }

    }

    public void InsertReRequestPreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            Cmd = new OleDbCommand("USP_OPPPN_PREAUTH_RE_REQUEST_NEW", conn);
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
            Cmd.Parameters.AddWithValue("@vDATETIME", objOPPatientInfoDetailsBO.DATETIME1);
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
            Cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objOPPatientInfoDetailsBO.CARD_ISSUDEDATE);


            Cmd.Parameters.AddWithValue("@vADAILMENT", objOPPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objOPPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objOPPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objOPPatientMedicalDetailBO.RELAVENTCLINFIND);

            Cmd.Parameters.AddWithValue("@vPATIENTID", objOPHospitalDetailsBO.PATIENTID);
            if (objOPHospitalDetailsBO.TREATDOCTOR.Length > 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR", DBNull.Value);
            }
            //Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objOPHospitalDetailsBO.TREATDOCTOR);
            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objOPHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objOPHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vREF_HOSPNAME", objOPHospitalDetailsBO.REF_HOSPNAME);
            Cmd.Parameters.AddWithValue("@vDCNAME", objOPHospitalDetailsBO.DCNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objOPHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TAB_SIZE", objOPHospitalDetailsBO.HIST_TABLE_SIZE);
            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objOPHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objOPHospitalDetailsBO.PACKAGE_RATE);
            Cmd.Parameters.AddWithValue("@vPROVIDER_REMARKS", objOPHospitalDetailsBO.PROVIDER_REMARKS);

            Cmd.Parameters.AddWithValue("@vpreauthstatus", objOPTPADetailsBO.PREAUTHSTATUS);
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

            Cmd.Parameters.AddWithValue("@vreferertype", objOPPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vRefererrem", objOPPPNPatientAdditionalInfoBO.REFERRER_REM);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objOPPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objOPPPNPatientAdditionalInfoBO.VILLAGE);


            conn.Open();
            Cmd.ExecuteNonQuery();
            conn.Close();


            //string hid = GetCurrentPreauthHistoryId(objOPPatientInfoDetailsBO.REFNO);
            //if (dtRelRefNo != null)
            //{
            //    if (dtRelRefNo.Rows.Count > 0)
            //    {
            //        InsertEarlierRefno(objOPPatientMedicalDetailBO.REFNO, hid, dtRelRefNo);
            //    }
            //}

        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Cmd != null) { Cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public DataTable FillReRequestDetails(string DCCode, string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT a.*,b.*,f.*,c.*,d.*,e.*,CONVERT(varchar(10),a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,CONVERT(varchar(10),a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1,CONVERT(varchar(10),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,a.REFERRER_ID REFERRER_ID,CONVERT(varchar(10),a.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,CONVERT(varchar(10),a.CARD_ISSUE_DATE ,103)CARD_ISSUE_DATE1  FROM OP_PATIENTINFODETAILS a,OP_PATIENTMEDIDETAIL b,OP_BROWSER f,OP_HOSPDETAILS c,OP_TPADETAILS d LEFT OUTER JOIN OP_PPN_PATADDINFO e ON (d.refno=e.refno)  where a.refno=b.refno AND a.refno=c.refno AND a.refno=f.refno AND a.refno=d.refno AND DCCODE=? and a.refno =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vHospCode", DCCode);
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

        try
        {
            string checkQuery = "select * from OP_BROWSER where refNo   = '" + RefNo + "'";
            adpt = new OleDbDataAdapter(checkQuery, conn);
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
        OleDbCommand cmd = null;
        OleDbCommand Histcmd = null;
        try
        {
            DataTable dtFile = GetBrowserDataByRefNo(refNo);
            if (dtFile.Rows.Count > 0)
            {
                //DataRow filerow = dtFile.Rows[0];

                //string updateQuery = "Update browser set ";
                //string updateHistQuery = "Update HISTORYTABLE set ";

                cmd = new OleDbCommand(updateQuery, conn);
                Histcmd = new OleDbCommand(updateHistQuery, conn);
                for (int i = 1; i <= 20; i++)
                {
                    if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                    {
                        cmd.Parameters.AddWithValue("@vfiles" + i.ToString(), fnArr[i - 1].ToString());
                        cmd.Parameters.AddWithValue("@vremarks" + i.ToString(), fileremarks[i - 1].Trim());

                        Histcmd.Parameters.AddWithValue("@vfiles" + i.ToString(), fnArr[i - 1].ToString());
                        Histcmd.Parameters.AddWithValue("@vremarks" + i.ToString(), fileremarks[i - 1].Trim());
                    }
                }
                cmd.Parameters.AddWithValue("@refno", refNo);

                Histcmd.Parameters.AddWithValue("@refno", refNo);
                Histcmd.Parameters.AddWithValue("@vHid", Convert.ToInt32(hid) + 1);

                conn.Open();
                cmd.ExecuteNonQuery();
                Histcmd.ExecuteNonQuery();
                conn.Close();

            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Histcmd != null) Histcmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }


    public DataTable FillPreauthDraftViewerGrid(string hospcode, string zone, string SerachQuries, string entitycode, string condition1, string Btntype)
    {
        DataTable dt = null;
        string StrCondition = "";
        //string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
        SqlCommand cmd = null;
        SqlDataAdapter Adpt = null;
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
                    condquery = " and (PD.SUBMIT_DATE  like '%'+@searchkey1+'%' OR PD.PROCESSED_TIME like '%'+@searchkey2+'%' OR PD.DATE_OF_BIRTH like '%'+@searchkey3+'%') ";
                }
                else
                {
                    condquery = " and (PD.REFNO like '%'+@searchkey1+'%' OR PD.PATIENT_NAME like '%'+@searchkey2+'%' OR PD.PROCESSED_BY like '%'+@searchkey3+'%') ";//remove PR_TPAID and USERID
                }
            }
            if (hospcode.Length > 0)
            {
                StrCondition += " AND PD.DC_CODE = @vTpaCode ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND PD.PAYER_ZONE =@vzone ";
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
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid,pd.DC_CODE from OP_PREAUTH_DRAFT PD WITH (NOLOCK) left outer join MASTERTPA MT WITH (NOLOCK) on pd.TPA_CODE=mt.TPACODE  where MT.TPACODE=@PAYERCODE" + condquery + " " + StrCondition + " " + condition1;
            cmd = new SqlCommand(QuriesStr, conn1);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);

            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey1", searchstr);
                cmd.Parameters.AddWithValue("@searchkey2", searchstr);
                cmd.Parameters.AddWithValue("@searchkey3", searchstr);
            }
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTpaCode", hospcode);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vzone", zone);
            }
            dt = new DataTable();
            Adpt = new SqlDataAdapter(cmd);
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
            cmd = new SqlCommand("USP_OP_PREAUTH_DRAFT_INBOX", conn1);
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
    #endregion
}
