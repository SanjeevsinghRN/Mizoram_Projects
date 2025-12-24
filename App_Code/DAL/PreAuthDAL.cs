using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;
using System.Web.UI.WebControls;
using Org.BouncyCastle.Ocsp;
using System.Reflection;
using System.Xml.Linq;

public class PreAuthDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    int inboxsize = 5;
    #endregion

    #region PUBLIC METHODS

    public PreAuthDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable getPreAuthInfo(string policyno, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        //string strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,TOTALAPPAMOUNT,PREAUTHSTATUS,DATETIME1 DATETIME,AUTHORIZEDTIME AUTHORIZEDTIME,APPROVEDBY FROM patientinfodetails a, tpadetails b,hospdetails c WHERE a.refno=b.refno and a.refno=c.refno AND UPPER(PR_POLNO)=? and UPPER(TPACODE)=?";
        string strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,FLOOR(TOTALAPPAMOUNT)TOTALAPPAMOUNT,PREAUTHSTATUS,(CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7)) DATETIME,(CONVERT(VARCHAR(10),cast(AUTHORIZEDTIME as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(AUTHORIZEDTIME as datetime),100),7)) AUTHORIZEDTIME,APPROVEDBY FROM patientinfodetails a, tpadetails b,hospdetails c WHERE a.refno=b.refno and a.refno=c.refno AND UPPER(PR_POLNO)=? and UPPER(TPACODE)=?";

        try
        {
            dt = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vPolicyNo", policyno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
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

    public DataTable FillPreAuth(string memberid, string entitycode, string status, string claimsubmit, string claimhistory)
    {
        string strQry = string.Empty;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            if (status == "Processed")
            {
                //strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(VARCHAR,DATETIME1,113) DATETIME,CONVERT(VARCHAR,AUTHORIZEDTIME,113) AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (TPARESPONSE IS NOT NULL AND TOTALAPPAMOUNT>0 ) THEN (CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '" + claimhistory + "'+a.refno END) ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and PR_TPAID=? and (tpacode=? or PR_INSCOMP=?) AND TPARESPONSE IS NOT NULL";
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,floor(TOTALAPPAMOUNT)TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(varchar(10),cast(DATETIME1 as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(DATETIME1 as datetime),100),7)DATETIME,CONVERT(varchar(10),cast(AUTHORIZEDTIME as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(AUTHORIZEDTIME as datetime),100),7)AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (TPARESPONSE IS NOT NULL AND TOTALAPPAMOUNT>0 ) THEN (CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '" + claimhistory + "'+a.refno END) ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and PR_TPAID=? and (tpacode=? or PR_INSCOMP=?) AND TPARESPONSE IS NOT NULL";
            }
            else if (status == "UnProcessed")
            {
                //strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(VARCHAR,DATETIME1,113) DATETIME,CONVERT(VARCHAR,AUTHORIZEDTIME,113) AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and PR_TPAID=? and (tpacode=? or PR_INSCOMP=? ) AND TPARESPONSE IS NULL";
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,floor(TOTALAPPAMOUNT)TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(varchar(10),cast(DATETIME1 as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(DATETIME1 as datetime),100),7)DATETIME,CONVERT(varchar(10),cast(AUTHORIZEDTIME as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(AUTHORIZEDTIME as datetime),100),7)AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and PR_TPAID=? and (tpacode=? or PR_INSCOMP=? ) AND TPARESPONSE IS NULL";
            }
            else
            {
                //strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(VARCHAR,DATETIME,113) DATETIME,CONVERT(VARCHAR,AUTHORIZEDTIME,113) AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and  PR_TPAID=? and (tpacode=? or PR_INSCOMP=? ) ";
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,floor(TOTALAPPAMOUNT)TOTALAPPAMOUNT,PREAUTHSTATUS,CONVERT(varchar(10),cast(DATETIME1 as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(DATETIME1 as datetime),100),7)DATETIME,CONVERT(varchar(10),cast(AUTHORIZEDTIME as datetime),103)+' '+ RIGHT(CONVERT(varchar,cast(AUTHORIZEDTIME as datetime),100),7)AUTHORIZEDTIME,APPROVEDBY,REMARKS,CLAIMSTATUS,(CASE WHEN (CLAIMSTATUS='UNSUBMITTED' AND TOTALAPPAMOUNT>0) THEN '" + claimsubmit + "'+a.refno ELSE '' END) REDIRECTRUL FROM PATIENTINFODETAILS a, TPADETAILS b, HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno and  PR_TPAID=? and (tpacode=? or PR_INSCOMP=? ) ";
            }
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vPR_TPAID", memberid);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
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

    public DataTable FillAdvanceSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string subquery = "";
        string alias = "";


        string packagequery = "";
        string surgeryquery = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        DateTime expecteddateofsurgery;
        try
        {
            dt = new DataTable();
            cul = new CultureInfo("RU-ru");
            fromdate = new DateTime();
            todate = new DateTime();
            expecteddateofsurgery = new DateTime();
            query_main = "";
            alias = "d";
            if (hospcode.Length > 3)
            {
                condition += "AND d.hospcode=?";
            }
            if (status.Length > 3)
            {
                condition += " AND d.CLAIMSTATUS =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(d.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                dateQuery = @" and d.claimsubtime between convert(datetime,?,103) and convert(datetime,?,103) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (package.Length > 3)
            {
                //condition += " and d.PACKAGE_PRO= ? ";
                packagequery = " and d.PACKAGE_PRO =?";
            }
            if (calender3.Length > 3)
            {
                //subquery = " left outer join HOSPDETAILS h on d.REFNO=h.REFNO";
                //condition += "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
                subquery = " left outer join HOSPDETAILS h on d.REFNO=h.REFNO";
                //condition += "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
                surgeryquery = "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
            }
            //query_main = "SELECT d.refno,d.pr_name,d.HOSPNAME ,(CONVERT(VARCHAR(10),d.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,d.CLAIMSUBTIME,100),7)) DATETIME,d.CLAIMSTATUS PREAUTHSTATUS, d.TOTALAPPAMOUNT,d.claimsubtime dateorder FROM " + tablename + " " + alias + subquery + " WHERE d.CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " ";
            query_main = "SELECT d.refno,d.pr_name,d.HOSPNAME ,(CONVERT(VARCHAR(10),d.CLAIMSUBTIME,103) +' '+ RIGHT(CONVERT(VARCHAR,d.CLAIMSUBTIME,100),7)) DATETIME,d.CLAIMSTATUS PREAUTHSTATUS, d.TOTALAPPAMOUNT,d.claimsubtime dateorder FROM " + tablename + " " + alias + subquery + " where d.refno is not null " + condition + " " + packagequery + " " + surgeryquery + " " + dateQuery + " ";

            cmd = new OleDbCommand(query_main, conn);
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("vhospcode", hospcode);
            }
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 3 && calender2.Length > 3)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }

            if (calender3.Length > 3)
            {
                if (DateTime.TryParse(calender3, cul, DateTimeStyles.None, out expecteddateofsurgery))
                {
                    cmd.Parameters.AddWithValue("vEXPECTED_DATE_SURGERY", expecteddateofsurgery);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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

    public String SendPreAuthRequest(PatientInfoDetailsBO patientInfoDetailsBO, PatientMedicalDetailBO patientMedicalDetailBO, HospitalDetailsBO hospitalDetailsBO, TPADetailsBO TPADetailBO, PPNPatientAdditionalInfoBO PPNPatientAddInfoBO)
    {
        String RefNo = String.Empty;
        OleDbCommand InsCmd = null;
        OleDbParameter Reffno = null;
        OleDbTransaction txn = null;

        try
        {
            InsCmd = new OleDbCommand("PPN_PREAUTH_REQUEST_NEW", conn);
            InsCmd.CommandType = CommandType.StoredProcedure;

            InsCmd.Parameters.AddWithValue("PR_NAME", patientInfoDetailsBO.PR_NAME);
            InsCmd.Parameters.AddWithValue("PR_SEX", patientInfoDetailsBO.PR_SEX);
            InsCmd.Parameters.AddWithValue("PR_CORP", patientInfoDetailsBO.PR_CORP);
            InsCmd.Parameters.AddWithValue("PR_CORPID", patientInfoDetailsBO.PR_CORPID);
            InsCmd.Parameters.AddWithValue("PR_TPA", patientInfoDetailsBO.PR_TPA);
            InsCmd.Parameters.AddWithValue("PR_TPAID", patientInfoDetailsBO.PR_TPAID);
            InsCmd.Parameters.AddWithValue("PR_MOBILE", patientInfoDetailsBO.PR_MOBILE);
            InsCmd.Parameters.AddWithValue("PR_IPNO", patientMedicalDetailBO.IP_OPNO);
            InsCmd.Parameters.AddWithValue("PR_POLTYPE", patientInfoDetailsBO.PR_POLTYPE);
            InsCmd.Parameters.AddWithValue("PR_POLNO", patientInfoDetailsBO.PR_POLNO);
            InsCmd.Parameters.AddWithValue("USERID", patientInfoDetailsBO.USERID);
            InsCmd.Parameters.AddWithValue("DATETIME1", patientInfoDetailsBO.DATETIME1);
            InsCmd.Parameters.AddWithValue("PR_ADD", patientInfoDetailsBO.PR_ADD);
            InsCmd.Parameters.AddWithValue("PR_MAILID", patientInfoDetailsBO.PR_MAILID);
            InsCmd.Parameters.AddWithValue("EMPLOYEENAME", patientInfoDetailsBO.EMPLOYEENAME);
            InsCmd.Parameters.AddWithValue("RELATION", patientInfoDetailsBO.RELATION);
            InsCmd.Parameters.AddWithValue("TPACODE", patientInfoDetailsBO.TPACODE);
            InsCmd.Parameters.AddWithValue("PR_AGE", patientInfoDetailsBO.PR_AGE);
            InsCmd.Parameters.AddWithValue("CITY", patientInfoDetailsBO.CITY);
            InsCmd.Parameters.AddWithValue("COUNTRY", patientInfoDetailsBO.COUNTRY);
            InsCmd.Parameters.AddWithValue("POSTCODE", patientInfoDetailsBO.POSTCODE);
            InsCmd.Parameters.AddWithValue("TPAZONE", patientInfoDetailsBO.TPAZONE);
            InsCmd.Parameters.AddWithValue("INSCOMP", patientInfoDetailsBO.PR_INSCOMP);
            InsCmd.Parameters.AddWithValue("ADAILMENT", patientMedicalDetailBO.ADAILMENT);
            InsCmd.Parameters.AddWithValue("DURADALIMENT", patientMedicalDetailBO.DURADALIMENT);
            InsCmd.Parameters.AddWithValue("EARHISOFAILMENT", patientMedicalDetailBO.EARHISOFAILMENT);
            InsCmd.Parameters.AddWithValue("RELAVENTCLINFIND", patientMedicalDetailBO.RELAVENTCLINFIND);
            InsCmd.Parameters.AddWithValue("ANYPREDIS", patientMedicalDetailBO.ANYPREDIS);
            InsCmd.Parameters.AddWithValue("PDIAGNOSIS1", patientMedicalDetailBO.PDIAGNOSIS1);
            InsCmd.Parameters.AddWithValue("ICD1", patientMedicalDetailBO.ICD1);
            InsCmd.Parameters.AddWithValue("PDIAGNOSIS2", patientMedicalDetailBO.PDIAGNOSIS2);
            InsCmd.Parameters.AddWithValue("ICD2", patientMedicalDetailBO.ICD2);
            InsCmd.Parameters.AddWithValue("INVESTIGATION", patientMedicalDetailBO.INVESTIGATION);
            InsCmd.Parameters.AddWithValue("CPTCODE1", patientMedicalDetailBO.CPTCODE1);
            InsCmd.Parameters.AddWithValue("INTENSIVECARE", patientMedicalDetailBO.INTENSIVECARE);
            InsCmd.Parameters.AddWithValue("CPTCODE2", patientMedicalDetailBO.CPTCODE2);
            InsCmd.Parameters.AddWithValue("MEDICALMANGEMENT", patientMedicalDetailBO.MEDICALMANGEMENT);
            InsCmd.Parameters.AddWithValue("CPTCODE3", patientMedicalDetailBO.CPTCODE3);
            InsCmd.Parameters.AddWithValue("SURGICALMANAGEMENT", patientMedicalDetailBO.SURGICALMANAGEMENT);
            InsCmd.Parameters.AddWithValue("CPTCODE4", patientMedicalDetailBO.CPTCODE4);
            InsCmd.Parameters.AddWithValue("PROPOSEDOTHERS", patientMedicalDetailBO.PROPOSEDOTHERS);
            InsCmd.Parameters.AddWithValue("CPTCODE5", patientMedicalDetailBO.CPTCODE5);
            InsCmd.Parameters.AddWithValue("BP", patientMedicalDetailBO.BP);
            InsCmd.Parameters.AddWithValue("CSV", patientMedicalDetailBO.CSV);
            InsCmd.Parameters.AddWithValue("PA", patientMedicalDetailBO.PA);
            InsCmd.Parameters.AddWithValue("RS", patientMedicalDetailBO.RS);
            InsCmd.Parameters.AddWithValue("HYPERTENSION", patientMedicalDetailBO.HYPERTENSION);
            InsCmd.Parameters.AddWithValue("DIABETICS", patientMedicalDetailBO.DIABETICS);
            InsCmd.Parameters.AddWithValue("HEARTDISEASE", patientMedicalDetailBO.HEARTDISEASE);
            InsCmd.Parameters.AddWithValue("COPD", patientMedicalDetailBO.COPD);
            InsCmd.Parameters.AddWithValue("ASTHMA", patientMedicalDetailBO.ASTHMA);
            InsCmd.Parameters.AddWithValue("STD", patientMedicalDetailBO.STD);
            InsCmd.Parameters.AddWithValue("PREOTHERS", patientMedicalDetailBO.PREOTHERS);
            InsCmd.Parameters.AddWithValue("CAUSEOFINJURY", patientMedicalDetailBO.CAUSEOFINJURY);
            InsCmd.Parameters.AddWithValue("DATEOFINJURY", patientMedicalDetailBO.DATEOFINJURY);
            InsCmd.Parameters.AddWithValue("FIR", patientMedicalDetailBO.FIR);
            InsCmd.Parameters.AddWithValue("ALCOHOL_DRUGS", patientMedicalDetailBO.ALCOHOL_DRUGS);
            InsCmd.Parameters.AddWithValue("G", patientMedicalDetailBO.G);
            InsCmd.Parameters.AddWithValue("P", patientMedicalDetailBO.P);
            InsCmd.Parameters.AddWithValue("L", patientMedicalDetailBO.L);
            InsCmd.Parameters.AddWithValue("A", patientMedicalDetailBO.A);
            InsCmd.Parameters.AddWithValue("LMP", patientMedicalDetailBO.LMP);
            InsCmd.Parameters.AddWithValue("EDD", patientMedicalDetailBO.EDD);
            InsCmd.Parameters.AddWithValue("EXPECTED", patientMedicalDetailBO.EXPECTED);
            InsCmd.Parameters.AddWithValue("ADATE", hospitalDetailsBO.ADATE);
            InsCmd.Parameters.AddWithValue("DDATE", hospitalDetailsBO.DDATE);
            InsCmd.Parameters.AddWithValue("ROOMTYPE", hospitalDetailsBO.ROOMTYPE);
            InsCmd.Parameters.AddWithValue("TREATDOCTOR", hospitalDetailsBO.TREATDOCTOR);
            InsCmd.Parameters.AddWithValue("HOSPREQUEST", hospitalDetailsBO.HOSPREQUEST);
            InsCmd.Parameters.AddWithValue("DOCPHNNO", hospitalDetailsBO.DOCPHNNO);
            InsCmd.Parameters.AddWithValue("DURSTAY", hospitalDetailsBO.DURSTAY);
            InsCmd.Parameters.AddWithValue("DOCREGNO", hospitalDetailsBO.PATIENTID);
            InsCmd.Parameters.AddWithValue("IMPLANT", hospitalDetailsBO.IMPLANTNAME);
            InsCmd.Parameters.AddWithValue("ROOMRENT", hospitalDetailsBO.ROOMRENT);
            InsCmd.Parameters.AddWithValue("DOCFEES", hospitalDetailsBO.DOCFEES);
            InsCmd.Parameters.AddWithValue("MEDICINE", hospitalDetailsBO.MEDICINE);
            InsCmd.Parameters.AddWithValue("INVCHARGES", hospitalDetailsBO.INVCHARGES);
            InsCmd.Parameters.AddWithValue("SEREXPENCIES", hospitalDetailsBO.SEREXPENCIES);
            InsCmd.Parameters.AddWithValue("OTHERS", hospitalDetailsBO.OTHERS);
            InsCmd.Parameters.AddWithValue("vPACKAGE_PRO", hospitalDetailsBO.PACKAGE_PRO);
            InsCmd.Parameters.AddWithValue("vPACKAGE_RATE", hospitalDetailsBO.PACKAGE_RATE);
            InsCmd.Parameters.AddWithValue("TREATMENTCOST", hospitalDetailsBO.TREATMENTCOST);
            InsCmd.Parameters.AddWithValue("TCINWORDS", hospitalDetailsBO.TCINWORDS);
            InsCmd.Parameters.AddWithValue("CASESHEET", hospitalDetailsBO.CASESHEET);
            InsCmd.Parameters.AddWithValue("HOSPNAME", hospitalDetailsBO.HOSPNAME);
            InsCmd.Parameters.AddWithValue("HOSPCLAIMREQ", hospitalDetailsBO.HOSPCLAIMREQ);
            InsCmd.Parameters.AddWithValue("HIST_TAB_SIZE", hospitalDetailsBO.HIST_TABLE_SIZE);
            InsCmd.Parameters.AddWithValue("preauthstatus", TPADetailBO.PREAUTHSTATUS);
            InsCmd.Parameters.AddWithValue("HOSPCODE", TPADetailBO.HOSPCODE);
            InsCmd.Parameters.AddWithValue("CLAIMSTATUS", TPADetailBO.CLAIMSTATUS);

            if (IsDouble(TPADetailBO.APPAMOUNT))
                InsCmd.Parameters.AddWithValue("APPAMOUNT", Convert.ToDouble(TPADetailBO.APPAMOUNT));
            else
                InsCmd.Parameters.AddWithValue("APPAMOUNT", DBNull.Value);

            if (IsDouble(TPADetailBO.TOTALAPPAMOUNT))
                InsCmd.Parameters.AddWithValue("TOTALAPPAMOUNT", Convert.ToDouble(TPADetailBO.TOTALAPPAMOUNT));
            else
                InsCmd.Parameters.AddWithValue("TOTALAPPAMOUNT", DBNull.Value);

            InsCmd.Parameters.AddWithValue("vTOKENVAL", patientInfoDetailsBO.TOKEN_VAL);
            InsCmd.Parameters.AddWithValue("vMEMBCATEGORY", PPNPatientAddInfoBO.MEMBCATEGORY);
            InsCmd.Parameters.AddWithValue("vEMPCATEGORY", PPNPatientAddInfoBO.EMPCATEGORY);
            InsCmd.Parameters.AddWithValue("vDISTRICT", PPNPatientAddInfoBO.DISTRICT);
            InsCmd.Parameters.AddWithValue("vSTATE", PPNPatientAddInfoBO.STATE);
            InsCmd.Parameters.AddWithValue("vDOCSPECIALITY", PPNPatientAddInfoBO.DOCSPECIALITY);
            InsCmd.Parameters.AddWithValue("vPACKAGE_PROC2", PPNPatientAddInfoBO.PACKAGE_PROC2);
            InsCmd.Parameters.AddWithValue("vPACKAGE_RATE2", PPNPatientAddInfoBO.PACKAGE_RATE2);
            InsCmd.Parameters.AddWithValue("vPACKAGE_PROC3", PPNPatientAddInfoBO.PACKAGE_PROC3);
            InsCmd.Parameters.AddWithValue("vPACKAGE_RATE3", PPNPatientAddInfoBO.PACKAGE_RATE3);
            InsCmd.Parameters.AddWithValue("vPACKAGE_PROC4", PPNPatientAddInfoBO.PACKAGE_PROC4);
            InsCmd.Parameters.AddWithValue("vPACKAGE_RATE4", PPNPatientAddInfoBO.PACKAGE_RATE4);
            InsCmd.Parameters.AddWithValue("vPACKAGE_PROC5", PPNPatientAddInfoBO.PACKAGE_PROC5);
            InsCmd.Parameters.AddWithValue("vPACKAGE_RATE5", PPNPatientAddInfoBO.PACKAGE_RATE5);
            InsCmd.Parameters.AddWithValue("vPULSE", PPNPatientAddInfoBO.PULSE);
            InsCmd.Parameters.AddWithValue("vreferertype", PPNPatientAddInfoBO.REFERRER_TYPE);
            InsCmd.Parameters.AddWithValue("vRefererrem", PPNPatientAddInfoBO.REFERRER_REM);
            InsCmd.Parameters.AddWithValue("vCNS", PPNPatientAddInfoBO.CNS);
            InsCmd.Parameters.AddWithValue("vCONGENT_DISEASE", PPNPatientAddInfoBO.CONGENT_DISEASE);
            InsCmd.Parameters.AddWithValue("vCONSANG_MARRIAGE", PPNPatientAddInfoBO.CONSANG_MARRIAGE);
            InsCmd.Parameters.AddWithValue("vFAMILYTYPE", PPNPatientAddInfoBO.FAMILYTYPE);
            InsCmd.Parameters.AddWithValue("vFAMILYCARDTYPE", PPNPatientAddInfoBO.FAMILYCARDTYPE);
            InsCmd.Parameters.AddWithValue("vPRESENTILLNESSDUETO", PPNPatientAddInfoBO.PRESENTILLNESSDUETO);
            InsCmd.Parameters.AddWithValue("vTYPEOFANESTHESIA", PPNPatientAddInfoBO.TYPEOFANESTHESIA);
            InsCmd.Parameters.AddWithValue("vVILLAGE", PPNPatientAddInfoBO.VILLAGE);
            InsCmd.Parameters.AddWithValue("vSMOKING", PPNPatientAddInfoBO.SMOKING);
            InsCmd.Parameters.AddWithValue("vEPILEPSY", PPNPatientAddInfoBO.EPILEPSY);
            InsCmd.Parameters.AddWithValue("vCANCER", PPNPatientAddInfoBO.CANCER);
            InsCmd.Parameters.AddWithValue("vARTHRITIS", PPNPatientAddInfoBO.ARTHRITIS);

            if (IsDouble(PPNPatientAddInfoBO.DUTYDOC_CHARGES))
                InsCmd.Parameters.AddWithValue("vDUTYDOC_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.DUTYDOC_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vDUTYDOC_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.NURSE_CHARGES))
                InsCmd.Parameters.AddWithValue("vNURSE_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.NURSE_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vNURSE_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.ICU_CHARGES))
                InsCmd.Parameters.AddWithValue("vICU_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ICU_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vICU_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.SURGEON_CHARGES))
                InsCmd.Parameters.AddWithValue("vSURGEON_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.SURGEON_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vSURGEON_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.ASSTSURGEON_CHARGES))
                InsCmd.Parameters.AddWithValue("vASSTSURGEON_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ASSTSURGEON_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vASSTSURGEON_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.ANESTHESIA_CHARGES))
                InsCmd.Parameters.AddWithValue("vANESTHESIA_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ANESTHESIA_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vANESTHESIA_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.IMPLANT_CHARGES))
                InsCmd.Parameters.AddWithValue("vIMPLANT_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.IMPLANT_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vIMPLANT_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.CONSUMABLES_CHARGES))
                InsCmd.Parameters.AddWithValue("vCONSUMABLES_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.CONSUMABLES_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vCONSUMABLES_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.DIET_CHARGES))
                InsCmd.Parameters.AddWithValue("vDIET_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.DIET_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vDIET_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.BEDSIDE_CHARGES))
                InsCmd.Parameters.AddWithValue("vBEDSIDE_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.BEDSIDE_CHARGES));
            else
                InsCmd.Parameters.AddWithValue("vBEDSIDE_CHARGES", DBNull.Value);

            InsCmd.Parameters.AddWithValue("vPREM_RECIEPTNO", PPNPatientAddInfoBO.PREM_RECIEPTNO);
            InsCmd.Parameters.AddWithValue("vPATIENT_OCCUPATION", PPNPatientAddInfoBO.PATIENT_OCCUPATION);
            InsCmd.Parameters.AddWithValue("vEMP_OCCUPATION", PPNPatientAddInfoBO.EMP_OCCUPATION);

            if (IsDouble(PPNPatientAddInfoBO.EMP_ANNUALINCOME))
                InsCmd.Parameters.AddWithValue("vEMP_ANNUALINCOME", Convert.ToDouble(PPNPatientAddInfoBO.EMP_ANNUALINCOME));
            else
                InsCmd.Parameters.AddWithValue("vEMP_ANNUALINCOME", DBNull.Value);

            InsCmd.Parameters.AddWithValue("vEMPLOYER_VILLAGE", PPNPatientAddInfoBO.EMPLOYER_VILLAGE);
            InsCmd.Parameters.AddWithValue("vEMPLOYER_TALUK", PPNPatientAddInfoBO.EMPLOYER_TALUK);
            InsCmd.Parameters.AddWithValue("vEMPLOYER_DISTRICT", PPNPatientAddInfoBO.EMPLOYER_DISTRICT);
            InsCmd.Parameters.AddWithValue("vPATIENT_PHONE", PPNPatientAddInfoBO.PATIENT_PHONE);
            InsCmd.Parameters.AddWithValue("vMLC_NONMLC", PPNPatientAddInfoBO.MLC_NONMLC);

            //Output Parameter
            Reffno = new OleDbParameter("REFF_NO", OleDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            InsCmd.Parameters.Add(Reffno);

            conn.Open();
            txn = conn.BeginTransaction();
            InsCmd.Transaction = txn;
            InsCmd.ExecuteNonQuery();
            txn.Commit();

            RefNo = Reffno.Value.ToString();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw (ex);
        }
        finally
        {
            Reffno = null;
            if (InsCmd != null) InsCmd.Dispose();
            if (txn != null) txn.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return (RefNo);
    }

    public void SendPreAuthReRequest(PatientInfoDetailsBO patientInfoDetailsBO, PatientMedicalDetailBO patientMedicalDetailBO, HospitalDetailsBO hospitalDetailsBO, TPADetailsBO TPADetailBO, PPNPatientAdditionalInfoBO PPNPatientAddInfoBO)
    {
        OleDbCommand cmdupdate = null;
        OleDbParameter Reffno = null;
        OleDbTransaction txn = null;

        try
        {
            cmdupdate = new OleDbCommand("PPN_PREAUTH_RE_REQUEST_NEW", conn);
            cmdupdate.CommandType = CommandType.StoredProcedure;

            cmdupdate.Parameters.AddWithValue("@vREFNo", patientInfoDetailsBO.REFNO);
            cmdupdate.Parameters.AddWithValue("@vPR_NAME", patientInfoDetailsBO.PR_NAME);
            cmdupdate.Parameters.AddWithValue("@vPR_AGE", patientInfoDetailsBO.PR_AGE);
            cmdupdate.Parameters.AddWithValue("@vPR_SEX", patientInfoDetailsBO.PR_SEX);
            cmdupdate.Parameters.AddWithValue("PR_CORP", patientInfoDetailsBO.PR_CORP);
            cmdupdate.Parameters.AddWithValue("PR_CORPID", patientInfoDetailsBO.PR_CORPID);
            cmdupdate.Parameters.AddWithValue("PR_TPA", patientInfoDetailsBO.PR_TPA);
            cmdupdate.Parameters.AddWithValue("PR_TPAID", patientInfoDetailsBO.PR_TPAID);
            cmdupdate.Parameters.AddWithValue("PR_MOBILE", patientInfoDetailsBO.PR_MOBILE);
            cmdupdate.Parameters.AddWithValue("PR_POLTYPE", patientInfoDetailsBO.PR_POLTYPE);
            cmdupdate.Parameters.AddWithValue("PR_POLNO", patientInfoDetailsBO.PR_POLNO);
            cmdupdate.Parameters.AddWithValue("vDATETIME", patientInfoDetailsBO.DATETIME1);
            cmdupdate.Parameters.AddWithValue("PR_ADD", patientInfoDetailsBO.PR_ADD);
            cmdupdate.Parameters.AddWithValue("PR_MAILID", patientInfoDetailsBO.PR_MAILID);
            cmdupdate.Parameters.AddWithValue("EMPLOYEENAME", patientInfoDetailsBO.EMPLOYEENAME);
            cmdupdate.Parameters.AddWithValue("RELATION", patientInfoDetailsBO.RELATION);
            cmdupdate.Parameters.AddWithValue("PR_IPNO", patientMedicalDetailBO.IP_OPNO);
            cmdupdate.Parameters.AddWithValue("vINSCOMP", patientInfoDetailsBO.PR_INSCOMP);
            cmdupdate.Parameters.AddWithValue("ADAILMENT", patientMedicalDetailBO.ADAILMENT);
            cmdupdate.Parameters.AddWithValue("DURADALIMENT", patientMedicalDetailBO.DURADALIMENT);
            cmdupdate.Parameters.AddWithValue("EARHISOFAILMENT", patientMedicalDetailBO.EARHISOFAILMENT);
            cmdupdate.Parameters.AddWithValue("RELAVENTCLINFIND", patientMedicalDetailBO.RELAVENTCLINFIND);
            cmdupdate.Parameters.AddWithValue("ANYPREDIS", patientMedicalDetailBO.ANYPREDIS);
            cmdupdate.Parameters.AddWithValue("PDIAGNOSIS1", patientMedicalDetailBO.PDIAGNOSIS1);
            cmdupdate.Parameters.AddWithValue("ICD1", patientMedicalDetailBO.ICD1);//25
            cmdupdate.Parameters.AddWithValue("PDIAGNOSIS2", patientMedicalDetailBO.PDIAGNOSIS2);
            cmdupdate.Parameters.AddWithValue("ICD2", patientMedicalDetailBO.ICD2);
            cmdupdate.Parameters.AddWithValue("@vPDIAGNOSIS3", patientMedicalDetailBO.PDIAGNOSIS3);
            cmdupdate.Parameters.AddWithValue("@vIcd3", patientMedicalDetailBO.ICD3);
            cmdupdate.Parameters.AddWithValue("@vPDIAGNOSIS4", patientMedicalDetailBO.PDIAGNOSIS4);
            cmdupdate.Parameters.AddWithValue("@vIcd4", patientMedicalDetailBO.ICD4);
            cmdupdate.Parameters.AddWithValue("@vPDIAGNOSIS5", patientMedicalDetailBO.PDIAGNOSIS5);
            cmdupdate.Parameters.AddWithValue("@vIcd5", patientMedicalDetailBO.ICD5);

            cmdupdate.Parameters.AddWithValue("INVESTIGATION", patientMedicalDetailBO.INVESTIGATION);
            cmdupdate.Parameters.AddWithValue("CPTCODE1", patientMedicalDetailBO.CPTCODE1);
            cmdupdate.Parameters.AddWithValue("INTENSIVECARE", patientMedicalDetailBO.INTENSIVECARE);
            cmdupdate.Parameters.AddWithValue("CPTCODE2", patientMedicalDetailBO.CPTCODE2);
            cmdupdate.Parameters.AddWithValue("MEDICALMANGEMENT", patientMedicalDetailBO.MEDICALMANGEMENT);
            cmdupdate.Parameters.AddWithValue("CPTCODE3", patientMedicalDetailBO.CPTCODE3);
            cmdupdate.Parameters.AddWithValue("SURGICALMANAGEMENT", patientMedicalDetailBO.SURGICALMANAGEMENT);
            cmdupdate.Parameters.AddWithValue("CPTCODE4", patientMedicalDetailBO.CPTCODE4);
            cmdupdate.Parameters.AddWithValue("PROPOSEDOTHERS", patientMedicalDetailBO.PROPOSEDOTHERS);
            cmdupdate.Parameters.AddWithValue("CPTCODE5", patientMedicalDetailBO.CPTCODE5);
            cmdupdate.Parameters.AddWithValue("BP", patientMedicalDetailBO.BP);
            cmdupdate.Parameters.AddWithValue("CSV", patientMedicalDetailBO.CSV);
            cmdupdate.Parameters.AddWithValue("PA", patientMedicalDetailBO.PA);
            cmdupdate.Parameters.AddWithValue("RS", patientMedicalDetailBO.RS);

            cmdupdate.Parameters.AddWithValue("HYPERTENSION", patientMedicalDetailBO.HYPERTENSION);
            cmdupdate.Parameters.AddWithValue("DIABETICS", patientMedicalDetailBO.DIABETICS);
            cmdupdate.Parameters.AddWithValue("HEARTDISEASE", patientMedicalDetailBO.HEARTDISEASE);//50
            cmdupdate.Parameters.AddWithValue("COPD", patientMedicalDetailBO.COPD);
            cmdupdate.Parameters.AddWithValue("ASTHMA", patientMedicalDetailBO.ASTHMA);
            cmdupdate.Parameters.AddWithValue("STD", patientMedicalDetailBO.STD);
            cmdupdate.Parameters.AddWithValue("PREOTHERS", patientMedicalDetailBO.PREOTHERS);

            cmdupdate.Parameters.AddWithValue("CAUSEOFINJURY", patientMedicalDetailBO.CAUSEOFINJURY);
            cmdupdate.Parameters.AddWithValue("DATEOFINJURY", patientMedicalDetailBO.DATEOFINJURY);
            cmdupdate.Parameters.AddWithValue("FIR", patientMedicalDetailBO.FIR);
            cmdupdate.Parameters.AddWithValue("ALCOHOL_DRUGS", patientMedicalDetailBO.ALCOHOL_DRUGS);
            cmdupdate.Parameters.AddWithValue("G", patientMedicalDetailBO.G);
            cmdupdate.Parameters.AddWithValue("P", patientMedicalDetailBO.P);
            cmdupdate.Parameters.AddWithValue("L", patientMedicalDetailBO.L);
            cmdupdate.Parameters.AddWithValue("A", patientMedicalDetailBO.A);
            cmdupdate.Parameters.AddWithValue("LMP", patientMedicalDetailBO.LMP);
            cmdupdate.Parameters.AddWithValue("EDD", patientMedicalDetailBO.EDD);
            cmdupdate.Parameters.AddWithValue("EXPECTED", patientMedicalDetailBO.EXPECTED);
            cmdupdate.Parameters.AddWithValue("ADATE", hospitalDetailsBO.ADATE);
            cmdupdate.Parameters.AddWithValue("DDATE", hospitalDetailsBO.DDATE);
            cmdupdate.Parameters.AddWithValue("DURSTAY", hospitalDetailsBO.DURSTAY);
            cmdupdate.Parameters.AddWithValue("ROOMTYPE", hospitalDetailsBO.ROOMTYPE);
            cmdupdate.Parameters.AddWithValue("ROOMRENT", hospitalDetailsBO.ROOMRENT);
            cmdupdate.Parameters.AddWithValue("MEDICINE", hospitalDetailsBO.MEDICINE);
            cmdupdate.Parameters.AddWithValue("SEREXPENCIES", hospitalDetailsBO.SEREXPENCIES);
            cmdupdate.Parameters.AddWithValue("TREATDOCTOR", hospitalDetailsBO.TREATDOCTOR);
            cmdupdate.Parameters.AddWithValue("DOCPHNNO", hospitalDetailsBO.DOCPHNNO);
            cmdupdate.Parameters.AddWithValue("vREQUESTTYPE", hospitalDetailsBO.HOSPREQUEST);//75
            cmdupdate.Parameters.AddWithValue("DOCFEES", hospitalDetailsBO.DOCFEES);
            cmdupdate.Parameters.AddWithValue("INVCHARGES", hospitalDetailsBO.INVCHARGES);
            cmdupdate.Parameters.AddWithValue("OTHERS", hospitalDetailsBO.OTHERS);
            cmdupdate.Parameters.AddWithValue("TREATMENTCOST", hospitalDetailsBO.TREATMENTCOST);
            cmdupdate.Parameters.AddWithValue("TCINWORDS", hospitalDetailsBO.TCINWORDS);
            cmdupdate.Parameters.AddWithValue("CASESHEET", hospitalDetailsBO.CASESHEET);
            cmdupdate.Parameters.AddWithValue("PATIENTID", hospitalDetailsBO.PATIENTID);
            cmdupdate.Parameters.AddWithValue("preauthstatus", TPADetailBO.PREAUTHSTATUS);

            if (IsDouble(TPADetailBO.APPAMOUNT))
            {
                cmdupdate.Parameters.AddWithValue("APPAMOUNT", Convert.ToDouble(TPADetailBO.APPAMOUNT));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("APPAMOUNT", DBNull.Value);
            }

            cmdupdate.Parameters.AddWithValue("@vTIMEDIFF", TPADetailBO.TIMEDIFF);
            cmdupdate.Parameters.AddWithValue("@vauthorizedtime", TPADetailBO.AUTHORIZEDTIME);

            cmdupdate.Parameters.AddWithValue("vPACKAGE_PRO", hospitalDetailsBO.PACKAGE_PRO);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_RATE", hospitalDetailsBO.PACKAGE_RATE);

            cmdupdate.Parameters.AddWithValue("IMPLANT", hospitalDetailsBO.IMPLANTNAME);
            cmdupdate.Parameters.AddWithValue("vTOKENVAL", patientInfoDetailsBO.TOKEN_VAL);
            cmdupdate.Parameters.AddWithValue("TPAZONE", patientInfoDetailsBO.TPAZONE);
            cmdupdate.Parameters.AddWithValue("vMEMBCATEGORY", PPNPatientAddInfoBO.MEMBCATEGORY);
            cmdupdate.Parameters.AddWithValue("vEMPCATEGORY", PPNPatientAddInfoBO.EMPCATEGORY);
            cmdupdate.Parameters.AddWithValue("vDISTRICT", PPNPatientAddInfoBO.DISTRICT);
            cmdupdate.Parameters.AddWithValue("vSTATE", PPNPatientAddInfoBO.STATE);
            cmdupdate.Parameters.AddWithValue("vDOCSPECIALITY", PPNPatientAddInfoBO.DOCSPECIALITY);

            cmdupdate.Parameters.AddWithValue("vPACKAGE_PROC2", PPNPatientAddInfoBO.PACKAGE_PROC2);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_RATE2", PPNPatientAddInfoBO.PACKAGE_RATE2);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_PROC3", PPNPatientAddInfoBO.PACKAGE_PROC3);//100
            cmdupdate.Parameters.AddWithValue("vPACKAGE_RATE3", PPNPatientAddInfoBO.PACKAGE_RATE3);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_PROC4", PPNPatientAddInfoBO.PACKAGE_PROC4);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_RATE4", PPNPatientAddInfoBO.PACKAGE_RATE4);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_PROC5", PPNPatientAddInfoBO.PACKAGE_PROC5);
            cmdupdate.Parameters.AddWithValue("vPACKAGE_RATE5", PPNPatientAddInfoBO.PACKAGE_RATE5);

            cmdupdate.Parameters.AddWithValue("vPULSE", PPNPatientAddInfoBO.PULSE);
            cmdupdate.Parameters.AddWithValue("vreferertype", PPNPatientAddInfoBO.REFERRER_TYPE);
            cmdupdate.Parameters.AddWithValue("vRefererrem", PPNPatientAddInfoBO.REFERRER_REM);
            cmdupdate.Parameters.AddWithValue("vCNS", PPNPatientAddInfoBO.CNS);
            cmdupdate.Parameters.AddWithValue("vCONGENT_DISEASE", PPNPatientAddInfoBO.CONGENT_DISEASE);
            cmdupdate.Parameters.AddWithValue("vCONSANG_MARRIAGE", PPNPatientAddInfoBO.CONSANG_MARRIAGE);
            cmdupdate.Parameters.AddWithValue("vFAMILYTYPE", PPNPatientAddInfoBO.FAMILYTYPE);
            cmdupdate.Parameters.AddWithValue("vFAMILYCARDTYPE", PPNPatientAddInfoBO.FAMILYCARDTYPE);
            cmdupdate.Parameters.AddWithValue("vPRESENTILLNESSDUETO", PPNPatientAddInfoBO.PRESENTILLNESSDUETO);
            cmdupdate.Parameters.AddWithValue("vTYPEOFANESTHESIA", PPNPatientAddInfoBO.TYPEOFANESTHESIA);
            cmdupdate.Parameters.AddWithValue("vVILLAGE", PPNPatientAddInfoBO.VILLAGE);
            cmdupdate.Parameters.AddWithValue("vSMOKING", PPNPatientAddInfoBO.SMOKING);
            cmdupdate.Parameters.AddWithValue("vEPILEPSY", PPNPatientAddInfoBO.EPILEPSY);
            cmdupdate.Parameters.AddWithValue("vCANCER", PPNPatientAddInfoBO.CANCER);
            cmdupdate.Parameters.AddWithValue("vARTHRITIS", PPNPatientAddInfoBO.ARTHRITIS);

            if (IsDouble(PPNPatientAddInfoBO.DUTYDOC_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vDUTYDOC_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.DUTYDOC_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vDUTYDOC_CHARGES", DBNull.Value);
            }
            if (IsDouble(PPNPatientAddInfoBO.NURSE_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vNURSE_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.NURSE_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vNURSE_CHARGES", DBNull.Value);
            }

            if (IsDouble(PPNPatientAddInfoBO.ICU_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vICU_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ICU_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vICU_CHARGES", DBNull.Value);
            }

            if (IsDouble(PPNPatientAddInfoBO.SURGEON_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vSURGEON_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.SURGEON_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vSURGEON_CHARGES", DBNull.Value);
            }
            if (IsDouble(PPNPatientAddInfoBO.ASSTSURGEON_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vASSTSURGEON_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ASSTSURGEON_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vASSTSURGEON_CHARGES", DBNull.Value);//125
            }
            if (IsDouble(PPNPatientAddInfoBO.ANESTHESIA_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vANESTHESIA_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.ANESTHESIA_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vANESTHESIA_CHARGES", DBNull.Value);
            }
            if (IsDouble(PPNPatientAddInfoBO.IMPLANT_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vIMPLANT_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.IMPLANT_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vIMPLANT_CHARGES", DBNull.Value);
            }
            if (IsDouble(PPNPatientAddInfoBO.CONSUMABLES_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vCONSUMABLES_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.CONSUMABLES_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vCONSUMABLES_CHARGES", DBNull.Value);
            }

            if (IsDouble(PPNPatientAddInfoBO.DIET_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vDIET_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.DIET_CHARGES));
            }
            else
                cmdupdate.Parameters.AddWithValue("vDIET_CHARGES", DBNull.Value);

            if (IsDouble(PPNPatientAddInfoBO.BEDSIDE_CHARGES))
            {
                cmdupdate.Parameters.AddWithValue("vBEDSIDE_CHARGES", Convert.ToDouble(PPNPatientAddInfoBO.BEDSIDE_CHARGES));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vBEDSIDE_CHARGES", DBNull.Value);
            }

            cmdupdate.Parameters.AddWithValue("vPREM_RECIEPTNO", PPNPatientAddInfoBO.PREM_RECIEPTNO);
            cmdupdate.Parameters.AddWithValue("vPATIENT_OCCUPATION", PPNPatientAddInfoBO.PATIENT_OCCUPATION);
            cmdupdate.Parameters.AddWithValue("vEMP_OCCUPATION", PPNPatientAddInfoBO.EMP_OCCUPATION);

            if (IsDouble(PPNPatientAddInfoBO.EMP_ANNUALINCOME))
            {
                cmdupdate.Parameters.AddWithValue("vEMP_ANNUALINCOME", Convert.ToDouble(PPNPatientAddInfoBO.EMP_ANNUALINCOME));
            }
            else
            {
                cmdupdate.Parameters.AddWithValue("vEMP_ANNUALINCOME", DBNull.Value);
            }

            cmdupdate.Parameters.AddWithValue("vEMPLOYER_VILLAGE", PPNPatientAddInfoBO.EMPLOYER_VILLAGE);
            cmdupdate.Parameters.AddWithValue("vEMPLOYER_TALUK", PPNPatientAddInfoBO.EMPLOYER_TALUK);
            cmdupdate.Parameters.AddWithValue("vEMPLOYER_DISTRICT", PPNPatientAddInfoBO.EMPLOYER_DISTRICT);
            cmdupdate.Parameters.AddWithValue("vPATIENT_PHONE", PPNPatientAddInfoBO.PATIENT_PHONE);
            cmdupdate.Parameters.AddWithValue("vPATIENT_CITY", patientInfoDetailsBO.CITY);
            cmdupdate.Parameters.AddWithValue("vPATIENT_POSTALCODE", patientInfoDetailsBO.POSTCODE);
            cmdupdate.Parameters.AddWithValue("vMLC_NONMLC", PPNPatientAddInfoBO.MLC_NONMLC);//141

            conn.Open();
            txn = conn.BeginTransaction();
            cmdupdate.Transaction = txn;
            cmdupdate.ExecuteNonQuery();
            txn.Commit();
        }
        catch (Exception ex)
        {
            txn.Rollback();
            throw (ex);
        }
        finally
        {
            if (cmdupdate != null) cmdupdate.Dispose();
            if (txn != null) txn.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateBrowser(BrowserBO objBrowserBO)
    {
        OleDbCommand InsCmd = null;

        try
        {
            string FileQuery = "Update BROWSER set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=? ";
            InsCmd = new OleDbCommand(FileQuery, conn);

            InsCmd.Parameters.AddWithValue("vfile1", objBrowserBO.FILE1);
            InsCmd.Parameters.AddWithValue("vfile2", objBrowserBO.FILE2);
            InsCmd.Parameters.AddWithValue("vfile3", objBrowserBO.FILE3);
            InsCmd.Parameters.AddWithValue("vfile4", objBrowserBO.FILE4);
            InsCmd.Parameters.AddWithValue("vremarks1", objBrowserBO.REMARKS1);
            InsCmd.Parameters.AddWithValue("vremarks2", objBrowserBO.REMARKS2);
            InsCmd.Parameters.AddWithValue("vremarks3", objBrowserBO.REMARKS3);
            InsCmd.Parameters.AddWithValue("vremarks4", objBrowserBO.REMARKS4);
            InsCmd.Parameters.AddWithValue("vrefno", objBrowserBO.REFNO);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateBrowserData(String updateQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks)
    {
        OleDbCommand cmd = null;
        OleDbTransaction txn = conn.BeginTransaction();
        try
        {
            cmd.Transaction = txn;
            cmd = new OleDbCommand(updateQuery, conn);

            for (int i = 1; i <= 20; i++)
            {
                if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                {
                    cmd.Parameters.AddWithValue("@files", fnArr[i - 1].ToString());
                    cmd.Parameters.AddWithValue("@remarks", fileremarks[i - 1].Trim());
                }
            }

            cmd.Parameters.AddWithValue("@refno", refNo);
            conn.Open();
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

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateBrowserHistory(BrowserBO objBrowserBO)
    {
        OleDbCommand InsCmd = null;

        try
        {
            string FileQuery = "Update HISTORYTABLE set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=?";
            InsCmd = new OleDbCommand(FileQuery, conn);

            InsCmd.Parameters.AddWithValue("vfile1", objBrowserBO.FILE1);
            InsCmd.Parameters.AddWithValue("vfile2", objBrowserBO.FILE2);
            InsCmd.Parameters.AddWithValue("vfile3", objBrowserBO.FILE3);
            InsCmd.Parameters.AddWithValue("vfile4", objBrowserBO.FILE4);
            InsCmd.Parameters.AddWithValue("vremarks1", objBrowserBO.REMARKS1);
            InsCmd.Parameters.AddWithValue("vremarks2", objBrowserBO.REMARKS2);
            InsCmd.Parameters.AddWithValue("vremarks3", objBrowserBO.REMARKS3);
            InsCmd.Parameters.AddWithValue("vremarks4", objBrowserBO.REMARKS4);
            InsCmd.Parameters.AddWithValue("vrefno", objBrowserBO.REFNO);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetBrowserDataByRefNo(String RefNo)
    {
        SqlDataAdapter adpt = null;
        DataTable filedt = null;

        try
        {
            string checkQuery = "select * from browser where refNo   = '" + RefNo + "'";
            adpt = new SqlDataAdapter(checkQuery, conn1);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return (filedt);
    }

    #region TPAPREAUTH
    public string GetTpaResponse(string refno, string historyId)
    {
        SqlCommand cmd = null;
        SqlDataReader rdr = null;
        string tparesponse = "";
        try
        {
            string getTPAresponse = "SELECT TPARESPONSE FROM HISTORYTABLE WHERE REFNO =@refno and historyid=@historyId";
            cmd = new SqlCommand(getTPAresponse, conn1);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyId", historyId);
            conn1.Open();
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                tparesponse = rdr["TPARESPONSE"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (rdr != null) rdr.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return tparesponse;
    }

    public DataTable getHistory(string refno, string historyid)
    {

        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = null;

        try
        {
            string authorizationDetailString = " select *,convert(varchar(10),convert(date, authorizedtime,101),103)+' '+RIGHT(convert(varchar, convert(datetime, authorizedtime,101),100),7) authorizedtime1 from historytable where refno=?  and historyid=?  ";
            cmd = new OleDbCommand(authorizationDetailString, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyid", historyid);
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

    public DataTable GetTPAHistory(string refno)
    {
        DataTable TPAhistoryDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter histAdaptor = null;
        try
        {
            string tpaHistoryQuery = "select historyid,refno,hosprequest,tparesponse status ,preauthstatus,Convert(varchar,authorizedtime,113) authorizedtime,appamount from historytable   where refno=? ORDER BY cast(historyid as int) ASC ";
            TPAhistoryDataTable = new DataTable();
            cmd = new OleDbCommand(tpaHistoryQuery, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            histAdaptor = new OleDbDataAdapter(cmd);
            TPAhistoryDataTable = new DataTable();
            histAdaptor.Fill(TPAhistoryDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (histAdaptor != null) histAdaptor.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return TPAhistoryDataTable;
    }

    public DataTable GetPreauthValidation(string refno, string historyid)
    {
        DataTable TPAhistoryDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter histAdaptor = null;
        try
        {
            string historyQuery = "select VID,CONVERT(VARCHAR,VTIME,113) VTIME,CONVERT(VARCHAR,ADMT_INTTIME,113) ADMT_INTTIME,ADMT_INTID,VREMARKS from CGHS_PREAUTH_VALID where REFNO=? AND HID=? ";
            cmd = new OleDbCommand(historyQuery, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyid", historyid);
            histAdaptor = new OleDbDataAdapter(cmd);
            TPAhistoryDataTable = new DataTable();
            histAdaptor.Fill(TPAhistoryDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (histAdaptor != null) histAdaptor.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return TPAhistoryDataTable;
    }

    public DataTable FillReportGridView(string refno, string historyid)
    {
        DataTable dt = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            //string tpaQuery = "select FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20 from historytable where refno=? and historyid=? ";
            //Above query commented & below query added done by Nithya on 28/3/2014
            string tpaQuery = "select FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20, FILE21, FILE22, FILE23, FILE24, FILE25, REMARKS21, REMARKS22, REMARKS23, REMARKS24, REMARKS25 from historytable where refno=? and historyid=? ";

            Cmd = new OleDbCommand(tpaQuery, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            Cmd.Parameters.AddWithValue("@vhid", historyid);
            da = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetBrowserFiles(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            //string sql = "SELECT FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,FILE11,FILE12,FILE13,FILE14,FILE15,FILE16,FILE17,FILE18,FILE19,FILE20 FROM BROWSER WHERE REFNO=?";
            string sql = "Select filepath from fileuploaddata WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            dt = new DataTable();
            oda.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (oda != null) oda.Dispose();
            if (cmd != null) cmd.Dispose();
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
                updatequery = "UPDATE CGHS_PREAUTH_VALID SET VID=?,VTIME=GETDATE(),VREMARKS=?,VCANCELLATIONTYPE=? WHERE REFNO=? AND HID=?";
            }
            else
            {
                updatequery = "INSERT INTO CGHS_PREAUTH_VALID(VID,VTIME,VREMARKS,VCANCELLATIONTYPE,REFNO,HID) VALUES(?,GETDATE(),?,?,?,?)";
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
            updatequery = "UPDATE CGHS_PREAUTH_VALID SET VID=?,VTIME=GETDATE(),VREMARKS=? WHERE REFNO=? AND HID=?";
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@VID", userid);
            Cmd.Parameters.AddWithValue("@VREMARKS", valRemarks);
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
        OleDbTransaction txn = null; //Added by Nithya on 7/5/2015 - canel with need more info
        try
        {
            updatequery = "UPDATE TPADETAILS SET PREAUTHSTATUS=?  WHERE REFNO=?";
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
            Cmd.Parameters.AddWithValue("@REFNO", refno);

            updatequery1 = "UPDATE historytable SET PREAUTHSTATUS=?  WHERE REFNO=? AND HISTORYID=?";
            Cmd1 = new OleDbCommand(updatequery1, conn);
            Cmd1.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
            Cmd1.Parameters.AddWithValue("@REFNO", refno);
            Cmd1.Parameters.AddWithValue("@HISTORYID", hid);

            updatequery2 = "UPDATE HOSPDETAILS SET VCANCELLATIONTYPE=?  WHERE REFNO=?";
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

    public DataTable GetNewsForTPA()
    {
        DataTable NewsDT = null;
        OleDbDataAdapter NewsAdpt = null;
        try
        {
            NewsDT = new DataTable();
            string selectQuery = "SELECT news_id ,subject,news  FROM ( SELECT news_id, subject,news,RANK() OVER (ORDER BY postedon DESC) as rank  FROM NEWSTICKER WHERE entitytype='T')aa WHERE rank <= 10";//"SELECT news_id ,subject,news FROM newsticker where entitytype='H' ";
            NewsAdpt = new OleDbDataAdapter(selectQuery, conn);
            NewsAdpt.Fill(NewsDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (NewsAdpt != null) NewsAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return NewsDT;

    }

    public DataTable GetPPNInternalMessage(string refno, string entitycode, string msgtype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adapter = null;
        DataTable Dt = null;
        try
        {
            string query = "select a.*, convert(varchar(10), a.postedon,103)+' '+RIGHT(convert(varchar, a.postedon,100),7) POSTEDON1 from PPN_INTERNAL_MESSAGES a where refno=? and entitycode=? and MSGTYPE=? order by a.postedon desc";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@MSGTYPE", msgtype);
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
    public DataTable GetPPNInternalMessageMIS(string entitycode, string msgtype, string fromdt, string enddt, string zone)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adapter = null;
        int totalsize = 15;
        DataTable Dt = null;
        try
        {
            string query = "";
            string con_txt = "";
            if ((fromdt.Length == 10) && (enddt.Length == 10))
            {
                fromdt = fromdt + " 00:00:00.000";
                enddt = enddt + " 23:59:59.000";
                con_txt = " a.postedon between CONVERT(DATETIME,'" + fromdt + "',103)  and CONVERT(DATETIME,'" + enddt + "',103)";
            }
            else
            {
                fromdt = "GETDATE() - " + totalsize;
                enddt = "GETDATE()";
                con_txt = " a.postedon between " + fromdt + "  and " + enddt;
            }
            if (!zone.Equals("Select Payer Zone"))
            {
                con_txt = con_txt + " and b.TPAZONE = '" + zone + "'";
            }

            if (msgtype.Contains("OP"))
            {
                query = "select a.REFNO,b.TPAZONE as ZONE, a.SUBJECT, a.MESSAGE, a.POSTEDBY, a.USERROLE,  a.POSTEDON "
      + " from PPN_INTERNAL_MESSAGES a, OP_PATIENTINFODETAILS b where   a.REFNO = b.REFNO and entitycode=? and MSGTYPE=?  "
                   + " and " + con_txt + " order by  a.POSTEDON desc";
            }
            else
            {
                query = "select a.REFNO,b.TPAZONE as ZONE, a.SUBJECT, a.MESSAGE, a.POSTEDBY, a.USERROLE,  a.POSTEDON "
       + " from PPN_INTERNAL_MESSAGES a, PATIENTINFODETAILS b where   a.REFNO = b.REFNO and entitycode=? and MSGTYPE=?  "
                    + " and " + con_txt + " order by  a.POSTEDON desc";
            }

            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@MSGTYPE", msgtype);
            //cmd.Parameters.AddWithValue("@postedon", fromdt);
            //cmd.Parameters.AddWithValue("@postedon", enddt);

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

    public void UpdatePPNPatAddInfo(PPNPatientAdditionalInfoBO BO, string HID)
    {
        SqlCommand cmd = null;
        SqlCommand cmd1 = null;
        try
        {
            string sql = "UPDATE PPN_PATADDINFO SET FVSTATUS=@vFVSTATUS ,ASSIGNED_DOCTORID=@vASSIGNED_DOCTORID, ASSIGNED_DOCTOR=@vASSIGNED_DOCTOR,ASSIGNED_REMARKS=@vASSIGNED_REMARKS,ASSIGNEDTIME=GETDATE(),ASSIGNEDBY=@vASSIGNEDBY WHERE refno=@vrefno";
            string sql1 = "UPDATE PPN_PATADDINFO_HIST SET FVSTATUS=@vFVSTATUS,ASSIGNED_DOCTORID=@vASSIGNED_DOCTORID, ASSIGNED_DOCTOR=@vASSIGNED_DOCTOR,ASSIGNED_REMARKS=@vASSIGNED_REMARKS,ASSIGNEDTIME=GETDATE(),ASSIGNEDBY=@vASSIGNEDBY WHERE refno=@vrefno AND HID=@vHID ";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vFVSTATUS", "FIELD VISIT REQUIRED");
            cmd.Parameters.AddWithValue("@vASSIGNED_DOCTORID", BO.ASSIGNED_DOCTORID);
            cmd.Parameters.AddWithValue("@vASSIGNED_DOCTOR", BO.ASSIGNED_DOCTOR);
            cmd.Parameters.AddWithValue("@vASSIGNED_REMARKS", BO.ASSIGNED_REMARKS);
            cmd.Parameters.AddWithValue("@vASSIGNEDBY", BO.ASSIGNEDBY);
            cmd.Parameters.AddWithValue("@vrefno", BO.REFNO);

            cmd1 = new SqlCommand(sql1, conn1);
            cmd1.Parameters.AddWithValue("@vFVSTATUS", "FIELD VISIT REQUIRED");
            cmd1.Parameters.AddWithValue("@vASSIGNED_DOCTORID", BO.ASSIGNED_DOCTORID);
            cmd1.Parameters.AddWithValue("@vASSIGNED_DOCTOR", BO.ASSIGNED_DOCTOR);
            cmd1.Parameters.AddWithValue("@vASSIGNED_REMARKS", BO.ASSIGNED_REMARKS);
            cmd1.Parameters.AddWithValue("@vASSIGNEDBY", BO.ASSIGNEDBY);
            cmd1.Parameters.AddWithValue("@vrefno", BO.REFNO);
            cmd1.Parameters.AddWithValue("@vHID", HID);

            conn1.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

    }

    public void UpdateFieldDoctorInfo(string updatefile, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;

        try
        {
            if (objPPNPatientAdditionalInfoBO.FIELD_REPORT.Length > 3)
            {
                updatefile = " FIELD_REPORT=?, ";
            }
            string sql = " UPDATE PPN_PATADDINFO SET FVSTATUS=?,FIELD_DOCTOR=?,FIELD_REMARKS=?," + updatefile + "REPORTTIME=GETDATE(),REPORTBY=?,FIELD_DOCTORID=? WHERE REFNO=?";
            string sql1 = "UPDATE PPN_PATADDINFO_HIST SET FVSTATUS=?,FIELD_DOCTOR=?,FIELD_REMARKS=?," + updatefile + "REPORTTIME=GETDATE(),REPORTBY=?,FIELD_DOCTORID=? WHERE REFNO=?  AND HID=(SELECT MAX(HID) FROM PPN_PATADDINFO_HIST WHERE refno=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vFVSTATUS", objPPNPatientAdditionalInfoBO.FVSTATUS);
            cmd.Parameters.AddWithValue("@vFIELD_DOCTOR", objPPNPatientAdditionalInfoBO.FIELD_DOCTOR);
            cmd.Parameters.AddWithValue("@vFIELD_REMARKS", objPPNPatientAdditionalInfoBO.FIELD_REMARKS);
            if (objPPNPatientAdditionalInfoBO.FIELD_REPORT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vFIELD_REPORT", objPPNPatientAdditionalInfoBO.FIELD_REPORT);
            }
            cmd.Parameters.AddWithValue("@vREPORTBY", objPPNPatientAdditionalInfoBO.REPORTBY);
            cmd.Parameters.AddWithValue("@vFIELD_DOCTORID", objPPNPatientAdditionalInfoBO.FIELD_DOCTORID);
            cmd.Parameters.AddWithValue("@vREFNO", objPPNPatientAdditionalInfoBO.REFNO);

            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@vFVSTATUS", objPPNPatientAdditionalInfoBO.FVSTATUS);
            cmd1.Parameters.AddWithValue("@vFIELD_DOCTOR", objPPNPatientAdditionalInfoBO.FIELD_DOCTOR);
            cmd1.Parameters.AddWithValue("@vFIELD_REMARKS", objPPNPatientAdditionalInfoBO.FIELD_REMARKS);
            if (objPPNPatientAdditionalInfoBO.FIELD_REPORT.Length > 3)
            {
                cmd1.Parameters.AddWithValue("@vFIELD_REPORT", objPPNPatientAdditionalInfoBO.FIELD_REPORT);
            }
            cmd1.Parameters.AddWithValue("@vREPORTBY", objPPNPatientAdditionalInfoBO.REPORTBY);
            cmd1.Parameters.AddWithValue("@vFIELD_DOCTORID", objPPNPatientAdditionalInfoBO.FIELD_DOCTORID);
            cmd1.Parameters.AddWithValue("@vREFNO", objPPNPatientAdditionalInfoBO.REFNO);
            cmd1.Parameters.AddWithValue("@vREFNO", objPPNPatientAdditionalInfoBO.REFNO);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();

        }
        catch (Exception ex)
        {
            throw ex;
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

    public DataTable GetPPNMsgStatus(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adapter = null;
        DataTable Dt = null;
        try
        {
            string query = "select INT_MSG_STATUS,INT_MSG_LASTPOSTEDBY from PPN_PATADDINFO  where refno=?";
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

    public DataTable fillFieldDoctorPreauth(string entitytype, string entitycode, string userRole, string searchType, string userid, string searchStr, string hospcode, string tpazone)
    {
        DataTable dt = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter da = null;
        string query = "";
        string condition = "";
        string conditonQuery = " AND a.DATETIME1 >=getdate()-30 ";
        try
        {
            if (entitytype.Equals("T"))
            {
                conditonQuery += " and a.TPACODE = ?";
            }
            else if (entitytype.Equals("H"))
            {
                conditonQuery += " and hospcode = ?";
            }
            if (userRole.Contains("FieldDoctor"))
            {
                conditonQuery += " and ASSIGNED_DOCTORID = ? ";
            }
            if (searchType.Length > 2)
            {
                if (searchType.Equals("Search"))
                {
                    conditonQuery += " and (LOWER(a.refno) like '%'+ ? +'%' or LOWER(PR_NAME) like '%'+ ? +'%' or LOWER(pr_tpaid) like '%'+ ? +'%' or LOWER(preauthstatus) like '%'+ ? +'%' or LOWER(ASSIGNED_DOCTOR) like '%'+ ? +'%') ";
                }
                else if (searchType.Equals("Unprocessed"))
                {
                    conditonQuery = conditonQuery + " AND REPORTTIME IS NULL ";
                }
                else if (searchType.Equals("Processed"))
                {
                    conditonQuery = conditonQuery + " AND REPORTTIME IS NOT NULL ";
                }
                if (hospcode.Length > 2)
                {
                    conditonQuery = conditonQuery + " AND HOSPCODE=? ";
                }
                if (tpazone.Length > 2)
                {
                    conditonQuery = conditonQuery + " AND TPAZONE=? ";
                }
            }
            query = @" SELECT a.refno,PR_NAME,pr_tpaid,hospname,TPAZONE,preauthstatus, (CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7)) DATETIME , 
                    (CONVERT(VARCHAR(10),cast(reporttime as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(reporttime as datetime),100),7)) reporttime,
                    field_doctor,(CASE WHEN FIELD_REMARKS IS NULL THEN NULL ELSE SUBSTRING(FIELD_REMARKS,0,20)+'...' END) FIELD_REMARKS,
                    FIELD_REPORT, (CONVERT(VARCHAR(10),cast(DATETIME1 as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as datetime),100),7))  dateorder,
                    reporttime dateorder1,FIELD_REMARKS FIELD_REMARKS1,HIST_TABLE_SIZE hid,HOSPCODE,ASSIGNED_DOCTOR,ASSIGNED_DOCTORID,
                    TPARESPONSE FROM commonview a,PPN_PATADDINFO b WHERE a.REFNO=b.REFNO and ASSIGNED_DOCTORID is not null  ";

            query = query + conditonQuery;
            if (searchType.Equals("Processed"))
            {
                query += " ORDER BY dateorder DESC ";
            }
            else
            {
                query += " ORDER BY dateorder DESC ";
            }
            Cmd = new OleDbCommand(query, conn);
            if (entitytype.Equals("T"))
            {
                Cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            }
            else if (entitytype.Equals("H"))
            {
                Cmd.Parameters.AddWithValue("@vhospcode", entitycode);
            }
            if (userRole.Contains("FieldDoctor"))
            {
                Cmd.Parameters.AddWithValue("@vASSIGNED_DOCTORID", userid);
            }

            if (searchType.Length > 2)
            {
                if (searchType.Equals("Search"))
                {
                    Cmd.Parameters.AddWithValue("@vREFNO", searchStr);
                    Cmd.Parameters.AddWithValue("@vPR_NAME", searchStr);
                    Cmd.Parameters.AddWithValue("@vPR_TPAID", searchStr);
                    Cmd.Parameters.AddWithValue("@vpreauthstatus", searchStr);
                    Cmd.Parameters.AddWithValue("@vASSIGNED_DOCTOR", searchStr);
                }
                if (hospcode.Length > 2)
                {
                    Cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
                }
                if (tpazone.Length > 2)
                {
                    Cmd.Parameters.AddWithValue("@vTPAZONE", tpazone);
                }
            }
            da = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdatePPNPatMsgStatus(string refno)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("Update PPN_PATADDINFO set INT_MSG_STATUS='N' where refno=?", conn);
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

            query_save_msg = "Update PPN_PATADDINFO set INT_MSG_STATUS='Y',INT_MSG_LASTPOSTEDBY=? where refno=?";
            cmd2 = new OleDbCommand(query_save_msg, conn);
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
    public DataTable GetEmergencyData(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable preauthData = null;
        try
        {
            //cmd = new SqlCommand("select *,(CONVERT(VARCHAR,cast(SUBMIT_DATE as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( SUBMIT_DATE as DATETIME),100),7)) EMERGENCY_SUBMIT_DATE from EMERGENCY_PREAUTH_DRAFT where refno=@vREFNO", conn1);
            cmd = new SqlCommand("select top 1   convert(varchar(10), SUBMIT_DATE,103)+' '+RIGHT(convert(varchar,SUBMIT_DATE,100),7)EMERGENCY_SUBMIT_DATE  from Emergency_Draft_Auditrial where refno=@vREFNO", conn1);
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataTable();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return preauthData;
    }
    public DataSet GetPreAuthData(string refno, string entitycode, string isPISEnable)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("PPN_PREAUTHDATAGETPREAUTHDATA2", conn1);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return preauthData;

    }
    public string getCommeteeApprvd(string refno, string entitycode)
    {
        string commteeApr = string.Empty;
        OleDbCommand cmd = null;
        try
        {
            string str = @"select CommiteAppFile from HOSPDETAILS h inner join TPADETAILS t on h.REFNO=t.REFNO 
                        inner join PATIENTINFODETAILS p on p.refno=h.refno where  h.CommiteAppFile is not null and len(isnull(h.CommiteAppFile,'')) > 0
                        and h.REFNO =? and p.TPACODE=?";
            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@TPACODE", entitycode);
            conn.Open();
            commteeApr = Convert.ToString(cmd.ExecuteScalar());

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
        return commteeApr;
    }

    #endregion

    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch)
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
                searchQuery = @" and UPPER(pr_name) LIKE '%'+ ? +'%' ";
            }
            if (tpaname.Length > 0)
            {
                searchQuery = searchQuery + @" and hospcode = ? ";
            }
            dt = new DataTable();
            string query_main = "";
            if (issearch)
            {
                datequery = " ORDER BY CONVERT(varchar,datetime1,113) DESC";
            }
            else
            {
                datequery = " AND convert(varchar,datetime1,113)>GETDATE()-60 ORDER BY convert(varchar,datetime1,113) DESC";
            }
            query_main = "select 'P' TYPE,refno,pr_name,hospname hospname, userid,APPROVEDBY,preauthstatus status from " + tablename + "  where refno is not null ";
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

    public DataTable FillHOSPClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch)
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
                searchQuery = @" and UPPER(pr_name) LIKE '%' +  ? + '%'";
            }
            if (tpaname.Length > 0)
            {
                searchQuery = searchQuery + @" and  TPACODE = ? ";
            }
            dt = new DataTable();
            string query_main = "";

            if (issearch)
            {
                datequery = " ORDER BY CONVERT(VARCHAR,datetime1,113) DESC";
            }
            else
            {
                datequery = " AND CONVERT(VARCHAR,datetime1,113)>GETDATE()-60 ORDER BY CONVERT(VARCHAR,datetime1,113) DESC";
            }
            query_main = "select 'P' TYPE,refno,pr_name,pr_tpa tpaname , userid,APPROVEDBY,preauthstatus status,TOTALAPPAMOUNT appamount from " + tablename + "  where refno is not null ";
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

    #region PRE AUTH
    public DataTable FillPreAuthGridView(string getview, string datequery, string searchQuery, string selectQuery, string Provoider, int ProvoiderIndex, string name)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            //sql = " select  refno,pr_name,pr_tpa tpaname,preauthstatus status,convert(varchar(10),convert(date, authorizedtime,101),103)+' '+RIGHT(convert(varchar, convert(datetime, authorizedtime,101),100),7) authorizedtime,FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus,convert(varchar(10), convert(date, authorizedtime,101),103)+' '+RIGHT(convert(varchar, convert(datetime, authorizedtime,101),100),7) dateorder from " + getview + " WHERE  refno IS NOT NULL ";
            //            sql = @" select  V.REFNO,pr_name,pr_tpa tpaname,preauthstatus status, convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime,
            //                    FLOOR(TOTALAPPAMOUNT) appamount ,V.PR_POLNO,lastpostedby,mailstatus, convert(varchar(10), cast(authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder,
            //                    PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE 
            //                    from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO  Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL GROUP BY REFNO HAVING V.REFNO=REFNO) AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID=(SELECT MAX(HID) FROM  DISCHARGE_SUMMARY GROUP BY REFNO HAVING V.REFNO=REFNO) AND BB.REFNO=V.REFNO    WHERE  v.REFNO IS NOT NULL ";
            /*
            if (searchQuery.Trim().Length > 3)
            {
                String sql1 = @"select  V.REFNO,pr_name,pr_tpa tpaname,preauthstatus status,convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime,
                                FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus, convert(varchar(10),cast(authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder
                                ,PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE 
                                from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL Where V.REFNO=REFNO )AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID=(SELECT MAX(HID) FROM  DISCHARGE_SUMMARY Where V.REFNO=REFNO) AND BB.REFNO=V.REFNO WHERE  v.REFNO IS NOT NULL  and pr_name=? ";
                sql1 = sql1 + selectQuery + datequery;
                //   Union 
                String sql2 = @" select  V.REFNO,pr_name,pr_tpa tpaname,preauthstatus status,convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime,
                                FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus, convert(varchar(10),cast(authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder
                                ,PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE 
                                from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL Where V.REFNO=REFNO )AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID=(SELECT MAX(HID) FROM  DISCHARGE_SUMMARY Where V.REFNO=REFNO) AND BB.REFNO=V.REFNO WHERE  v.REFNO IS NOT NULL 	And V.refno =? ";
                sql2 = sql2 + selectQuery + datequery;
                // Union 
                String sql3 = @"select  V.REFNO,pr_name,pr_tpa tpaname,preauthstatus status,convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime,
                                FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus, convert(varchar(10),cast(authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder
                                ,PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE 
                                from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL Where V.REFNO=REFNO )AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID=(SELECT MAX(HID) FROM  DISCHARGE_SUMMARY Where V.REFNO=REFNO) AND BB.REFNO=V.REFNO WHERE  v.REFNO IS NOT NULL 	And V.PR_POLNO=? ";
                sql3 = sql3 + selectQuery + datequery;

                sql = " Select * From( " + sql1 + " Union " + sql2 + " Union " + sql3 + " )A order by dateorder desc ";
            }
            else
            {
                sql = @"select  V.REFNO,pr_name,pr_tpa tpaname ,preauthstatus status, convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime
	                ,FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus, convert(varchar(10), cast(authorizedtime as datetime),103) +' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder
                    ,PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL Where REFNO=V.REFNO) AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID= (SELECT MAX(HID) FROM  DISCHARGE_SUMMARY Where REFNO=V.REFNO) AND BB.REFNO=V.REFNO WHERE  v.REFNO IS NOT NULL  ";
                sql = sql + datequery + searchQuery + selectQuery ;
            }
            */

            sql = @"select  V.REFNO,pr_name,pr_tpa tpaname ,preauthstatus status, convert(varchar(10),cast( authorizedtime as datetime),103)+' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) authorizedtime
	                ,FLOOR(TOTALAPPAMOUNT) appamount ,lastpostedby,mailstatus, convert(varchar(10), cast(authorizedtime as datetime),103) +' '+RIGHT(convert(varchar, cast(authorizedtime as datetime),100),7) dateorder
                    ,PREAUTHSTATUS,CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE,CONVERT(VARCHAR(10),HO.DDATE,103)DDATE,AA.FILE_NAME FILENAMES,BB.DISCHARG_SUMMARY_FILE from " + getview + " V Left outer join PATIENTMEDIDETAIL PM on Pm.REFNO= V.REFNO Left outer join HOSPDETAILS HO on Ho.REFNO =v.REFNO  LEFT OUTER JOIN (SELECT HID,REFNO,FILE_NAME FROM PREAUTH_OT_FILES_DETAIL) AA ON AA.HID =(SELECT MAX(HID) FROM PREAUTH_OT_FILES_DETAIL Where REFNO=V.REFNO) AND AA.REFNO=V.REFNO LEFT OUTER JOIN (SELECT HID,REFNO,DISCHARG_SUMMARY_FILE FROM DISCHARGE_SUMMARY )BB ON BB.HID= (SELECT MAX(HID) FROM  DISCHARGE_SUMMARY Where REFNO=V.REFNO) AND BB.REFNO=V.REFNO WHERE  v.REFNO IS NOT NULL  ";
            sql = sql + datequery + searchQuery + selectQuery;

            cmd = new OleDbCommand(sql, conn);
            if (ProvoiderIndex > 0)
            {
                cmd.Parameters.AddWithValue("vTPACODE", Provoider);
            }
            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("vuserName", name);
                cmd.Parameters.AddWithValue("vrefno", name);
                cmd.Parameters.AddWithValue("vPR_POLNO", name);
            }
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

    public DataTable GetOwnerTypeDAL(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();

        try
        {
            string selectQry = "SELECT  OWNERTYPE  FROM MASTERHOSPITAL  WHERE HOSPCODE=@vHOSPCODE";
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetTPAOwnerTypeDAL(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();

        try
        {
            string selectQry = "SELECT B.OWNERTYPE FROM TPADETAILS A INNER JOIN MASTERHOSPITAL B ON A.HOSPCODE=B.HOSPCODE WHERE A.REFNO= @vHOSPCODE";
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPeratuhInbox(string hospCode, string btnType, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_PREAUTH_INBOX_HOSPITAL", conn1);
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

    public DataTable GetPeratuhInbox_RTA(string hospCode, string btnType, string entitycode, string tpazone)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;


        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_PREAUTH_INBOX_HOSPITAL_RTA", conn1);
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
            if (tpazone.Length > 2)
            {
                cmd.Parameters.AddWithValue("@tpazone", tpazone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpazone", DBNull.Value);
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

    public DataTable GetPeratuhInboxSearch(string hospCode, string refno, string name, string urnno, string cardno, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_PREAUTH_INBOX_HOSPITAL_SEARCH_v1", conn1);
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

    public DataTable GetPeratuhInboxSearch_RTA(string hospCode, string refno, string name, string urnno, string cardno, string entitycode, string tapzone)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_PREAUTH_INBOX_HOSPITAL_SEARCH_RTA", conn1);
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

            if (tapzone.Length > 2)
            {
                cmd.Parameters.AddWithValue("@tapzone", tapzone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tapzone", DBNull.Value);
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

    public string[] mailstatus(string getview, string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string[] strArr = new string[2];
        try
        {
            string statusquery = "select mailstatus,lastpostedby from " + getview + "  where refno=?";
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
            sql = "Update patientinfodetails set mailstatus='old' where refno=?";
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

    public string[] Patientinfodetails(string getview, string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string[] strArr = new string[5];
        try
        {
            string query_head = "select refno,hospname,pr_tpa,pr_name ,pr_tpaid   from " + getview + "  where refno=?";
            cmd = new OleDbCommand(query_head, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
            strArr[0] = Dt.Rows[0]["pr_name"].ToString();
            strArr[1] = Dt.Rows[0]["hospname"].ToString();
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
            if (Da != null) Da.Dispose();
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
            conn.Close();
            odr_msgid.Dispose();

            query_msgid = "Insert into messagebox values(?,?,?,sysdatetime(),?)";
            cmd1 = new OleDbCommand(query_msgid, conn);
            cmd1.Parameters.AddWithValue("vmsgid", msgid);
            cmd1.Parameters.AddWithValue("vmessage", message);
            cmd1.Parameters.AddWithValue("vrefno", refno);
            cmd1.Parameters.AddWithValue("vUsername", Username);
            conn.Open();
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

    public void UpdateMessageboxDetails(string lastpostedby, string refno)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "Update patientinfodetails set mailstatus=?,lastpostedby=? where refno=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vmailstatus", "new");
            cmd.Parameters.AddWithValue("vlastpostedby", lastpostedby);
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

    #endregion

    #region NEW PREAUTH
    public DataTable FillPatientDetails(string Patientid, string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT a.*,b.*,c.REGNO,(c.FIRSTNAME+' '+c.SECONDNAME) consultant,c.MOBILE FROM HCOMMPATIENTINFODETAILS a,PATIENTADMISSION b,MASTERCONSULTANT c WHERE a.PID=b.PID AND b.SID=c.CONSULTANTID AND a.pid=@vPatientid AND a.hospcode=@ventitycode ";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vPatientid", Patientid);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
        }
        return Dt;
    }

    public string[] RoomDeatils(string Patientid, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string[] strArr = new string[3];
        try
        {
            string sql = "SELECT d.wname,REPLACE(rid,roomprefix,'') ROOMNO,REPLACE(bedid,rid + 'b','') bedno FROM PATIENTADMISSION b,WARDINFO d WHERE b.WID=d.WID AND b.pid=? AND b.hospcode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPatientid", Patientid);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);

            strArr[0] = Dt.Rows[0]["wname"].ToString();
            strArr[1] = Dt.Rows[0]["ROOMNO"].ToString();
            strArr[2] = Dt.Rows[0]["bedno"].ToString();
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
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
        }
        return strArr;
    }

    public string InsertReRequestPreAuthdetails(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        SqlCommand cmd = null;
        string sql = "";
        SqlTransaction txn = null; //Added by Nithya on 10-04-2015
        string ReferNo = string.Empty;
        try
        {
            cmd = new SqlCommand("PPN_PREAUTH_RE_REQUEST_NEW", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vNK48BeneficiaryRefNo", objPatientInfoDetailsBO.NK48BeneficiaryRefNo);
            cmd.Parameters.AddWithValue("@vREFNo", objPatientInfoDetailsBO.REFNO);
            cmd.Parameters.AddWithValue("@vPR_NAME", objPatientInfoDetailsBO.PR_NAME);
            cmd.Parameters.AddWithValue("@vPR_AGE", objPatientInfoDetailsBO.PR_AGE);
            cmd.Parameters.AddWithValue("@vPR_SEX", objPatientInfoDetailsBO.PR_SEX);
            cmd.Parameters.AddWithValue("@vPR_CORP", objPatientInfoDetailsBO.PR_CORP);
            cmd.Parameters.AddWithValue("@vPR_CORPID", objPatientInfoDetailsBO.PR_CORPID);
            cmd.Parameters.AddWithValue("@vPR_TPA", objPatientInfoDetailsBO.PR_TPA);
            cmd.Parameters.AddWithValue("@vPR_TPAID", objPatientInfoDetailsBO.PR_TPAID);
            cmd.Parameters.AddWithValue("@vPR_MOBILE", objPatientInfoDetailsBO.PR_MOBILE);
            cmd.Parameters.AddWithValue("@vPR_POLTYPE", objPatientInfoDetailsBO.PR_POLTYPE);
            cmd.Parameters.AddWithValue("@vPR_POLNO", objPatientInfoDetailsBO.PR_POLNO);
            cmd.Parameters.AddWithValue("@vDATETIME", objPatientInfoDetailsBO.DATETIME1);
            cmd.Parameters.AddWithValue("@vPR_ADD", objPatientInfoDetailsBO.PR_ADD);
            cmd.Parameters.AddWithValue("@vPR_MAILID", objPatientInfoDetailsBO.PR_MAILID);
            cmd.Parameters.AddWithValue("@vEMPLOYEENAME", objPatientInfoDetailsBO.EMPLOYEENAME);
            cmd.Parameters.AddWithValue("@vRELATION", objPatientInfoDetailsBO.RELATION);

            cmd.Parameters.AddWithValue("@vIP_OPNO", objPatientMedicalDetailBO.IP_OPNO);

            cmd.Parameters.AddWithValue("@vINSCOMP", objPatientInfoDetailsBO.PR_INSCOMP);

            cmd.Parameters.AddWithValue("@vADAILMENT", objPatientMedicalDetailBO.ADAILMENT);
            cmd.Parameters.AddWithValue("@vDURADALIMENT", objPatientMedicalDetailBO.DURADALIMENT);
            cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objPatientMedicalDetailBO.EARHISOFAILMENT);
            cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objPatientMedicalDetailBO.RELAVENTCLINFIND);

            cmd.Parameters.AddWithValue("@vANYPREDIS", objPatientMedicalDetailBO.ANYPREDIS);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objPatientMedicalDetailBO.PDIAGNOSIS1);
            cmd.Parameters.AddWithValue("@vICD1", objPatientMedicalDetailBO.ICD1);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS2", objPatientMedicalDetailBO.PDIAGNOSIS2);
            cmd.Parameters.AddWithValue("@vICD2", objPatientMedicalDetailBO.ICD2);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS3", objPatientMedicalDetailBO.PDIAGNOSIS3);
            cmd.Parameters.AddWithValue("@vICD3", objPatientMedicalDetailBO.ICD3);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS4", objPatientMedicalDetailBO.PDIAGNOSIS4);
            cmd.Parameters.AddWithValue("@vICD4", objPatientMedicalDetailBO.ICD4);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS5", objPatientMedicalDetailBO.PDIAGNOSIS5);
            cmd.Parameters.AddWithValue("@vICD5", objPatientMedicalDetailBO.ICD5);
            cmd.Parameters.AddWithValue("@vINVESTIGATION", objPatientMedicalDetailBO.INVESTIGATION);
            cmd.Parameters.AddWithValue("@vCPTCODE1", objPatientMedicalDetailBO.CPTCODE1);
            cmd.Parameters.AddWithValue("@vINTENSIVECARE", objPatientMedicalDetailBO.INTENSIVECARE);
            cmd.Parameters.AddWithValue("@vCPTCODE2", objPatientMedicalDetailBO.CPTCODE2);
            cmd.Parameters.AddWithValue("@vMEDICALMANGEMENT", objPatientMedicalDetailBO.MEDICALMANGEMENT);
            cmd.Parameters.AddWithValue("@vCPTCODE3", objPatientMedicalDetailBO.CPTCODE3);
            cmd.Parameters.AddWithValue("@vSURGICALMANAGEMENT", objPatientMedicalDetailBO.SURGICALMANAGEMENT);
            cmd.Parameters.AddWithValue("@vCPTCODE4", objPatientMedicalDetailBO.CPTCODE4);
            cmd.Parameters.AddWithValue("@vPROPOSEDOTHERS", objPatientMedicalDetailBO.PROPOSEDOTHERS);
            cmd.Parameters.AddWithValue("@vCPTCODE5", objPatientMedicalDetailBO.CPTCODE5);
            cmd.Parameters.AddWithValue("@vBP", objPatientMedicalDetailBO.BP);
            cmd.Parameters.AddWithValue("@vCSV", objPatientMedicalDetailBO.CSV);
            cmd.Parameters.AddWithValue("@vPA", objPatientMedicalDetailBO.PA);
            cmd.Parameters.AddWithValue("@vRS", objPatientMedicalDetailBO.RS);
            cmd.Parameters.AddWithValue("@vHYPERTENSION", objPatientMedicalDetailBO.HYPERTENSION);
            cmd.Parameters.AddWithValue("@vDIABETICS", objPatientMedicalDetailBO.DIABETICS);
            cmd.Parameters.AddWithValue("@vHEARTDISEASE", objPatientMedicalDetailBO.HEARTDISEASE);
            cmd.Parameters.AddWithValue("@vCOPD", objPatientMedicalDetailBO.COPD);
            cmd.Parameters.AddWithValue("@vASTHMA", objPatientMedicalDetailBO.ASTHMA);
            cmd.Parameters.AddWithValue("@vSTD", objPatientMedicalDetailBO.STD);
            cmd.Parameters.AddWithValue("@vPREOTHERS", objPatientMedicalDetailBO.PREOTHERS);


            cmd.Parameters.AddWithValue("@vCAUSEOFINJURY", objPatientMedicalDetailBO.CAUSEOFINJURY);
            cmd.Parameters.AddWithValue("@vDATEOFINJURY", objPatientMedicalDetailBO.DATEOFINJURY);
            cmd.Parameters.AddWithValue("@vFIR", objPatientMedicalDetailBO.FIR);

            cmd.Parameters.AddWithValue("@vALCOHOL_DRUGS", objPatientMedicalDetailBO.ALCOHOL_DRUGS);
            cmd.Parameters.AddWithValue("@vG", objPatientMedicalDetailBO.G);
            cmd.Parameters.AddWithValue("@vP", objPatientMedicalDetailBO.P);
            cmd.Parameters.AddWithValue("@vL", objPatientMedicalDetailBO.L);
            cmd.Parameters.AddWithValue("@vA", objPatientMedicalDetailBO.A);
            cmd.Parameters.AddWithValue("@vLMP", objPatientMedicalDetailBO.LMP);
            cmd.Parameters.AddWithValue("@vEDD", objPatientMedicalDetailBO.EDD);
            cmd.Parameters.AddWithValue("@vEXPECTED", objPatientMedicalDetailBO.EXPECTED);

            cmd.Parameters.AddWithValue("@vADATE", objHospitalDetailsBO.ADATE);
            cmd.Parameters.AddWithValue("@vDDATE", objHospitalDetailsBO.DDATE);
            cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", objHospitalDetailsBO.FOLLOWUPDATE);
            cmd.Parameters.AddWithValue("@vDURSTAY", objHospitalDetailsBO.DURSTAY);
            cmd.Parameters.AddWithValue("@vROOMTYPE", objHospitalDetailsBO.ROOMTYPE);
            cmd.Parameters.AddWithValue("@vROOMRENT", objHospitalDetailsBO.ROOMRENT);
            cmd.Parameters.AddWithValue("@vMEDICINE", objHospitalDetailsBO.MEDICINE);
            cmd.Parameters.AddWithValue("@vSEREXPENCIES", objHospitalDetailsBO.SEREXPENCIES);
            cmd.Parameters.AddWithValue("@vTREATDOCTOR", objHospitalDetailsBO.TREATDOCTOR);
            cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN", objHospitalDetailsBO.TREATDOCTOR_DESIGN); //Added by Nithya on 02/03/2017
            cmd.Parameters.AddWithValue("@vDOCPHNNO", objHospitalDetailsBO.DOCPHNNO);
            cmd.Parameters.AddWithValue("@vREQUESTTYPE", objHospitalDetailsBO.HOSPREQUEST);
            cmd.Parameters.AddWithValue("@vDOCFEES", objHospitalDetailsBO.DOCFEES);
            cmd.Parameters.AddWithValue("@vINVCHARGES", objHospitalDetailsBO.INVCHARGES);
            cmd.Parameters.AddWithValue("@vOTHERS", objHospitalDetailsBO.OTHERS);
            cmd.Parameters.AddWithValue("@vTREATMENTCOST", objHospitalDetailsBO.TREATMENTCOST);
            cmd.Parameters.AddWithValue("@vTCINWORDS", objHospitalDetailsBO.TCINWORDS);
            cmd.Parameters.AddWithValue("@vCASESHEET", objHospitalDetailsBO.CASESHEET);
            cmd.Parameters.AddWithValue("@vPATIENTID", objHospitalDetailsBO.PATIENTID);

            cmd.Parameters.AddWithValue("@vpreauthstatus", objTPADetailsBO.PREAUTHSTATUS);
            //cmd.Parameters.AddWithValue("@vtparesponse", objTPADetailsBO.TPARESPONSE);


            if (IsDouble(objTPADetailsBO.APPAMOUNT))
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.APPAMOUNT));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@vTIMEDIFF", objTPADetailsBO.TIMEDIFF);
            cmd.Parameters.AddWithValue("@vAUTHORIZEDTIME", objTPADetailsBO.AUTHORIZEDTIME);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC", objHospitalDetailsBO.PACKAGE_PRO);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objHospitalDetailsBO.PACKAGE_RATE);
            cmd.Parameters.AddWithValue("@vIMPLANTNAME", objHospitalDetailsBO.IMPLANTNAME);
            cmd.Parameters.AddWithValue("@vTOKEN_VAL", objPatientInfoDetailsBO.TOKEN_VAL);
            cmd.Parameters.AddWithValue("@vTPAZONE", objPatientInfoDetailsBO.TPAZONE);
            cmd.Parameters.AddWithValue("@vMEMBCATEGORY", objPPNPatientAdditionalInfoBO.MEMBCATEGORY);
            cmd.Parameters.AddWithValue("@vEMPCATEGORY", objPPNPatientAdditionalInfoBO.EMPCATEGORY);
            cmd.Parameters.AddWithValue("@vDISTRICT", objPPNPatientAdditionalInfoBO.DISTRICT);
            cmd.Parameters.AddWithValue("@vSTATE", objPPNPatientAdditionalInfoBO.STATE);
            cmd.Parameters.AddWithValue("@vDOCSPECIALITY", objPPNPatientAdditionalInfoBO.DOCSPECIALITY);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objPPNPatientAdditionalInfoBO.PACKAGE_RATE4);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objPPNPatientAdditionalInfoBO.PACKAGE_RATE5);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objPPNPatientAdditionalInfoBO.PACKAGE_RATE6);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objPPNPatientAdditionalInfoBO.PACKAGE_RATE7);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objPPNPatientAdditionalInfoBO.PACKAGE_RATE8);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objPPNPatientAdditionalInfoBO.PACKAGE_RATE9);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objPPNPatientAdditionalInfoBO.PACKAGE_RATE10);

            cmd.Parameters.AddWithValue("@vPULSE", objPPNPatientAdditionalInfoBO.PULSE);
            cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            cmd.Parameters.AddWithValue("@vREFERRER_REM", objPPNPatientAdditionalInfoBO.REFERRER_REM);
            cmd.Parameters.AddWithValue("@vCNS", objPPNPatientAdditionalInfoBO.CNS);
            cmd.Parameters.AddWithValue("@vCONGENT_DISEASE", objPPNPatientAdditionalInfoBO.CONGENT_DISEASE);
            cmd.Parameters.AddWithValue("@vCONSANG_MARRIAGE", objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE);

            cmd.Parameters.AddWithValue("@vFAMILYTYPE", objPPNPatientAdditionalInfoBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            cmd.Parameters.AddWithValue("@vPRESENTILLNESSDUETO", objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO);
            cmd.Parameters.AddWithValue("@vTYPEOFANESTHESIA", objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA);

            cmd.Parameters.AddWithValue("@vVILLAGE", objPPNPatientAdditionalInfoBO.VILLAGE);
            cmd.Parameters.AddWithValue("@vSMOKING", objPPNPatientAdditionalInfoBO.SMOKING);
            cmd.Parameters.AddWithValue("@vEPILEPSY", objPPNPatientAdditionalInfoBO.EPILEPSY);
            cmd.Parameters.AddWithValue("@vCANCER", objPPNPatientAdditionalInfoBO.CANCER);
            cmd.Parameters.AddWithValue("@vARTHRITIS", objPPNPatientAdditionalInfoBO.ARTHRITIS);

            if (IsDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vNURSE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vNURSE_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vICU_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vICU_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vDIET_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDIET_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vPREM_RECIEPTNO", objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO);
            cmd.Parameters.AddWithValue("@vPATIENT_OCCUPATION", objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION);
            cmd.Parameters.AddWithValue("@vEMP_OCCUPATION", objPPNPatientAdditionalInfoBO.EMP_OCCUPATION);
            // cmd.Parameters.AddWithValue("vEMP_ANNUALINCOME", objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME);
            if (IsDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME))
            {
                cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", Convert.ToDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vEMPLOYER_VILLAGE", objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE);
            cmd.Parameters.AddWithValue("@vEMPLOYER_TALUK", objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK);
            cmd.Parameters.AddWithValue("@vEMPLOYER_DISTRICT", objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_PHONE", objPPNPatientAdditionalInfoBO.PATIENT_PHONE);
            cmd.Parameters.AddWithValue("@vPATIENT_CITY", objPatientInfoDetailsBO.CITY);
            cmd.Parameters.AddWithValue("@vPATIENT_POSTALCODE", objPatientInfoDetailsBO.POSTCODE);
            cmd.Parameters.AddWithValue("@vMLC_NONMLC", objPPNPatientAdditionalInfoBO.MLC_NONMLC);

            //if (objPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_REPORTING_NWH", objPatientInfoDetailsBO.DATE_REPORTING_NWH);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("DATE_REPORTING_NWH", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("MARITAL_STATUS", objPatientInfoDetailsBO.MARITAL_STATUS);
            //cmd.Parameters.AddWithValue("IS_CHILD", objPatientInfoDetailsBO.IS_CHILD);
            //if (objPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_BIRTH", objPatientInfoDetailsBO.DATE_OF_BIRTH);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_BIRTH", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("REFERAL_TYPE", objPatientInfoDetailsBO.REFERAL_TYPE);
            //if (objPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_REFERAL", objPatientInfoDetailsBO.DATE_OF_REFERAL);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("REFERRER_REMARKS", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("REFERRER_ID", objPatientInfoDetailsBO.REFERRER_ID);
            cmd.Parameters.AddWithValue("@vTREATMENT_TYPE", objPatientMedicalDetailBO.TREATMENT_TYPE);
            cmd.Parameters.AddWithValue("@vTEMPERATURE", objPatientMedicalDetailBO.TEMPERATURE);
            if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Trim().Length > 5)
            {
                cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", objHospitalDetailsBO.EXPECTED_DATE_SURGERY);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@COUNSELING_DOCTOR_REMARKS", objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS);
            if (objHospitalDetailsBO.DURATION_STAY_ICU == 0)
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", objHospitalDetailsBO.DURATION_STAY_ICU);
            }
            if (objHospitalDetailsBO.DURATION_STAY_ROOM == 0)
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", objHospitalDetailsBO.DURATION_STAY_ROOM);
            }

            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY2", objPPNPatientAdditionalInfoBO.PKG_CATEGORY2);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY3", objPPNPatientAdditionalInfoBO.PKG_CATEGORY3);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY4", objPPNPatientAdditionalInfoBO.PKG_CATEGORY4);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY5", objPPNPatientAdditionalInfoBO.PKG_CATEGORY5);

            cmd.Parameters.AddWithValue("@vCommiteAppFile", objHospitalDetailsBO.CommiteAppFile);

            //Added by Nithya on 02/02/2015 - entrolment type
            if (objPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objPatientInfoDetailsBO.ENROLMENTTYPE);
            }

            //Added by Karthick Aadhar Card No on 19/01/2015
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objPatientInfoDetailsBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objPatientInfoDetailsBO.AADHAARSEEDING);
            cmd.Parameters.AddWithValue("@vPMJAYFLAG", objPatientInfoDetailsBO.PMJAYFLAG);
            cmd.Parameters.AddWithValue("@vTPACODE", objPatientInfoDetailsBO.TPACODE);
            cmd.Parameters.AddWithValue("@vUSERID", objPatientInfoDetailsBO.USERID);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);
            cmd.Parameters.AddWithValue("@vPreAuthSubmit", objPatientInfoDetailsBO.trnEventDate);

            if (objHospitalDetailsBO.TREATDOCTOR2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR2", objHospitalDetailsBO.TREATDOCTOR2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR2", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN2.Trim().Equals("Select"))
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", objHospitalDetailsBO.TREATDOCTOR_DESIGN2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO2", objHospitalDetailsBO.DOCREGNO2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO2", objHospitalDetailsBO.DOCPHNNO2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO2", DBNull.Value);
            }

            if (objHospitalDetailsBO.TREATDOCTOR3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR3", objHospitalDetailsBO.TREATDOCTOR3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR3", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN3.Trim().Equals("Select"))
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", objHospitalDetailsBO.TREATDOCTOR_DESIGN3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO3", objHospitalDetailsBO.DOCREGNO3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO3", objHospitalDetailsBO.DOCPHNNO3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO3", DBNull.Value);
            }

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", DBNull.Value);


            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", DBNull.Value);
            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", DBNull.Value);



            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", DBNull.Value);


            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", DBNull.Value);



            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            //Commented & added by Nithya on 10-04-2015
            //cmd.ExecuteNonQuery();           
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();

            ReferNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();

            string hid = GetCurrentPreauthHistoryId(objPatientInfoDetailsBO.REFNO);
            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objPatientMedicalDetailBO.REFNO, hid, dtRelRefNo);
                }
            }

        }
        catch (Exception ex)
        {
            txn.Rollback(); //Added by Nithya on 10-04-2015 
            throw ex;
        }

        finally
        {
            //Added by Nithya on 10-04-2015 
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
        return ReferNo;
    }

    public string InsertReRequestPreAuthdetails_RTA(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        SqlCommand cmd = null;
        string sql = "";
        SqlTransaction txn = null; //Added by Nithya on 10-04-2015
        string ReferNo = string.Empty;
        try
        {
            cmd = new SqlCommand("PPN_PREAUTH_RE_REQUEST_NEW_RTA", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNo", objPatientInfoDetailsBO.REFNO);
            cmd.Parameters.AddWithValue("@vPR_NAME", objPatientInfoDetailsBO.PR_NAME);
            cmd.Parameters.AddWithValue("@vPR_AGE", objPatientInfoDetailsBO.PR_AGE);
            cmd.Parameters.AddWithValue("@vPR_SEX", objPatientInfoDetailsBO.PR_SEX);
            cmd.Parameters.AddWithValue("@vPR_CORP", objPatientInfoDetailsBO.PR_CORP);
            cmd.Parameters.AddWithValue("@vPR_CORPID", objPatientInfoDetailsBO.PR_CORPID);
            cmd.Parameters.AddWithValue("@vPR_TPA", objPatientInfoDetailsBO.PR_TPA);
            cmd.Parameters.AddWithValue("@vPR_TPAID", objPatientInfoDetailsBO.PR_TPAID);
            cmd.Parameters.AddWithValue("@vPR_MOBILE", objPatientInfoDetailsBO.PR_MOBILE);
            cmd.Parameters.AddWithValue("@vPR_POLTYPE", objPatientInfoDetailsBO.PR_POLTYPE);
            cmd.Parameters.AddWithValue("@vPR_POLNO", objPatientInfoDetailsBO.PR_POLNO);
            cmd.Parameters.AddWithValue("@vDATETIME", objPatientInfoDetailsBO.DATETIME1);
            cmd.Parameters.AddWithValue("@vPR_ADD", objPatientInfoDetailsBO.PR_ADD);
            cmd.Parameters.AddWithValue("@vPR_MAILID", objPatientInfoDetailsBO.PR_MAILID);
            cmd.Parameters.AddWithValue("@vEMPLOYEENAME", objPatientInfoDetailsBO.EMPLOYEENAME);
            cmd.Parameters.AddWithValue("@vRELATION", objPatientInfoDetailsBO.RELATION);

            cmd.Parameters.AddWithValue("@vIP_OPNO", objPatientMedicalDetailBO.IP_OPNO);

            cmd.Parameters.AddWithValue("@vINSCOMP", objPatientInfoDetailsBO.PR_INSCOMP);

            cmd.Parameters.AddWithValue("@vADAILMENT", objPatientMedicalDetailBO.ADAILMENT);
            cmd.Parameters.AddWithValue("@vDURADALIMENT", objPatientMedicalDetailBO.DURADALIMENT);
            cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objPatientMedicalDetailBO.EARHISOFAILMENT);
            cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objPatientMedicalDetailBO.RELAVENTCLINFIND);

            cmd.Parameters.AddWithValue("@vANYPREDIS", objPatientMedicalDetailBO.ANYPREDIS);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objPatientMedicalDetailBO.PDIAGNOSIS1);
            cmd.Parameters.AddWithValue("@vICD1", objPatientMedicalDetailBO.ICD1);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS2", objPatientMedicalDetailBO.PDIAGNOSIS2);
            cmd.Parameters.AddWithValue("@vICD2", objPatientMedicalDetailBO.ICD2);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS3", objPatientMedicalDetailBO.PDIAGNOSIS3);
            cmd.Parameters.AddWithValue("@vICD3", objPatientMedicalDetailBO.ICD3);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS4", objPatientMedicalDetailBO.PDIAGNOSIS4);
            cmd.Parameters.AddWithValue("@vICD4", objPatientMedicalDetailBO.ICD4);
            cmd.Parameters.AddWithValue("@vPDIAGNOSIS5", objPatientMedicalDetailBO.PDIAGNOSIS5);
            cmd.Parameters.AddWithValue("@vICD5", objPatientMedicalDetailBO.ICD5);
            cmd.Parameters.AddWithValue("@vINVESTIGATION", objPatientMedicalDetailBO.INVESTIGATION);
            cmd.Parameters.AddWithValue("@vCPTCODE1", objPatientMedicalDetailBO.CPTCODE1);
            cmd.Parameters.AddWithValue("@vINTENSIVECARE", objPatientMedicalDetailBO.INTENSIVECARE);
            cmd.Parameters.AddWithValue("@vCPTCODE2", objPatientMedicalDetailBO.CPTCODE2);
            cmd.Parameters.AddWithValue("@vMEDICALMANGEMENT", objPatientMedicalDetailBO.MEDICALMANGEMENT);
            cmd.Parameters.AddWithValue("@vCPTCODE3", objPatientMedicalDetailBO.CPTCODE3);
            cmd.Parameters.AddWithValue("@vSURGICALMANAGEMENT", objPatientMedicalDetailBO.SURGICALMANAGEMENT);
            cmd.Parameters.AddWithValue("@vCPTCODE4", objPatientMedicalDetailBO.CPTCODE4);
            cmd.Parameters.AddWithValue("@vPROPOSEDOTHERS", objPatientMedicalDetailBO.PROPOSEDOTHERS);
            cmd.Parameters.AddWithValue("@vCPTCODE5", objPatientMedicalDetailBO.CPTCODE5);
            cmd.Parameters.AddWithValue("@vBP", objPatientMedicalDetailBO.BP);
            cmd.Parameters.AddWithValue("@vCSV", objPatientMedicalDetailBO.CSV);
            cmd.Parameters.AddWithValue("@vPA", objPatientMedicalDetailBO.PA);
            cmd.Parameters.AddWithValue("@vRS", objPatientMedicalDetailBO.RS);
            cmd.Parameters.AddWithValue("@vHYPERTENSION", objPatientMedicalDetailBO.HYPERTENSION);
            cmd.Parameters.AddWithValue("@vDIABETICS", objPatientMedicalDetailBO.DIABETICS);
            cmd.Parameters.AddWithValue("@vHEARTDISEASE", objPatientMedicalDetailBO.HEARTDISEASE);
            cmd.Parameters.AddWithValue("@vCOPD", objPatientMedicalDetailBO.COPD);
            cmd.Parameters.AddWithValue("@vASTHMA", objPatientMedicalDetailBO.ASTHMA);
            cmd.Parameters.AddWithValue("@vSTD", objPatientMedicalDetailBO.STD);
            cmd.Parameters.AddWithValue("@vPREOTHERS", objPatientMedicalDetailBO.PREOTHERS);


            cmd.Parameters.AddWithValue("@vCAUSEOFINJURY", objPatientMedicalDetailBO.CAUSEOFINJURY);
            cmd.Parameters.AddWithValue("@vDATEOFINJURY", objPatientMedicalDetailBO.DATEOFINJURY);
            cmd.Parameters.AddWithValue("@vFIR", objPatientMedicalDetailBO.FIR);

            cmd.Parameters.AddWithValue("@vALCOHOL_DRUGS", objPatientMedicalDetailBO.ALCOHOL_DRUGS);
            cmd.Parameters.AddWithValue("@vG", objPatientMedicalDetailBO.G);
            cmd.Parameters.AddWithValue("@vP", objPatientMedicalDetailBO.P);
            cmd.Parameters.AddWithValue("@vL", objPatientMedicalDetailBO.L);
            cmd.Parameters.AddWithValue("@vA", objPatientMedicalDetailBO.A);
            cmd.Parameters.AddWithValue("@vLMP", objPatientMedicalDetailBO.LMP);
            cmd.Parameters.AddWithValue("@vEDD", objPatientMedicalDetailBO.EDD);
            cmd.Parameters.AddWithValue("@vEXPECTED", objPatientMedicalDetailBO.EXPECTED);

            cmd.Parameters.AddWithValue("@vADATE", objHospitalDetailsBO.ADATE);
            cmd.Parameters.AddWithValue("@vDDATE", objHospitalDetailsBO.DDATE);
            cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", objHospitalDetailsBO.FOLLOWUPDATE);
            cmd.Parameters.AddWithValue("@vDURSTAY", objHospitalDetailsBO.DURSTAY);
            cmd.Parameters.AddWithValue("@vROOMTYPE", objHospitalDetailsBO.ROOMTYPE);
            cmd.Parameters.AddWithValue("@vROOMRENT", objHospitalDetailsBO.ROOMRENT);
            cmd.Parameters.AddWithValue("@vMEDICINE", objHospitalDetailsBO.MEDICINE);
            cmd.Parameters.AddWithValue("@vSEREXPENCIES", objHospitalDetailsBO.SEREXPENCIES);
            cmd.Parameters.AddWithValue("@vTREATDOCTOR", objHospitalDetailsBO.TREATDOCTOR);
            cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN", objHospitalDetailsBO.TREATDOCTOR_DESIGN); //Added by Nithya on 02/03/2017
            cmd.Parameters.AddWithValue("@vDOCPHNNO", objHospitalDetailsBO.DOCPHNNO);
            cmd.Parameters.AddWithValue("@vREQUESTTYPE", objHospitalDetailsBO.HOSPREQUEST);
            cmd.Parameters.AddWithValue("@vDOCFEES", objHospitalDetailsBO.DOCFEES);
            cmd.Parameters.AddWithValue("@vINVCHARGES", objHospitalDetailsBO.INVCHARGES);
            cmd.Parameters.AddWithValue("@vOTHERS", objHospitalDetailsBO.OTHERS);
            cmd.Parameters.AddWithValue("@vTREATMENTCOST", objHospitalDetailsBO.TREATMENTCOST);
            cmd.Parameters.AddWithValue("@vTCINWORDS", objHospitalDetailsBO.TCINWORDS);
            cmd.Parameters.AddWithValue("@vCASESHEET", objHospitalDetailsBO.CASESHEET);
            cmd.Parameters.AddWithValue("@vPATIENTID", objHospitalDetailsBO.PATIENTID);

            cmd.Parameters.AddWithValue("@vpreauthstatus", objTPADetailsBO.PREAUTHSTATUS);
            //cmd.Parameters.AddWithValue("@vtparesponse", objTPADetailsBO.TPARESPONSE);


            if (IsDouble(objTPADetailsBO.APPAMOUNT))
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.APPAMOUNT));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@vTIMEDIFF", objTPADetailsBO.TIMEDIFF);
            cmd.Parameters.AddWithValue("@vAUTHORIZEDTIME", objTPADetailsBO.AUTHORIZEDTIME);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC", objHospitalDetailsBO.PACKAGE_PRO);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objHospitalDetailsBO.PACKAGE_RATE);
            cmd.Parameters.AddWithValue("@vIMPLANTNAME", objHospitalDetailsBO.IMPLANTNAME);
            cmd.Parameters.AddWithValue("@vTOKEN_VAL", objPatientInfoDetailsBO.TOKEN_VAL);
            cmd.Parameters.AddWithValue("@vTPAZONE", objPatientInfoDetailsBO.TPAZONE);
            cmd.Parameters.AddWithValue("@vMEMBCATEGORY", objPPNPatientAdditionalInfoBO.MEMBCATEGORY);
            cmd.Parameters.AddWithValue("@vEMPCATEGORY", objPPNPatientAdditionalInfoBO.EMPCATEGORY);
            cmd.Parameters.AddWithValue("@vDISTRICT", objPPNPatientAdditionalInfoBO.DISTRICT);
            cmd.Parameters.AddWithValue("@vSTATE", objPPNPatientAdditionalInfoBO.STATE);
            cmd.Parameters.AddWithValue("@vDOCSPECIALITY", objPPNPatientAdditionalInfoBO.DOCSPECIALITY);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objPPNPatientAdditionalInfoBO.PACKAGE_RATE2);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objPPNPatientAdditionalInfoBO.PACKAGE_RATE3);
            cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objPPNPatientAdditionalInfoBO.PACKAGE_RATE4);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objPPNPatientAdditionalInfoBO.PACKAGE_RATE5);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objPPNPatientAdditionalInfoBO.PACKAGE_RATE6);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objPPNPatientAdditionalInfoBO.PACKAGE_RATE7);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objPPNPatientAdditionalInfoBO.PACKAGE_RATE8);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objPPNPatientAdditionalInfoBO.PACKAGE_RATE9);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objPPNPatientAdditionalInfoBO.PACKAGE_RATE10);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC11", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE11", objPPNPatientAdditionalInfoBO.PACKAGE_RATE11);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC12", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE12", objPPNPatientAdditionalInfoBO.PACKAGE_RATE12);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC13", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE13", objPPNPatientAdditionalInfoBO.PACKAGE_RATE13);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC14", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE14", objPPNPatientAdditionalInfoBO.PACKAGE_RATE14);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC15", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE15", objPPNPatientAdditionalInfoBO.PACKAGE_RATE15);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC16", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE16", objPPNPatientAdditionalInfoBO.PACKAGE_RATE16);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC17", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE17", objPPNPatientAdditionalInfoBO.PACKAGE_RATE17);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC18", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE18", objPPNPatientAdditionalInfoBO.PACKAGE_RATE18);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC19", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE19", objPPNPatientAdditionalInfoBO.PACKAGE_RATE19);

            cmd.Parameters.AddWithValue("@vPACKAGE_PROC20", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20);
            cmd.Parameters.AddWithValue("@vPACKAGE_RATE20", objPPNPatientAdditionalInfoBO.PACKAGE_RATE20);

            cmd.Parameters.AddWithValue("@vPULSE", objPPNPatientAdditionalInfoBO.PULSE);
            cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            cmd.Parameters.AddWithValue("@vREFERRER_REM", objPPNPatientAdditionalInfoBO.REFERRER_REM);
            cmd.Parameters.AddWithValue("@vCNS", objPPNPatientAdditionalInfoBO.CNS);
            cmd.Parameters.AddWithValue("@vCONGENT_DISEASE", objPPNPatientAdditionalInfoBO.CONGENT_DISEASE);
            cmd.Parameters.AddWithValue("@vCONSANG_MARRIAGE", objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE);

            cmd.Parameters.AddWithValue("@vFAMILYTYPE", objPPNPatientAdditionalInfoBO.FAMILYTYPE);
            cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            cmd.Parameters.AddWithValue("@vPRESENTILLNESSDUETO", objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO);
            cmd.Parameters.AddWithValue("@vTYPEOFANESTHESIA", objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA);

            cmd.Parameters.AddWithValue("@vVILLAGE", objPPNPatientAdditionalInfoBO.VILLAGE);
            cmd.Parameters.AddWithValue("@vSMOKING", objPPNPatientAdditionalInfoBO.SMOKING);
            cmd.Parameters.AddWithValue("@vEPILEPSY", objPPNPatientAdditionalInfoBO.EPILEPSY);
            cmd.Parameters.AddWithValue("@vCANCER", objPPNPatientAdditionalInfoBO.CANCER);
            cmd.Parameters.AddWithValue("@vARTHRITIS", objPPNPatientAdditionalInfoBO.ARTHRITIS);

            if (IsDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vNURSE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vNURSE_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vICU_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vICU_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vDIET_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDIET_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES))
            {
                cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vPREM_RECIEPTNO", objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO);
            cmd.Parameters.AddWithValue("@vPATIENT_OCCUPATION", objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION);
            cmd.Parameters.AddWithValue("@vEMP_OCCUPATION", objPPNPatientAdditionalInfoBO.EMP_OCCUPATION);
            // cmd.Parameters.AddWithValue("vEMP_ANNUALINCOME", objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME);
            if (IsDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME))
            {
                cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", Convert.ToDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME));
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vEMPLOYER_VILLAGE", objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE);
            cmd.Parameters.AddWithValue("@vEMPLOYER_TALUK", objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK);
            cmd.Parameters.AddWithValue("@vEMPLOYER_DISTRICT", objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_PHONE", objPPNPatientAdditionalInfoBO.PATIENT_PHONE);
            cmd.Parameters.AddWithValue("@vPATIENT_CITY", objPatientInfoDetailsBO.CITY);
            cmd.Parameters.AddWithValue("@vPATIENT_POSTALCODE", objPatientInfoDetailsBO.POSTCODE);
            cmd.Parameters.AddWithValue("@vMLC_NONMLC", objPPNPatientAdditionalInfoBO.MLC_NONMLC);

            //if (objPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_REPORTING_NWH", objPatientInfoDetailsBO.DATE_REPORTING_NWH);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("DATE_REPORTING_NWH", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("MARITAL_STATUS", objPatientInfoDetailsBO.MARITAL_STATUS);
            //cmd.Parameters.AddWithValue("IS_CHILD", objPatientInfoDetailsBO.IS_CHILD);
            //if (objPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_BIRTH", objPatientInfoDetailsBO.DATE_OF_BIRTH);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_BIRTH", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("REFERAL_TYPE", objPatientInfoDetailsBO.REFERAL_TYPE);
            //if (objPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            //{
            //    cmd.Parameters.AddWithValue("DATE_OF_REFERAL", objPatientInfoDetailsBO.DATE_OF_REFERAL);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("REFERRER_REMARKS", DBNull.Value);
            //}
            //cmd.Parameters.AddWithValue("REFERRER_ID", objPatientInfoDetailsBO.REFERRER_ID);
            cmd.Parameters.AddWithValue("@vTREATMENT_TYPE", objPatientMedicalDetailBO.TREATMENT_TYPE);
            cmd.Parameters.AddWithValue("@vTEMPERATURE", objPatientMedicalDetailBO.TEMPERATURE);
            if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Trim().Length > 5)
            {
                cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", objHospitalDetailsBO.EXPECTED_DATE_SURGERY);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@COUNSELING_DOCTOR_REMARKS", objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS);
            if (objHospitalDetailsBO.DURATION_STAY_ICU == 0)
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", objHospitalDetailsBO.DURATION_STAY_ICU);
            }
            if (objHospitalDetailsBO.DURATION_STAY_ROOM == 0)
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", objHospitalDetailsBO.DURATION_STAY_ROOM);
            }

            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY2", objPPNPatientAdditionalInfoBO.PKG_CATEGORY2);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY3", objPPNPatientAdditionalInfoBO.PKG_CATEGORY3);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY4", objPPNPatientAdditionalInfoBO.PKG_CATEGORY4);
            //cmd.Parameters.AddWithValue("@vPKG_CATEGORY5", objPPNPatientAdditionalInfoBO.PKG_CATEGORY5);

            cmd.Parameters.AddWithValue("@vCommiteAppFile", objHospitalDetailsBO.CommiteAppFile);

            //Added by Nithya on 02/02/2015 - entrolment type
            if (objPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objPatientInfoDetailsBO.ENROLMENTTYPE);
            }

            //Added by Karthick Aadhar Card No on 19/01/2015
            cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objPatientInfoDetailsBO.AADHARCARDNO);
            cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objPatientInfoDetailsBO.AADHAARSEEDING);
            cmd.Parameters.AddWithValue("@vPMJAYFLAG", objPatientInfoDetailsBO.PMJAYFLAG);
            cmd.Parameters.AddWithValue("@vTPACODE", objPatientInfoDetailsBO.TPACODE);
            cmd.Parameters.AddWithValue("@vUSERID", objPatientInfoDetailsBO.USERID);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);
            cmd.Parameters.AddWithValue("@vPreAuthSubmit", objPatientInfoDetailsBO.trnEventDate);

            if (objHospitalDetailsBO.TREATDOCTOR2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR2", objHospitalDetailsBO.TREATDOCTOR2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR2", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN2.Trim().Equals("Select"))
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", objHospitalDetailsBO.TREATDOCTOR_DESIGN2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO2", objHospitalDetailsBO.DOCREGNO2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO2.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO2", objHospitalDetailsBO.DOCPHNNO2);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO2", DBNull.Value);
            }

            if (objHospitalDetailsBO.TREATDOCTOR3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR3", objHospitalDetailsBO.TREATDOCTOR3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR3", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN3.Trim().Equals("Select"))
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", objHospitalDetailsBO.TREATDOCTOR_DESIGN3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO3", objHospitalDetailsBO.DOCREGNO3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCREGNO3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO3.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO3", objHospitalDetailsBO.DOCPHNNO3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDOCPHNNO3", DBNull.Value);
            }

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", DBNull.Value);


            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", DBNull.Value);
            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_FLAG", DBNull.Value);
            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_FLAG", DBNull.Value);


            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT.Length > 0)
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT);
            else
                cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_COUNT", DBNull.Value);

            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            //Commented & added by Nithya on 10-04-2015
            //cmd.ExecuteNonQuery();           
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            conn1.Close();

            ReferNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();

            string hid = GetCurrentPreauthHistoryId(objPatientInfoDetailsBO.REFNO);
            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objPatientMedicalDetailBO.REFNO, hid, dtRelRefNo);
                }
            }

        }
        catch (Exception ex)
        {
            txn.Rollback(); //Added by Nithya on 10-04-2015 
            throw ex;
        }

        finally
        {
            //Added by Nithya on 10-04-2015 
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
        return ReferNo;
    }

    public DataTable UpdatePreAuthdetails(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        SqlCommand Cmd = null;
        string sql = "";
        DataTable ReferNo = new DataTable();
        ReferNo.Columns.Add("REFNO");
        SqlTransaction txn = null;
        try
        {

            Cmd = new SqlCommand("PPN_PREAUTH_REQUEST_NEW", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vNK48BeneficiaryRefNo", objPatientInfoDetailsBO.NK48BeneficiaryRefNo);
            Cmd.Parameters.AddWithValue("@vPR_NAME", objPatientInfoDetailsBO.PR_NAME);
            Cmd.Parameters.AddWithValue("@vPR_SEX", objPatientInfoDetailsBO.PR_SEX);
            Cmd.Parameters.AddWithValue("@vPR_CORP", objPatientInfoDetailsBO.PR_CORP);
            Cmd.Parameters.AddWithValue("@vPR_CORPID", objPatientInfoDetailsBO.PR_CORPID);
            Cmd.Parameters.AddWithValue("@vPR_TPA", objPatientInfoDetailsBO.PR_TPA);
            Cmd.Parameters.AddWithValue("@vPR_TPAID", objPatientInfoDetailsBO.PR_TPAID);
            Cmd.Parameters.AddWithValue("@vPR_MOBILE", objPatientInfoDetailsBO.PR_MOBILE);
            Cmd.Parameters.AddWithValue("@vPR_IPNO", objPatientMedicalDetailBO.IP_OPNO);
            Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objPatientInfoDetailsBO.PR_POLTYPE);
            Cmd.Parameters.AddWithValue("@vPR_POLNO", objPatientInfoDetailsBO.PR_POLNO);
            Cmd.Parameters.AddWithValue("@vUSERID", objPatientInfoDetailsBO.USERID);
            Cmd.Parameters.AddWithValue("@vDATETIME", objPatientInfoDetailsBO.DATETIME1);
            Cmd.Parameters.AddWithValue("@vPR_ADD", objPatientInfoDetailsBO.PR_ADD);
            Cmd.Parameters.AddWithValue("@vPR_MAILID", objPatientInfoDetailsBO.PR_MAILID);
            Cmd.Parameters.AddWithValue("@vEMPLOYEENAME", objPatientInfoDetailsBO.EMPLOYEENAME);
            Cmd.Parameters.AddWithValue("@vRELATION", objPatientInfoDetailsBO.RELATION);
            Cmd.Parameters.AddWithValue("@vTPACODE", objPatientInfoDetailsBO.TPACODE);
            Cmd.Parameters.AddWithValue("@vPR_AGE", objPatientInfoDetailsBO.PR_AGE);
            Cmd.Parameters.AddWithValue("@vCITY", objPatientInfoDetailsBO.CITY);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objPatientInfoDetailsBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vPOSTCODE", objPatientInfoDetailsBO.POSTCODE);
            Cmd.Parameters.AddWithValue("@vTPAZONE", objPatientInfoDetailsBO.TPAZONE);
            Cmd.Parameters.AddWithValue("@vINSCOMP", objPatientInfoDetailsBO.PR_INSCOMP);
            if (objPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objPatientInfoDetailsBO.DATE_REPORTING_NWH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objPatientInfoDetailsBO.MARITAL_STATUS);
            Cmd.Parameters.AddWithValue("@vIS_CHILD", objPatientInfoDetailsBO.IS_CHILD);
            if (objPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objPatientInfoDetailsBO.DATE_OF_BIRTH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objPatientInfoDetailsBO.REFERAL_TYPE);
            if (objPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objPatientInfoDetailsBO.DATE_OF_REFERAL);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objPatientInfoDetailsBO.REFERRER_REMARKS);
            Cmd.Parameters.AddWithValue("@vREFERRER_ID", objPatientInfoDetailsBO.REFERRER_ID);

            Cmd.Parameters.AddWithValue("@vADAILMENT", objPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objPatientMedicalDetailBO.RELAVENTCLINFIND);
            Cmd.Parameters.AddWithValue("@vANYPREDIS", objPatientMedicalDetailBO.ANYPREDIS);
            Cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objPatientMedicalDetailBO.PDIAGNOSIS1);
            Cmd.Parameters.AddWithValue("@vICD1", objPatientMedicalDetailBO.ICD1);
            Cmd.Parameters.AddWithValue("@vPDIAGNOSIS2", objPatientMedicalDetailBO.PDIAGNOSIS2);
            Cmd.Parameters.AddWithValue("@vICD2", objPatientMedicalDetailBO.ICD2);
            Cmd.Parameters.AddWithValue("@vINVESTIGATION", objPatientMedicalDetailBO.INVESTIGATION);
            Cmd.Parameters.AddWithValue("@vCPTCODE1", objPatientMedicalDetailBO.CPTCODE1);
            Cmd.Parameters.AddWithValue("@vINTENSIVECARE", objPatientMedicalDetailBO.INTENSIVECARE);
            Cmd.Parameters.AddWithValue("@vCPTCODE2", objPatientMedicalDetailBO.CPTCODE2);
            Cmd.Parameters.AddWithValue("@vMEDICALMANGEMENT", objPatientMedicalDetailBO.MEDICALMANGEMENT);
            Cmd.Parameters.AddWithValue("@vCPTCODE3", objPatientMedicalDetailBO.CPTCODE3);
            Cmd.Parameters.AddWithValue("@vSURGICALMANAGEMENT", objPatientMedicalDetailBO.SURGICALMANAGEMENT);
            Cmd.Parameters.AddWithValue("@vCPTCODE4", objPatientMedicalDetailBO.CPTCODE4);
            Cmd.Parameters.AddWithValue("@vPROPOSEDOTHERS", objPatientMedicalDetailBO.PROPOSEDOTHERS);
            Cmd.Parameters.AddWithValue("@vCPTCODE5", objPatientMedicalDetailBO.CPTCODE5);
            Cmd.Parameters.AddWithValue("@vBP", objPatientMedicalDetailBO.BP);
            Cmd.Parameters.AddWithValue("@vCSV", objPatientMedicalDetailBO.CSV);
            Cmd.Parameters.AddWithValue("@vPA", objPatientMedicalDetailBO.PA);
            Cmd.Parameters.AddWithValue("@vRS", objPatientMedicalDetailBO.RS);
            Cmd.Parameters.AddWithValue("@vTREATMENT_TYPE", objPatientMedicalDetailBO.TREATMENT_TYPE);
            Cmd.Parameters.AddWithValue("@vTEMPERATURE", objPatientMedicalDetailBO.TEMPERATURE);

            Cmd.Parameters.AddWithValue("@vHYPERTENSION", objPatientMedicalDetailBO.HYPERTENSION);
            Cmd.Parameters.AddWithValue("@vDIABETICS", objPatientMedicalDetailBO.DIABETICS);
            Cmd.Parameters.AddWithValue("@vCOPD", objPatientMedicalDetailBO.COPD);
            Cmd.Parameters.AddWithValue("@vHEARTDISEASE", objPatientMedicalDetailBO.HEARTDISEASE);
            Cmd.Parameters.AddWithValue("@vASTHMA", objPatientMedicalDetailBO.ASTHMA);
            Cmd.Parameters.AddWithValue("@vSTD", objPatientMedicalDetailBO.STD);

            Cmd.Parameters.AddWithValue("@vPREOTHERS", objPatientMedicalDetailBO.PREOTHERS);
            Cmd.Parameters.AddWithValue("@vCAUSEOFINJURY", objPatientMedicalDetailBO.CAUSEOFINJURY);
            Cmd.Parameters.AddWithValue("@vDATEOFINJURY", objPatientMedicalDetailBO.DATEOFINJURY);
            Cmd.Parameters.AddWithValue("@vFIR", objPatientMedicalDetailBO.FIR);
            Cmd.Parameters.AddWithValue("@vALCOHOL_DRUGS", objPatientMedicalDetailBO.ALCOHOL_DRUGS);
            Cmd.Parameters.AddWithValue("@vG", objPatientMedicalDetailBO.G);
            Cmd.Parameters.AddWithValue("@vP", objPatientMedicalDetailBO.P);
            Cmd.Parameters.AddWithValue("@vL", objPatientMedicalDetailBO.L);
            Cmd.Parameters.AddWithValue("@vA", objPatientMedicalDetailBO.A);
            Cmd.Parameters.AddWithValue("@vLMP", objPatientMedicalDetailBO.LMP);
            Cmd.Parameters.AddWithValue("@vEDD", objPatientMedicalDetailBO.EDD);
            Cmd.Parameters.AddWithValue("@vEXPECTED", objPatientMedicalDetailBO.EXPECTED);

            Cmd.Parameters.AddWithValue("@vADATE", objHospitalDetailsBO.ADATE);
            Cmd.Parameters.AddWithValue("@vDDATE", objHospitalDetailsBO.DDATE);
            if (String.IsNullOrEmpty(objHospitalDetailsBO.FOLLOWUPDATE))
            {
                Cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", objHospitalDetailsBO.FOLLOWUPDATE);
            }
            Cmd.Parameters.AddWithValue("@vROOMTYPE", objHospitalDetailsBO.ROOMTYPE);
            Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objHospitalDetailsBO.TREATDOCTOR);
            Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN ", objHospitalDetailsBO.TREATDOCTOR_DESIGN);
            Cmd.Parameters.AddWithValue("@vHOSPREQUEST", objHospitalDetailsBO.HOSPREQUEST);
            Cmd.Parameters.AddWithValue("@vDOCPHNNO", objHospitalDetailsBO.DOCPHNNO);
            Cmd.Parameters.AddWithValue("@vDURSTAY", objHospitalDetailsBO.DURSTAY);
            Cmd.Parameters.AddWithValue("@vDOCREGNO", objHospitalDetailsBO.PATIENTID);
            Cmd.Parameters.AddWithValue("@vIMPLANTNAME", objHospitalDetailsBO.IMPLANTNAME);
            Cmd.Parameters.AddWithValue("@vROOMRENT", objHospitalDetailsBO.ROOMRENT);
            Cmd.Parameters.AddWithValue("@vDOCFEES", objHospitalDetailsBO.DOCFEES);
            Cmd.Parameters.AddWithValue("@vMEDICINE", objHospitalDetailsBO.MEDICINE);
            Cmd.Parameters.AddWithValue("@vINVCHARGES", objHospitalDetailsBO.INVCHARGES);
            Cmd.Parameters.AddWithValue("@vSEREXPENCIES", objHospitalDetailsBO.SEREXPENCIES);
            Cmd.Parameters.AddWithValue("@vOTHERS", objHospitalDetailsBO.OTHERS);
            if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", objHospitalDetailsBO.EXPECTED_DATE_SURGERY);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vCOUNSELING_DOCTOR_REMARKS", objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objHospitalDetailsBO.PACKAGE_RATE);



            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vCASESHEET", objHospitalDetailsBO.CASESHEET);
            Cmd.Parameters.AddWithValue("@vHOSPNAME", objHospitalDetailsBO.HOSPNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TABLE_SIZE", objHospitalDetailsBO.HIST_TABLE_SIZE);


            Cmd.Parameters.AddWithValue("@vpreauthstatus", objTPADetailsBO.PREAUTHSTATUS);
            Cmd.Parameters.AddWithValue("@vHOSPCODE", objTPADetailsBO.HOSPCODE);
            Cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objTPADetailsBO.CLAIMSTATUS);
            if (IsDouble(objTPADetailsBO.APPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.APPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }

            if (IsDouble(objTPADetailsBO.TOTALAPPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.TOTALAPPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", DBNull.Value);
            }

            // Cmd.Parameters.AddWithValue("TOTALAPPAMOUNT", objTPADetailsBO.TOTALAPPAMOUNT);
            if (objPatientInfoDetailsBO.TOKEN_VAL.Trim().Length < 6)
            {
                Cmd.Parameters.AddWithValue("@vTOKENVAL", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOKENVAL", objPatientInfoDetailsBO.TOKEN_VAL);
            }

            Cmd.Parameters.AddWithValue("@vMEMBCATEGORY", objPPNPatientAdditionalInfoBO.MEMBCATEGORY);
            Cmd.Parameters.AddWithValue("@vEMPCATEGORY", objPPNPatientAdditionalInfoBO.EMPCATEGORY);
            Cmd.Parameters.AddWithValue("@vDISTRICT", objPPNPatientAdditionalInfoBO.DISTRICT);
            Cmd.Parameters.AddWithValue("@vSTATE", objPPNPatientAdditionalInfoBO.STATE);
            Cmd.Parameters.AddWithValue("@vDOCSPECIALITY", objPPNPatientAdditionalInfoBO.DOCSPECIALITY);


            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objPPNPatientAdditionalInfoBO.PACKAGE_RATE2);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objPPNPatientAdditionalInfoBO.PACKAGE_RATE3);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objPPNPatientAdditionalInfoBO.PACKAGE_RATE4);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objPPNPatientAdditionalInfoBO.PACKAGE_RATE5);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objPPNPatientAdditionalInfoBO.PACKAGE_RATE6);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objPPNPatientAdditionalInfoBO.PACKAGE_RATE7);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objPPNPatientAdditionalInfoBO.PACKAGE_RATE8);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objPPNPatientAdditionalInfoBO.PACKAGE_RATE9);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objPPNPatientAdditionalInfoBO.PACKAGE_RATE10);

            Cmd.Parameters.AddWithValue("@vPULSE", objPPNPatientAdditionalInfoBO.PULSE);
            Cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vREFERRER_REM", objPPNPatientAdditionalInfoBO.REFERRER_REM);
            Cmd.Parameters.AddWithValue("@vCNS", objPPNPatientAdditionalInfoBO.CNS);
            Cmd.Parameters.AddWithValue("@vCONGENT_DISEASE", objPPNPatientAdditionalInfoBO.CONGENT_DISEASE);
            Cmd.Parameters.AddWithValue("@vCONSANG_MARRIAGE", objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vPRESENTILLNESSDUETO", objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO);
            Cmd.Parameters.AddWithValue("@vTYPEOFANESTHESIA", objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objPPNPatientAdditionalInfoBO.VILLAGE);
            Cmd.Parameters.AddWithValue("@vSMOKING", objPPNPatientAdditionalInfoBO.SMOKING);
            Cmd.Parameters.AddWithValue("@vEPILEPSY", objPPNPatientAdditionalInfoBO.EPILEPSY);
            Cmd.Parameters.AddWithValue("@vCANCER", objPPNPatientAdditionalInfoBO.CANCER);
            Cmd.Parameters.AddWithValue("@vARTHRITIS", objPPNPatientAdditionalInfoBO.ARTHRITIS);
            if (IsDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vNURSE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vNURSE_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vICU_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vICU_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vDIET_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDIET_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vPREM_RECIEPTNO", objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO);
            Cmd.Parameters.AddWithValue("@vPATIENT_OCCUPATION", objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION);
            Cmd.Parameters.AddWithValue("@vEMP_OCCUPATION", objPPNPatientAdditionalInfoBO.EMP_OCCUPATION);
            if (IsDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME))
            {
                Cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", Convert.ToDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vEMPLOYER_VILLAGE", objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE);
            Cmd.Parameters.AddWithValue("@vEMPLOYER_TALUK", objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK);
            Cmd.Parameters.AddWithValue("@vEMPLOYER_DISTRICT", objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT);
            Cmd.Parameters.AddWithValue("@vPATIENT_PHONE", objPPNPatientAdditionalInfoBO.PATIENT_PHONE);
            Cmd.Parameters.AddWithValue("@vMLC_NONMLC", objPPNPatientAdditionalInfoBO.MLC_NONMLC);
            //Cmd.Parameters.AddWithValue("@vINT_MSG_STATUS" ,objPPNPatientAdditionalInfoBO.INT_MSG_STATUS);
            //Cmd.Parameters.AddWithValue("@vINT_MSG_LASTPOSTEDBY", objPPNPatientAdditionalInfoBO.INT_MSG_LASTPOSTEDBY);

            //Cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);


            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY1", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY1);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY2", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY2);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY3", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY3);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY4", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY4);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY5", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY5);

            if (objHospitalDetailsBO.DURATION_STAY_ICU == 0)
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", objHospitalDetailsBO.DURATION_STAY_ICU);
            }
            if (objHospitalDetailsBO.DURATION_STAY_ROOM == 0)
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", objHospitalDetailsBO.DURATION_STAY_ROOM);
            }

            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY2", objPPNPatientAdditionalInfoBO.PKG_CATEGORY2);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY3", objPPNPatientAdditionalInfoBO.PKG_CATEGORY3);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY4", objPPNPatientAdditionalInfoBO.PKG_CATEGORY4);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY5", objPPNPatientAdditionalInfoBO.PKG_CATEGORY5);

            Cmd.Parameters.AddWithValue("@vCommiteAppFile", objHospitalDetailsBO.CommiteAppFile);

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objPatientInfoDetailsBO.ENROLMENTTYPE);
            }
            //Added by Karthick Aadhar Card No on 19/01/2015
            Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objPatientInfoDetailsBO.AADHARCARDNO);
            Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objPatientInfoDetailsBO.AADHAARSEEDING);
            Cmd.Parameters.AddWithValue("@vPMJAYFLAG", objPatientInfoDetailsBO.PMJAYFLAG);
            Cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            Cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);

            if (objPatientMedicalDetailBO.REFNO != null)
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", objPatientMedicalDetailBO.REFNO);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", "SENT");
            }
            else
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", DBNull.Value);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vFirstPreAuthSubmit", objPatientInfoDetailsBO.trnEventDate);
            if (objHospitalDetailsBO.TREATDOCTOR2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR2", objHospitalDetailsBO.TREATDOCTOR2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR2", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN2.Trim().Equals("Select"))
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", objHospitalDetailsBO.TREATDOCTOR_DESIGN2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO2", objHospitalDetailsBO.DOCREGNO2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO2", objHospitalDetailsBO.DOCPHNNO2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO2", DBNull.Value);
            }

            if (objHospitalDetailsBO.TREATDOCTOR3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR3", objHospitalDetailsBO.TREATDOCTOR3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR3", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN3.Trim().Equals("Select"))
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", objHospitalDetailsBO.TREATDOCTOR_DESIGN3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO3", objHospitalDetailsBO.DOCREGNO3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO3", objHospitalDetailsBO.DOCPHNNO3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO3", DBNull.Value);
            }

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", DBNull.Value);



            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", DBNull.Value);



            Cmd.Parameters.Add("@REFF_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
            Cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            //conn.Open();
            //txn = conn.BeginTransaction();
            //Cmd.Transaction = txn;
            //Cmd.ExecuteNonQuery();

            //txn.Commit();
            //conn.Close();

            conn1.Open();
            txn = conn1.BeginTransaction();
            try
            {
                Cmd.CommandTimeout = 300;
                Cmd.Transaction = txn;
                Cmd.ExecuteNonQuery();
                txn.Commit();
            }
            catch
            {
                txn.Rollback();
            }
            finally
            {
                conn1.Close();
            }

            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objPatientMedicalDetailBO.REFNO, "1", dtRelRefNo);
                }
            }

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

    public DataTable UpdatePreAuthdetails_RTA(PatientInfoDetailsBO objPatientInfoDetailsBO, PatientMedicalDetailBO objPatientMedicalDetailBO, HospitalDetailsBO objHospitalDetailsBO, TPADetailsBO objTPADetailsBO, PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string jsonPmjayNew)
    {
        SqlCommand Cmd = null;
        string sql = "";
        DataTable ReferNo = new DataTable();
        ReferNo.Columns.Add("REFNO");
        SqlTransaction txn = null;
        try
        {

            Cmd = new SqlCommand("PPN_PREAUTH_REQUEST_NEW_RTA", conn1);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vPR_NAME", objPatientInfoDetailsBO.PR_NAME);
            Cmd.Parameters.AddWithValue("@vPR_SEX", objPatientInfoDetailsBO.PR_SEX);
            Cmd.Parameters.AddWithValue("@vPR_CORP", objPatientInfoDetailsBO.PR_CORP);
            Cmd.Parameters.AddWithValue("@vPR_CORPID", objPatientInfoDetailsBO.PR_CORPID);
            Cmd.Parameters.AddWithValue("@vPR_TPA", objPatientInfoDetailsBO.PR_TPA);
            Cmd.Parameters.AddWithValue("@vPR_TPAID", objPatientInfoDetailsBO.PR_TPAID);
            Cmd.Parameters.AddWithValue("@vPR_MOBILE", objPatientInfoDetailsBO.PR_MOBILE);
            Cmd.Parameters.AddWithValue("@vPR_IPNO", objPatientMedicalDetailBO.IP_OPNO);
            Cmd.Parameters.AddWithValue("@vPR_POLTYPE", objPatientInfoDetailsBO.PR_POLTYPE);
            Cmd.Parameters.AddWithValue("@vPR_POLNO", objPatientInfoDetailsBO.PR_POLNO);
            Cmd.Parameters.AddWithValue("@vUSERID", objPatientInfoDetailsBO.USERID);
            Cmd.Parameters.AddWithValue("@vDATETIME", objPatientInfoDetailsBO.DATETIME1);
            Cmd.Parameters.AddWithValue("@vPR_ADD", objPatientInfoDetailsBO.PR_ADD);
            Cmd.Parameters.AddWithValue("@vPR_MAILID", objPatientInfoDetailsBO.PR_MAILID);
            Cmd.Parameters.AddWithValue("@vEMPLOYEENAME", objPatientInfoDetailsBO.EMPLOYEENAME);
            Cmd.Parameters.AddWithValue("@vRELATION", objPatientInfoDetailsBO.RELATION);
            Cmd.Parameters.AddWithValue("@vTPACODE", objPatientInfoDetailsBO.TPACODE);
            Cmd.Parameters.AddWithValue("@vPR_AGE", objPatientInfoDetailsBO.PR_AGE);
            Cmd.Parameters.AddWithValue("@vCITY", objPatientInfoDetailsBO.CITY);
            Cmd.Parameters.AddWithValue("@vCOUNTRY", objPatientInfoDetailsBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vPOSTCODE", objPatientInfoDetailsBO.POSTCODE);
            Cmd.Parameters.AddWithValue("@vTPAZONE", objPatientInfoDetailsBO.TPAZONE);
            Cmd.Parameters.AddWithValue("@vINSCOMP", objPatientInfoDetailsBO.PR_INSCOMP);
            if (objPatientInfoDetailsBO.DATE_REPORTING_NWH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", objPatientInfoDetailsBO.DATE_REPORTING_NWH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_REPORTING_NWH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vMARITAL_STATUS", objPatientInfoDetailsBO.MARITAL_STATUS);
            Cmd.Parameters.AddWithValue("@vIS_CHILD", objPatientInfoDetailsBO.IS_CHILD);
            if (objPatientInfoDetailsBO.DATE_OF_BIRTH.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objPatientInfoDetailsBO.DATE_OF_BIRTH);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERAL_TYPE", objPatientInfoDetailsBO.REFERAL_TYPE);
            if (objPatientInfoDetailsBO.DATE_OF_REFERAL.Trim().Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", objPatientInfoDetailsBO.DATE_OF_REFERAL);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDATE_OF_REFERAL", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vREFERRER_REMARKS", objPatientInfoDetailsBO.REFERRER_REMARKS);
            Cmd.Parameters.AddWithValue("@vREFERRER_ID", objPatientInfoDetailsBO.REFERRER_ID);

            Cmd.Parameters.AddWithValue("@vADAILMENT", objPatientMedicalDetailBO.ADAILMENT);
            Cmd.Parameters.AddWithValue("@vINJURYCATEGORY", objPatientMedicalDetailBO.INJURYCATEGORY);
            Cmd.Parameters.AddWithValue("@vDURADALIMENT", objPatientMedicalDetailBO.DURADALIMENT);
            Cmd.Parameters.AddWithValue("@vEARHISOFAILMENT", objPatientMedicalDetailBO.EARHISOFAILMENT);
            Cmd.Parameters.AddWithValue("@vRELAVENTCLINFIND", objPatientMedicalDetailBO.RELAVENTCLINFIND);
            Cmd.Parameters.AddWithValue("@vANYPREDIS", objPatientMedicalDetailBO.ANYPREDIS);
            Cmd.Parameters.AddWithValue("@vPDIAGNOSIS1", objPatientMedicalDetailBO.PDIAGNOSIS1);
            Cmd.Parameters.AddWithValue("@vICD1", objPatientMedicalDetailBO.ICD1);
            Cmd.Parameters.AddWithValue("@vPDIAGNOSIS2", objPatientMedicalDetailBO.PDIAGNOSIS2);
            Cmd.Parameters.AddWithValue("@vICD2", objPatientMedicalDetailBO.ICD2);
            Cmd.Parameters.AddWithValue("@vINVESTIGATION", objPatientMedicalDetailBO.INVESTIGATION);
            Cmd.Parameters.AddWithValue("@vCPTCODE1", objPatientMedicalDetailBO.CPTCODE1);
            Cmd.Parameters.AddWithValue("@vINTENSIVECARE", objPatientMedicalDetailBO.INTENSIVECARE);
            Cmd.Parameters.AddWithValue("@vCPTCODE2", objPatientMedicalDetailBO.CPTCODE2);
            Cmd.Parameters.AddWithValue("@vMEDICALMANGEMENT", objPatientMedicalDetailBO.MEDICALMANGEMENT);
            Cmd.Parameters.AddWithValue("@vCPTCODE3", objPatientMedicalDetailBO.CPTCODE3);
            Cmd.Parameters.AddWithValue("@vSURGICALMANAGEMENT", objPatientMedicalDetailBO.SURGICALMANAGEMENT);
            Cmd.Parameters.AddWithValue("@vCPTCODE4", objPatientMedicalDetailBO.CPTCODE4);
            Cmd.Parameters.AddWithValue("@vPROPOSEDOTHERS", objPatientMedicalDetailBO.PROPOSEDOTHERS);
            Cmd.Parameters.AddWithValue("@vCPTCODE5", objPatientMedicalDetailBO.CPTCODE5);
            Cmd.Parameters.AddWithValue("@vBP", objPatientMedicalDetailBO.BP);
            Cmd.Parameters.AddWithValue("@vCSV", objPatientMedicalDetailBO.CSV);
            Cmd.Parameters.AddWithValue("@vPA", objPatientMedicalDetailBO.PA);
            Cmd.Parameters.AddWithValue("@vRS", objPatientMedicalDetailBO.RS);
            Cmd.Parameters.AddWithValue("@vTREATMENT_TYPE", objPatientMedicalDetailBO.TREATMENT_TYPE);
            Cmd.Parameters.AddWithValue("@vTEMPERATURE", objPatientMedicalDetailBO.TEMPERATURE);

            Cmd.Parameters.AddWithValue("@vHYPERTENSION", objPatientMedicalDetailBO.HYPERTENSION);
            Cmd.Parameters.AddWithValue("@vDIABETICS", objPatientMedicalDetailBO.DIABETICS);
            Cmd.Parameters.AddWithValue("@vCOPD", objPatientMedicalDetailBO.COPD);
            Cmd.Parameters.AddWithValue("@vHEARTDISEASE", objPatientMedicalDetailBO.HEARTDISEASE);
            Cmd.Parameters.AddWithValue("@vASTHMA", objPatientMedicalDetailBO.ASTHMA);
            Cmd.Parameters.AddWithValue("@vSTD", objPatientMedicalDetailBO.STD);

            Cmd.Parameters.AddWithValue("@vPREOTHERS", objPatientMedicalDetailBO.PREOTHERS);
            Cmd.Parameters.AddWithValue("@vCAUSEOFINJURY", objPatientMedicalDetailBO.CAUSEOFINJURY);
            Cmd.Parameters.AddWithValue("@vDATEOFINJURY", objPatientMedicalDetailBO.DATEOFINJURY);
            Cmd.Parameters.AddWithValue("@vFIR", objPatientMedicalDetailBO.FIR);
            Cmd.Parameters.AddWithValue("@vALCOHOL_DRUGS", objPatientMedicalDetailBO.ALCOHOL_DRUGS);
            Cmd.Parameters.AddWithValue("@vG", objPatientMedicalDetailBO.G);
            Cmd.Parameters.AddWithValue("@vP", objPatientMedicalDetailBO.P);
            Cmd.Parameters.AddWithValue("@vL", objPatientMedicalDetailBO.L);
            Cmd.Parameters.AddWithValue("@vA", objPatientMedicalDetailBO.A);
            Cmd.Parameters.AddWithValue("@vLMP", objPatientMedicalDetailBO.LMP);
            Cmd.Parameters.AddWithValue("@vEDD", objPatientMedicalDetailBO.EDD);
            Cmd.Parameters.AddWithValue("@vEXPECTED", objPatientMedicalDetailBO.EXPECTED);

            Cmd.Parameters.AddWithValue("@vADATE", objHospitalDetailsBO.ADATE);
            Cmd.Parameters.AddWithValue("@vDDATE", objHospitalDetailsBO.DDATE);
            if (String.IsNullOrEmpty(objHospitalDetailsBO.FOLLOWUPDATE))
            {
                Cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vFOLLOWUPDATE", objHospitalDetailsBO.FOLLOWUPDATE);
            }
            Cmd.Parameters.AddWithValue("@vROOMTYPE", objHospitalDetailsBO.ROOMTYPE);
            Cmd.Parameters.AddWithValue("@vTREATDOCTOR", objHospitalDetailsBO.TREATDOCTOR);
            Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN ", objHospitalDetailsBO.TREATDOCTOR_DESIGN);
            Cmd.Parameters.AddWithValue("@vHOSPREQUEST", objHospitalDetailsBO.HOSPREQUEST);
            Cmd.Parameters.AddWithValue("@vDOCPHNNO", objHospitalDetailsBO.DOCPHNNO);
            Cmd.Parameters.AddWithValue("@vDURSTAY", objHospitalDetailsBO.DURSTAY);
            Cmd.Parameters.AddWithValue("@vDOCREGNO", objHospitalDetailsBO.PATIENTID);
            Cmd.Parameters.AddWithValue("@vIMPLANTNAME", objHospitalDetailsBO.IMPLANTNAME);
            Cmd.Parameters.AddWithValue("@vROOMRENT", objHospitalDetailsBO.ROOMRENT);
            Cmd.Parameters.AddWithValue("@vDOCFEES", objHospitalDetailsBO.DOCFEES);
            Cmd.Parameters.AddWithValue("@vMEDICINE", objHospitalDetailsBO.MEDICINE);
            Cmd.Parameters.AddWithValue("@vINVCHARGES", objHospitalDetailsBO.INVCHARGES);
            Cmd.Parameters.AddWithValue("@vSEREXPENCIES", objHospitalDetailsBO.SEREXPENCIES);
            Cmd.Parameters.AddWithValue("@vOTHERS", objHospitalDetailsBO.OTHERS);
            if (objHospitalDetailsBO.EXPECTED_DATE_SURGERY.Length > 5)
            {
                Cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", objHospitalDetailsBO.EXPECTED_DATE_SURGERY);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vEXPECTED_DATE_SURGERY", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vCOUNSELING_DOCTOR_REMARKS", objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PRO", objHospitalDetailsBO.PACKAGE_PRO);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE", objHospitalDetailsBO.PACKAGE_RATE);



            Cmd.Parameters.AddWithValue("@vTREATMENTCOST", objHospitalDetailsBO.TREATMENTCOST);
            Cmd.Parameters.AddWithValue("@vTCINWORDS", objHospitalDetailsBO.TCINWORDS);
            Cmd.Parameters.AddWithValue("@vCASESHEET", objHospitalDetailsBO.CASESHEET);
            Cmd.Parameters.AddWithValue("@vHOSPNAME", objHospitalDetailsBO.HOSPNAME);
            Cmd.Parameters.AddWithValue("@vHOSPCLAIMREQ", objHospitalDetailsBO.HOSPCLAIMREQ);
            Cmd.Parameters.AddWithValue("@vHIST_TABLE_SIZE", objHospitalDetailsBO.HIST_TABLE_SIZE);


            Cmd.Parameters.AddWithValue("@vpreauthstatus", objTPADetailsBO.PREAUTHSTATUS);
            Cmd.Parameters.AddWithValue("@vHOSPCODE", objTPADetailsBO.HOSPCODE);
            Cmd.Parameters.AddWithValue("@vCLAIMSTATUS", objTPADetailsBO.CLAIMSTATUS);
            if (IsDouble(objTPADetailsBO.APPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.APPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);
            }

            if (IsDouble(objTPADetailsBO.TOTALAPPAMOUNT))
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", Convert.ToDouble(objTPADetailsBO.TOTALAPPAMOUNT));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOTALAPPAMOUNT", DBNull.Value);
            }

            // Cmd.Parameters.AddWithValue("TOTALAPPAMOUNT", objTPADetailsBO.TOTALAPPAMOUNT);
            if (objPatientInfoDetailsBO.TOKEN_VAL.Trim().Length < 6)
            {
                Cmd.Parameters.AddWithValue("@vTOKENVAL", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTOKENVAL", objPatientInfoDetailsBO.TOKEN_VAL);
            }

            Cmd.Parameters.AddWithValue("@vMEMBCATEGORY", objPPNPatientAdditionalInfoBO.MEMBCATEGORY);
            Cmd.Parameters.AddWithValue("@vEMPCATEGORY", objPPNPatientAdditionalInfoBO.EMPCATEGORY);
            Cmd.Parameters.AddWithValue("@vDISTRICT", objPPNPatientAdditionalInfoBO.DISTRICT);
            Cmd.Parameters.AddWithValue("@vSTATE", objPPNPatientAdditionalInfoBO.STATE);
            Cmd.Parameters.AddWithValue("@vDOCSPECIALITY", objPPNPatientAdditionalInfoBO.DOCSPECIALITY);


            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE2", objPPNPatientAdditionalInfoBO.PACKAGE_RATE2);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE3", objPPNPatientAdditionalInfoBO.PACKAGE_RATE3);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE4", objPPNPatientAdditionalInfoBO.PACKAGE_RATE4);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE5", objPPNPatientAdditionalInfoBO.PACKAGE_RATE5);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE6", objPPNPatientAdditionalInfoBO.PACKAGE_RATE6);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE7", objPPNPatientAdditionalInfoBO.PACKAGE_RATE7);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE8", objPPNPatientAdditionalInfoBO.PACKAGE_RATE8);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE9", objPPNPatientAdditionalInfoBO.PACKAGE_RATE9);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE10", objPPNPatientAdditionalInfoBO.PACKAGE_RATE10);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE11", objPPNPatientAdditionalInfoBO.PACKAGE_RATE11);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE12", objPPNPatientAdditionalInfoBO.PACKAGE_RATE12);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE13", objPPNPatientAdditionalInfoBO.PACKAGE_RATE13);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE14", objPPNPatientAdditionalInfoBO.PACKAGE_RATE14);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE15", objPPNPatientAdditionalInfoBO.PACKAGE_RATE15);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE16", objPPNPatientAdditionalInfoBO.PACKAGE_RATE16);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE17", objPPNPatientAdditionalInfoBO.PACKAGE_RATE17);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE18", objPPNPatientAdditionalInfoBO.PACKAGE_RATE18);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE19", objPPNPatientAdditionalInfoBO.PACKAGE_RATE19);

            Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20);
            Cmd.Parameters.AddWithValue("@vPACKAGE_RATE20", objPPNPatientAdditionalInfoBO.PACKAGE_RATE20);

            Cmd.Parameters.AddWithValue("@vPULSE", objPPNPatientAdditionalInfoBO.PULSE);
            Cmd.Parameters.AddWithValue("@vREFERRER_TYPE", objPPNPatientAdditionalInfoBO.REFERRER_TYPE);
            Cmd.Parameters.AddWithValue("@vREFERRER_REM", objPPNPatientAdditionalInfoBO.REFERRER_REM);
            Cmd.Parameters.AddWithValue("@vCNS", objPPNPatientAdditionalInfoBO.CNS);
            Cmd.Parameters.AddWithValue("@vCONGENT_DISEASE", objPPNPatientAdditionalInfoBO.CONGENT_DISEASE);
            Cmd.Parameters.AddWithValue("@vCONSANG_MARRIAGE", objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE);

            Cmd.Parameters.AddWithValue("@vFAMILYTYPE", objPPNPatientAdditionalInfoBO.FAMILYTYPE);
            Cmd.Parameters.AddWithValue("@vFAMILYCARDTYPE", objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE);

            Cmd.Parameters.AddWithValue("@vPRESENTILLNESSDUETO", objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO);
            Cmd.Parameters.AddWithValue("@vTYPEOFANESTHESIA", objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA);

            Cmd.Parameters.AddWithValue("@vVILLAGE", objPPNPatientAdditionalInfoBO.VILLAGE);
            Cmd.Parameters.AddWithValue("@vSMOKING", objPPNPatientAdditionalInfoBO.SMOKING);
            Cmd.Parameters.AddWithValue("@vEPILEPSY", objPPNPatientAdditionalInfoBO.EPILEPSY);
            Cmd.Parameters.AddWithValue("@vCANCER", objPPNPatientAdditionalInfoBO.CANCER);
            Cmd.Parameters.AddWithValue("@vARTHRITIS", objPPNPatientAdditionalInfoBO.ARTHRITIS);
            if (IsDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDUTYDOC_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vNURSE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.NURSE_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vNURSE_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vICU_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ICU_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vICU_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.SURGEON_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vASSTSURGEON_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vANESTHESIA_CHARGES", DBNull.Value);
            }
            if (IsDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vIMPLANT_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCONSUMABLES_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vDIET_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.DIET_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDIET_CHARGES", DBNull.Value);
            }

            if (IsDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES))
            {
                Cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", Convert.ToDouble(objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vBEDSIDE_CHARGES", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vPREM_RECIEPTNO", objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO);
            Cmd.Parameters.AddWithValue("@vPATIENT_OCCUPATION", objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION);
            Cmd.Parameters.AddWithValue("@vEMP_OCCUPATION", objPPNPatientAdditionalInfoBO.EMP_OCCUPATION);
            if (IsDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME))
            {
                Cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", Convert.ToDouble(objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME));
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vEMP_ANNUALINCOME", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vEMPLOYER_VILLAGE", objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE);
            Cmd.Parameters.AddWithValue("@vEMPLOYER_TALUK", objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK);
            Cmd.Parameters.AddWithValue("@vEMPLOYER_DISTRICT", objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT);
            Cmd.Parameters.AddWithValue("@vPATIENT_PHONE", objPPNPatientAdditionalInfoBO.PATIENT_PHONE);
            Cmd.Parameters.AddWithValue("@vMLC_NONMLC", objPPNPatientAdditionalInfoBO.MLC_NONMLC);
            //Cmd.Parameters.AddWithValue("@vINT_MSG_STATUS" ,objPPNPatientAdditionalInfoBO.INT_MSG_STATUS);
            //Cmd.Parameters.AddWithValue("@vINT_MSG_LASTPOSTEDBY", objPPNPatientAdditionalInfoBO.INT_MSG_LASTPOSTEDBY);

            //Cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);


            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY1", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY1);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY2", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY2);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY3", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY3);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY4", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY4);
            //Cmd.Parameters.AddWithValue("@vPKG_SPECIALITY5", objPPNPatientAdditionalInfoBO.PKG_SPECIALITY5);

            if (objHospitalDetailsBO.DURATION_STAY_ICU == 0)
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ICU", objHospitalDetailsBO.DURATION_STAY_ICU);
            }
            if (objHospitalDetailsBO.DURATION_STAY_ROOM == 0)
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDURATION_STAY_ROOM", objHospitalDetailsBO.DURATION_STAY_ROOM);
            }

            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY1", objHospitalDetailsBO.PKG_CATEGORY1);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY2", objPPNPatientAdditionalInfoBO.PKG_CATEGORY2);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY3", objPPNPatientAdditionalInfoBO.PKG_CATEGORY3);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY4", objPPNPatientAdditionalInfoBO.PKG_CATEGORY4);
            Cmd.Parameters.AddWithValue("@vPKG_CATEGORY5", objPPNPatientAdditionalInfoBO.PKG_CATEGORY5);

            Cmd.Parameters.AddWithValue("@vCommiteAppFile", objHospitalDetailsBO.CommiteAppFile);

            //Added by Nithya on 19/11/2014 - entrolment type
            if (objPatientInfoDetailsBO.ENROLMENTTYPE.Equals(0))
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", DBNull.Value);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vENROLMENTTYPE", objPatientInfoDetailsBO.ENROLMENTTYPE);
            }
            //Added by Karthick Aadhar Card No on 19/01/2015
            Cmd.Parameters.AddWithValue("@vAADHAR_CARD_NO", objPatientInfoDetailsBO.AADHARCARDNO);
            Cmd.Parameters.AddWithValue("@vAADHAARSEEDING", objPatientInfoDetailsBO.AADHAARSEEDING);
            Cmd.Parameters.AddWithValue("@vPMJAYFLAG", objPatientInfoDetailsBO.PMJAYFLAG);
            Cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            Cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);

            if (objPatientMedicalDetailBO.REFNO != null)
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", objPatientMedicalDetailBO.REFNO);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", "SENT");
            }
            else
            {
                Cmd.Parameters.AddWithValue("@REFF_NO", DBNull.Value);
                Cmd.Parameters.AddWithValue("@PREAUTH_DRAFT_STATUS", DBNull.Value);
            }
            Cmd.Parameters.AddWithValue("@vFirstPreAuthSubmit", objPatientInfoDetailsBO.trnEventDate);
            if (objHospitalDetailsBO.TREATDOCTOR2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR2", objHospitalDetailsBO.TREATDOCTOR2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR2", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN2.Trim().Equals("Select"))
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", objHospitalDetailsBO.TREATDOCTOR_DESIGN2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO2", objHospitalDetailsBO.DOCREGNO2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO2", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO2.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO2", objHospitalDetailsBO.DOCPHNNO2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO2", DBNull.Value);
            }

            if (objHospitalDetailsBO.TREATDOCTOR3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR3", objHospitalDetailsBO.TREATDOCTOR3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR3", DBNull.Value);
            }
            if (!objHospitalDetailsBO.TREATDOCTOR_DESIGN3.Trim().Equals("Select"))
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", objHospitalDetailsBO.TREATDOCTOR_DESIGN3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTREATDOCTOR_DESIGN3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCREGNO3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO3", objHospitalDetailsBO.DOCREGNO3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCREGNO3", DBNull.Value);
            }
            if (objHospitalDetailsBO.DOCPHNNO3.Trim().Length >= 3)
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO3", objHospitalDetailsBO.DOCPHNNO3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vDOCPHNNO3", DBNull.Value);
            }

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_SUB_TOTAL", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_FLAG", DBNull.Value);

            if (objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PRO_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC2_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC3_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC4_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC5_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_COUNT", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_COUNT", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC6_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC7_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC8_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC9_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC10_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC11_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC12_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC13_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC14_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC15_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC16_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC17_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC18_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC19_NOOFSTAY_FLAG", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_SUB_TOTAL", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_SUB_TOTAL", DBNull.Value);

            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG.Length > 0)
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_FLAG", objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG);
            else
                Cmd.Parameters.AddWithValue("@vPACKAGE_PROC20_NOOFSTAY_FLAG", DBNull.Value);

            Cmd.Parameters.Add("@REFF_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
            Cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            //conn.Open();
            //txn = conn.BeginTransaction();
            //Cmd.Transaction = txn;
            //Cmd.ExecuteNonQuery();

            //txn.Commit();
            //conn.Close();

            conn1.Open();
            txn = conn1.BeginTransaction();
            try
            {
                Cmd.CommandTimeout = 300;
                Cmd.Transaction = txn;
                Cmd.ExecuteNonQuery();
                txn.Commit();
            }
            catch
            {
                txn.Rollback();
            }
            finally
            {
                conn1.Close();
            }

            if (dtRelRefNo != null)
            {
                if (dtRelRefNo.Rows.Count > 0)
                {
                    InsertEarlierRefno(objPatientMedicalDetailBO.REFNO, "1", dtRelRefNo);
                }
            }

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

    //public void UpdateBrowseDetails(BrowserBO objBrowserBO)
    //{
    //    SqlTransaction txn = null;
    //    SqlCommand Cmd1 = null;
    //    SqlCommand Cmd2 = null;
    //    string sql = "";
    //    try
    //    {
    //        //sql = "Update BROWSER set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=?";
    //        //above line commented & below line added by Nithya on 28/3/2014 - upload video files
    //        sql = "Update BROWSER set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,FILE7=@vfile7,FILE8=@vfile8,FILE9=@vfile9,FILE10=@vfile10,FILE11=@vfile11,FILE12=@vfile12,FILE13=@vfile13,FILE14=@vfile14,FILE15=@vfile15,"
    //            + "FILE16=@vfile16,FILE17=@vfile17,FILE18=@vfile18,FILE19=@vfile19,FILE20=@vfile20,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6,REMARKS7=@vremarks7,REMARKS8=@vremarks8,REMARKS9=@vremarks9,"
    //            + "REMARKS10=@vremarks10,REMARKS11=@vremarks11,REMARKS12=@vremarks12,REMARKS13=@vremarks13,REMARKS14=@vremarks14,REMARKS15=@vremarks15,REMARKS16=@vremarks16,REMARKS17=@vremarks17,REMARKS18=@vremarks18,REMARKS19=@vremarks19,REMARKS20=@vremarks20,FILE21=@vfile21,"
    //            + "FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno";

    //        Cmd1 = new SqlCommand(sql, conn1);
    //        Cmd1.Parameters.AddWithValue("@vfile1", objBrowserBO.FILE1);
    //        Cmd1.Parameters.AddWithValue("@vfile2", objBrowserBO.FILE2);
    //        Cmd1.Parameters.AddWithValue("@vfile3", objBrowserBO.FILE3);
    //        Cmd1.Parameters.AddWithValue("@vfile4", objBrowserBO.FILE4);

    //        Cmd1.Parameters.AddWithValue("@vfile5", objBrowserBO.FILE5);
    //        Cmd1.Parameters.AddWithValue("@vfile6", objBrowserBO.FILE6);
    //        Cmd1.Parameters.AddWithValue("@vfile7", objBrowserBO.FILE7);
    //        Cmd1.Parameters.AddWithValue("@vfile8", objBrowserBO.FILE8);
    //        Cmd1.Parameters.AddWithValue("@vfile9", objBrowserBO.FILE9);
    //        Cmd1.Parameters.AddWithValue("@vfile10", objBrowserBO.FILE10);
    //        Cmd1.Parameters.AddWithValue("@vfile11", objBrowserBO.FILE11);
    //        Cmd1.Parameters.AddWithValue("@vfile12", objBrowserBO.FILE12);
    //        Cmd1.Parameters.AddWithValue("@vfile13", objBrowserBO.FILE13);
    //        Cmd1.Parameters.AddWithValue("@vfile14", objBrowserBO.FILE14);
    //        Cmd1.Parameters.AddWithValue("@vfile15", objBrowserBO.FILE15);
    //        Cmd1.Parameters.AddWithValue("@vfile16", objBrowserBO.FILE16);
    //        Cmd1.Parameters.AddWithValue("@vfile17", objBrowserBO.FILE17);
    //        Cmd1.Parameters.AddWithValue("@vfile18", objBrowserBO.FILE18);
    //        Cmd1.Parameters.AddWithValue("@vfile19", objBrowserBO.FILE19);
    //        Cmd1.Parameters.AddWithValue("@vfile20", objBrowserBO.FILE20);

    //        Cmd1.Parameters.AddWithValue("@vremarks1", objBrowserBO.REMARKS1);
    //        Cmd1.Parameters.AddWithValue("@vremarks2", objBrowserBO.REMARKS2);
    //        Cmd1.Parameters.AddWithValue("@vremarks3", objBrowserBO.REMARKS3);
    //        Cmd1.Parameters.AddWithValue("@vremarks4", objBrowserBO.REMARKS4);

    //        Cmd1.Parameters.AddWithValue("@vremarks5", objBrowserBO.REMARKS5);
    //        Cmd1.Parameters.AddWithValue("@vremarks6", objBrowserBO.REMARKS6);
    //        Cmd1.Parameters.AddWithValue("@vremarks7", objBrowserBO.REMARKS7);
    //        Cmd1.Parameters.AddWithValue("@vremarks8", objBrowserBO.REMARKS8);
    //        Cmd1.Parameters.AddWithValue("@vremarks9", objBrowserBO.REMARKS9);
    //        Cmd1.Parameters.AddWithValue("@vremarks10", objBrowserBO.REMARKS10);
    //        Cmd1.Parameters.AddWithValue("@vremarks11", objBrowserBO.REMARKS11);
    //        Cmd1.Parameters.AddWithValue("@vremarks12", objBrowserBO.REMARKS12);
    //        Cmd1.Parameters.AddWithValue("@vremarks13", objBrowserBO.REMARKS13);
    //        Cmd1.Parameters.AddWithValue("@vremarks14", objBrowserBO.REMARKS14);
    //        Cmd1.Parameters.AddWithValue("@vremarks15", objBrowserBO.REMARKS15);
    //        Cmd1.Parameters.AddWithValue("@vremarks16", objBrowserBO.REMARKS16);
    //        Cmd1.Parameters.AddWithValue("@vremarks17", objBrowserBO.REMARKS17);
    //        Cmd1.Parameters.AddWithValue("@vremarks18", objBrowserBO.REMARKS18);
    //        Cmd1.Parameters.AddWithValue("@vremarks19", objBrowserBO.REMARKS19);
    //        Cmd1.Parameters.AddWithValue("@vremarks20", objBrowserBO.REMARKS20);

    //        //Added by Nithya on 28/3/2014 - upload video files
    //        Cmd1.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
    //        Cmd1.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
    //        Cmd1.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
    //        Cmd1.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
    //        Cmd1.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
    //        Cmd1.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
    //        Cmd1.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
    //        Cmd1.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
    //        Cmd1.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
    //        Cmd1.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
    //        //END

    //        Cmd1.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);
    //        //conn.Open();
    //        //Cmd1.ExecuteNonQuery();
    //        //conn.Close();
    //        //sql = "Update HISTORYTABLE set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=? ";
    //        //above line commented & below line added by Nithya on 28/3/2014 - upload video files
    //        sql = "Update HISTORYTABLE set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,FILE7=@vfile7,FILE8=@vfile8,FILE9=@vfile9,FILE10=@vfile10,FILE11=@vfile11,FILE12=@vfile12,FILE13=@vfile13,FILE14=@vfile14,FILE15=@vfile15,"
    //            + "FILE16=@vfile16,FILE17=@vfile17,FILE18=@vfile18,FILE19=@vfile19,FILE20=@vfile20,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6,REMARKS7=@vremarks7,REMARKS8=@vremarks8,REMARKS9=@vremarks9,"
    //            + "REMARKS10=@vremarks10,REMARKS11=@vremarks11,REMARKS12=@vremarks12,REMARKS13=@vremarks13,REMARKS14=@vremarks14,REMARKS15=@vremarks15,REMARKS16=@vremarks16,REMARKS17=@vremarks17,REMARKS18=@vremarks18,REMARKS19=@vremarks19,REMARKS20=@vremarks20,FILE21=@vfile21,"
    //            + "FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno";


    //        Cmd2 = new SqlCommand(sql, conn1);
    //        Cmd2.Parameters.AddWithValue("@vfile1", objBrowserBO.FILE1);
    //        Cmd2.Parameters.AddWithValue("@vfile2", objBrowserBO.FILE2);
    //        Cmd2.Parameters.AddWithValue("@vfile3", objBrowserBO.FILE3);
    //        Cmd2.Parameters.AddWithValue("@vfile4", objBrowserBO.FILE4);

    //        Cmd2.Parameters.AddWithValue("@vfile5", objBrowserBO.FILE5);
    //        Cmd2.Parameters.AddWithValue("@vfile6", objBrowserBO.FILE6);
    //        Cmd2.Parameters.AddWithValue("@vfile7", objBrowserBO.FILE7);
    //        Cmd2.Parameters.AddWithValue("@vfile8", objBrowserBO.FILE8);
    //        Cmd2.Parameters.AddWithValue("@vfile9", objBrowserBO.FILE9);
    //        Cmd2.Parameters.AddWithValue("@vfile10", objBrowserBO.FILE10);
    //        Cmd2.Parameters.AddWithValue("@vfile11", objBrowserBO.FILE11);
    //        Cmd2.Parameters.AddWithValue("@vfile12", objBrowserBO.FILE12);
    //        Cmd2.Parameters.AddWithValue("@vfile13", objBrowserBO.FILE13);
    //        Cmd2.Parameters.AddWithValue("@vfile14", objBrowserBO.FILE14);
    //        Cmd2.Parameters.AddWithValue("@vfile15", objBrowserBO.FILE15);
    //        Cmd2.Parameters.AddWithValue("@vfile16", objBrowserBO.FILE16);
    //        Cmd2.Parameters.AddWithValue("@vfile17", objBrowserBO.FILE17);
    //        Cmd2.Parameters.AddWithValue("@vfile18", objBrowserBO.FILE18);
    //        Cmd2.Parameters.AddWithValue("@vfile19", objBrowserBO.FILE19);
    //        Cmd2.Parameters.AddWithValue("@vfile20", objBrowserBO.FILE20);

    //        Cmd2.Parameters.AddWithValue("@vremarks1", objBrowserBO.REMARKS1);
    //        Cmd2.Parameters.AddWithValue("@vremarks2", objBrowserBO.REMARKS2);
    //        Cmd2.Parameters.AddWithValue("@vremarks3", objBrowserBO.REMARKS3);
    //        Cmd2.Parameters.AddWithValue("@vremarks4", objBrowserBO.REMARKS4);

    //        Cmd2.Parameters.AddWithValue("@vremarks5", objBrowserBO.REMARKS5);
    //        Cmd2.Parameters.AddWithValue("@vremarks6", objBrowserBO.REMARKS6);
    //        Cmd2.Parameters.AddWithValue("@vremarks7", objBrowserBO.REMARKS7);
    //        Cmd2.Parameters.AddWithValue("@vremarks8", objBrowserBO.REMARKS8);
    //        Cmd2.Parameters.AddWithValue("@vremarks9", objBrowserBO.REMARKS9);
    //        Cmd2.Parameters.AddWithValue("@vremarks10", objBrowserBO.REMARKS10);
    //        Cmd2.Parameters.AddWithValue("@vremarks11", objBrowserBO.REMARKS11);
    //        Cmd2.Parameters.AddWithValue("@vremarks12", objBrowserBO.REMARKS12);
    //        Cmd2.Parameters.AddWithValue("@vremarks13", objBrowserBO.REMARKS13);
    //        Cmd2.Parameters.AddWithValue("@vremarks14", objBrowserBO.REMARKS14);
    //        Cmd2.Parameters.AddWithValue("@vremarks15", objBrowserBO.REMARKS15);
    //        Cmd2.Parameters.AddWithValue("@vremarks16", objBrowserBO.REMARKS16);
    //        Cmd2.Parameters.AddWithValue("@vremarks17", objBrowserBO.REMARKS17);
    //        Cmd2.Parameters.AddWithValue("@vremarks18", objBrowserBO.REMARKS18);
    //        Cmd2.Parameters.AddWithValue("@vremarks19", objBrowserBO.REMARKS19);
    //        Cmd2.Parameters.AddWithValue("@vremarks20", objBrowserBO.REMARKS20);

    //        //Added by Nithya on 28/3/2014 - upload video files
    //        Cmd2.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
    //        Cmd2.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
    //        Cmd2.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
    //        Cmd2.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
    //        Cmd2.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
    //        Cmd2.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
    //        Cmd2.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
    //        Cmd2.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
    //        Cmd2.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
    //        Cmd2.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
    //        //END

    //        Cmd2.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);
    //        //conn.Open();
    //        //Cmd2.ExecuteNonQuery();
    //        //conn.Close();

    //        conn1.Open();
    //        txn = conn1.BeginTransaction();
    //        Cmd1.Transaction = txn;
    //        Cmd2.Transaction = txn;
    //        Cmd1.ExecuteNonQuery();
    //        Cmd2.ExecuteNonQuery();
    //        txn.Commit();
    //        conn1.Close();
    //    }
    //    catch (Exception ex)
    //    {
    //        txn.Rollback();
    //        throw ex;
    //    }

    //    finally
    //    {
    //        if (conn1.State != ConnectionState.Closed)
    //        {
    //            conn1.Close();
    //        }
    //        if (Cmd2 != null) { Cmd2.Dispose(); }
    //        if (Cmd1 != null) { Cmd1.Dispose(); }
    //    }

    //}

    public void UpdateBrowserVideo(BrowserBO objBrowserBO, int historyId)
    {
        //Added by Nithya on 28/3/2014 - upload video files
        SqlCommand InsCmd = null;
        SqlCommand hisCmd = null;
        try
        {
            string FileQuery = "Update BROWSER set FILE21=@vfile21,FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno ";
            InsCmd = new SqlCommand(FileQuery, conn1);

            InsCmd.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
            InsCmd.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
            InsCmd.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
            InsCmd.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
            InsCmd.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
            InsCmd.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
            InsCmd.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
            InsCmd.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
            InsCmd.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
            InsCmd.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
            InsCmd.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);

            conn1.Open();
            InsCmd.ExecuteNonQuery();
            conn1.Close();

            string HistroyQuery = "Update HISTORYTABLE set FILE21=@vfile21,FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno and historyID=@vhistoryID";
            hisCmd = new SqlCommand(HistroyQuery, conn1);

            hisCmd.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
            hisCmd.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
            hisCmd.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
            hisCmd.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
            hisCmd.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
            hisCmd.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
            hisCmd.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
            hisCmd.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
            hisCmd.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
            hisCmd.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
            hisCmd.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);
            hisCmd.Parameters.AddWithValue("@vhistoryID", historyId);

            conn1.Open();
            hisCmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();

            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }


    public DataTable FillReRequestDetails(string HospCode, string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            //string sql = "SELECT a.*,b.*,f.*,c.*,d.*,e.*,c.OTHERS OTHERSHOSP FROM PATIENTINFODETAILS a,PATIENTMEDIDETAIL b,browser f,HOSPDETAILS c,TPADETAILS d LEFT OUTER JOIN PPN_PATADDINFO e ON (d.refno=e.refno) where a.refno=b.refno AND a.refno=c.refno AND a.refno=f.refno AND a.refno=d.refno AND hospcode=? and a.refno =? ";
            string sql = @"SELECT a.*,b.*,f.*,c.*,d.*,e.*,pd.HIS_FILE_NAME,c.OTHERS OTHERSHOSP,CONVERT(varchar(10), a.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH1,CONVERT(varchar(10),a.DATE_OF_BIRTH,103) DATE_OF_BIRTH1,CONVERT(varchar(10),a.DATE_OF_REFERAL,103)DATE_OF_REFERAL1,CONVERT(varchar(10),TOKEN_VAL,103) TOKEN_VAL1,
                        CONVERT(varchar(10),c.EXPECTED_DATE_SURGERY,103)EXPECTED_DATE_SURGERY1, a.REFERRER_ID REFERRER_ID,CONVERT(varchar(10),a.DATE_OF_BIRTH,103)DATE_OF_BIRTH1,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1,pd.ORGIN_RTA,t.*,j.* FROM PATIENTINFODETAILS a left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=a.EnrolmentType left outer join Tbl_PmjayFlag j on j.PmjayFlagID = a.PMJAYFLAG,PATIENTMEDIDETAIL b,browser f,HOSPDETAILS c,PREAUTH_DRAFT pd,TPADETAILS d LEFT OUTER JOIN PPN_PATADDINFO e ON (d.refno=e.refno)  where a.refno=b.refno AND 
                        a.refno=c.refno  and pd.REFNO=a.REFNO AND  a.refno=f.refno AND a.refno=d.refno AND hospcode=@vHospCode and a.refno =@vrefno ";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vHospCode", HospCode);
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

    public DataTable FillBrowseData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "select * from browser where refNo= ?";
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

    public string FillBrowseDetails(string refno, string[] fnArr, TextBox[] fileremarks, int Hid)
    {
        OleDbCommand cmd = null;
        string fileQuery = "";
        DataTable filedt = null;
        try
        {
            filedt = new DataTable();
            filedt = FillBrowseData(refno);
            if (filedt.Rows.Count > 0)
            {
                DataRow filerow = filedt.Rows[0];
                string updateQuery = "Update browser set ";
                string updateHistQuery = "Update HISTORYTABLE set ";

                for (int i = 1; i <= 20; i++)
                {
                    if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                    {
                        fileQuery += filedt.Columns[i].ColumnName + "='" + fnArr[i - 1].ToString() + "'," + filedt.Columns[i + 20].ColumnName + "='" + fileremarks[i - 1].Text.Replace("'", "").Trim() + "',";
                        updateQuery += filedt.Columns[i].ColumnName + "=?," + filedt.Columns[i + 20].ColumnName + "=?,";
                        updateHistQuery += filedt.Columns[i].ColumnName + "=?," + filedt.Columns[i + 20].ColumnName + "=?,";
                    }
                }
                updateQuery = updateQuery.TrimEnd(',');
                updateQuery += " where refNo =? ";

                updateHistQuery = updateHistQuery.TrimEnd(',');
                updateHistQuery += " where refNo =? and HISTORYID=?";

                fileQuery = fileQuery.TrimEnd(',');

                cmd = new OleDbCommand(updateQuery, conn);
                OleDbCommand Histcmd = new OleDbCommand(updateHistQuery, conn);

                for (int i = 1; i <= 20; i++)
                {
                    if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                    {
                        cmd.Parameters.AddWithValue("@vfiles" + i.ToString(), fnArr[i - 1].ToString());
                        cmd.Parameters.AddWithValue("@vremarks" + i.ToString(), fileremarks[i - 1].Text.Trim());

                        Histcmd.Parameters.AddWithValue("@vfiles" + i.ToString(), fnArr[i - 1].ToString());
                        Histcmd.Parameters.AddWithValue("@vremarks" + i.ToString(), fileremarks[i - 1].Text.Trim());
                    }
                }
                cmd.Parameters.AddWithValue("@refno", refno);
                Histcmd.Parameters.AddWithValue("@refno", refno);
                Histcmd.Parameters.AddWithValue("@vHid", Hid);
                conn.Open();
                cmd.ExecuteNonQuery();
                Histcmd.ExecuteNonQuery();
                conn.Close();
            }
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
        return fileQuery;
    }
    #endregion

    #region Hospital
    public DataTable ViewLBApprovalLetter(string refno, string historyId)
    {
        DataTable dt = null;
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            string getTPAresponse = "SELECT TPARESPONSE,TPACODE FROM HISTORYTABLE WHERE REFNO = @vrefno and historyid=@vhistoryId ";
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

    public DataTable FillHistoryGridView(string refno)
    {
        SqlCommand Cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string tpaQuery = "select FD.proc_code,FD.documentlabel  as DocumentType,FD.filepath,FD.remarks,PD.PROCEDURE_DESCRIPTION from FileUploads fd left outer JOIN PACKAGEDESCRIPTION PD" +
                " ON PD.PROCEDURECODE = FD.Proc_Code WHERE fd.refno= @vrefno";
            Cmd = new SqlCommand(tpaQuery, conn1);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            da = new SqlDataAdapter(Cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void CGHSAdmitIntimation(string isexist, string userid, string hid, string refno)
    {
        OleDbCommand Cmd = null;
        string updatequery = "";
        try
        {
            if (isexist.Equals("yes"))
            {
                updatequery = "UPDATE CGHS_PREAUTH_VALID SET ADMT_INTID=?,ADMT_INTTIME=sysdatetime() WHERE REFNO=? AND HID=? ";

            }
            else
            {
                updatequery = "INSERT INTO CGHS_PREAUTH_VALID(ADMT_INTID,ADMT_INTTIME,REFNO,HID) VALUES(?,sysdatetime(),?,? )";
            }

            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("v_VID", userid);
            Cmd.Parameters.AddWithValue("v_REFNO", refno);
            Cmd.Parameters.AddWithValue("v_HID", hid);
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

    public string CancelPreauth(string refno, decimal appamt, string userid, string remarks, string strCancelFiles, string cancellationtype, string tpacode, string jsonPmjay, string tranDate, string jsonPmjayNew)
    {
        string ReferNo = string.Empty;
        SqlCommand cmd = null;
        SqlTransaction txn = null;
        try
        {
            cmd = new SqlCommand("PPN_PREAUTHCANCEL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vAPPAMOUNT", appamt);
            cmd.Parameters.AddWithValue("@vAPPAMTINWORDS", "Zero Only");
            cmd.Parameters.AddWithValue("@vTPARESPONSE", "");
            cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", "CANCEL");
            cmd.Parameters.AddWithValue("@vAPPROVEDBY", userid);
            cmd.Parameters.AddWithValue("@vREMARKS", remarks);
            cmd.Parameters.AddWithValue("@vCANCELFILE", strCancelFiles);                // changed on 24/06/2013 santhosh
            cmd.Parameters.AddWithValue("@vCANCELTYPE", cancellationtype);              // changed on 24/06/2013 santhosh
            //conn.Open();
            //cmd.ExecuteNonQuery();

            cmd.Parameters.AddWithValue("@vTPACODE", tpacode);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);
            cmd.Parameters.AddWithValue("@vFirstPreAuthSubmit", tranDate);
            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();                    // changed on 10/06/2013 santhosh
            txn = conn1.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();

            txn.Commit();
            conn1.Close();

            ReferNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();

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
        }
        return ReferNo;
    }

    public DataTable PreAuthDisplay(string entitycode, string refno)
    {
        SqlDataAdapter da = null;
        SqlCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            string query1 = " SELECT a.*,b.*,c.*,d.*,e.*,(CONVERT(VARCHAR,cast(d.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(d.authorizedtime as DATETIME),100),7))authorizedtime1,(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2,c.OTHERS OTHERSHOSP,d.ROOMRENT ROOMRENT_CAP,d.REMARKS REMARKSP,d.OTHERS OTHERSTPA,CONVERT(varchar(10), a.DATE_REPORTING_NWH ,103) DATE_REPORTING_NWH1,CONVERT(varchar(10), a.DATE_OF_BIRTH ,103) DATE_OF_BIRTH1,CONVERT(varchar(10), a.DATE_OF_REFERAL ,103) DATE_OF_REFERAL1,CONVERT(varchar(10), c.EXPECTED_DATE_SURGERY ,103) EXPECTED_DATE_SURGERY1,convert(varchar(10),FirstPreAuthSubmit,103) + ' ' + RIGHT(convert(varchar,FirstPreAuthSubmit,100),7) FirstPreAuthSubmit1,t.* FROM PATIENTINFODETAILS a left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=a.EnrolmentType,PATIENTMEDIDETAIL b,HOSPDETAILS c,TPADETAILS d LEFT OUTER JOIN PPN_PATADDINFO e ON (d.refno=e.refno) where a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno and a.refno =@vrefno AND HOSPCODE=@ventitycode";

            cmd2 = new SqlCommand(query1, conn1);
            cmd2.Parameters.AddWithValue("@vrefno", refno);
            cmd2.Parameters.AddWithValue("@ventitycode", entitycode);
            da = new SqlDataAdapter(cmd2);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable PreAuthValid(string refno, string histid)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            string query1 = "select * from CGHS_PREAUTH_VALID where REFNO=? AND HID=? ";
            cmd2 = new OleDbCommand(query1, conn);
            cmd2.Parameters.AddWithValue("@vREFNO", refno);
            cmd2.Parameters.AddWithValue("@vHID", histid);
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

    public DataTable PreAuthHistoryData(string refno)
    {
        OleDbDataAdapter histAdaptor = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            string tpaHistoryQuery = "select historyid,refno,hosprequest,tparesponse,preauthstatus ,(CONVERT(VARCHAR,cast(authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(authorizedtime as DATETIME),100),7))authorizedtime,appamount ,(CONVERT(VARCHAR,cast(DATETIME1 as DATETIME),103) +' '+RIGHT(CONVERT(VARCHAR,cast(DATETIME1 as DATETIME),100),7))datetime_new from historytable where refno=? ORDER BY historyid ASC";
            dt = new DataTable();
            cmd2 = new OleDbCommand(tpaHistoryQuery, conn);
            cmd2.Parameters.AddWithValue("@vREFNO", refno);
            histAdaptor = new OleDbDataAdapter(cmd2);
            histAdaptor.Fill(dt);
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
            if (histAdaptor != null)
            {
                histAdaptor.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable PreAuthHistoryDisplay(string refno, string historyid)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            //string HistoryQuery = "SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.authorizedtime as DATETIME),100),7))authorizedtime1,(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2 FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) WHERE a.refno=? AND a.historyid=? ";
            string HistoryQuery = @"SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.authorizedtime as DATETIME),100),7))authorizedtime1,
                                (CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2 ,
                                PD.REFERAL_ID,PD.REFERAL_TYPE,PD.REFERRER_REMARKS,CONVERT(varchar(10),PD.DATE_OF_REFERAL,103) DATE_OF_REFERAL,CONVERT(VARCHAR(10),a.EXPECTED_DATE_SURGERY ,103)EXPECTED_DATE_SURGERY1 ,
                                CONVERT(VARCHAR(10), PD.DATE_REPORTING_NWH,103)DATE_REPORTING_NWH, PD.MARITAL_STATUS,PD.IS_CHILD,CONVERT(VARCHAR(10),PD.DATE_OF_BIRTH,103)DATE_OF_BIRTH ,pd.EnrolmentType,pd.AADHAR_CARD_NO,pd.AadhaarSeeding, t.*  
                                 FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) LEFT OUTER JOIN 
                                PREAUTH_DRAFT PD ON a.REFNO=PD.REFNO left outer join Tbl_EnrolmentType t on t.EnrolmentTypeID=pd.EnrolmentType WHERE a.refno=? AND a.historyid=? ";
            cmd2 = new OleDbCommand(HistoryQuery, conn);
            cmd2.Parameters.AddWithValue("@vrefno", refno);
            cmd2.Parameters.AddWithValue("@vhistoryid", historyid);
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

    public DataTable getLastApprovedPackages(string refno)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            //string HistoryQuery = "SELECT a.*,b.*,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast( a.authorizedtime as DATETIME),100),7))authorizedtime1,(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),103)+' '+RIGHT(CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),100),7))datetime2 FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) WHERE a.refno=? AND a.historyid=? ";
            string HistoryQuery = @"select a.HISTORYID,a.PACKAGE_PRO,b.PACKAGE_PROC2,b.PACKAGE_PROC3,b.PACKAGE_RATE3,b.PACKAGE_PROC4,b.PACKAGE_RATE4,b.PACKAGE_PROC5,
                        B.PACKAGE_RATE5,b.PACKAGE_PROC6,b.PACKAGE_RATE6,b.PACKAGE_PROC7,b.PACKAGE_RATE7,b.PACKAGE_PROC8,b.PACKAGE_RATE8,b.PACKAGE_PROC9,b.PACKAGE_RATE9,b.PACKAGE_PROC10,b.PACKAGE_RATE10,b.PACKAGE_PROC11,b.PACKAGE_RATE11,b.PACKAGE_PROC12,b.PACKAGE_RATE12,
                        b.PACKAGE_PROC13,b.PACKAGE_RATE13,b.PACKAGE_PROC14,b.PACKAGE_RATE14,b.PACKAGE_PROC15,b.PACKAGE_RATE15,b.PACKAGE_PROC16,b.PACKAGE_RATE16,b.PACKAGE_PROC17,b.PACKAGE_RATE17,
                        b.PACKAGE_PROC18,b.PACKAGE_RATE18,b.PACKAGE_PROC19,b.PACKAGE_RATE19,b.PACKAGE_PROC20,b.PACKAGE_RATE20
                    FROM  HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno and a.HISTORYID=b.HID) 
                    LEFT OUTER JOIN PREAUTH_DRAFT PD ON a.REFNO=PD.REFNO  
                    WHERE a.refno=? 
                    AND a.historyid=(select max(HISTORYID) from historytable where TPARESPONSE in ('APPROVED' ,'ENHANCED') and refno=?)";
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

    public string GetApprovalForm(string refno)
    {
        OleDbDataReader odr = null;
        OleDbCommand Cmd = null;
        string TPACode = "";
        try
        {
            string getTPACode = "SELECT TPACODE FROM PATIENTINFODETAILS WHERE REFNO =? ";
            Cmd = new OleDbCommand(getTPACode, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            odr = Cmd.ExecuteReader();
            if (odr.Read())
            {
                TPACode = odr["TPACODE"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return TPACode;
    }

    public DataTable FillHistoryGridView1(string refno, string historyid)
    {
        OleDbCommand Cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //string tpaQuery = "select refno,FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20 from historytable where refno=? and historyid=? ";
            //above line commented & below line added by Nithya on 28/3/2014 - upload video file
            string tpaQuery = "select refno,FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20, FILE21,FILE22,FILE23,FILE24,FILE25,REMARKS21,REMARKS22,REMARKS23,REMARKS24,REMARKS25 from historytable where refno=? and historyid=? ";

            Cmd = new OleDbCommand(tpaQuery, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            Cmd.Parameters.AddWithValue("@vhid", historyid);
            da = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null)
            {
                Cmd.Dispose();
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
    #endregion

    #region Remedinet
    #region HSInbox and History
    public DataTable PreAuthHSDisplay(string refno, string historyid)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd2 = null;
        DataTable dt = null;
        try
        {
            string query1 = " SELECT a.*,convert(varchar(10),convert(date, a.datetime1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.datetime1,101),100),7) datetime2,convert(varchar(10),convert(date, a.authorizedtime ,101),103)+' '+RIGHT(convert(varchar, convert(datetime, a.authorizedtime ,101),100),7) authorizedtime1,b.*,c.CITY,c.POSTCODE  FROM  PATIENTINFODETAILS c,HISTORYTABLE a LEFT OUTER JOIN PPN_PATADDINFO_HIST b ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.refno=c.refno AND a.refno=? AND a.historyid=? ";

            cmd2 = new OleDbCommand(query1, conn);
            cmd2.Parameters.AddWithValue("@vrefno", refno);
            cmd2.Parameters.AddWithValue("@ventitycode", historyid);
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

    public DataTable FillHSGridView(string hospcode, string userName, int ddltpaIndex)
    {
        DataTable dt = null;
        string dateQuery = "";
        string query_main = "";
        OleDbDataAdapter adpt = null;
        try
        {
            query_main = "select  refno,pr_name,hospname,pr_tpa,preauthstatus status,convert(varchar(10),convert(date, datetime1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime1,101),100),7) Adate,TOTALAPPAMOUNT,mailstatus,lastpostedby,tparesponse ,hospcode,tpacode,convert(varchar(10),convert(date, datetime1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime1,101),100),7) dateorder  from  commonview where refno is  Not Null";
            // string hospcode = Txthospcode.Value.Trim();
            //  string userName = txtname.Value.Trim();

            if (userName.Length > 2)
            {
                dateQuery = "";
            }
            else if (hospcode.Length > 2 || ddltpaIndex > 0)
            {
                dateQuery = " AND cast(datetime1 as datetime) > GETDATE() - 30";
            }
            else
            {
                dateQuery = " AND cast(datetime1 as datetime) > GETDATE()- " + inboxsize + "";
            }
            // string datequery = ValidDates();
            string orderquery = " Order By dateorder desc ";

            query_main = query_main + dateQuery + orderquery;
            adpt = new OleDbDataAdapter(query_main, conn);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHSSearchDetail(string hospcode, string userName, string ddltpavalue, string searchQuery, int ddltpaIndex)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string dateQuery = "";
        string filterQuery = "";
        try
        {
            if (userName.Length > 2)
            {
                dateQuery = "";
            }
            else if (hospcode.Length > 2 || ddltpaIndex > 0)
            {
                dateQuery = " AND cast(datetime1 as datetime) > GETDATE() - 30";
            }
            else
            {
                dateQuery = " AND cast(datetime1 as datetime) > GETDATE()- " + inboxsize + "";
            }

            if (userName.Length > 1)
            {
                filterQuery = filterQuery + " AND UPPER(pr_name) LIKE '%'+?+'%'";
            }
            if (hospcode.Length > 2)
            {
                filterQuery = filterQuery + " and hospcode= ? ";
            }
            if (ddltpaIndex > 0)
            {
                filterQuery = filterQuery + " and tpacode= ? ";
            }

            string commonquery = " select  refno,pr_name,hospname,pr_tpa,preauthstatus status,convert(varchar(10),convert(date, datetime1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime1,101),100),7)Adate,TOTALAPPAMOUNT,mailstatus,lastpostedby,tparesponse ,hospcode,tpacode,convert(varchar(10),convert(date, datetime1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, datetime1,101),100),7) dateorder   from  commonview where refno is  Not Null";


            commonquery = commonquery + filterQuery + searchQuery + dateQuery + " Order By dateorder desc ";
            cmd = new OleDbCommand(commonquery, conn);

            if (userName.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vuserName", userName);
            }
            if (hospcode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@vhospcode", hospcode);
            }
            if (ddltpaIndex > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode", ddltpavalue);
            }
            globalDataTable = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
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
        return globalDataTable;
    }

    public DataTable FillHSReportGridView(string refno, string historyid)
    {
        OleDbCommand Cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string tpaQuery = "select FILE1, FILE2, FILE3, FILE4, FILE5, FILE6, FILE7, FILE8, FILE9, FILE10, FILE11, FILE12, FILE13, FILE14, FILE15, FILE16, FILE17, FILE18, FILE19, FILE20, REMARKS1, REMARKS2, REMARKS3, REMARKS4, REMARKS5, REMARKS6, REMARKS7, REMARKS8, REMARKS9, REMARKS10, REMARKS11, REMARKS12, REMARKS13, REMARKS14, REMARKS15, REMARKS16, REMARKS17, REMARKS18, REMARKS19, REMARKS20 from historytable where refno=? and historyid=? ";
            Cmd = new OleDbCommand(tpaQuery, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            Cmd.Parameters.AddWithValue("@vhid", historyid);
            da = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null)
            {
                Cmd.Dispose();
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
    #endregion

    #region AdvancedSearch
    public DataTable FillHSPreAuthSearchGridView(string Hospital, string DdlTPA, string userName, string refno, string status, string calender1, string calender2)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string fromdate = "";
        string tilldate = "";
        try
        {
            dt = new DataTable();
            if (Hospital.Length > 1)
            {
                condition += " AND hospcode=?";
            }
            if (DdlTPA.Length > 1)
            {
                condition += " AND tpacode=?";
            }
            if (status.Length > 1)
            {
                condition += " AND preauthstatus =?";
            }
            if (userName.Length >= 3)
            {
                condition += " and UPPER(pr_name) LIKE '%'+?+'%'";
            }
            if (refno.Length >= 3)
            {
                condition += " and UPPER(refno) LIKE '%'+?+'%'";
            }
            if ((calender1.Length == 10) && (calender2.Length == 10))
            {
                string[] fdateArr = calender1.Split('/');
                string[] tdareArr = calender2.Split('/');

                fromdate = fdateArr[1].ToString() + "/" + fdateArr[0].ToString() + "/" + fdateArr[2].ToString();
                tilldate = tdareArr[1].ToString() + "/" + tdareArr[0].ToString() + "/" + tdareArr[2].ToString();

                dateQuery = @" and CAST(DATETIME1 AS DATE) between  CAST(? as DATE) and CAST(? as DATE) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }

            query_main = "select  refno,pr_name,hospname,pr_tpa,preauthstatus ,convert(varchar(10),convert(date, DATETIME1,101),103)+' '+RIGHT(convert(varchar, convert(datetime, DATETIME1,101),100),7) DATETIME3 ,TOTALAPPAMOUNT,mailstatus,lastpostedby,(CONVERT(VARCHAR,DATETIME1,103)) dateorder  from  commonview where refno is  Not Null " + condition + " " + dateQuery + "";
            cmd = new OleDbCommand(query_main, conn);
            if (Hospital.Length > 1)
            {
                cmd.Parameters.AddWithValue("@hospcode", Hospital);
            }
            if (DdlTPA.Length > 1)
            {
                cmd.Parameters.AddWithValue("@tpacode", DdlTPA);
            }
            if (status.Length > 1)
            {
                cmd.Parameters.AddWithValue("@status", status);
            }
            if (userName.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@userName", userName);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            if ((calender1.Length == 10) && (calender2.Length == 10))
            {
                cmd.Parameters.AddWithValue("@fromparam", fromdate);
                cmd.Parameters.AddWithValue("@tillparam", tilldate);
            }

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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
    #endregion

    #region HSTransactionTrail
    public DataTable FillTransactionTrailGridView(string userName, string hospcode, string tpacode, string viewSearch)
    {
        DataTable globalDataTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string searchQuery = "";
        string datequery = "";
        bool issearch = false;

        try
        {
            if (viewSearch.Equals("true"))
            {
                if (userName.Contains("'"))
                {
                    userName = userName.Replace("'", "''");
                }
                if (userName.Length > 2)
                {
                    issearch = true;
                    searchQuery = @" and UPPER(pr_name) LIKE '%'+?+'%'";
                }
                if (hospcode.Length > 1)
                {
                    issearch = true;
                    searchQuery = searchQuery + @" and hospcode = ?";
                }
                if (tpacode.Length > 1)
                {
                    issearch = true;
                    searchQuery = searchQuery + @" and tpacode = ?";
                }
            }

            if (issearch)
            {
                datequery = " ORDER BY CAST(datetime1 AS DATETIME) DESC";
            }
            else
            {
                datequery = " AND CAST(datetime1 AS DATETIME)>GETDATE()-60 ORDER BY CAST(datetime1 AS DATETIME) DESC";
            }

            query_main = "SELECT 'P' TYPE,refno,pr_name,hospname,hospcode,tpacode,pr_tpa, userid,APPROVEDBY,preauthstatus status FROM commonview  WHERE refno IS NOT NULL ";


            query_main = query_main + searchQuery + datequery;
            cmd = new OleDbCommand(query_main, conn);

            if (viewSearch.Equals("true"))
            {
                if (userName.Length > 2)
                {
                    cmd.Parameters.AddWithValue("@userName", userName);
                }
                if (hospcode.Length > 1)
                {
                    cmd.Parameters.AddWithValue("@hospcode", hospcode);
                }
                if (tpacode.Length > 1)
                {
                    cmd.Parameters.AddWithValue("@tpacode", tpacode);
                }
            }

            globalDataTable = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
        }
        catch (System.Exception ex)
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

    public DataTable FillHsTransactionTrailDetail(string refno)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string query = "SELECT PR_NAME,PR_TPA,HOSPNAME,a.historyid,a.HOSPREQUEST,a.userid,(CONVERT(VARCHAR(25),CAST(a.datetime1 AS DATETIME),103)+' '+CONVERT(VARCHAR,cast(a.datetime1 as DATETIME),108))datetime1,a.TPARESPONSE,a.approvedby,(CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),103) +' '+CONVERT(VARCHAR,cast(a.authorizedtime as DATETIME),108))authorizedtime,a.appamount,b.VID,(CONVERT(VARCHAR,b.VTIME,103)+' '+CONVERT(VARCHAR,b.VTIME,108)) VTIME FROM HISTORYTABLE a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON(a.refno=b.refno AND a.HISTORYID=b.HID) WHERE a.REFNO=? order by a.HISTORYID asc";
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
    #endregion
    #endregion

    public DataTable FillProcessUnprocessPreAuth(String SearchQuery, String SelectQuery, String EntityCode, String TPAZone, String HospitalCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            globalDataTable = new DataTable();
            //string commonquery = "SELECT P.refno,P.pr_name,H.hospname,P.PR_TPAID,P.PR_POLNO,P.PR_MOBILE,EMPLOYEENAME,P.PR_CORP,P.TPAZONE,T.TOTALAPPAMOUNT, TO_CHAR(TO_DATE(T.AUTHORIZEDTIME,'MM/dd/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:AM') AUTHORIZEDTIME,T.CLAIMSTATUS, TO_CHAR(TO_DATE(T.AUTHORIZEDTIME,'MM/dd/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:AM') dateorder1 ,TO_CHAR(TO_DATE(P.datetime,'MM/dd/yyyy HH12:MI:SSAM'),'dd/MM/yyyy HH12:MI:AM') dateorder,T.preauthstatus FROM PATIENTINFODETAILS P, TPADETAILS T,HOSPDETAILS H WHERE P.refno=T.refno AND  P.refno=H.refno   AND P.TPACODE=? ";
            string commonquery = "SELECT P.refno,P.pr_name,H.hospname,P.PR_TPAID,P.PR_POLNO,P.PR_MOBILE,EMPLOYEENAME,P.PR_CORP,P.TPAZONE,floor(T.TOTALAPPAMOUNT)TOTALAPPAMOUNT,convert(varchar(10),convert(date,  T.AUTHORIZEDTIME,101),103)+' '+RIGHT(convert(varchar, convert(datetime,  T.AUTHORIZEDTIME,101),100),7)AUTHORIZEDTIME,T.CLAIMSTATUS, CONVERT(VARCHAR(10),CONVERT(DATETIME,T.AUTHORIZEDTIME,101),103) dateorder1 ,CONVERT(VARCHAR(10),CONVERT(DATETIME,P.datetime1,101),103) dateorder,T.preauthstatus FROM PATIENTINFODETAILS P, TPADETAILS T,HOSPDETAILS H WHERE P.refno=T.refno AND  P.refno=H.refno   AND P.TPACODE=? ";

            if (TPAZone.Length > 0)
            {
                commonquery = commonquery + " AND rtrim(ltrim(P.TPAZONE)) = ? ";
            }
            if (HospitalCode.Length > 0)
            {
                commonquery = commonquery + " AND rtrim(ltrim(T.HOSPCODE)) = ? ";
            }

            commonquery = commonquery + SearchQuery;
            commonquery = commonquery + SelectQuery;

            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("ventitycode", EntityCode);

            if (TPAZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("vTPAZONE", TPAZone);
            }

            if (HospitalCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", HospitalCode);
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

    public DataTable FillSearchPreAuthGridView(String SearchQuery, String UserName, String EntityCode, String TPAZone, String HospitalCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        Int32 Num;

        try
        {
            globalDataTable = new DataTable();
            string commonquery = "SELECT P.refno,P.pr_name,H.hospname,P.PR_TPAID,P.PR_POLNO,P.PR_MOBILE,EMPLOYEENAME,P.PR_CORP,P.TPAZONE,floor(T.TOTALAPPAMOUNT)TOTALAPPAMOUNT,convert(varchar(10),convert(date,  T.AUTHORIZEDTIME,101),103)+' '+RIGHT(convert(varchar, convert(datetime,  T.AUTHORIZEDTIME,101),100),7)AUTHORIZEDTIME,T.CLAIMSTATUS, CONVERT(VARCHAR(10),CONVERT(DATETIME,T.AUTHORIZEDTIME,101),103) dateorder1 ,CONVERT(VARCHAR(10),CONVERT(DATETIME,P.datetime1,101),103) dateorder,T.preauthstatus FROM PATIENTINFODETAILS P, TPADETAILS T,HOSPDETAILS H WHERE P.refno=T.refno AND  P.refno=H.refno   AND P.TPACODE=? ";
            bool isNum = Int32.TryParse(UserName, out Num);

            if (isNum)
            {
                if (UserName.Length > 2)
                {
                    commonquery = commonquery + " AND (P.PR_POLNO LIKE '%'+?+'%' OR P.refno LIKE '%'+? +'%' OR   P.PR_TPAID LIKE '%'+? +'%'  ) ";
                    SearchQuery = "";
                }
            }
            else
            {
                if (UserName.Length > 2)
                {
                    commonquery = commonquery + " AND (LOWER(P.PR_POLNO) LIKE '%'+?+'%' OR LOWER(P.refno) LIKE '%'+? +'%' OR   LOWER(P.PR_TPAID) LIKE '%'+? +'%'  ) ";
                    SearchQuery = "";
                }
            }
            if (TPAZone.Length > 0)
            {
                commonquery = commonquery + " AND rtrim(ltrim(P.TPAZONE)) = ? ";
            }
            if (HospitalCode.Length > 0)
            {
                commonquery = commonquery + " AND rtrim(ltrim(T.HOSPCODE)) = ? ";
            }

            commonquery = commonquery + SearchQuery + "order by AUTHORIZEDTIME";
            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("ventitycode", EntityCode);

            if (UserName.Trim().Length > 2)
            {
                cmd.Parameters.AddWithValue("vPR_POLNO", UserName);
                cmd.Parameters.AddWithValue("vrefno", UserName);
                cmd.Parameters.AddWithValue("vPR_TPAID", UserName);
            }
            if (TPAZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("vTPAZONE", TPAZone);
            }
            if (HospitalCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", HospitalCode);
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

    public DataTable FillPreviousPreAuth(string entitycode, string membid, string cardno)
    {
        //string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            //if ((membid.Length > 3) && (cardno.Length > 3))
            //{
            //    sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,hospname,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7))  PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and (UPPER(pr_tpaid)=? OR UPPER(pr_polno)=? OR UPPER(pr_tpaid)=? OR UPPER(pr_polno)=?) order by CONVERT(VARCHAR,AUTHORIZEDTIME,103) desc";
            //}
            //else if (membid.Length > 3)
            //{
            //    sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,hospname,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME  AS DATETIME),100),7)) PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and ( UPPER(pr_tpaid)=? OR (UPPER(pr_polno)=? ) order by CONVERT(VARCHAR, AUTHORIZEDTIME,103) desc";
            //}
            //else if (cardno.Length > 3)
            //{
            //    sql = "select a.REFNO,PR_NAME,pr_tpaid,pr_polno,hospname,preauthstatus status,(convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar,CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT from patientinfodetails a,tpadetails b,hospdetails c where a.refno=b.refno and a.refno=c.refno and tpacode=? and  (len(pr_tpaid)>=5 OR len(pr_polno)>=5 ) and ( UPPER(pr_tpaid)=? OR UPPER(pr_polno)=? ) order by CONVERT(VARCHAR,AUTHORIZEDTIME,103) desc";
            //}
            //cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("entitycode", entitycode);

            //if ((membid.Length > 3) && (cardno.Length > 3))
            //{
            //    cmd.Parameters.AddWithValue("param1", membid);
            //    cmd.Parameters.AddWithValue("param2", membid);
            //    cmd.Parameters.AddWithValue("param3", cardno);
            //    cmd.Parameters.AddWithValue("param4", cardno);
            //}
            //else if (membid.Length > 3)
            //{
            //    cmd.Parameters.AddWithValue("param1", membid);
            //    cmd.Parameters.AddWithValue("param2", membid);
            //}
            //else if (cardno.Length > 3)
            //{
            //    cmd.Parameters.AddWithValue("param1", cardno);
            //    cmd.Parameters.AddWithValue("param2", cardno);
            //}
            //            string strCardnoQry = @"SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
            //		                            (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
            //		                            ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
            //	                            FROM patientinfodetails a,tpadetails b,hospdetails c 
            //	                            WHERE a.refno=b.refno AND a.refno=c.refno 
            //		                            AND pr_tpaid=?";
            //            string strCardnoQry = @"SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
            //		                            (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
            //		                            ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
            //	                            FROM patientinfodetails a,tpadetails b,hospdetails c 
            //	                            WHERE a.refno=b.refno AND a.refno=c.refno 
            //		                            AND pr_polno=?";
            string strQry = "";
            if (membid.Trim().Length > 3 && cardno.Trim().Length > 3)
            {
                strQry = @"Select *From 
                        (
                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
                                (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
                                ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK)
                            WHERE a.refno=b.refno AND a.refno=c.refno 
                                AND (PR_TPAID_Clean=? or  PR_TPAID_Clean=?)
                            Union 
                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
                                (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
                                ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK)  
                            WHERE a.refno=b.refno AND a.refno=c.refno 
                                AND (PR_POLNO_Clean=? or PR_POLNO_Clean=?)
                            )
                            a
                        Where TPACODE=?
                        ORDER BY PROCESSTIME desc";
            }
            else if (membid.Trim().Length > 3)
            {
                strQry = @"Select *From 
                        (
                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
                                (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
                                ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK) 
                            WHERE a.refno=b.refno AND a.refno=c.refno 
                                AND PR_TPAID_Clean=?
                            Union 
                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
                                (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
                                ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK) 
                            WHERE a.refno=b.refno AND a.refno=c.refno 
                                AND PR_POLNO_Clean=?
                            )
                            a
                        Where TPACODE=?
                        ORDER BY PROCESSTIME desc";
            }
            else
            {
                strQry = @"Select *From 
                            (
	                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
		                            (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
		                            ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
	                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK) 
	                            WHERE a.refno=b.refno AND a.refno=c.refno 
		                            AND PR_TPAID_Clean=?
	                            Union 
	                            SELECT a.REFNO, PR_NAME, pr_tpaid, pr_polno, hospname, preauthstatus status,
		                            (convert(varchar(10),CAST(AUTHORIZEDTIME AS DATETIME),103)+' '+RIGHT(convert(varchar, CAST(AUTHORIZEDTIME AS DATETIME),100),7)) PROCESSTIME,
		                            ISNULL(ROUND(totalappamount,0),0) TOTALAPPAMOUNT,claimstatus,TPACODE
	                            FROM patientinfodetails a WITH (NOLOCK),tpadetails b WITH (NOLOCK),hospdetails c WITH (NOLOCK) 
	                            WHERE a.refno=b.refno AND a.refno=c.refno 
		                            AND PR_POLNO_Clean=?
	                            )
	                            a
                            Where TPACODE=?
                            ORDER BY PROCESSTIME desc";
            }

            cmd = new OleDbCommand(strQry, conn);

            if (membid.Trim().Length > 3 && cardno.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("param2", membid);
                cmd.Parameters.AddWithValue("param3", cardno);
                cmd.Parameters.AddWithValue("param4", membid);
                cmd.Parameters.AddWithValue("param5", cardno);
            }
            else if (membid.Trim().Length > 3)
            {
                cmd.Parameters.AddWithValue("param2", membid);
                cmd.Parameters.AddWithValue("param3", membid);
            }
            else
            {
                cmd.Parameters.AddWithValue("param2", cardno);
                cmd.Parameters.AddWithValue("param3", cardno);
            }
            cmd.Parameters.AddWithValue("entitycode", entitycode);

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

    public DataTable FillHospitalSearchGridView(string tpacode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DateTime todate;
        DateTime fromdate;
        DateTime expecteddateofsurgery;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string alias = "";
        string subquery = "";
        string packagequery = "";
        string surgeryquery = "";
        CultureInfo cul;
        try
        {
            dt = new DataTable();
            todate = new DateTime();
            fromdate = new DateTime();
            expecteddateofsurgery = new DateTime();
            query_main = "";
            alias = "d";
            cul = new CultureInfo("ru-RU");
            if (tpacode.Length > 0)
            {
                condition += " AND d.tpacode=? ";
            }
            if (status.Length > 0)
            {
                condition += " AND d.preauthstatus =?";
            }
            if (username.Length >= 3)
            {
                condition += " AND (UPPER(d.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " AND (UPPER(d.refno)LIKE '%'+ ? +'%')";
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                dateQuery = @" and d.datetime1 between convert(datetime,?,103) and convert(datetime,?,103) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }
            if (calender3.Length > 3)
            {
                subquery = " left outer join HOSPDETAILS h on d.REFNO=h.REFNO";
                surgeryquery = "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
            }
            if (package.Length > 3)
            {
                packagequery = " and d.PACKAGE_PRO =?";
            }

            //query_main = "select  refno,CONVERT(VARCHAR,DATETIME1,103)DATETIME, pr_name,pr_tpa tpaname,preauthstatus status,CONVERT(VARCHAR,AUTHORIZEDTIME,103)AUTHORIZEDTIME,TOTALAPPAMOUNT appamount,CONVERT(VARCHAR,AUTHORIZEDTIME,103) dateorder from " + tablename + " where refno is not null " + condition + " " + dateQuery + " ";
            query_main = "select d.refno,d.pr_name,d.pr_tpa tpaname,CONVERT(VARCHAR,d.datetime1,113)DATETIME,CONVERT(VARCHAR,AUTHORIZEDTIME,103)AUTHORIZEDTIME,d.PREAUTHSTATUS status, d.TOTALAPPAMOUNT appamount,CONVERT(VARCHAR,d.AUTHORIZEDTIME,113) dateorder from " + tablename + " " + alias + subquery + " where d.refno is not null " + condition + " " + packagequery + " " + surgeryquery + " " + dateQuery + " ";
            cmd = new OleDbCommand(query_main, conn);

            if (tpacode.Length > 0)
            {
                cmd.Parameters.AddWithValue("vtpacode", tpacode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }

            if (calender3.Length > 3)
            {
                if (DateTime.TryParse(calender3, cul, DateTimeStyles.None, out expecteddateofsurgery))
                {
                    cmd.Parameters.AddWithValue("vEXPECTED_DATE_SURGERY", expecteddateofsurgery);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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

    public string TPAResponseNew(string entitycode, string authno, string payerremarks, string iscopayment, string copaymenttype, string ddl, string appAmt, string appinwords, string userID, string rrent, string dfee, string others, string main, string totalAmt, string refno, string Dispensary, string AdvisedBy, string Claimno, string FileNo, string ICUCap, string AsstSurgeonCAP, string AnesthesiaCAP, string expenCAP, string medicine, string icharge, string SurgeonChargesCAP, string OTPackageCAP, string DurationCAP, string CopayPercent, string HidAbsValue, string copayremarks, string pisEnable_flag, string polno, string treatmentplan, string roomtype_tpa, string icd10_tpa, string inscomp_code, string cghszone, bool isfound, string strIsPackageBuffer, double COMMTAPPAMOUNT, string userrole, string verifyFirstPreauthSubmit, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string trnDate, string jsonPmjayNew)
    {
        string referNo = string.Empty;
        SqlTransaction ot = null;
        SqlCommand updateCommand = null;
        try
        {
            updateCommand = new SqlCommand("RESPONSE_AT_TPA_NEW", conn1);
            updateCommand.CommandType = CommandType.StoredProcedure;
            string timeNow = DateTime.Now.ToString();

            if (authno.Length > 25)
            {
                authno = authno.Substring(0, 25);
            }

            updateCommand.Parameters.AddWithValue("@vAUTHRIZATIONNO", authno);
            updateCommand.Parameters.AddWithValue("@vtparesponse", ddl);
            updateCommand.Parameters.AddWithValue("@vpreauthstatus", ddl);

            if (IsDouble(appAmt))
                updateCommand.Parameters.AddWithValue("@vAPPAMOUNT", Convert.ToDouble(appAmt));
            else
                updateCommand.Parameters.AddWithValue("@vAPPAMOUNT", DBNull.Value);

            updateCommand.Parameters.AddWithValue("@vAPPAMOUNTWORDS", appinwords);
            updateCommand.Parameters.AddWithValue("@vAPPROVEDBY", userID);

            updateCommand.Parameters.AddWithValue("@vREMARKS", payerremarks);
            updateCommand.Parameters.AddWithValue("@vROOMRENT", rrent);
            updateCommand.Parameters.AddWithValue("@vDOCTORFEE", dfee);
            updateCommand.Parameters.AddWithValue("@vOTHERS", others);
            //updateCommand.Parameters.AddWithValue("UPLOADEDTIME", lbluptime.Text);
            updateCommand.Parameters.AddWithValue("@vAUTHORIZEDTIME", timeNow);
            updateCommand.Parameters.AddWithValue("@vTIMEDIFF", main);

            if (IsDouble(totalAmt))
                updateCommand.Parameters.AddWithValue("@vtotalappamount", Convert.ToDouble(totalAmt));
            else
                updateCommand.Parameters.AddWithValue("@vtotalappamount", DBNull.Value);

            updateCommand.Parameters.AddWithValue("@vRefNo", refno);

            updateCommand.Parameters.AddWithValue("@vDISP_CLINICS", Dispensary);
            updateCommand.Parameters.AddWithValue("@vADVISEDBY", AdvisedBy);
            updateCommand.Parameters.AddWithValue("@vCLAIMNO", Claimno);
            updateCommand.Parameters.AddWithValue("@vTPA_FILENO", FileNo);
            updateCommand.Parameters.AddWithValue("@vICUCAP", ICUCap);

            //new fields
            updateCommand.Parameters.AddWithValue("@vNURSE_CAP", DBNull.Value);
            updateCommand.Parameters.AddWithValue("@vDUTYDOC_CAP", DBNull.Value);

            if (IsDouble(AsstSurgeonCAP))
                updateCommand.Parameters.AddWithValue("@vASSTSURGEON_CAP", Convert.ToDouble(AsstSurgeonCAP));
            else
                updateCommand.Parameters.AddWithValue("@vASSTSURGEON_CAP", DBNull.Value);

            if (IsDouble(AnesthesiaCAP))
                updateCommand.Parameters.AddWithValue("@vANESTHESIA_CAP", Convert.ToDouble(AnesthesiaCAP));
            else
                updateCommand.Parameters.AddWithValue("@vANESTHESIA_CAP", DBNull.Value);

            if (IsDouble(expenCAP))
                updateCommand.Parameters.AddWithValue("@vOT_CAP", Convert.ToDouble(expenCAP));
            else
                updateCommand.Parameters.AddWithValue("@vOT_CAP", DBNull.Value);

            if (IsDouble(medicine))
                updateCommand.Parameters.AddWithValue("@vMEDICINE_CAP", Convert.ToDouble(medicine));
            else
                updateCommand.Parameters.AddWithValue("@vMEDICINE_CAP", DBNull.Value);

            if (IsDouble(icharge))
                updateCommand.Parameters.AddWithValue("@vINVESTIGATION_CAP", Convert.ToDouble(icharge));
            else
                updateCommand.Parameters.AddWithValue("@vINVESTIGATION_CAP", DBNull.Value);

            if (IsDouble(SurgeonChargesCAP))
                updateCommand.Parameters.AddWithValue("@vSURGEON_CAP", Convert.ToDouble(SurgeonChargesCAP));
            else
                updateCommand.Parameters.AddWithValue("@vSURGEON_CAP", DBNull.Value);

            updateCommand.Parameters.AddWithValue("@vBEDSIDE_CAP", DBNull.Value);
            updateCommand.Parameters.AddWithValue("@vCONSUMABLES_CAP", DBNull.Value);
            updateCommand.Parameters.AddWithValue("@vDIET_CAP", DBNull.Value);

            if (IsDouble(OTPackageCAP))
                updateCommand.Parameters.AddWithValue("@vOT_PACKAGECAP", Convert.ToDouble(OTPackageCAP));
            else
                updateCommand.Parameters.AddWithValue("@vOT_PACKAGECAP", DBNull.Value);

            if (IsDouble(DurationCAP))
                updateCommand.Parameters.AddWithValue("@vDUR_STAY_CAP", Convert.ToDouble(DurationCAP));
            else
                updateCommand.Parameters.AddWithValue("@vDUR_STAY_CAP", DBNull.Value);

            updateCommand.Parameters.AddWithValue("@vCOPAYMENT", iscopayment);
            updateCommand.Parameters.AddWithValue("@vCOPAYMENT_TYPE", copaymenttype);

            if (IsDouble(CopayPercent))
                updateCommand.Parameters.AddWithValue("@vCOPAYMENT_PERC", Convert.ToDouble(CopayPercent));
            else
                updateCommand.Parameters.AddWithValue("@vCOPAYMENT_PERC", DBNull.Value);

            if (IsDouble(HidAbsValue))
                updateCommand.Parameters.AddWithValue("@vCOPAYMENT_AMT", Convert.ToDouble(HidAbsValue));
            else
                updateCommand.Parameters.AddWithValue("@vCOPAYMENT_AMT", DBNull.Value);

            updateCommand.Parameters.AddWithValue("@vCOPAYMENT_REMARKS", copayremarks);

            updateCommand.Parameters.AddWithValue("@vpisEnable_flag", pisEnable_flag);
            updateCommand.Parameters.AddWithValue("@vPOLICYNO", polno);
            updateCommand.Parameters.AddWithValue("@vENTITYCODE", entitycode);

            updateCommand.Parameters.AddWithValue("@vTREATMENT_PLAN", treatmentplan);
            updateCommand.Parameters.AddWithValue("@vROOMTYPE_TPA", roomtype_tpa);
            updateCommand.Parameters.AddWithValue("@vICD10_TPA", icd10_tpa);
            updateCommand.Parameters.AddWithValue("@vPR_INSCOMP", inscomp_code);

            updateCommand.Parameters.AddWithValue("@vIsPackageBuffer", strIsPackageBuffer);
            updateCommand.Parameters.AddWithValue("@COMMTAPPAMOUNT", COMMTAPPAMOUNT);

            updateCommand.Parameters.AddWithValue("@USERROLE ", userrole);
            updateCommand.Parameters.AddWithValue("@Verify_FirstPreAuthSubmit", verifyFirstPreauthSubmit);

            updateCommand.Parameters.AddWithValue("@JSON", jsonPmjay);
            updateCommand.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);
            updateCommand.Parameters.AddWithValue("@vPreAuthSubmit ", trnDate);
            updateCommand.Parameters.Add("PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            ot = conn1.BeginTransaction();
            updateCommand.Transaction = ot;
            updateCommand.ExecuteNonQuery();

            if (isfound)
            {
                string zoneupd = "UPDATE PATIENTINFODETAILS SET TPAZONE=@vTPAZONE WHERE refno=@vrefno";
                updateCommand = new SqlCommand(zoneupd, conn1);
                updateCommand.Transaction = ot;
                updateCommand.Parameters.AddWithValue("@vTPAZONE", cghszone);
                updateCommand.Parameters.AddWithValue("@vrefno", refno);
                updateCommand.ExecuteNonQuery();
                string zoneupd1 = "UPDATE HISTORYTABLE SET TPAZONE=@vTPAZONE WHERE refno=@vrefno";
                updateCommand = new SqlCommand(zoneupd1, conn1);
                updateCommand.Transaction = ot;
                updateCommand.Parameters.AddWithValue("vTPAZONE", cghszone);
                updateCommand.Parameters.AddWithValue("vrefno", refno);
                updateCommand.ExecuteNonQuery();
            }

            ot.Commit();

            referNo = updateCommand.Parameters["PMJAY_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception ex)
        {
            ot.Rollback();
            throw ex;
        }
        finally
        {
            if (ot != null) ot.Dispose();
            if (updateCommand != null) updateCommand.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return referNo;
    }

    public DataTable GetPreAuthResponseAmount(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string tparesponseQuery = "select TPARESPONSE,PREAUTHSTATUS,totalappamount,CLAIMSTATUS,APPAMOUNT from tpadetails where refno=@REFNO ";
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


    public DataTable GetPatientName(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string tparesponseQuery = "select PR_NAME from CMCHISTN_TA..PATIENTINFODETAILS  with(nolock)  WHERE Refno = @REFNO ";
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
    public DataTable PreauthLiasonOfficerInfo(string refno, bool IsEmergency)
    {
        DataTable dtTable = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string Query = "";
        try
        {
            if (IsEmergency)
            {
                Query = @"select pd.TPA_CODE,pd.PATIENT_NAME,pd.AGE,CONVERT(VARCHAR(10), pd.DATE_OF_BIRTH,103) DATE_OF_BIRTH,pd.GENDER,pd.FAMILY_HEAD_NAME,pd.PAYER_ZONE,pd.FAMILY_TYPE,pd.FAMILY_CARD_TYPE,pd.FAMILY_CARD_NO,
                        pd.CASTE,pd.RELATION_WITH_HEAD,CONVERT(VARCHAR(10),pd.CARD_ISSUE_DATE,103) CARD_ISSUE_DATE,CONVERT(VARCHAR(10),pd.DATE_REPORTING_NWH,103) DATE_REPORTING_NWH,pd.MARITAL_STATUS,pd.IS_CHILD,pd.MOBILE,
                        PD.EMAIL EMAIL, pd.PATIENT_IP_NO,pd.ADDRESS,pd.PATIENT_VILLAGE,pd.PATIENT_DISTRICT,pd.PATIENT_STATE,pd.PATIENT_COUNTRY,pd.PINCODE,pd.INSURANCE_COMP_CODE,pd.REFERAL_TYPE,CONVERT(VARCHAR(10),
                        pd.DATE_OF_REFERAL,103)DATE_OF_REFERAL,pd.REFERRER_REMARKS,pd.UPLOAD_FILE1,pd.UPLOAD_FILE2,pd.UPLOAD_FILE1_REMARKS,pd.UPLOAD_FILE2_REMARKS,pd.SUBMIT_DATE,pd.CREATED_BY,pd.REFERAL_ID,
                        pd.age_time,pd.PATIENT_TALUK,MT.TPANAME,PD.PR_TPAID, EPD.ADATE,EPD.PDIAGNOSIS1,HIS_FILE_NAME, PD.HCAttendeeId,PD.ATTENDEEHOSP,PD.ATTENDEENAME,PD.ATTENDEEVILAGE,pd.EnrolmentType,e.EnrolmentTypeDesc,e.EnrolementTypeDescDisp,pd.AADHAR_CARD_NO,AADHAARSEEDING,pd.pmjayflag,f.PmjayFlagDesc,f.PmjayFlagDescDisp,pd.TA_URN,pd.ORGIN_RTA from PREAUTH_DRAFT PD LEFT OUTER JOIN MASTERTPA MT ON PD.TPA_CODE=MT.TPACODE left outer join EMERGENCY_PREAUTH_DRAFT EPD on  PD.REFNO=EPD.REFNO left outer join Tbl_EnrolmentType e on e.EnrolmentTypeID=pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG WHERE pd.REFNO=@REFNO";
            }
            else
            {
                Query = @"select TPA_CODE,PATIENT_NAME,AGE,CONVERT(VARCHAR(10), DATE_OF_BIRTH,103) DATE_OF_BIRTH,GENDER,FAMILY_HEAD_NAME,PAYER_ZONE,FAMILY_TYPE,FAMILY_CARD_TYPE,FAMILY_CARD_NO,
                            CASTE,RELATION_WITH_HEAD,CONVERT(VARCHAR(10),CARD_ISSUE_DATE,103) CARD_ISSUE_DATE,CONVERT(VARCHAR(10),DATE_REPORTING_NWH,103) DATE_REPORTING_NWH,MARITAL_STATUS,IS_CHILD,MOBILE,
                            PD.EMAIL EMAIL, PATIENT_IP_NO,ADDRESS,PATIENT_VILLAGE,PATIENT_DISTRICT,PATIENT_STATE,PATIENT_COUNTRY,PINCODE,INSURANCE_COMP_CODE,REFERAL_TYPE,CONVERT(VARCHAR(10),
                            DATE_OF_REFERAL,103)DATE_OF_REFERAL,REFERRER_REMARKS,UPLOAD_FILE1,UPLOAD_FILE2,UPLOAD_FILE1_REMARKS,UPLOAD_FILE2_REMARKS,SUBMIT_DATE,CREATED_BY,REFERAL_ID,
                            age_time,PATIENT_TALUK,MT.TPANAME,PD.PR_TPAID, PD.HCAttendeeId,PD.ATTENDEEHOSP,HIS_FILE_NAME,PD.ATTENDEENAME,PD.ATTENDEEVILAGE,pd.EnrolmentType,e.EnrolmentTypeDesc,e.EnrolementTypeDescDisp,pd.AADHAR_CARD_NO,AADHAARSEEDING,pd.pmjayflag,f.PmjayFlagDesc,f.PmjayFlagDescDisp,pd.TA_URN,pd.ORGIN_RTA from PREAUTH_DRAFT PD LEFT OUTER JOIN MASTERTPA MT ON PD.TPA_CODE=MT.TPACODE left outer join Tbl_EnrolmentType e on e.EnrolmentTypeID=pd.EnrolmentType left outer join Tbl_PmjayFlag f on f.PmjayFlagID = pd.PMJAYFLAG WHERE REFNO=@REFNO ";
            }
            cmd = new SqlCommand(Query, conn1);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            da = new SqlDataAdapter(cmd);
            dtTable = new DataTable();
            da.Fill(dtTable);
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
        return dtTable;
    }

    public void UpdateDischargeDate(string refno, DateTime ExpdateSurgery)
    {
        OleDbCommand InsCmd = null;

        try
        {
            string FileQuery = " UPDATE HOSPDETAILS SET DDATE=? WHERE REFNO=?";
            InsCmd = new OleDbCommand(FileQuery, conn);
            InsCmd.Parameters.AddWithValue("ExpdateSurgery", ExpdateSurgery);
            InsCmd.Parameters.AddWithValue("refno", refno);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void updateUploadMedicalFiles(string refno, string filename)
    {
        OleDbCommand InsCmd = null;
        try
        {
            string FileQuery = " UPDATE BROWSER SET FILE21=? WHERE REFNO=?";
            InsCmd = new OleDbCommand(FileQuery, conn);
            InsCmd.Parameters.AddWithValue("FILE21", filename);
            InsCmd.Parameters.AddWithValue("refno", refno);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public string GetMedicalFileName(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string filename = string.Empty;
        try
        {
            string STRQRY = "SELECT FILE21 from BROWSER WHERE REFNO=? ";
            cmd = new OleDbCommand(STRQRY, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                filename = dt.Rows[0]["FILE21"].ToString();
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
        return filename;
    }

    #region PreAuthFinalDischargeDate

    public void InsertPreauthFinalDischargeDate(string refno, string DischargeDate, string CreatedBy, string userrole)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader dr = null;
        try
        {
            int hid = 0;
            string qry = "select MAX(HID)HID from PREAUTH_FINAL_DISCHARGE_DATE  WHERE REFNO=?";
            Cmd = new OleDbCommand(qry, conn);
            Cmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
            dr = Cmd.ExecuteReader();
            if (dr.Read())
            {
                string HID = Convert.ToString(dr["HID"]);
                if (HID != "" && HID != null)
                    hid = Convert.ToInt16(HID) + 1;
                else
                    hid = 1;

            }
            else
            {
                hid = 1;
            }
            string FileQuery = " INSERT INTO PREAUTH_FINAL_DISCHARGE_DATE(REFNO,HID,DISCHARGE_DATE,CREATED_BY,CREATED_ON)VALUES(?,?,CONVERT(DATETIME,?,103),?,GETDATE())";
            Cmd = new OleDbCommand(FileQuery, conn);
            Cmd.Parameters.AddWithValue("@refno", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            Cmd.Parameters.AddWithValue("@DischargeDate", DischargeDate);
            Cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);
            Cmd.ExecuteNonQuery();

            if (userrole.ToLower().Contains("payercoordinator"))
            {
                string updateqry = "UPDATE HOSPDETAILS SET DDATE_LO=? WHERE REFNO=?";
                Cmd = new OleDbCommand(updateqry, conn);
                Cmd.Parameters.AddWithValue("@DDATE", DischargeDate);
                Cmd.Parameters.AddWithValue("@REFNO", refno);
                Cmd.ExecuteNonQuery();
            }
            else
            {
                string updateqry = "UPDATE HOSPDETAILS SET DDATE=? WHERE  REFNO=?";
                Cmd = new OleDbCommand(updateqry, conn);
                Cmd.Parameters.AddWithValue("@DDATE", DischargeDate);
                Cmd.Parameters.AddWithValue("@REFNO", refno);
                Cmd.ExecuteNonQuery();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (Cmd != null) Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillPreauthFinalDDateGrid(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query = "";
        try
        {
            dt = new DataTable();
            query = "SELECT REFNO,HID,CREATED_BY,CONVERT(varchar(10),discharge_date,103) DISCHARGE_DATE,CONVERT(varchar(10),CREATED_ON,103)+' '+RIGHT(CONVERT(varchar,CREATED_ON,100),7)CREATED_ON from PREAUTH_FINAL_DISCHARGE_DATE  WHERE REFNO=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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

    public DataTable checkOTNotesUploadStatus(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string tparesponseQuery = @"select CLAIMSTATUS,HO.EXPECTED_DATE_SURGERY EXPECTED_DATE_SURGERY,PM.TREATMENT_TYPE TREATMENT_TYPE from TPADETAILS V inner join PATIENTMEDIDETAIL PM
                                        on Pm.REFNO= V.REFNO  inner join HOSPDETAILS HO on Ho.REFNO =v.REFNO  WHERE HO.REFNO=?";
            cmd = new OleDbCommand(tparesponseQuery, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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

    public void InsertUploadOTNotesFile(string refno, int hid, string filename, string createdBy, DateTime createdOn)
    {
        OleDbCommand InsCmd = null;
        try
        {
            string FileQuery = "INSERT INTO PREAUTH_OT_FILES_DETAIL(REFNO,HID,FILE_NAME,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?)";
            InsCmd = new OleDbCommand(FileQuery, conn);
            InsCmd.Parameters.AddWithValue("refno", refno);
            InsCmd.Parameters.AddWithValue("hid", hid);
            InsCmd.Parameters.AddWithValue("filename", filename);
            InsCmd.Parameters.AddWithValue("createdBy", createdBy);
            InsCmd.Parameters.AddWithValue("createdOn", createdOn);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void InsertUploadDischargeNotesFile(string refno, int hid, string filename, string createdBy, DateTime createdOn)
    {
        OleDbCommand InsCmd = null;
        try
        {
            InsCmd = new OleDbCommand("USP_INSERT_DISCHARGE_SUMMARY", conn);
            InsCmd.CommandType = CommandType.StoredProcedure;
            InsCmd.Parameters.AddWithValue("@REFNO", refno);
            InsCmd.Parameters.AddWithValue("@HID", hid);
            InsCmd.Parameters.AddWithValue("@DISCHARG_SUMMARY_FILE", filename);
            InsCmd.Parameters.AddWithValue("@UPDATEDBY", createdBy);

            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetUploadOtNotesData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string Qry = "SELECT HID,FILE_NAME,CREATED_BY,convert(varchar(10),CREATED_ON,103)+' '+RIGHT(convert(varchar, convert(datetime,  CREATED_ON,101),100),7) CREATED_ON FROM PREAUTH_OT_FILES_DETAIL WHERE REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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

    public DataTable GetUploadDischargeNotes(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string Qry = "SELECT HID,DISCHARG_SUMMARY_FILE,UPDATEDBY,convert(varchar(10), UPDATEDON,103)+' '+RIGHT(convert(varchar, convert(datetime,  UPDATEDON,101),100),7) CREATED_ON FROM DISCHARGE_SUMMARY WHERE REFNO=? ORDER BY HID";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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


    public int GetUploadOTNotesMaxHid(string refno)
    {
        int hid = 1;

        OleDbDataReader odr = null;
        OleDbCommand Cmd = null;
        try
        {
            string Qry = "SELECT ISNULL(MAX(HID),0)+1 HID FROM PREAUTH_OT_FILES_DETAIL WHERE REFNO=?";
            Cmd = new OleDbCommand(Qry, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            odr = Cmd.ExecuteReader();
            if (odr.Read())
            {
                hid = Convert.ToInt32(odr["HID"].ToString());
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return hid;
    }

    public int GetUploadDischargeMaxHid(string refno)
    {
        int hid = 1;

        OleDbDataReader odr = null;
        OleDbCommand Cmd = null;
        try
        {
            string Qry = "SELECT ISNULL(MAX(HID),0)+1 HID FROM DISCHARGE_SUMMARY WHERE REFNO=?";
            Cmd = new OleDbCommand(Qry, conn);
            Cmd.Parameters.AddWithValue("@vrefno", refno);
            conn.Open();
            odr = Cmd.ExecuteReader();
            if (odr.Read())
            {
                hid = Convert.ToInt32(odr["HID"].ToString());
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return hid;
    }

    private void InsertEarlierRefno(string refno, string hid, DataTable dtRelRefNo)
    {
        SqlCommand Cmd = null;
        try
        {

            Cmd = new SqlCommand("USP_PREAUTH_RELATED_REFNO", conn1);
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

    public DataTable FillPreauthEarlierRefno(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string Qry = "SELECT REFNO, RELATED_REFNO REL_REFNO FROM PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_1 AND HID=(SELECT MAX(HID) FROM PREAUTH_RELATED_REFNO WHERE REFNO=@REFNO_2)";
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

    private string GetCurrentPreauthHistoryId(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string cur_hid = "";
        try
        {
            string Qry = "SELECT HOSPDETAILS.HIST_TABLE_SIZE FROM dbo.HOSPDETAILS WHERE HOSPDETAILS.REFNO =? ";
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

    public DataTable FillEarlierRelatedPreauthData(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string Qry = @"SELECT PR.RELATED_REFNO REFNO, PD.PR_NAME,PD.PR_TPAID,PD.PR_POLNO,HD.HOSPNAME,TD.PREAUTHSTATUS STATUS,TD.AUTHORIZEDTIME PROCESSTIME,TD.APPAMOUNT TOTALAPPAMOUNT
                          FROM (SELECT * FROM PREAUTH_RELATED_REFNO WHERE REFNO=? AND HID=(SELECT MAX(HID) FROM PREAUTH_RELATED_REFNO WHERE REFNO=?)) PR 
                          LEFT OUTER JOIN PATIENTINFODETAILS PD ON PR.RELATED_REFNO =PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD ON PR.RELATED_REFNO=HD.REFNO 
                          LEFT OUTER JOIN TPADETAILS TD ON PR.RELATED_REFNO=TD.REFNO";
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

    public void UpdatePreauthBrowserHistoryFiles(String updateQuery, String updateHistQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks, string hid)
    {
        SqlCommand cmd = null;
        SqlCommand Histcmd = null;
        try
        {
            DataTable dtFile = GetBrowserDataByRefNo(refNo);
            if (dtFile.Rows.Count > 0)
            {
                //DataRow filerow = dtFile.Rows[0];

                //string updateQuery = "Update browser set ";
                //string updateHistQuery = "Update HISTORYTABLE set ";

                cmd = new SqlCommand(updateQuery, conn1);
                Histcmd = new SqlCommand(updateHistQuery, conn1);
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

                conn1.Open();
                cmd.ExecuteNonQuery();
                Histcmd.ExecuteNonQuery();
                conn1.Close();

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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetMemberPreauthOnlineAccess(string policyno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = @"SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,TOTALAPPAMOUNT,PREAUTHSTATUS,
                           (CONVERT(VARCHAR(10),datetime1,103) +' '+ RIGHT( CONVERT(VARCHAR(10),datetime1,103),7)) DATETIME,
                           (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103) +' '+ RIGHT( CONVERT(VARCHAR(10),AUTHORIZEDTIME,103),7))  AUTHORIZEDTIME,APPROVEDBY 
                           FROM patientinfodetails a, tpadetails b,hospdetails c WHERE a.refno=b.refno and a.refno=c.refno AND UPPER(PR_POLNO)=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpolicyno", policyno);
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

    public Boolean isPayerCoordinatorInfo(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string Qry = "";
        Boolean isPayerCoordinator = false;
        try
        {
            Qry = " SELECT REFNO FROM PREAUTH_DRAFT WHERE REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                isPayerCoordinator = true;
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
            if (cmd != null) { cmd.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }
        return isPayerCoordinator;
    }

    public string CancelPreauthCMO(string refno, decimal appamt, string userid, string remarks, string preauthstatus, string entitycode, string jsonPmjay, string tranDate, string jsonPmjayNew)
    {
        string ReferNo = string.Empty;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("PPN_PREAUTHCANCEL_STAR", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vAPPAMOUNT", appamt);
            cmd.Parameters.AddWithValue("@vAPPAMTINWORDS", "Zero Only");
            cmd.Parameters.AddWithValue("@vTPARESPONSE", "CANCELLED");
            cmd.Parameters.AddWithValue("@vPREAUTHSTATUS", preauthstatus);
            cmd.Parameters.AddWithValue("@vAPPROVEDBY", userid);
            cmd.Parameters.AddWithValue("@vREMARKS", remarks);
            cmd.Parameters.AddWithValue("@vTPACODE", entitycode);
            cmd.Parameters.AddWithValue("@JSON", jsonPmjay);
            cmd.Parameters.AddWithValue("@JSON_NEW", jsonPmjayNew);
            cmd.Parameters.AddWithValue("@vFirstPreAuthSubmit", tranDate);
            cmd.Parameters.Add("@PMJAY_NO_OUTPUT", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;

            conn1.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            ReferNo = cmd.Parameters["@PMJAY_NO_OUTPUT"].Value.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

        return ReferNo;
    }

    public DataTable GetTreatingDoctor(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            //string selectQry = "select a.specialist_name from HOSP_EMPANEL_SPECIALISTS_DETAIL a left outer join HOSPITAL_EMPANELMENT_DATA b on a.REFNO = b.REFNO";
            string selectQry = " select a.specialist_name from HOSP_EMPANEL_SPECIALISTS_DETAIL a left outer join  HOSPITAL_EMPANELMENT_DATA b on a.REFNO = b.REFNO inner join HOSP_EMPANEL_VIRTUAL_ENTITY_CODE d  on d.REFNO=a.REFNO  and b.HID=(SELECT MAX(hid) FROM HOSPITAL_EMPANELMENT_DATA c WHERE c.refno=a.REFNO) and a.HID=b.HID and d.VIRTUAL_ENTITY_CODE=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //cmd.Parameters.AddWithValue("@entityname", entityname);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
        }
        return dt;
    }

    public DataTable fillpackagegridview(string tpacode, string packagename)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        OleDbDataAdapter da = null;
        OleDbDataAdapter da2 = null;
        DataTable dt = null;
        DataTable dt2 = null;
        string procedurecode = "";
        try
        {
            dt = new DataTable();
            dt2 = new DataTable();
            string selectQry = "select PROCEDURECODE from PACKAGEDESCRIPTION where PROCEDURE_DESCRIPTION=? and PAYERCODE=? ";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@PROCEDURE_DESCRIPTION", packagename);
            cmd.Parameters.AddWithValue("@PAYERCODE", tpacode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                procedurecode = dt.Rows[0]["PROCEDURECODE"].ToString();
                string selectQry2 = "select PREOPINVESTIGATION,POSTOPINVESTIGATION from PACKAGE_INVESTIGATIONS_MAP where ENTITYCODE = ? and (UPPER(PROCEDURECODE) like '%' + ? + '%') ";
                cmd2 = new OleDbCommand(selectQry2, conn);
                cmd2.Parameters.AddWithValue("@ENTITYCODE", tpacode);
                cmd2.Parameters.AddWithValue("vprocedurecode", procedurecode);
                da2 = new OleDbDataAdapter(cmd2);
                da2.Fill(dt2);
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
            if (cmd != null) { cmd.Dispose(); }
            if (cmd2 != null) { cmd2.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (da2 != null) { da2.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }
        return dt2;
    }

    public void SavePackagePrePostOperative(string reff_no, string packagename, DataTable dtpackage)
    {
        int HID = 0;
        SqlCommand cmd = null;
        try
        {
            HID = 1;
            cmd = new SqlCommand("PRE_POST_OPERATIVE_PACKAGE_CHARGES", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@PACKAGE_DEATAILS", SqlDbType.Structured);
            param.Value = dtpackage;
            cmd.Parameters.AddWithValue("@REFNO ", reff_no);
            cmd.Parameters.AddWithValue("@HID ", HID);
            cmd.Parameters.AddWithValue("@PROCEDURE_NAME", packagename);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public void SavePackageRerequestPrePostOperative(string reff_no, string hid, string packagename, DataTable dtpackage)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("PRE_POST_OPERATIVE_PACKAGE_CHARGES", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@PACKAGE_DEATAILS", SqlDbType.Structured);
            param.Value = dtpackage;
            cmd.Parameters.AddWithValue("@REFNO ", reff_no);
            cmd.Parameters.AddWithValue("@HID ", hid);
            cmd.Parameters.AddWithValue("@PROCEDURE_NAME", packagename);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable GetPrePostOperativeCharges(string reff_no, string hid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string selectQry = "select * from PACKAGE_PRE_POSTOP_INVESTIGATION where REFNO=? and HID=? ";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", reff_no);
            cmd.Parameters.AddWithValue("@HID", hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetReRequestPrePostOperativeCharges(string reff_no, string hid, string packagename)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string selectQry = "select PREOPINVESTIGATION,POSTOPINVESTIGATION from PACKAGE_PRE_POSTOP_INVESTIGATION where REFNO=? and HID=? and PROCEDURE_NAME=? ";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", reff_no);
            cmd.Parameters.AddWithValue("@HID", hid);
            cmd.Parameters.AddWithValue("@PROCEDURE_NAME", packagename);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable fillcategory(string tpacode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string selectQry = "select CategoryId,CategoryName from PaclageCategoryMaster where EntityCode=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@EntityCode", tpacode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    /*---------------Delibrate Lockin for TN CMCHISTN------------------*/
    #region Lock

    public DataTable CheckLockEnable(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            string Qry = "SELECT EN_PA_LOCK,EN_CL_LOCK FROM PPN_CLAIMLOCK WHERE ENTITYCODE=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public void InsertLockDetails(string refno, string entitycode, string lockedBy, string lockedRemarks, string processtype, string btnType)
    {
        OleDbCommand InsCmd = null;
        string FileQuery = "";
        int LockHid = 0;
        int i = 0;
        try
        {
            LockHid = ChkMaxHid(refno);
            if (LockHid == 0)
            {
                i = 1;
            }
            else
            {
                i = LockHid + 1;
            }

            FileQuery = "INSERT INTO MANAGELOCK(LOCKHID,LOCKENABLE,ENTITYCODE,LOCKEDBY,LOCKEDREMARKS,LOCKEDTIME,CASETYPE,REFNO)VALUES(?,?,?,?,?,SYSDATETIME(),?,?)";

            InsCmd = new OleDbCommand(FileQuery, conn);
            InsCmd.Parameters.AddWithValue("LockHid", i);
            InsCmd.Parameters.AddWithValue("LOCKENABLE", "Y");
            InsCmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            InsCmd.Parameters.AddWithValue("LOCKEDBY", lockedBy);
            InsCmd.Parameters.AddWithValue("LOCKEDREMARKS", lockedRemarks);
            InsCmd.Parameters.AddWithValue("PROCESSTYPE", processtype);
            InsCmd.Parameters.AddWithValue("refno", refno);
            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }


    public void upadteLockDetails(string refno, string UnlockedBy, string UnlockedRemarks)
    {
        OleDbCommand InsCmd = null;
        string FileQuery = "";
        int LockHid = 0;
        int i = 0;
        try
        {
            LockHid = ChkMaxHid(refno);
            FileQuery = "UPDATE MANAGELOCK SET LOCKENABLE=? ,UNLOCKEDBY=?,UNLOCKEDTIME=SYSDATETIME(),UNLOCKEDREMARKS=? where REFNO=? and LOCKHID=?";
            InsCmd = new OleDbCommand(FileQuery, conn);
            InsCmd.Parameters.AddWithValue("LOCKENABLE", "N");
            InsCmd.Parameters.AddWithValue("UNLOCKEDBY", UnlockedBy);
            InsCmd.Parameters.AddWithValue("UNLOCKEDBY", UnlockedRemarks);
            InsCmd.Parameters.AddWithValue("refno", refno);
            InsCmd.Parameters.AddWithValue("LOCKHID", LockHid);
            conn.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public int ChkMaxHid(string refno)
    {
        OleDbCommand cmd = null;
        int hid = 0;
        try
        {
            string Qry = "SELECT isnull(max(LOCKHID),0) LOCKHID FROM MANAGELOCK WHERE REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
            hid = Convert.ToInt16(cmd.ExecuteScalar());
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
        }
        return hid;
    }

    public DataTable CheckLock(string entitycode, string SrchStr, string btnType)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable Dt = null;
        int maxid = 0;
        string condquery = "";
        string Qry = "";
        try
        {
            if (SrchStr.Length > 2)
            {

                condquery += " and  UPPER(REFNO)= ? ";
            }
            if (btnType == "Audit Trail")
            {
                Qry = "select a.*,s.*,CASETYPE,convert(varchar(10),s.LOCKEDTIME,103)+' '+RIGHT(convert(varchar,s.LOCKEDTIME,100),7) LOCKEDTIME1,convert(varchar(10),s.UNLOCKEDTIME,103)+' '+RIGHT(convert(varchar,s.UNLOCKEDTIME,100),7) UNLOCKEDTIME1 from (select REFNO REFNO1,MAX(lockhid)LOCKHID1 from MANAGELOCK group by REFNO )a, (select * from MANAGELOCK) s  where a.REFNO1=s.REFNO and a.LOCKHID1=s.LOCKHID and ENTITYCODE=? order by a.REFNO1 ";
            }
            else
            {
                Qry = "SELECT m.*,convert(varchar(10),m.LOCKEDTIME,103)+' '+RIGHT(convert(varchar,m.LOCKEDTIME,100),7) LOCKEDTIME1,convert(varchar(10),m.UNLOCKEDTIME,103)+' '+RIGHT(convert(varchar,m.UNLOCKEDTIME,100),7) UNLOCKEDTIME1 FROM MANAGELOCK m WHERE ENTITYCODE=? and LOCKENABLE=? " + condquery;
            }
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            if (btnType != "Audit Trail")
            {
                cmd.Parameters.AddWithValue("@LOCKENABLE", "Y");
                if (SrchStr.Length > 2)
                {
                    cmd.Parameters.AddWithValue("@REFNO", SrchStr);
                }
            }

            da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            da.Fill(Dt);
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
            if (da != null) da.Dispose();
        }
        return Dt;
    }

    public DataTable CheckRefNoExists(string Refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable Dt = null;
        int maxid = 0;
        try
        {

            string Qry = "select REFNO,PREAUTHSTATUS,CLAIMSTATUS from TPADETAILS where REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            da.Fill(Dt);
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
            if (da != null) da.Dispose();
        }
        return Dt;
    }
    public DataTable CheckRefNoExistsDC(string Refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable Dt = null;
        int maxid = 0;
        try
        {

            string Qry = "select REFNO,PREAUTHSTATUS,CLAIMSTATUS from OP_TPADETAILS where REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            da.Fill(Dt);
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
            if (da != null) da.Dispose();
        }
        return Dt;
    }

    public DataTable RefNoExists(string Refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        int maxid = 0;
        try
        {
            dt = new DataTable();
            maxid = ChkMaxHid(Refno);
            string Qry = "SELECT REFNO,LOCKEDBY from MANAGELOCK where REFNO=@REFNO AND LOCKENABLE=@LOCKENABLE AND LOCKHID=@LOCKHID ";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            cmd.Parameters.AddWithValue("@LOCKENABLE", "Y");
            cmd.Parameters.AddWithValue("@LOCKHID", maxid);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();

        }
        return dt;
    }

    public DataTable CaseWithHeldExists(string Refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        int maxid = 0;
        try
        {
            dt = new DataTable();
            maxid = ChkMaxHid(Refno);
            string Qry = "SELECT REFNO,LOCKEDBY from MANAGELOCK where REFNO=@REFNO  AND LOCKHID=@LOCKHID ";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            cmd.Parameters.AddWithValue("@LOCKHID", maxid);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();

        }
        return dt;
    }




    public DataTable CaseWithHeldHistory(string Refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string Qry = "SELECT m.*,convert(varchar(10),m.LOCKEDTIME,103)+' '+RIGHT(convert(varchar,m.LOCKEDTIME,100),7) LOCKEDTIME1,convert(varchar(10),m.UNLOCKEDTIME,103)+' '+RIGHT(convert(varchar,m.UNLOCKEDTIME,100),7) UNLOCKEDTIME1 FROM MANAGELOCK m WHERE REFNO=? ORDER BY LOCKEDTIME1 desc";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();

        }
        return dt;
    }

    public string CheckEftFileExists(string Refno)
    {
        OleDbCommand cmd = null;
        string Eftfileid = "";
        try
        {

            string Qry = "select EFTFILEID from PAYER_EFTDATA where REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            conn.Open();
            Eftfileid = Convert.ToString(cmd.ExecuteScalar());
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
        return Eftfileid;
    }
    public string CheckEftFileExistsDC(string Refno)
    {
        OleDbCommand cmd = null;
        string Eftfileid = "";
        try
        {

            string Qry = "select EFTFILEID from OP_PAYER_EFTDATA where REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            conn.Open();
            Eftfileid = Convert.ToString(cmd.ExecuteScalar());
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
        return Eftfileid;
    }
    #endregion

    #region PreAuthfollowUpDetails

    public void InsertPreauthfollowUpDetails(string refno, string DischargeDate, string advice, string CreatedBy)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader dr = null;
        try
        {
            int hid = 0;
            string qry = "select MAX(HID)HID from PREAUTH_FOLLOWUPDETAILS  WHERE REFNO=?";
            Cmd = new OleDbCommand(qry, conn);
            Cmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
            dr = Cmd.ExecuteReader();
            if (dr.Read())
            {
                string HID = Convert.ToString(dr["HID"]);
                if (HID != "" && HID != null)
                    hid = Convert.ToInt16(HID) + 1;
                else
                    hid = 1;

            }
            else
            {
                hid = 1;
            }
            string FileQuery = " INSERT INTO PREAUTH_FOLLOWUPDETAILS(REFNO,HID,FOLLOWUPDATE,FOLLOWUPDETAILS,CREATEDBY,CREATEDON)VALUES(?,?,CONVERT(DATETIME,?,103),?,?,GETDATE())";
            Cmd = new OleDbCommand(FileQuery, conn);
            Cmd.Parameters.AddWithValue("@refno", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            Cmd.Parameters.AddWithValue("@FOLLOWUPDATE", DischargeDate);
            Cmd.Parameters.AddWithValue("@FOLLOWUPDETAILS", advice);
            Cmd.Parameters.AddWithValue("@CREATEDBY", CreatedBy);
            Cmd.ExecuteNonQuery();


        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (Cmd != null) Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable PreauthfollowUpGrid(string refno)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query = "";
        try
        {
            dt = new DataTable();
            query = "SELECT REFNO,HID,CREATEDBY,CONVERT(varchar(10),FOLLOWUPDATE,103)+' '+RIGHT(CONVERT(varchar,FOLLOWUPDATE,100),7)FOLLOWUPDATE,CONVERT(varchar(10),CREATEDON,103)+' '+RIGHT(CONVERT(varchar,CREATEDON,100),7)CREATEDON,FOLLOWUPDETAILS from PREAUTH_FOLLOWUPDETAILS  WHERE REFNO=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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

    #endregion

    #region Senior
    public void UpdateSeniorValidatorDetails(string userid, string valRemarks, string status, string refno, string hid, string cancellationType)
    {
        SqlCommand Cmd = null;
        string updatequery = "";
        try
        {
            updatequery = "UPDATE CGHS_PREAUTH_VALID SET SE_VID=@SE_VID,SE_VTIME=GETDATE(),SE_VREMARKS=@SE_VREMARKS,SE_VSTATUS=@SE_VSTATUS,VCANCELLATIONTYPE=@CANCELLATIONTYPE WHERE REFNO=@REFNO AND HID=@HID";
            Cmd = new SqlCommand(updatequery, conn1);
            Cmd.Parameters.AddWithValue("@SE_VID", userid);
            Cmd.Parameters.AddWithValue("@SE_VREMARKS", valRemarks);
            Cmd.Parameters.AddWithValue("@SE_VSTATUS", status);
            Cmd.Parameters.AddWithValue("@CANCELLATIONTYPE", cancellationType);
            Cmd.Parameters.AddWithValue("@REFNO", refno);
            Cmd.Parameters.AddWithValue("@HID", hid);
            conn1.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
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

    public void UpdateSeniorResponseValidatorDetails(string preauth_status, string userid, string refno, string hid)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string updatequery = "";
        string updatequery1 = "";
        try
        {
            if (preauth_status.Equals("NEED MORE INFO"))
            {
                updatequery = "UPDATE TPADETAILS SET PREAUTHSTATUS=?,TPARESPONSE=?,APPROVEDBY=?,APPAMOUNT=?,APPAMOUNTWORDS=?,AUTHORIZEDTIME=CONVERT(VARCHAR(10), GETDATE(), 101) + ' ' + CONVERT(VARCHAR(10),GETDATE(),108) WHERE REFNO=?";
            }
            else
            {
                updatequery = "UPDATE TPADETAILS SET PREAUTHSTATUS=? WHERE REFNO=?";
            }
            Cmd = new OleDbCommand(updatequery, conn);
            Cmd.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
            if (preauth_status.Equals("NEED MORE INFO"))
            {
                Cmd.Parameters.AddWithValue("@TPARESPONSE", preauth_status);
                Cmd.Parameters.AddWithValue("@APPROVEDBY", userid);
                Cmd.Parameters.AddWithValue("@APPAMOUNT", 0);
                Cmd.Parameters.AddWithValue("@APPAMOUNTWORDS", "Zero Only");
            }

            Cmd.Parameters.AddWithValue("@REFNO", refno);
            conn.Open();
            Cmd.ExecuteNonQuery();
            //conn.Close();
            if (preauth_status.Equals("NEED MORE INFO"))
            {
                updatequery1 = "UPDATE historytable SET PREAUTHSTATUS=?,TPARESPONSE=?,APPROVEDBY=?,AUTHORIZEDTIME=CONVERT(VARCHAR(10), GETDATE(), 101) + ' ' + CONVERT(VARCHAR(10),GETDATE(),108) WHERE REFNO=? AND HISTORYID=?";
            }
            else
            {
                updatequery1 = "UPDATE historytable SET PREAUTHSTATUS=? WHERE REFNO=? AND HISTORYID=?";
            }
            //,TPARESPONSE=? WHERE REFNO=? AND HISTORYID=?";
            Cmd1 = new OleDbCommand(updatequery1, conn);
            Cmd1.Parameters.AddWithValue("@TPARESPONSE", preauth_status);
            if (preauth_status.Equals("NEED MORE INFO"))
            {
                Cmd1.Parameters.AddWithValue("@PREAUTHSTATUS", preauth_status);
                Cmd1.Parameters.AddWithValue("@APPROVEDBY", userid);
                Cmd.Parameters.AddWithValue("@APPAMOUNT", 0);
                Cmd.Parameters.AddWithValue("@APPAMOUNTWORDS", "Zero Only");
            }

            Cmd1.Parameters.AddWithValue("@REFNO", refno);
            Cmd1.Parameters.AddWithValue("@HISTORYID", hid);
            //conn.Open();
            Cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Cmd1 != null) Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
    #endregion

    public DataTable BalanceSumInsuredWithBuffer(string entitycode, string refno, string cardno, string strURN, string PolicyId, string ModuleType, string isMemberEnabled, string userrole)
    {
        SqlCommand Cmd = null;
        SqlDataAdapter Adpt = null;
        SqlCommand Cmd1 = null;
        SqlDataAdapter Adpt1 = null;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        try
        {
            //Added by Nithya on 4/1/2016 - bsi calculation based on setting
            string bsi_setting = string.Empty;
            string CalculateBy = "urn";
            string CalculatePolicyNo = strURN;

            string sql = @"select MASTER_DATA from MASTERTYPEDATA where MASTER_TYPE_CODE='BSIC' and ENTITYCODE='HSPRINT' order by UPDATE_TIME desc";
            Cmd1 = new SqlCommand(sql, conn1);
            Adpt1 = new SqlDataAdapter(Cmd1);
            dt1 = new DataTable();
            Adpt1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                bsi_setting = dt1.Rows[0]["MASTER_DATA"].ToString();
            }

            if (refno.Length > 0 && bsi_setting.Length > 0)
            {
                string[] bsi = bsi_setting.Split(',');
                foreach (string s in bsi)
                {
                    if (refno.StartsWith(s))
                    {
                        if (isMemberEnabled.Equals("Y"))
                        {
                            CalculateBy = "urn";
                            CalculatePolicyNo = strURN;
                            break;
                        }
                        else
                        {
                            CalculateBy = "card";
                            CalculatePolicyNo = cardno;
                            break;
                        }
                    }
                }
            }

            if (CalculatePolicyNo.Trim().Length > 3)
            {
                Cmd = new SqlCommand("Usp_SumInsured_Bilance", conn1);
                Cmd.CommandType = CommandType.StoredProcedure;
                //Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                //Cmd.Parameters.AddWithValue("@Cardno", CalculatePolicyNo);
                Cmd.Parameters.AddWithValue("@refno", refno);
                //Cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                //Cmd.Parameters.AddWithValue("@ModuleType", ModuleType);
                // Cmd.Parameters.AddWithValue("@userrole", userrole);
                Cmd.CommandTimeout = 300;
                Adpt = new SqlDataAdapter(Cmd);
                Adpt.Fill(dt);
            }

            /*if (isMemberEnabled.Equals("Y"))
             {
                 Cmd = new SqlCommand("Usp_SumInsured_PolicyNo_WithBuffer", conn1);
                 Cmd.CommandType = CommandType.StoredProcedure;
                 Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                 Cmd.Parameters.AddWithValue("@Policyno", strURN);
                 Cmd.Parameters.AddWithValue("@refno", refno);
                 Cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                 Cmd.Parameters.AddWithValue("@ModuleType", ModuleType);
                 Cmd.CommandTimeout = 300;
                 Adpt = new SqlDataAdapter(Cmd);
                 Adpt.Fill(dt);
             }
             else
             {
                 if (cardno.Trim().Length > 3)
                 {
                     Cmd = new SqlCommand("Usp_SumInsured_Cardno_WithBuffer", conn1);
                     Cmd.CommandType = CommandType.StoredProcedure;
                     Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                     Cmd.Parameters.AddWithValue("@Cardno", cardno);
                     Cmd.Parameters.AddWithValue("@refno", refno);
                     Cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                     Cmd.Parameters.AddWithValue("@ModuleType", ModuleType);
                     Cmd.CommandTimeout = 300;
                     Adpt = new SqlDataAdapter(Cmd);
                     Adpt.Fill(dt);
                 }
                 else if (strURN.Trim().Length > 3)
                 {
                     Cmd = new SqlCommand("Usp_SumInsured_PolicyNo_WithBuffer", conn1);
                     Cmd.CommandType = CommandType.StoredProcedure;
                     Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                     Cmd.Parameters.AddWithValue("@Policyno", strURN);
                     Cmd.Parameters.AddWithValue("@refno", refno);
                     Cmd.Parameters.AddWithValue("@PolicyId", PolicyId);
                     Cmd.Parameters.AddWithValue("@ModuleType", ModuleType);
                     Cmd.CommandTimeout = 300;
                     Adpt = new SqlDataAdapter(Cmd);
                     Adpt.Fill(dt);
                 }
             }*/
        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Adpt != null) Adpt.Dispose();
            if (Cmd1 != null) Cmd1.Dispose();
            if (Adpt1 != null) Adpt1.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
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
                Qry = @"SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM PATIENTINFODETAILS P
                          INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=?
                          AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') = ?
                          OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') = ? )";
                Cmd = new OleDbCommand(Qry, conn);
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
                Qry = @"SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT FROM PATIENTINFODETAILS P
                            INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=?
                            AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') = ?
                            OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') =?)";

                Cmd1 = new OleDbCommand(Qry, conn);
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

            Qry = @"SELECT ISNULL(P.POLSUM_ASSURED,0)POLSUM_ASSURED FROM PAYER_MEMBPOLICY P INNER JOIN PAYER_MEMBDEMOGRAPHIC D ON P.MEMBERID=D.MEMBERID
                    where D.ENTITYCODE=? and POLICYNO=?";
            Cmd2 = new OleDbCommand(Qry, conn);
            Cmd2.Parameters.AddWithValue("@entitycode", entitycode);
            Cmd2.Parameters.AddWithValue("@URN", strURN);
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



    /*    public string[] DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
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
            try
            {
                string Qry = @"SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0) TOTALAPPAMOUNT FROM PATIENTINFODETAILS P
                              INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=? 
                              AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                              OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%')";
                Cmd = new OleDbCommand(Qry, conn);
                Cmd.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd.Parameters.AddWithValue("@Rcardno1", strRcardno);
                Cmd.Parameters.AddWithValue("@Rcardno2", strRcardno);
                conn.Open();
                odr = Cmd.ExecuteReader();
                if (odr.Read())
                {
                    strSumValue[0] = Convert.ToString(odr["TOTALAPPAMOUNT"].ToString());
                }
                else
                {
                    strSumValue[0] = "0";
                }

                Qry = @"SELECT ISNULL(SUM(T.TOTALAPPAMOUNT),0)TOTALAPPAMOUNT FROM PATIENTINFODETAILS P 
                                INNER JOIN TPADETAILS T ON P.REFNO=T.REFNO WHERE TPACODE=? 
                                AND (REPLACE(REPLACE(REPLACE(REPLACE(PR_TPAID, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%' 
                                OR REPLACE(REPLACE(REPLACE(REPLACE(PR_POLNO, '/',''),'\',''),' ',''),'-','') LIKE '%'+ ? +'%')";

                Cmd1 = new OleDbCommand(Qry, conn);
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

                Qry = @"SELECT ISNULL(P.POLSUM_ASSURED,0)POLSUM_ASSURED FROM PAYER_MEMBPOLICY P INNER JOIN PAYER_MEMBDEMOGRAPHIC D ON P.MEMBERID=D.MEMBERID
                        where D.ENTITYCODE=? and POLICYNO=?";
                Cmd2 = new OleDbCommand(Qry, conn);
                Cmd2.Parameters.AddWithValue("@entitycode", entitycode);
                Cmd2.Parameters.AddWithValue("@URN", strURN);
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
    */

    public DataTable FillSearchGridView(string hospcode, string tablename, string status, string username, string refno, string calender1, string calender2, string calender3, string package)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string query_main = "";
        string dateQuery = "";
        string condition = "";
        string alias = "";
        string subquery = "";
        string packagequery = "";
        string surgeryquery = "";
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        DateTime expecteddateofsurgery;
        try
        {
            todate = new DateTime();
            fromdate = new DateTime();
            expecteddateofsurgery = new DateTime();
            dt = new DataTable();
            query_main = "";
            alias = "d";
            cul = new CultureInfo("ru-RU");
            if (hospcode.Length > 0)
            {
                condition += "AND d.hospcode=?";
            }
            if (status.Length > 0)
            {
                condition += " AND d.preauthstatus =?";
            }
            if (username.Length >= 3)
            {
                condition += " and (UPPER(d.pr_name) LIKE '%'+ ? +'%')";
            }
            if (refno.Length >= 3)
            {
                condition += " and (UPPER(d.refno)LIKE '%' + ? + '%')";
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                dateQuery = @" and convert(datetime,d.datetime1 ,103)  between convert(datetime,?,103) and convert(datetime,?,103) ORDER BY dateorder DESC";
            }
            else
            {
                dateQuery = " ORDER BY dateorder DESC";
            }

            if (calender3.Length > 3)
            {
                subquery = " left outer join HOSPDETAILS h on d.REFNO=h.REFNO";
                //condition += "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
                surgeryquery = "and h.EXPECTED_DATE_SURGERY = convert(datetime,?,103)";
            }
            if (package.Length > 3)
            {
                //condition += " and d.PACKAGE_PRO =?";
                packagequery = " and d.PACKAGE_PRO =?";
            }
            //query_main = "select d.refno,d.pr_name,d.HOSPNAME,CONVERT(VARCHAR,d.datetime1,113)DATETIME,d.PREAUTHSTATUS, d.TOTALAPPAMOUNT,CONVERT(VARCHAR,d.datetime1,113) dateorder from " + tablename + " " + alias + subquery + " where d.refno is not null " + condition + " "  + dateQuery + " ";
            query_main = "select d.refno,d.pr_name,d.HOSPNAME,CONVERT(VARCHAR,d.datetime1,113)DATETIME,d.PREAUTHSTATUS, d.TOTALAPPAMOUNT,CONVERT(VARCHAR,d.datetime1,113) dateorder from " + tablename + " " + alias + subquery + " where d.refno is not null " + condition + " " + packagequery + " " + surgeryquery + " " + dateQuery + " ";
            cmd = new OleDbCommand(query_main, conn);
            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", hospcode);
            }
            if (status.Length > 0)
            {
                cmd.Parameters.AddWithValue("vstatus", status);
            }
            if (username.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vuserName", username);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("vrefno", refno);
            }
            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }
            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("vpackage", package);
            }
            if (calender3.Length > 3)
            {
                if (DateTime.TryParse(calender3, cul, DateTimeStyles.None, out expecteddateofsurgery))
                {
                    cmd.Parameters.AddWithValue("vEXPECTED_DATE_SURGERY", expecteddateofsurgery);
                }
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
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

    //Added By Raj Sharma on 18-10-2013
    //For Committee Approver Amount
    //Get High End Package
    public string getHighEndPackage(string tpacode, string policyID, string refno)
    {
        SqlCommand cmd = null;
        string str = string.Empty;
        try
        {
            string Qry = @"Select pb.ProcedureName From PayerPackageBuffer pb Where pb.EntityCode=pb.EntityCode And pb.EntityCode = @tpacode 
                           And pb.PolicyId=@policyID And IsNull(pb.isEnabled,'1')='1' And ISNULL(IsCommtAppReq,1)=1
                            and (pb.ProcedureName  in (SELECT h.PACKAGE_PRO
                            from Hospdetails H where H.REFNO =@REFNO1)
                            Or pb.ProcedureName in (SELECT P.PACKAGE_PROC2
	                        FROM PPN_PATADDINFO P where P.REFNO =@REFNO2)
                            OR  pb.ProcedureName in (SELECT P.PACKAGE_PROC3
	                        FROM PPN_PATADDINFO P where P.REFNO =@REFNO3)
                            OR  pb.ProcedureName in (SELECT P.PACKAGE_PROC4
	                        FROM PPN_PATADDINFO P where P.REFNO =@REFNO4)
                            OR  pb.ProcedureName in (SELECT P.PACKAGE_PROC5
	                        FROM PPN_PATADDINFO P where P.REFNO =@REFNO5))";
            cmd = new SqlCommand(Qry, conn1);
            cmd.Parameters.AddWithValue("@tpacode", tpacode);
            cmd.Parameters.AddWithValue("@policyID", policyID);
            cmd.Parameters.AddWithValue("@REFNO1", refno);
            cmd.Parameters.AddWithValue("@REFNO2", refno);
            cmd.Parameters.AddWithValue("@REFNO3", refno);
            cmd.Parameters.AddWithValue("@REFNO4", refno);
            cmd.Parameters.AddWithValue("@REFNO5", refno);

            conn1.Open();
            str = (string)cmd.ExecuteScalar();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }

        }
        return str;

    }
    //ENd
    #endregion

    public void Preauth_SaveBy_Validator(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_PREAUTH_SAVEBY_VALIDATOR", conn1);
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

    public void Preauth_SaveBy_Validator_RTA(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist, string hospStatus)
    {
        SqlTransaction txn = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_PREAUTH_SAVEBY_VALIDATOR_RTA", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@valRemarks", valRemarks);
            cmd.Parameters.AddWithValue("@vCancellationType", cancellationType);
            cmd.Parameters.AddWithValue("@preauthStatus", preauthStatus);
            cmd.Parameters.AddWithValue("@isExist", isexist.ToLower());
            cmd.Parameters.AddWithValue("@hospStatus", hospStatus);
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

    public int checkrefvalid(string refno, string Hid2)
    {
        SqlCommand cmd = null;
        int i = 0;
        try
        {
            string sql = "select COUNT(*) from CGHS_PREAUTH_VALID where REFNO=@vrefno and HID=@vHid2";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vHid2", Hid2);
            if (conn1.State == ConnectionState.Closed)
            {
                conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return i;
    }

    public DataTable GetPreAuthHospStatus(string refno, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT HOSPREQUEST from historytable where refno=@vrefno and HISTORYID=@vhid";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vhid", hid);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (Da != null) Da.Dispose();
            if (cmd != null) { cmd.Dispose(); }
        }
        return Dt;
    }

    public DataTable GetPreauth_Documents(string REFNO)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string strQry = string.Empty;

        try
        {
            dt = new DataTable();
            strQry = "SELECT distinct a.REFNO,   x.Files   "
                    + " from PREAUTH_DRAFT a  "
                    + " inner join HOSPDETAILS b on a.REFNO=b.REFNO  "
                    + " inner join browser c on b.REFNO=c.REFNO    "
                    + " CROSS APPLY  "
                    + " (    VALUES "
                    + "         ('File1', FILE1),('File2', FILE2),('File3', FILE3),('File4', FILE4),('File5', FILE5),('File6', FILE6), "
                    + "         ('File7', FILE7),('File8', FILE8),('File9', FILE9),('File10', FILE10),('File11', FILE11),('File12', FILE12), "
                    + "         ('File13', FILE13),('File14', FILE14),('File15', FILE15),('File16', FILE16),('File17', FILE17),('File18', FILE18), "
                    + "         ('File19', FILE19),('File20', FILE20),('File21', FILE21),('File22', FILE22),('File23', FILE23),('File24', FILE24), "
                    + "         ('File25', FILE25),('UPLOAD_FILE1', UPLOAD_FILE1),('UPLOAD_FILE2', UPLOAD_FILE2), "
                    + "         ('CommiteAppFile', CommiteAppFile) "
                    + " ) x (Col, Files) "
                    + " where len(x.Files)>0 and a.REFNO=? "
                    + " order by x.Files";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vRefno", REFNO);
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

    public DataTable GetHospital_IP_Update(string tpaCode, string hospCode, string entryDate)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();

            string strQry = "select af.TPACODE, m.HOSPCODE, '" + entryDate + "'  entrydate, " +
                            "Male,Female, ip.HOSPITAL_IP_ID,NONSCHEME_MALE, NONSCHEME_FEMALE " +
                            "from  masterhospital m  inner join AFFILIATION af on af.HOSPCODE=m.HOSPCODE  " +
                            "left outer join " +
                            " ( " +
                            "   select * from ( " +
                            "	select a.TPACODE,c.HOSPCODE, convert(varchar(10),d.FirstPreAuthSubmit,103) FirstPreAuthSubmitDate,a.PR_SEX " +
                            "	FROM TPADETAILS c " +
                            "	inner join PATIENTINFODETAILS a on a.REFNO=c.REFNO " +
                            "	inner join HOSPDETAILS d on d.REFNO = a.REFNO " +
                            "	where a.TPACODE =@sTPACODE and c.HOSPCODE=@sHOSPCODE " +
                            "	and convert(varchar(10),d.FirstPreAuthSubmit,103) =  @sFirstPreAuthSubmit  " +
                            "	) y PIVOT (count(PR_SEX) FOR PR_SEX IN (MALE,FEMALE))AS s  " +
                            " ) x on x.HOSPCODE=m.HOSPCODE and x.TPACODE=af.TPACODE " +
                            " left outer join  " +
                            "(select ip.HOSPITAL_IP_ID, tpacode, hospcode, NONSCHEME_MALE, NONSCHEME_FEMALE from HOSPITAL_IP_UPDATE ip  " +
                            "	where ip.TPACODE=@nsTPACODE  and ip.HOSPCODE = @nsHOSPCODE " +
                            "	and  convert(varchar(10),hospital_ip_date,103) = @nsFirstPreAuthSubmit ) ip on ip.tpacode = af.TPACODE and ip.hospcode = m.hospcode " +
                            " where af.TPACODE=@TPACODE and m.HOSPCODE=@HOSPCODE";

            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@sTPACODE", tpaCode);
            cmd.Parameters.AddWithValue("@sHOSPCODE", hospCode);
            cmd.Parameters.AddWithValue("@sFirstPreAuthSubmit", entryDate);
            cmd.Parameters.AddWithValue("@nsTPACODE", tpaCode);
            cmd.Parameters.AddWithValue("@nsHOSPCODE", hospCode);
            cmd.Parameters.AddWithValue("@nsFirstPreAuthSubmit", entryDate);
            cmd.Parameters.AddWithValue("@TPACODE", tpaCode);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospCode);


            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string SaveHospital_IP_Update(string HOSPITAL_IP_ID, string HOSPITAL_IP_DATE, string TPACODE, string HOSPCODE, int NONSCHEME_MALE, int NONSCHEME_FEMALE, string SUBMITTED_BY)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HOSPITAL_IP_UPDATE_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (HOSPITAL_IP_ID.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HOSPITAL_IP_ID", HOSPITAL_IP_ID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HOSPITAL_IP_ID", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@HOSPITAL_IP_DATE", HOSPITAL_IP_DATE);
            cmd.Parameters.AddWithValue("@TPACODE", TPACODE);
            cmd.Parameters.AddWithValue("@HOSPCODE", HOSPCODE);
            cmd.Parameters.AddWithValue("@NONSCHEME_MALE", NONSCHEME_MALE);
            cmd.Parameters.AddWithValue("@NONSCHEME_FEMALE", NONSCHEME_FEMALE);
            cmd.Parameters.AddWithValue("@SUBMITTED_BY", SUBMITTED_BY);

            conn1.Open();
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
        return refNo;
    }

    public DataTable GenerateMis_Hospital_IP_Update(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HOSPITAL_IP_UPDATE_MIS", conn1);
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

    public DataTable GetNotifiableDisease(string mode, string tpaCode, string hospCode, string entryDate)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();


            if (mode == "available")
            {
                string strQry = "select R.REPORTID,R.REPORTING_DATE,R.TPACODE,T.TPANAME,R.HOSPCODE,H.HOSPNAME,R.NOTIFIABLE_DISEASE_TYPE_ID,D.MASTER_TYPE_DATA " +
                                " from NOTIFIABLE_DISEASE_REPORT R " +
                                " inner join MASTERHOSPITAL H on H.HOSPCODE=R.HOSPCODE  " +
                                " inner join AFFILIATION A on A.HOSPCODE=R.HOSPCODE and A.TPACODE=R.TPACODE " +
                                " inner join MASTERTPA T on T.TPACODE = R.TPACODE " +
                                " inner join MASTER_TYPE_DATABASE D on D.MASTER_TYPE_DATA_ID = R.NOTIFIABLE_DISEASE_TYPE_ID and D.MASTER_TYPE_ID = 'HND'  " +
                                " where R.AVAILABLE=1 and R.TPACODE=@vTPACODE and R.HOSPCODE=@vHOSPCODE and " +
                                " CONVERT(varchar(10),R.REPORTING_DATE,103)=@vREPORTDATE";

                cmd = new SqlCommand(strQry, conn1);
                cmd.Parameters.AddWithValue("@vTPACODE", tpaCode);
                cmd.Parameters.AddWithValue("@vHOSPCODE", hospCode);
                cmd.Parameters.AddWithValue("@vREPORTDATE", entryDate);
            }
            else
            {

                string strQry = "SELECT  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA,B.AVAILABLE,patientCount = (select COUNT(*) from  NOTIFIABLE_DISEASE_PATIENT p where p.reportid=b.reportid) " +
                                " FROM MASTER_TYPE_DATABASE A   " +
                                " LEFT JOIN ( SELECT * FROM  NOTIFIABLE_DISEASE_REPORT WHERE TPACODE=@vTPACODE and HOSPCODE=@vHOSPCODE and CONVERT(Varchar(10), REPORTING_DATE,103)=@vREPORTDATE) B  " +
                                " ON A.MASTER_TYPE_DATA_ID=B.NOTIFIABLE_DISEASE_TYPE_ID WHERE A.MASTER_TYPE_ID = 'HND'  " +
                                " AND A.ENTITY_TYPE='H' AND A.ENTITY_CODE=@TPACODE";

                cmd = new SqlCommand(strQry, conn1);
                cmd.Parameters.AddWithValue("@vTPACODE", tpaCode);
                cmd.Parameters.AddWithValue("@vHOSPCODE", hospCode);
                cmd.Parameters.AddWithValue("@vREPORTDATE", entryDate);
                cmd.Parameters.AddWithValue("@TPACODE", tpaCode);
            }


            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string SaveNotifiable_Disease_Report(string TPACODE, string HOSPCODE, string REPORT_DATE, string available, string REPORTING_BY, DataTable dtDisease)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_NOTIFIABLE_DISEASE_REPORT_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TPACODE", TPACODE);
            cmd.Parameters.AddWithValue("@HOSPCODE", HOSPCODE);
            cmd.Parameters.AddWithValue("@REPORTING_DATE", REPORT_DATE);
            cmd.Parameters.AddWithValue("@AVAILABLE", available);
            cmd.Parameters.AddWithValue("@REPORTING_BY", REPORTING_BY);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_NOTIFIABLE_DISEASE", SqlDbType.Structured);
            param1.Value = dtDisease;

            conn1.Open();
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
        return refNo;
    }

    public string SaveNotifiable_Disease_Patient(NotifiableDiseasePatientBO objNDPatientBO, string refnoPrefix)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_NOTIFIABLE_DISEASE_PATIENT_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", objNDPatientBO.REFNO);
            cmd.Parameters.AddWithValue("@vREPORTID", objNDPatientBO.REPORTID);
            cmd.Parameters.AddWithValue("@PR_TPAID", objNDPatientBO.PR_TPAID);
            cmd.Parameters.AddWithValue("@FAMILY_CARD_NO", objNDPatientBO.FAMILY_CARD_NO);

            if (objNDPatientBO.AADHAR_CARD_NO.Length > 3)
            {
                cmd.Parameters.AddWithValue("@AADHAR_CARD_NO", objNDPatientBO.AADHAR_CARD_NO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@AADHAR_CARD_NO", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@PAYER_ZONE", objNDPatientBO.PAYER_ZONE);

            if (objNDPatientBO.FAMILY_CARD_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILY_CARD_TYPE", objNDPatientBO.FAMILY_CARD_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_CARD_TYPE", DBNull.Value);
            }

            if (objNDPatientBO.FAMILY_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILY_TYPE", objNDPatientBO.FAMILY_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_TYPE", DBNull.Value);
            }


            if (objNDPatientBO.ENROLMENTTYPE > 0)
            {
                cmd.Parameters.AddWithValue("@ENROLMENTTYPE", objNDPatientBO.ENROLMENTTYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ENROLMENTTYPE", DBNull.Value);
            }

            if (objNDPatientBO.FAMILY_HEAD_NAME.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILY_HEAD_NAME", objNDPatientBO.FAMILY_HEAD_NAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_HEAD_NAME", DBNull.Value);
            }

            if (objNDPatientBO.PATIENT_VILLAGE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_VILLAGE", objNDPatientBO.PATIENT_VILLAGE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_VILLAGE", DBNull.Value);
            }

            if (objNDPatientBO.PATIENT_TALUK.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_TALUK", objNDPatientBO.PATIENT_TALUK);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_TALUK", DBNull.Value);
            }

            if (objNDPatientBO.PATIENT_DISTRICT.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_DISTRICT", objNDPatientBO.PATIENT_DISTRICT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_DISTRICT", DBNull.Value);
            }

            if (objNDPatientBO.PATIENT_STATE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_STATE", objNDPatientBO.PATIENT_STATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_STATE", DBNull.Value);
            }

            if (objNDPatientBO.PATIENT_COUNTRY.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_COUNTRY", objNDPatientBO.PATIENT_COUNTRY);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_COUNTRY", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@PINCODE", objNDPatientBO.PINCODE);
            cmd.Parameters.AddWithValue("@ADDRESS", objNDPatientBO.ADDRESS);
            cmd.Parameters.AddWithValue("@PATIENT_NAME", objNDPatientBO.PATIENT_NAME);

            if (objNDPatientBO.FATHER_NAME.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FATHER_NAME", objNDPatientBO.FATHER_NAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FATHER_NAME", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@AGE", objNDPatientBO.AGE);
            cmd.Parameters.AddWithValue("@AGE_TIME", objNDPatientBO.AGE_TIME);

            if (objNDPatientBO.DATE_OF_BIRTH.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", objNDPatientBO.DATE_OF_BIRTH);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@GENDER", objNDPatientBO.GENDER);
            cmd.Parameters.AddWithValue("@CASTE", objNDPatientBO.CASTE);
            cmd.Parameters.AddWithValue("@RELATION_WITH_HEAD", objNDPatientBO.RELATION_WITH_HEAD);

            if (objNDPatientBO.MARITAL_STATUS.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MARITAL_STATUS", objNDPatientBO.MARITAL_STATUS);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MARITAL_STATUS", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@IS_CHILD", objNDPatientBO.IS_CHILD);
            cmd.Parameters.AddWithValue("@MOBILE", objNDPatientBO.MOBILE);
            cmd.Parameters.AddWithValue("@EMAIL", objNDPatientBO.EMAIL);

            if (objNDPatientBO.REMARKS.Length > 3)
            {
                cmd.Parameters.AddWithValue("@REMARKS", objNDPatientBO.REMARKS);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REMARKS", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@CLINICALDIAGNOSIS", objNDPatientBO.CLINICALDIAGNOSIS);
            cmd.Parameters.AddWithValue("@LABINVESTIGATIONS", objNDPatientBO.LABINVESTIGATIONS);
            cmd.Parameters.AddWithValue("@FINALDIAGNOSIS", objNDPatientBO.FINALDIAGNOSIS);

            if (objNDPatientBO.DOA.Length == 10)
            {
                cmd.Parameters.AddWithValue("@DOA", objNDPatientBO.DOA);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DOA", DBNull.Value);
            }

            if (objNDPatientBO.DOD.Length == 10)
            {
                cmd.Parameters.AddWithValue("@DOD", objNDPatientBO.DOD);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DOD", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@CONDITIONATDISCHARGE", objNDPatientBO.CONDITIONATDISCHARGE);

            cmd.Parameters.AddWithValue("@SUBMITTED_BY", objNDPatientBO.SUBMITTED_BY);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoPrefix);

            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();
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
        return refNo;
    }

    public void SaveNotifiable_DiseaseDraftFiles(NotifiableDiseasePatientBO objNDPBO, string refno)
    {
        OleDbCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE NOTIFIABLE_DISEASE_PATIENT SET UPLOAD_FILE1=?,UPLOAD_FILE2 =?,UPLOAD_FILE3 =?,UPLOAD_FILE4 =?,UPLOAD_FILE5 =?,UPLOAD_FILE1_REMARKS=?,UPLOAD_FILE2_REMARKS=?,UPLOAD_FILE3_REMARKS=?,UPLOAD_FILE4_REMARKS=?,UPLOAD_FILE5_REMARKS=? WHERE REFNO=? and HISTORYID =(select MAX(x.historyId) from NOTIFIABLE_DISEASE_PATIENT x where x.REFNO=NOTIFIABLE_DISEASE_PATIENT.REFNO)";
            Cmd = new OleDbCommand(SaveFilequery, conn);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objNDPBO.UPLOAD_FILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objNDPBO.UPLOAD_FILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3", objNDPBO.UPLOAD_FILE3);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4", objNDPBO.UPLOAD_FILE4);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5", objNDPBO.UPLOAD_FILE5);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objNDPBO.UPLOAD_FILE1_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objNDPBO.UPLOAD_FILE2_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3_REMARKS", objNDPBO.UPLOAD_FILE3_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4_REMARKS", objNDPBO.UPLOAD_FILE4_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5_REMARKS", objNDPBO.UPLOAD_FILE5_REMARKS);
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

    public DataTable GetNotifiableDiseasePatient(string tpaCode, string hospCode, string reportDate)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();

            string strQry = "select M.MASTER_TYPE_DATA,P.REFNO,P.HISTORYID,P.PATIENT_NAME,P.SUBMITTED_BY,P.SUBMITTED_DATE, " +
                            "convert(varchar(10),convert(date,P.SUBMITTED_DATE,101),103)+' '+RIGHT(convert(varchar, convert(datetime, P.SUBMITTED_DATE,101),100),7) SUBMITTED_DATE1 " +
                            "from NOTIFIABLE_DISEASE_REPORT R " +
                            "inner join NOTIFIABLE_DISEASE_PATIENT P on p.REPORTID = r.REPORTID " +
                            "inner join MASTER_TYPE_DATABASE M on M.MASTER_TYPE_DATA_ID = r.NOTIFIABLE_DISEASE_TYPE_ID " +
                            "where R.TPACODE=@tpaCode and R.HOSPCODE=@hospCode and convert(varchar(10),R.REPORTING_DATE,103)=@reportDate";

            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@tpaCode", tpaCode);
            cmd.Parameters.AddWithValue("@hospCode", hospCode);
            cmd.Parameters.AddWithValue("@reportDate", reportDate);


            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetNotifiableDiseasePatient(string refno, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_NOTIFIABLE_DISEASE_DISPLAY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@refno", refno);

            if (!String.IsNullOrEmpty(hid))
            {
                cmd.Parameters.AddWithValue("@hid", hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hid", DBNull.Value);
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

    public DataTable GenerateMis_NotifiableDisease(string TpaCode, string FromDate, string ToDate, string HospCode, string diseaseId)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_NOTIFIABLE_DISEASE_MIS", conn1);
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

            if (diseaseId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@diseaseId", diseaseId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@diseaseId", DBNull.Value);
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


    public DataTable GenerateMis_NotifiableDiseaseHosp(string TpaCode, string FromDate, string ToDate, string HospCode, string available, string dataSubmitted)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_NOTIFIABLE_DISEASE_HOSP_MIS", conn1);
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

            if (available.Length > 0)
            {
                cmd.Parameters.AddWithValue("@available", available);
            }
            else
            {
                cmd.Parameters.AddWithValue("@available", DBNull.Value);
            }

            if (dataSubmitted.Length > 0)
            {
                cmd.Parameters.AddWithValue("@dataSubmitted", dataSubmitted);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dataSubmitted", DBNull.Value);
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

    public int SumAssuredExhausted(string Urnno, string entitycode)
    {
        SqlCommand cmd = null;
        int IsExhausted = 0;
        try
        {
            cmd = new SqlCommand("USP_SumAssuredExhausted", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UrnNo", Urnno);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            SqlParameter ParmIsExhausted = null;
            ParmIsExhausted = new SqlParameter("@IsExhausted", SqlDbType.Int);
            ParmIsExhausted.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(ParmIsExhausted);
            conn1.Open();
            cmd.ExecuteNonQuery();
            IsExhausted = ParmIsExhausted.Value != null ? Convert.ToInt32(ParmIsExhausted.Value) : 0;
        }
        catch (Exception ex)
        {
            //txn.Rollback();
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
        return IsExhausted;

    }

    public string Trigger_Validation(string triggerType, string module, string userrole, string entitycode, string refno, string procedure, string urnNo, string rationCard, string hospCode)
    {
        SqlCommand cmd = null;
        string triggerMsg = string.Empty;
        try
        {
            cmd = new SqlCommand("USP_TRIGGER_VALIDATION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@triggerType", triggerType);
            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@userrole", userrole);
            cmd.Parameters.AddWithValue("@entityCode", entitycode);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@procedure", procedure);
            cmd.Parameters.AddWithValue("@urn", urnNo);
            cmd.Parameters.AddWithValue("@rationcard", rationCard);
            cmd.Parameters.AddWithValue("@hospCode", hospCode);

            //Output Parameter
            SqlParameter validateMsg = null;
            validateMsg = new SqlParameter("@triggerMsg", SqlDbType.VarChar);
            validateMsg.Direction = ParameterDirection.Output;
            validateMsg.Size = 2000;
            cmd.Parameters.Add(validateMsg);
            conn1.Open();
            cmd.ExecuteNonQuery();
            triggerMsg = validateMsg.Value.ToString();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return triggerMsg;
    }

    public DataTable GenerateMis_TreatmentType(string TpaCode, string HospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_TREATMENT_TYPE_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@tpaCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@tpaCode", DBNull.Value);
            }
            if (HospCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HospCode", HospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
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
    public DataTable GenerateMis_MultiSpeciality(string TpaCode, string FromDate, string ToDate, string HospCode, string pkg_CategoryId)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_MULTISPECIALITY_MIS", conn1);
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

            if (pkg_CategoryId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@pkg_CategoryId", pkg_CategoryId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pkg_CategoryId", DBNull.Value);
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

    public DataTable GenerateMis_FollowupDate(string TpaCode, string FromDate, string ToDate, string HospCode, string procedureName)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_FOLLOWUPDATE_MIS", conn1);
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

            if (procedureName.Length > 0)
            {
                cmd.Parameters.AddWithValue("@procedureName", procedureName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@procedureName", DBNull.Value);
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

    public DataSet getPreviousClaims(string tpaCode, string urnNo, string cardNo)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet ds = null;

        try
        {
            cmd = new SqlCommand("USP_PREVIOUS_CLAIMS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (tpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@TPACODE", tpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TPACODE", DBNull.Value);
            }

            if (urnNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYNO", urnNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@POLICYNO", DBNull.Value);
            }

            if (cardNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@RATIONCARDNO", cardNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RATIONCARDNO", DBNull.Value);
            }


            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            da.Fill(ds);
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
        return ds;
    }

    public DataTable GenerateMis_UnsentDraft(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_UNSENT_DRAFT_MIS", conn1);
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

    public void UpdateInsertINOUT_PATIENTDETAILS(string ENTRY_DATE, string HOSPCODE, string IPADMITTED, string IPDISCHARGED, string OPADMITTED, string OPDISCHARGED, string TPACODE, string SUBMIT_BY)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        try
        {

            string query_save_msg = "Insert into INOUT_PATIENTDETAILS(ENTRY_DATE,HID,IPADMITTED,IPDISCHARGED,OPADMITTED,OPDISCHARGED,HOSPCODE,TPACODE,SUBMIT_BY,SUBMIT_DATE) VALUES(CONVERT(datetime, ' " + ENTRY_DATE + "',103),(SELECT ISNULL(MAX(HID),0)+1 FROM INOUT_PATIENTDETAILS WHERE ENTRY_DATE=CONVERT(datetime, ' " + ENTRY_DATE + "',103) and HOSPCODE=?),?,?,?,?,?,?,?,GETDATE())";
            cmd1 = new OleDbCommand(query_save_msg, conn);
            //cmd1.Parameters.AddWithValue("@ENTRY_DATE", ENTRY_DATE);
            //cmd1.Parameters.AddWithValue("@ENTRY_DATE", ENTRY_DATE);
            cmd1.Parameters.AddWithValue("@HOSPCODE", HOSPCODE);
            //cmd1.Parameters.AddWithValue("@HID", refno);
            if (IPADMITTED.Length > 0)
            {
                cmd1.Parameters.AddWithValue("@IPADMITTED", IPADMITTED);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@IPADMITTED", DBNull.Value);
            }
            if (IPDISCHARGED.Length > 0)
            {
                cmd1.Parameters.AddWithValue("@IPDISCHARGED", IPDISCHARGED);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@IPDISCHARGED", DBNull.Value);
            }
            if (OPADMITTED.Length > 0)
            {
                cmd1.Parameters.AddWithValue("@OPADMITTED", OPADMITTED);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@OPADMITTED", DBNull.Value);
            }
            if (OPDISCHARGED.Length > 0)
            {
                cmd1.Parameters.AddWithValue("@OPDISCHARGED", OPDISCHARGED);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@OPDISCHARGED", DBNull.Value);
            }
            cmd1.Parameters.AddWithValue("@HOSPCODE", HOSPCODE);
            cmd1.Parameters.AddWithValue("@TPACODE", TPACODE);
            cmd1.Parameters.AddWithValue("@SUBMIT_BY", SUBMIT_BY);
            //cmd1.Parameters.AddWithValue("@SUBMIT_DATE", SUBMIT_DATE);

            //query_save_msg = "Update PPN_PATADDINFO set INT_MSG_STATUS='Y',INT_MSG_LASTPOSTEDBY=? where refno=?";
            //cmd2 = new OleDbCommand(query_save_msg, conn);
            //cmd2 = new OleDbCommand(query_save_msg, conn);
            //cmd2.Parameters.AddWithValue("@INT_MSG_LASTPOSTEDBY", userid);
            //cmd2.Parameters.AddWithValue("@refno", refno);

            conn.Open();
            cmd1.ExecuteNonQuery();
            //cmd2.ExecuteNonQuery();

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

    public DataTable GePatientInOutSum(string entitycode, string entitytype, string FromDate, string ToDate)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        string combineQry = "";
        try
        {
            dt = new DataTable();
            if (entitytype.Equals("H"))
            {
                combineQry = " and I.HOSPCODE = @entitycode";
            }
            else
            {
                combineQry = " and I.TPACODE = @entitycode";
            }
            string strQry = "select HOSPNAME,I.HOSPCODE,ISNULL(sum(IPADMITTED),0) IPADMITTED , " +
                            " ISNULL(sum(IPDISCHARGED), 0) IPDISCHARGED, " +
                            " ISNULL(sum(OPADMITTED), 0) OPADMITTED, " +
                            " ISNULL(sum(OPDISCHARGED), 0)  OPDISCHARGED from INOUT_PATIENTDETAILS I " +
                            " inner join MASTERHOSPITAL m on I.HOSPCODE = m.HOSPCODE " +
                            " where I.HID = (select MAX(HID) from INOUT_PATIENTDETAILS x where x.ENTRY_DATE = I.ENTRY_DATE and x.HOSPCODE = I.HOSPCODE ) and " +
                            " CONVERT(datetime, ENTRY_DATE,103)  between CONVERT(datetime, @FromDate ,103) and CONVERT(datetime, @ToDate ,103) " + combineQry +
                            " Group by HOSPNAME ,I.HOSPCODE ";

            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);


            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GePatientInOutDetails(string entitycode, string entitytype, string FromDate, string ToDate)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        string combineQry = "";
        try
        {
            dt = new DataTable();
            //if (entitytype.Equals("H"))
            //{
            //    combineQry = " and I.HOSPCODE = @entitycode";
            //}
            //else
            //{
            combineQry = " and I.TPACODE = @entitycode";
            //}
            combineQry = " and I.HOSPCODE = @entitycode";
            string strQry = "select  CONVERT(VARCHAR(10),cast(ENTRY_DATE as datetime),103) as ENTRY_DATE , HID, HOSPNAME, IPADMITTED, IPDISCHARGED, OPADMITTED, OPDISCHARGED, SUBMIT_BY, (CONVERT(VARCHAR(10),cast(SUBMIT_DATE as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(SUBMIT_DATE as datetime),100),7)) as SUBMIT_DATE, " +
                            " CONVERT(varchar(6),DATEDIFF(second,SUBMIT_DATE,GETDATE())/86400) + ' '     + RIGHT('0' + CONVERT(varchar(6), (DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 86400) / 3600), 2)    + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 86400) % 3600) / 60), 2)    + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 60), 2) as aging " +
                            " from INOUT_PATIENTDETAILS I  inner  join MASTERHOSPITAL m on I.HOSPCODE = m.HOSPCODE " +
                            " where I.HID = (select MAX(HID) from INOUT_PATIENTDETAILS x where x.ENTRY_DATE = I.ENTRY_DATE and x.HOSPCODE = I.HOSPCODE ) " +
                            " and CONVERT(datetime, ENTRY_DATE,103)  between CONVERT(datetime, @FromDate ,103) and CONVERT(datetime, @ToDate,103) " + combineQry;

            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);


            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GePatientInOutInbox(string entitycode, string entitytype, int NoofDays)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        string combineQry = "";
        try
        {
            dt = new DataTable();
            //if (entitytype.Equals("H"))
            //{
            //    combineQry = " and I.HOSPCODE = @entitycode";
            //}
            //else
            //{
            combineQry = " and I.TPACODE = @entitycode";
            //}
            combineQry = " and I.HOSPCODE = @entitycode";
            string strQry = "select  CONVERT(VARCHAR(10),cast(ENTRY_DATE as datetime),103) as ENTRY_DATE , HID, HOSPNAME, IPADMITTED, IPDISCHARGED," +
                            " OPADMITTED, OPDISCHARGED, SUBMIT_BY, (CONVERT(VARCHAR(10),cast(SUBMIT_DATE as datetime),103) +' '+ RIGHT(CONVERT(VARCHAR,cast(SUBMIT_DATE as datetime),100),7)) as SUBMIT_DATE, " +
                            " CONVERT(varchar(6),DATEDIFF(second,SUBMIT_DATE,GETDATE())/86400) + ' '     + RIGHT('0' + CONVERT(varchar(6), (DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 86400) / 3600), 2)    + ':' + RIGHT('0' + CONVERT(varchar(2), ((DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 86400) % 3600) / 60), 2)    + ':' + RIGHT('0' + CONVERT(varchar(2), DATEDIFF(second, SUBMIT_DATE, GETDATE()) % 60), 2) as aging " +
                            " from INOUT_PATIENTDETAILS I  inner  join MASTERHOSPITAL m on I.HOSPCODE = m.HOSPCODE " +
                            " where I.HID = (select MAX(x.HID) from INOUT_PATIENTDETAILS x where x.ENTRY_DATE = I.ENTRY_DATE and x.HOSPCODE = I.HOSPCODE ) " +
                              combineQry + " and I.SUBMIT_DATE > getdate() - @NoOfDays order by SUBMIT_DATE desc";

            cmd = new SqlCommand(strQry, conn1);
            //cmd.Parameters.AddWithValue("@FromDate", FromDate);
            //cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@NoofDays", NoofDays);

            adpt = new SqlDataAdapter(cmd);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void InsertSuspicious(SuspiciousBO BO, string userrole)
    {
        SqlCommand InsCmd = null;
        try
        {
            InsCmd = new SqlCommand("USP_SUSPICIOUS_SAVE", conn1);
            InsCmd.CommandType = CommandType.StoredProcedure;

            InsCmd.Parameters.AddWithValue("@REFNO", BO.REFNO);
            InsCmd.Parameters.AddWithValue("@CREATED_BY", BO.CREATED_BY);
            InsCmd.Parameters.AddWithValue("@CREATED_ON", BO.CREATED_ON);
            InsCmd.Parameters.AddWithValue("@SUSPICIOUS_DATE", BO.SUSPICIOUS_DATE);

            if (!String.IsNullOrEmpty(BO.SUSPICIOUS_TYPE))
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_TYPE", BO.SUSPICIOUS_TYPE);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_TYPE", DBNull.Value);
            }

            InsCmd.Parameters.AddWithValue("@SUSPICIOUS_REMARKS", BO.SUSPICIOUS_REMARKS);

            if (!String.IsNullOrEmpty(BO.SUSPICIOUS_FILE1))
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_FILE1", BO.SUSPICIOUS_FILE1);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_FILE1", DBNull.Value);
            }

            if (!String.IsNullOrEmpty(BO.SUSPICIOUS_FILE2))
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_FILE2", BO.SUSPICIOUS_FILE2);
            }
            else
            {
                InsCmd.Parameters.AddWithValue("@SUSPICIOUS_FILE2", DBNull.Value);
            }

            conn1.Open();
            InsCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (InsCmd != null) InsCmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable FillSuspiciousGrid(string refno)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            cmd = new SqlCommand("USP_SUSPICIOUS_GET", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable get_LO_Cancelled_Mis(string module, string entitycode, string refnoPrefix, string refno, string userrole, string userid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_LO_CANCELLED_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (module.Length > 0)
            {
                cmd.Parameters.AddWithValue("@module", module);
            }
            else
            {
                cmd.Parameters.AddWithValue("@module", DBNull.Value);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (userrole.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userid", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userid", DBNull.Value);
            }

            conn1.Open();
            cmd.CommandTimeout = 600;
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
    public DataTable GetHISPatientDetails(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string STRQRY = "select serialno,ref_no,lab_result,radiology_result,investigation_result,other_uploads,comments,submission_date,doctor_name,department,institution_name,his_filename from TBL_HISCMCTNDATA where ref_no=? order by cast (serialno as int) desc ";//"select RequestJson from tbl_HIS_REQUEST_RESPONSE  where refno=? and servicename='GetHISFILEDATA'";
            cmd = new OleDbCommand(STRQRY, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable HISINFOSUBMITTEDDATA(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string STRQRY = "select refno,history_id,app_amt,app_amt_in_words,remarks,validation_severity,cancelletion_type,validation_Remarks,createddate,status from HISINFOSUBMITTED_DATA where refno=?";//"select RequestJson from tbl_HIS_REQUEST_RESPONSE  where refno=? and servicename='GetHISFILEDATA'";
            cmd = new OleDbCommand(STRQRY, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public string GetHISfilename(string refno)
    {
        OleDbCommand cmd = null;
        string filename = string.Empty;
        try
        {
            string STRQRY = "select HIS_FILE_NAME from PREAUTH_DRAFT  where refno=? ";//"select RequestJson from tbl_HIS_REQUEST_RESPONSE  where refno=? and servicename='GetHISFILEDATA'";
            cmd = new OleDbCommand(STRQRY, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            filename = cmd.ExecuteScalar().ToString();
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
        return filename;
    }
    public int GetUpdateRefNoHISCount(string refno)
    {
        OleDbCommand cmd = null;
        int count = 0;
        try
        {
            string STRQRY = "select count(*)  from tbl_HIS_REQUEST_RESPONSE where refno=? and servicename='UpdateRefNoHIS'";//"select RequestJson from tbl_HIS_REQUEST_RESPONSE  where refno=? and servicename='GetHISFILEDATA'";
            cmd = new OleDbCommand(STRQRY, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            count = Convert.ToInt32(cmd.ExecuteScalar());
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
        return count;
    }
    public string Getnoofstay(string text)
    {
        SqlCommand cmd = null;
        //SqlDataAdapter da = null;
        //DataTable dt = null;
        string txt = string.Empty;

        try
        {
            string tparesponseQuery = "select NOOFSTAY_COUNT from PACKAGEDESCRIPTION_MAPPING where procedure_description LIKE '%" + text + "%'";
            cmd = new SqlCommand(tparesponseQuery, conn1);
            conn1.Open();
            txt = Convert.ToString(cmd.ExecuteScalar());

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {

            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return txt;
    }

    public void UpdateBrowseDetails(BrowserBO objBrowserBO)
    {
        SqlTransaction txn = null;
        SqlCommand Cmd1 = null;
        SqlCommand Cmd2 = null;
        SqlCommand Cmd3 = null;
        string sql = "";
        try
        {
            //sql = "Update BROWSER set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=?";
            //above line commented & below line added by Nithya on 28/3/2014 - upload video files
            sql = "Update BROWSER set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,FILE7=@vfile7,FILE8=@vfile8,FILE9=@vfile9,FILE10=@vfile10,FILE11=@vfile11,FILE12=@vfile12,FILE13=@vfile13,FILE14=@vfile14,FILE15=@vfile15,"
                + "FILE16=@vfile16,FILE17=@vfile17,FILE18=@vfile18,FILE19=@vfile19,FILE20=@vfile20,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6,REMARKS7=@vremarks7,REMARKS8=@vremarks8,REMARKS9=@vremarks9,"
                + "REMARKS10=@vremarks10,REMARKS11=@vremarks11,REMARKS12=@vremarks12,REMARKS13=@vremarks13,REMARKS14=@vremarks14,REMARKS15=@vremarks15,REMARKS16=@vremarks16,REMARKS17=@vremarks17,REMARKS18=@vremarks18,REMARKS19=@vremarks19,REMARKS20=@vremarks20,FILE21=@vfile21,"
                + "FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno";

            Cmd1 = new SqlCommand(sql, conn1);
            Cmd1.Parameters.AddWithValue("@vfile1", objBrowserBO.FILE1);
            Cmd1.Parameters.AddWithValue("@vfile2", objBrowserBO.FILE2);
            Cmd1.Parameters.AddWithValue("@vfile3", objBrowserBO.FILE3);
            Cmd1.Parameters.AddWithValue("@vfile4", objBrowserBO.FILE4);

            Cmd1.Parameters.AddWithValue("@vfile5", objBrowserBO.FILE5);
            Cmd1.Parameters.AddWithValue("@vfile6", objBrowserBO.FILE6);
            Cmd1.Parameters.AddWithValue("@vfile7", objBrowserBO.FILE7);
            Cmd1.Parameters.AddWithValue("@vfile8", objBrowserBO.FILE8);
            Cmd1.Parameters.AddWithValue("@vfile9", objBrowserBO.FILE9);
            Cmd1.Parameters.AddWithValue("@vfile10", objBrowserBO.FILE10);
            Cmd1.Parameters.AddWithValue("@vfile11", objBrowserBO.FILE11);
            Cmd1.Parameters.AddWithValue("@vfile12", objBrowserBO.FILE12);
            Cmd1.Parameters.AddWithValue("@vfile13", objBrowserBO.FILE13);
            Cmd1.Parameters.AddWithValue("@vfile14", objBrowserBO.FILE14);
            Cmd1.Parameters.AddWithValue("@vfile15", objBrowserBO.FILE15);
            Cmd1.Parameters.AddWithValue("@vfile16", objBrowserBO.FILE16);
            Cmd1.Parameters.AddWithValue("@vfile17", objBrowserBO.FILE17);
            Cmd1.Parameters.AddWithValue("@vfile18", objBrowserBO.FILE18);
            Cmd1.Parameters.AddWithValue("@vfile19", objBrowserBO.FILE19);
            Cmd1.Parameters.AddWithValue("@vfile20", objBrowserBO.FILE20);

            Cmd1.Parameters.AddWithValue("@vremarks1", objBrowserBO.REMARKS1);
            Cmd1.Parameters.AddWithValue("@vremarks2", objBrowserBO.REMARKS2);
            Cmd1.Parameters.AddWithValue("@vremarks3", objBrowserBO.REMARKS3);
            Cmd1.Parameters.AddWithValue("@vremarks4", objBrowserBO.REMARKS4);

            Cmd1.Parameters.AddWithValue("@vremarks5", objBrowserBO.REMARKS5);
            Cmd1.Parameters.AddWithValue("@vremarks6", objBrowserBO.REMARKS6);
            Cmd1.Parameters.AddWithValue("@vremarks7", objBrowserBO.REMARKS7);
            Cmd1.Parameters.AddWithValue("@vremarks8", objBrowserBO.REMARKS8);
            Cmd1.Parameters.AddWithValue("@vremarks9", objBrowserBO.REMARKS9);
            Cmd1.Parameters.AddWithValue("@vremarks10", objBrowserBO.REMARKS10);
            Cmd1.Parameters.AddWithValue("@vremarks11", objBrowserBO.REMARKS11);
            Cmd1.Parameters.AddWithValue("@vremarks12", objBrowserBO.REMARKS12);
            Cmd1.Parameters.AddWithValue("@vremarks13", objBrowserBO.REMARKS13);
            Cmd1.Parameters.AddWithValue("@vremarks14", objBrowserBO.REMARKS14);
            Cmd1.Parameters.AddWithValue("@vremarks15", objBrowserBO.REMARKS15);
            Cmd1.Parameters.AddWithValue("@vremarks16", objBrowserBO.REMARKS16);
            Cmd1.Parameters.AddWithValue("@vremarks17", objBrowserBO.REMARKS17);
            Cmd1.Parameters.AddWithValue("@vremarks18", objBrowserBO.REMARKS18);
            Cmd1.Parameters.AddWithValue("@vremarks19", objBrowserBO.REMARKS19);
            Cmd1.Parameters.AddWithValue("@vremarks20", objBrowserBO.REMARKS20);

            //Added by Nithya on 28/3/2014 - upload video files
            Cmd1.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
            Cmd1.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
            Cmd1.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
            Cmd1.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
            Cmd1.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
            Cmd1.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
            Cmd1.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
            Cmd1.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
            Cmd1.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
            Cmd1.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
            //END

            Cmd1.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);
            //conn.Open();
            //Cmd1.ExecuteNonQuery();
            //conn.Close();
            //sql = "Update HISTORYTABLE set FILE1=?,FILE2=?,FILE3=?,FILE4=?,REMARKS1=?,REMARKS2=?,REMARKS3=?,REMARKS4=? where REFNO=? ";
            //above line commented & below line added by Nithya on 28/3/2014 - upload video files
            sql = "Update HISTORYTABLE set FILE1=@vfile1,FILE2=@vfile2,FILE3=@vfile3,FILE4=@vfile4,FILE5=@vfile5,FILE6=@vfile6,FILE7=@vfile7,FILE8=@vfile8,FILE9=@vfile9,FILE10=@vfile10,FILE11=@vfile11,FILE12=@vfile12,FILE13=@vfile13,FILE14=@vfile14,FILE15=@vfile15,"
                + "FILE16=@vfile16,FILE17=@vfile17,FILE18=@vfile18,FILE19=@vfile19,FILE20=@vfile20,REMARKS1=@vremarks1,REMARKS2=@vremarks2,REMARKS3=@vremarks3,REMARKS4=@vremarks4,REMARKS5=@vremarks5,REMARKS6=@vremarks6,REMARKS7=@vremarks7,REMARKS8=@vremarks8,REMARKS9=@vremarks9,"
                + "REMARKS10=@vremarks10,REMARKS11=@vremarks11,REMARKS12=@vremarks12,REMARKS13=@vremarks13,REMARKS14=@vremarks14,REMARKS15=@vremarks15,REMARKS16=@vremarks16,REMARKS17=@vremarks17,REMARKS18=@vremarks18,REMARKS19=@vremarks19,REMARKS20=@vremarks20,FILE21=@vfile21,"
                + "FILE22=@vfile22,FILE23=@vfile23,FILE24=@vfile24,FILE25=@vfile25,REMARKS21=@vremarks21,REMARKS22=@vremarks22,REMARKS23=@vremarks23,REMARKS24=@vremarks24,REMARKS25=@vremarks25 where REFNO=@vrefno";


            Cmd2 = new SqlCommand(sql, conn1);
            Cmd2.Parameters.AddWithValue("@vfile1", objBrowserBO.FILE1);
            Cmd2.Parameters.AddWithValue("@vfile2", objBrowserBO.FILE2);
            Cmd2.Parameters.AddWithValue("@vfile3", objBrowserBO.FILE3);
            Cmd2.Parameters.AddWithValue("@vfile4", objBrowserBO.FILE4);

            Cmd2.Parameters.AddWithValue("@vfile5", objBrowserBO.FILE5);
            Cmd2.Parameters.AddWithValue("@vfile6", objBrowserBO.FILE6);
            Cmd2.Parameters.AddWithValue("@vfile7", objBrowserBO.FILE7);
            Cmd2.Parameters.AddWithValue("@vfile8", objBrowserBO.FILE8);
            Cmd2.Parameters.AddWithValue("@vfile9", objBrowserBO.FILE9);
            Cmd2.Parameters.AddWithValue("@vfile10", objBrowserBO.FILE10);
            Cmd2.Parameters.AddWithValue("@vfile11", objBrowserBO.FILE11);
            Cmd2.Parameters.AddWithValue("@vfile12", objBrowserBO.FILE12);
            Cmd2.Parameters.AddWithValue("@vfile13", objBrowserBO.FILE13);
            Cmd2.Parameters.AddWithValue("@vfile14", objBrowserBO.FILE14);
            Cmd2.Parameters.AddWithValue("@vfile15", objBrowserBO.FILE15);
            Cmd2.Parameters.AddWithValue("@vfile16", objBrowserBO.FILE16);
            Cmd2.Parameters.AddWithValue("@vfile17", objBrowserBO.FILE17);
            Cmd2.Parameters.AddWithValue("@vfile18", objBrowserBO.FILE18);
            Cmd2.Parameters.AddWithValue("@vfile19", objBrowserBO.FILE19);
            Cmd2.Parameters.AddWithValue("@vfile20", objBrowserBO.FILE20);

            Cmd2.Parameters.AddWithValue("@vremarks1", objBrowserBO.REMARKS1);
            Cmd2.Parameters.AddWithValue("@vremarks2", objBrowserBO.REMARKS2);
            Cmd2.Parameters.AddWithValue("@vremarks3", objBrowserBO.REMARKS3);
            Cmd2.Parameters.AddWithValue("@vremarks4", objBrowserBO.REMARKS4);

            Cmd2.Parameters.AddWithValue("@vremarks5", objBrowserBO.REMARKS5);
            Cmd2.Parameters.AddWithValue("@vremarks6", objBrowserBO.REMARKS6);
            Cmd2.Parameters.AddWithValue("@vremarks7", objBrowserBO.REMARKS7);
            Cmd2.Parameters.AddWithValue("@vremarks8", objBrowserBO.REMARKS8);
            Cmd2.Parameters.AddWithValue("@vremarks9", objBrowserBO.REMARKS9);
            Cmd2.Parameters.AddWithValue("@vremarks10", objBrowserBO.REMARKS10);
            Cmd2.Parameters.AddWithValue("@vremarks11", objBrowserBO.REMARKS11);
            Cmd2.Parameters.AddWithValue("@vremarks12", objBrowserBO.REMARKS12);
            Cmd2.Parameters.AddWithValue("@vremarks13", objBrowserBO.REMARKS13);
            Cmd2.Parameters.AddWithValue("@vremarks14", objBrowserBO.REMARKS14);
            Cmd2.Parameters.AddWithValue("@vremarks15", objBrowserBO.REMARKS15);
            Cmd2.Parameters.AddWithValue("@vremarks16", objBrowserBO.REMARKS16);
            Cmd2.Parameters.AddWithValue("@vremarks17", objBrowserBO.REMARKS17);
            Cmd2.Parameters.AddWithValue("@vremarks18", objBrowserBO.REMARKS18);
            Cmd2.Parameters.AddWithValue("@vremarks19", objBrowserBO.REMARKS19);
            Cmd2.Parameters.AddWithValue("@vremarks20", objBrowserBO.REMARKS20);

            //Added by Nithya on 28/3/2014 - upload video files
            Cmd2.Parameters.AddWithValue("@vfile21", objBrowserBO.FILE21);
            Cmd2.Parameters.AddWithValue("@vfile22", objBrowserBO.FILE22);
            Cmd2.Parameters.AddWithValue("@vfile23", objBrowserBO.FILE23);
            Cmd2.Parameters.AddWithValue("@vfile24", objBrowserBO.FILE24);
            Cmd2.Parameters.AddWithValue("@vfile25", objBrowserBO.FILE25);
            Cmd2.Parameters.AddWithValue("@vremarks21", objBrowserBO.REMARKS21);
            Cmd2.Parameters.AddWithValue("@vremarks22", objBrowserBO.REMARKS22);
            Cmd2.Parameters.AddWithValue("@vremarks23", objBrowserBO.REMARKS23);
            Cmd2.Parameters.AddWithValue("@vremarks24", objBrowserBO.REMARKS24);
            Cmd2.Parameters.AddWithValue("@vremarks25", objBrowserBO.REMARKS25);
            //END

            Cmd2.Parameters.AddWithValue("@vrefno", objBrowserBO.REFNO);
            //conn.Open();
            //Cmd2.ExecuteNonQuery();
            //conn.Close();

            XDocument xmlDoc = new XDocument(new XElement("Files"));

            for (int i = 1; i <= 25; i++)
            {
                PropertyInfo fileProp = typeof(BrowserBO).GetProperty("FILE" + i);
                PropertyInfo remarkProp = typeof(BrowserBO).GetProperty("REMARKS" + i);
                PropertyInfo labelProp = typeof(BrowserBO).GetProperty("Label" + i);

                string filePath = fileProp != null ? Convert.ToString(fileProp.GetValue(objBrowserBO, null)) : "";
                string remark = remarkProp != null ? Convert.ToString(remarkProp.GetValue(objBrowserBO, null)) : "";
                string documentLabel = labelProp != null ? Convert.ToString(labelProp.GetValue(objBrowserBO, null)) : "";

                if (!string.IsNullOrWhiteSpace(filePath))
                {
                    xmlDoc.Root.Add(new XElement("File",
                        new XElement("refno", objBrowserBO.REFNO),
                        new XElement("Hid", 1),
                        new XElement("ProC_Code", "PR00"),
                        new XElement("Documentlable", documentLabel ?? ""),
                        new XElement("Filepath", filePath),
                        new XElement("Remarks", remark ?? "")
                    ));
                }
            }

            string xmlString = xmlDoc.ToString();
            Cmd3 = new SqlCommand("TMS_InsertFileUploadData", conn1);
            Cmd3.CommandType = CommandType.StoredProcedure;
            Cmd3.Parameters.Add("@XmlData", SqlDbType.Xml).Value = xmlString;

            

            conn1.Open();
            txn = conn1.BeginTransaction();
            Cmd1.Transaction = txn;
            Cmd2.Transaction = txn;
            Cmd3.Transaction = txn;
            Cmd1.ExecuteNonQuery();
            Cmd2.ExecuteNonQuery();
            Cmd3.ExecuteNonQuery();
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
            if (Cmd2 != null) { Cmd2.Dispose(); }
            if (Cmd1 != null) { Cmd1.Dispose(); }
        }

    }
}
