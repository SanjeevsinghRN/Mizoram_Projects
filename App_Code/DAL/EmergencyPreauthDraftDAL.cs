using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections;
using System.Data.SqlClient;
/// <summary>
/// Summary description for EmergencyPreauthDraftDAL
/// </summary>
public class EmergencyPreauthDraftDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperDateUI objHelperDateUI = null;
    int DateInterval = 60;
    #endregion

    #region CONSTRUCTOR
    public EmergencyPreauthDraftDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string SaveUpdatePreAuthDraft(EmergencyPreauthDraftBO objEmergencyPreauthDraftBO, string refnoprefix)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        // CultureInfo culture = new CultureInfo("ru-RU");
        string code = "";
        string refNo = "";
        objHelperDateUI = new HelperDateUI();
        try
        {
            cmd = new SqlCommand("USP_EMERGENCY_PREAUTHDRAFT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.AddWithValue("@FLAG", Flag);
            cmd.Parameters.AddWithValue("@vREFNO", objEmergencyPreauthDraftBO.REFNO);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", objEmergencyPreauthDraftBO.HOSPCODE);

            cmd.Parameters.AddWithValue("@vHOSP_NAME", objEmergencyPreauthDraftBO.HOSPNAME);
            
            cmd.Parameters.AddWithValue("@vTPA_CODE", objEmergencyPreauthDraftBO.TPACODE);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objEmergencyPreauthDraftBO.PATIENTNAME);
            if (objEmergencyPreauthDraftBO.AGE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vAGE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE", objEmergencyPreauthDraftBO.AGE);
            }
            cmd.Parameters.AddWithValue("@vAGE_TIME", objEmergencyPreauthDraftBO.agetime);
            if (objEmergencyPreauthDraftBO.DATEOFBIRTH.Length < 10)
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objEmergencyPreauthDraftBO.DATEOFBIRTH);
            }
            cmd.Parameters.AddWithValue("@vGENDER", objEmergencyPreauthDraftBO.GENDER);
            cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objEmergencyPreauthDraftBO.FAMILYHEADNAME);
            cmd.Parameters.AddWithValue("@vPAYER_ZONE", objEmergencyPreauthDraftBO.PAYERZONE);
            cmd.Parameters.AddWithValue("@vFAMILY_TYPE", objEmergencyPreauthDraftBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_TYPE", objEmergencyPreauthDraftBO.FAMILYCARDTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", objEmergencyPreauthDraftBO.FAMILYCARDNO);
            cmd.Parameters.AddWithValue("@vCASTE", objEmergencyPreauthDraftBO.CASTE);
            cmd.Parameters.AddWithValue("@vRELATION_WITH_HEAD", objEmergencyPreauthDraftBO.RELATIONWITHHEAD);
            if (objEmergencyPreauthDraftBO.CARDISSUEDATE.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objEmergencyPreauthDraftBO.CARDISSUEDATE);
            }
            if (objEmergencyPreauthDraftBO.DATEREPORTINGNWH.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objEmergencyPreauthDraftBO.DATEREPORTINGNWH);
            }
            cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objEmergencyPreauthDraftBO.MARITALSTATUS);
            cmd.Parameters.AddWithValue("@vIS_CHILD", objEmergencyPreauthDraftBO.ISCHILD);
            cmd.Parameters.AddWithValue("@vMOBILE", objEmergencyPreauthDraftBO.MOBILE);
            cmd.Parameters.AddWithValue("@vEMAIL", objEmergencyPreauthDraftBO.EMAIL);
            cmd.Parameters.AddWithValue("@vPRTPAID", objEmergencyPreauthDraftBO.PRTPAID);
            cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objEmergencyPreauthDraftBO.PATIENTIPNO);
            cmd.Parameters.AddWithValue("@vADDRESS", objEmergencyPreauthDraftBO.ADDRESS);
            cmd.Parameters.AddWithValue("@vPATIENT_VILLAGE", objEmergencyPreauthDraftBO.PATIENTVILLAGE);
            cmd.Parameters.AddWithValue("@vPATIENT_TALUK", objEmergencyPreauthDraftBO.PATIENTTALUK);
            cmd.Parameters.AddWithValue("@vPATIENT_DISTRICT", objEmergencyPreauthDraftBO.PATIENTDISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_STATE", objEmergencyPreauthDraftBO.PATIENTSTATE);
            cmd.Parameters.AddWithValue("@vPATIENT_COUNTRY", objEmergencyPreauthDraftBO.PATIENTCOUNTRY);
            cmd.Parameters.AddWithValue("@vPINCODE", objEmergencyPreauthDraftBO.PINCODE);
            cmd.Parameters.AddWithValue("@vINSURANCE_COMP_CODE", objEmergencyPreauthDraftBO.INSURANCECOMPCODE);
            cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objEmergencyPreauthDraftBO.REFERALTYPE);
            if (objEmergencyPreauthDraftBO.DATEOFREFERAL == "")
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objEmergencyPreauthDraftBO.DATEOFREFERAL);
            }
            cmd.Parameters.AddWithValue("@vREFERAL_ID", objEmergencyPreauthDraftBO.REFERALID);
            cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objEmergencyPreauthDraftBO.REFERRERREMARKS);
            cmd.Parameters.AddWithValue("@vCREATED_BY", objEmergencyPreauthDraftBO.CREATEDBY);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoprefix);

            cmd.Parameters.AddWithValue("@vADATE", objEmergencyPreauthDraftBO.ADATE);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objEmergencyPreauthDraftBO.PDIAGNOSIS1);
            //Added by Karthick Aadhar Card No on 19/01/2015
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objEmergencyPreauthDraftBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vCALLERPHONENO", objEmergencyPreauthDraftBO.CALLERPHONENO);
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
            //conn.Close();

            //InsertIntoPreauthDraft(objEmergencyPreauthDraftBO, refNo);
           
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

    public string SaveUpdatePreAuthDraft_RTA(EmergencyPreauthDraftBO objEmergencyPreauthDraftBO, string refnoprefix)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        string code = "";
        string refNo = "";
        string POLICYNO1 = "";
        objHelperDateUI = new HelperDateUI();
        try
        {
            cmd = new SqlCommand("USP_EMERGENCY_PREAUTHDRAFT_RTA", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", objEmergencyPreauthDraftBO.REFNO);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", objEmergencyPreauthDraftBO.HOSPCODE);

            cmd.Parameters.AddWithValue("@vHOSP_NAME", objEmergencyPreauthDraftBO.HOSPNAME);

            cmd.Parameters.AddWithValue("@vTPA_CODE", objEmergencyPreauthDraftBO.TPACODE);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objEmergencyPreauthDraftBO.PATIENTNAME);
            if (objEmergencyPreauthDraftBO.AGE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vAGE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE", objEmergencyPreauthDraftBO.AGE);
            }
            cmd.Parameters.AddWithValue("@vAGE_TIME", objEmergencyPreauthDraftBO.agetime);
            if (objEmergencyPreauthDraftBO.DATEOFBIRTH.Length < 10)
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objEmergencyPreauthDraftBO.DATEOFBIRTH);
            }
            cmd.Parameters.AddWithValue("@vGENDER", objEmergencyPreauthDraftBO.GENDER);
            cmd.Parameters.AddWithValue("@vFAMILY_HEAD_NAME", objEmergencyPreauthDraftBO.FAMILYHEADNAME);
            cmd.Parameters.AddWithValue("@vPAYER_ZONE", objEmergencyPreauthDraftBO.PAYERZONE);
            cmd.Parameters.AddWithValue("@vFAMILY_TYPE", objEmergencyPreauthDraftBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_TYPE", objEmergencyPreauthDraftBO.FAMILYCARDTYPE);
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", objEmergencyPreauthDraftBO.FAMILYCARDNO);
            cmd.Parameters.AddWithValue("@vCASTE", objEmergencyPreauthDraftBO.CASTE);
            cmd.Parameters.AddWithValue("@vRELATION_WITH_HEAD", objEmergencyPreauthDraftBO.RELATIONWITHHEAD);
            if (objEmergencyPreauthDraftBO.CARDISSUEDATE.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCARD_ISSUE_DATE", objEmergencyPreauthDraftBO.CARDISSUEDATE);
            }
            if (objEmergencyPreauthDraftBO.DATEREPORTINGNWH.Trim().Length < 6)
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objEmergencyPreauthDraftBO.DATEREPORTINGNWH);
            }
            cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objEmergencyPreauthDraftBO.MARITALSTATUS);
            cmd.Parameters.AddWithValue("@vIS_CHILD", objEmergencyPreauthDraftBO.ISCHILD);
            cmd.Parameters.AddWithValue("@vMOBILE", objEmergencyPreauthDraftBO.MOBILE);
            cmd.Parameters.AddWithValue("@vEMAIL", objEmergencyPreauthDraftBO.EMAIL);
            cmd.Parameters.AddWithValue("@vPRTPAID", objEmergencyPreauthDraftBO.PRTPAID);
            cmd.Parameters.AddWithValue("@vPATIENT_IP_NO", objEmergencyPreauthDraftBO.PATIENTIPNO);
            cmd.Parameters.AddWithValue("@vADDRESS", objEmergencyPreauthDraftBO.ADDRESS);
            cmd.Parameters.AddWithValue("@vPATIENT_VILLAGE", objEmergencyPreauthDraftBO.PATIENTVILLAGE);
            cmd.Parameters.AddWithValue("@vPATIENT_TALUK", objEmergencyPreauthDraftBO.PATIENTTALUK);
            cmd.Parameters.AddWithValue("@vPATIENT_DISTRICT", objEmergencyPreauthDraftBO.PATIENTDISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_STATE", objEmergencyPreauthDraftBO.PATIENTSTATE);
            cmd.Parameters.AddWithValue("@vPATIENT_COUNTRY", objEmergencyPreauthDraftBO.PATIENTCOUNTRY);
            cmd.Parameters.AddWithValue("@vPINCODE", objEmergencyPreauthDraftBO.PINCODE);
            cmd.Parameters.AddWithValue("@vINSURANCE_COMP_CODE", objEmergencyPreauthDraftBO.INSURANCECOMPCODE);
            cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objEmergencyPreauthDraftBO.REFERALTYPE);
            if (objEmergencyPreauthDraftBO.DATEOFREFERAL == "")
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objEmergencyPreauthDraftBO.DATEOFREFERAL);
            }
            cmd.Parameters.AddWithValue("@vREFERAL_ID", objEmergencyPreauthDraftBO.REFERALID);
            cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objEmergencyPreauthDraftBO.REFERRERREMARKS);
            cmd.Parameters.AddWithValue("@vCREATED_BY", objEmergencyPreauthDraftBO.CREATEDBY);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoprefix);

            cmd.Parameters.AddWithValue("@vADATE", objEmergencyPreauthDraftBO.ADATE);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objEmergencyPreauthDraftBO.PDIAGNOSIS1);
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objEmergencyPreauthDraftBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vCALLERPHONENO", objEmergencyPreauthDraftBO.CALLERPHONENO);
            cmd.Parameters.AddWithValue("@vTRACHECK", objEmergencyPreauthDraftBO.TRACHECK);
            cmd.Parameters.AddWithValue("@vRTPACODE", objEmergencyPreauthDraftBO.RTPACODE);
            cmd.Parameters.AddWithValue("@vRDISTCODE", objEmergencyPreauthDraftBO.RDISTCODE);
            cmd.Parameters.AddWithValue("@vORGIN", objEmergencyPreauthDraftBO.orgin);
            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);

            //SqlParameter MEMBERID = new SqlParameter("@vMEMBERID", SqlDbType.VarChar);
            //MEMBERID.Direction = ParameterDirection.Output;
            //MEMBERID.Size = 30;
            //cmd.Parameters.Add(MEMBERID);

            SqlParameter POLICYNO = new SqlParameter("@vPOLICYNO", SqlDbType.VarChar);
            POLICYNO.Direction = ParameterDirection.Output;
            POLICYNO.Size = 30;
            cmd.Parameters.Add(POLICYNO);

            conn1.Open();
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();

            refNo = Reffno.Value.ToString() + '|' + POLICYNO.Value.ToString();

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

    public DataTable FillPreauthDraft(string hospcode, string zone, string SerachQuries, string entitycode, string condition1, string Btntype)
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
                    condquery = " and (PD.SUBMIT_DATE  like '%'+ @searchkey1 +'%' OR PD.PROCESSED_TIME like '%'+ @searchkey2 +'%' OR PD.DATE_OF_BIRTH like '%'+ @searchkey3 +'%') ";
                }
                else
                {
                    condquery = " and (PD.REFNO like '%'+ @searchkey1 +'%' OR PD.PATIENT_NAME like '%'+ @searchkey2 +'%' OR PD.PROCESSED_BY like '%'+ @searchkey3 +'%') ";//remove PR_TPAID and USERID
                }
            }
            if (hospcode.Length > 0)
            {
                StrCondition += " AND pd.hosp_code =@vTpaCode ";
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
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,pd.hosp_name,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid from EMERGENCY_PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE where MT.TPACODE=@PAYERCODE" + condquery + " " + StrCondition + " " + condition1;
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

    public DataTable EmergencyDraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "SELECT CURRENT_STATUS from EMERGENCY_PREAUTH_DRAFT where REFNO=?";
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
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }

    public DataTable FillEmergencyDraftDetails(string refno, string payercode)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {

            string sql = "SELECT *,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME FROM EMERGENCY_PREAUTH_DRAFT PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE  where REFNO=@vrefno and tpa_code=@vpayercode";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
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

    public void CancleEmergencyPreauthDraft(string remarks, string refno, string userid)
    {
        SqlCommand cmd = null;
        SqlTransaction txn = null;
        try
        {
            //string sql = "Update EMERGENCY_PREAUTH_DRAFT set CURRENT_STATUS=?, CREATED_BY=?,SUBMIT_DATE =sysdatetime(),CANCEL_REMARKS=? where REFNO=?";
            cmd = new SqlCommand("USP_EMERGENCY_PREAUTH_DRAFT_CANCEL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("@vPROCESSEDBY", userid);
            cmd.Parameters.AddWithValue("@vCANCEL_REM", remarks);
            cmd.Parameters.AddWithValue("@vRefno", refno);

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

    public DataTable FillEmergencyPreauthGrid(string providercode)
    {
        DataTable dt = null;
        string QuriesStr = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DateTime logindate;
        CultureInfo culture = new CultureInfo("ru-RU");
        try
        {
            QuriesStr = "select PD.REFNO,PD.PATIENT_NAME,PD.TPA_CODE,MT.TPANAME,pd.PAYER_ZONE,pd.PATIENT_IP_NO,pd.CURRENT_STATUS,pd.SUBMIT_DATE,convert(varchar(10), pd.SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,pd.SUBMIT_DATE,100),7)SUBMIT_DATE1,pd.CREATED_BY,pd.PROCESSED_BY ,pd.PROCESSED_TIME ,convert(varchar(10), pd.PROCESSED_TIME,103)+' '+RIGHT(convert(varchar,pd.PROCESSED_TIME,100),7)PROCESSED_TIME1,pd.CANCEL_REMARKS,pd.pr_tpaid,'' IsEmergency from EMERGENCY_PREAUTH_DRAFT PD left outer join MASTERTPA MT on pd.TPA_CODE=mt.TPACODE where PD.hosp_code=? and CURRENT_STATUS='EMERGENCY' AND PD.SUBMIT_DATE >GETDATE()- " + DateInterval + " order by submit_date asc";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@providercode", providercode);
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

    public DataTable FillPayerCoordDraftDetails(string refno, string providercode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {

            string sql = "SELECT pd.*,hv.*,e.*,f.*,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME,d.AadhaarSeeding FROM EMERGENCY_PREAUTH_DRAFT PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE left outer join PAYER_MEMBDEMOGRAPHIC d on d.URN = pd.PR_TPAID left outer join tbl_enrolmentType e on e.EnrolmentTypeID = d.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = d.PMJAYFLAG where REFNO=? and HOSP_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vpayercode", providercode);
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

    public DataTable FillAuditrialHistoryGrid(string refno)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "select refno,hid historyid, convert(varchar(10), SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,SUBMIT_DATE,100),7)SUBMIT_DATE ,CREATED_BY from Emergency_Draft_Auditrial where refno=@vrefno order by historyid asc";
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

    public DataTable FillPreauthAuditrial(string refno, string payercode, string hid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = "SELECT *,convert(varchar(15),DATE_REPORTING_NWH ,103)DATE_REPORTING_NWH1,convert(varchar(15),CARD_ISSUE_DATE,103)CARD_ISSUE_DATE1,convert(varchar(15),DATE_OF_REFERAL,103)DATE_OF_REFERAL1,convert(varchar(15),DATE_OF_BIRTH,103)DATE_OF_BIRTH1,HV.ENTITYNAME FROM Emergency_Draft_Auditrial PD left outer join HSENTITY_VIEW HV on PD.INSURANCE_COMP_CODE=HV.ENTITYCODE  where REFNO=@vrefno and tpa_code=@vtpa_code and pd.hid=@vhid";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vtpa_code", payercode);
            cmd.Parameters.AddWithValue("@vhid", hid);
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
    public DataTable EmergencyDraftMis(string entitycode, string hospCode, string tpaZone, string refno, string name, string urnno, string cardno, string emergencyStatus, string preauthStatus, string claimStatus, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_EMERGENCYDRAFT_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

            if (hospCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);                
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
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

            if (emergencyStatus.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EmergencyStatus", emergencyStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EmergencyStatus", DBNull.Value);
            }

            if (preauthStatus.Length > 2)
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", preauthStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PreauthStatus", DBNull.Value);
            }

            if (claimStatus.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", claimStatus);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ClaimStatus", DBNull.Value);
            }

            if (fromDate.Length ==10)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (toDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", toDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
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
    public int checkgovhosp(string providercode)
    {       
        OleDbCommand cmd = null;
        int i = 0;
        try
        {

            string sql = "select COUNT(*) from MASTERHOSPITAL where OWNERTYPE ='Government' and HOSPCODE=?";
            cmd = new OleDbCommand(sql, conn);            
            cmd.Parameters.AddWithValue("@vpayercode", providercode);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            i = Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }            
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return i;
    }
    public int checkgovhospname(string providercode)
    {
        OleDbCommand cmd = null;
        int i = 0;
        try
        {

            string sql = "select COUNT(*) from MASTERHOSPITAL where OWNERTYPE ='Government' and HOSPNAME=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", providercode);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            i = Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return i;
    }
    public void SaveRequest(string refno, int hid, string requestjson, string responseJson, string hospname, string servicename)
    {
        SqlCommand Cmd = null;
        string sql = null;
        try
        {
            sql = @"insert into tbl_HIS_REQUEST_RESPONSE (refno,history_id,RequestJson,hospitalname,Response_Json,Insertdate,servicename) 
                   VALUES('" + refno + "','" + hid + "','" + requestjson + "','" + hospname + "','" + responseJson + "',GETDATE(),'" + servicename + "')";
            Cmd = new SqlCommand(sql, conn1);
            conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {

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

    public string GetLocationNameDAL(string locationame)
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        //MasterTypeCode = "POLYN";
        string LocationName = "";
        try
        {
            sql = @"select LOC from MASTERHOSPITAL where HOSPNAME=@vlocationame";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vlocationame", locationame);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                LocationName = dt.Rows[0]["LOC"].ToString();
            }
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
        return LocationName;
    }

    public DataTable GetTPADistDAL(string TPADist)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            string sql = @"SELECT DISTINCT a.TPACode,a.districtcodes from TAMASTERHOSPITAL a LEFT JOIN MASTERHOSPITAL b on a.District = b.LOC WHERE B.LOC = @vTPADist";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vTPADist", TPADist);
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
    #endregion
}
