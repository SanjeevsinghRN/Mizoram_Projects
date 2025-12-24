using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Globalization;
using System.Web;

/// <summary>
/// Summary description for ReImbursementClaimsDAL
/// </summary>
public class ReImbursementClaimsDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
 HelperUI objHelperUI = new HelperUI();
    #endregion

    public ReImbursementClaimsDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable GetPayerSpecialClaimType(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT CLAIMTYPEID,CLAIMTYPE,NOPERPOLICY,VALUEPERPOLICY,NOPERMEMBER,VALUEPERMEMBER from PAYER_SPECIALCLAIMTYPE where ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillRerequestDetails(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable claimdt = null;
        try
        {
            string sql = "select * from CLAIM_REIMBURSE where REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new OleDbDataAdapter(cmd);
            claimdt = new DataTable();
            adpt.Fill(claimdt);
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
        return claimdt;
    }

    public DataTable FillReImbursementHistory(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable claimdt = null;
        try
        {
            string sql = @"SELECT HID,CUS_REQUEST,refno,claimtype,CLAIMSTATUS,TPARESPONSE,(CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)) DATETIME,
                        (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7)) AUTHORIZEDTIME,TOTALAPPAMOUNT,approvedby FROM CLAIM_REIMBURSE_HIST 
                        WHERE REFNO=? ORDER BY HID ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            adpt = new OleDbDataAdapter(cmd);
            claimdt = new DataTable();
            adpt.Fill(claimdt);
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
        return claimdt;
    }

    public string ReImbursementRequestUpdate(ClaimReimburseBO objClaimReimburseBO, string reqType)
    {
        string reff_no = null;
        OleDbCommand Inscmd = null;
        try
        {           
            if (reqType.Equals("UPDATE"))
            {
                Inscmd = new OleDbCommand("CLAIMREIMBURSE_UPDATE", conn);
            }
            else
            {
                Inscmd = new OleDbCommand("CLAIMREIMBURSE_REQUEST", conn);
            }

            Inscmd.CommandType = CommandType.StoredProcedure;

            Inscmd.Parameters.AddWithValue("CLAIMTYPE", objClaimReimburseBO.CLAIMTYPE);
            Inscmd.Parameters.AddWithValue("PR_NAME", objClaimReimburseBO.PR_NAME);
            Inscmd.Parameters.AddWithValue("PR_SEX", objClaimReimburseBO.PR_SEX);
            Inscmd.Parameters.AddWithValue("PR_AGE", objClaimReimburseBO.PR_AGE);

            Inscmd.Parameters.AddWithValue("PR_CORP", objClaimReimburseBO.PR_CORP);
            Inscmd.Parameters.AddWithValue("EMPLOYEENAME", objClaimReimburseBO.EMPLOYEENAME);
            Inscmd.Parameters.AddWithValue("PR_TPA", objClaimReimburseBO.PR_TPA);
            Inscmd.Parameters.AddWithValue("TPACODE", objClaimReimburseBO.PR_TPACODE);

            Inscmd.Parameters.AddWithValue("PR_TPAID", objClaimReimburseBO.PR_TPAID);
            Inscmd.Parameters.AddWithValue("TPAZONE", objClaimReimburseBO.TPAZONE);
            Inscmd.Parameters.AddWithValue("RELATION", objClaimReimburseBO.RELATION);
            Inscmd.Parameters.AddWithValue("vTOKENVAL", objClaimReimburseBO.TOKEN_VAL);

            Inscmd.Parameters.AddWithValue("PR_CORPID", objClaimReimburseBO.PR_CORPID);
            Inscmd.Parameters.AddWithValue("PR_MOBILE", objClaimReimburseBO.PR_MOBILE);
            Inscmd.Parameters.AddWithValue("PR_PHONE", objClaimReimburseBO.PR_PHONE);
            Inscmd.Parameters.AddWithValue("PR_POLTYPE", objClaimReimburseBO.PR_POLTYPE);

            Inscmd.Parameters.AddWithValue("PR_POLNO", objClaimReimburseBO.PR_POLNO);
            Inscmd.Parameters.AddWithValue("vPR_IPNO", objClaimReimburseBO.PR_IPOPNO);
            Inscmd.Parameters.AddWithValue("PR_ADD", objClaimReimburseBO.PR_ADD);
            Inscmd.Parameters.AddWithValue("PR_MAILID", objClaimReimburseBO.PR_EMAIL);

            Inscmd.Parameters.AddWithValue("CITY", objClaimReimburseBO.PR_LOC);
            Inscmd.Parameters.AddWithValue("POSTCODE", objClaimReimburseBO.PR_PINCODE);
            Inscmd.Parameters.AddWithValue("COUNTRY", objClaimReimburseBO.PR_COUNTRY);
            Inscmd.Parameters.AddWithValue("INSCOMP", objClaimReimburseBO.PR_INSCOMP);

            Inscmd.Parameters.AddWithValue("HOSPNAME", objClaimReimburseBO.HOSPNAME);
            Inscmd.Parameters.AddWithValue("HOSPCODE", objClaimReimburseBO.HOSPCODE);
            Inscmd.Parameters.AddWithValue("vHOSP_PHONE", objClaimReimburseBO.HOSP_PHONE);
            Inscmd.Parameters.AddWithValue("vHOSP_ADDRESS", objClaimReimburseBO.HOSP_ADDRESS);

            Inscmd.Parameters.AddWithValue("vHOSP_LOC", objClaimReimburseBO.HOSP_LOC);
            Inscmd.Parameters.AddWithValue("vPR_BANK", objClaimReimburseBO.PR_BANK);
            Inscmd.Parameters.AddWithValue("vPR_MICRCODE", objClaimReimburseBO.PR_MICRCODE);
            Inscmd.Parameters.AddWithValue("vPR_ACCNO", objClaimReimburseBO.PR_ACCNO);

            Inscmd.Parameters.AddWithValue("vBANK_LOC", objClaimReimburseBO.BANK_LOC);
            Inscmd.Parameters.AddWithValue("ADAILMENT", objClaimReimburseBO.ADAILMENT);
            Inscmd.Parameters.AddWithValue("DURADALIMENT", objClaimReimburseBO.DURADAILMENT);
            Inscmd.Parameters.AddWithValue("EARHISOFAILMENT", objClaimReimburseBO.EARHISOFAILMENT);

            Inscmd.Parameters.AddWithValue("RELAVENTCLINFIND", objClaimReimburseBO.RELAVANTCLINFIND);
            Inscmd.Parameters.AddWithValue("ANYPREDIS", objClaimReimburseBO.ANYPREDIS);
            Inscmd.Parameters.AddWithValue("PDIAGNOSIS1", objClaimReimburseBO.PDIAGNOSIS1);
            Inscmd.Parameters.AddWithValue("ICD1", objClaimReimburseBO.ICD1);

            Inscmd.Parameters.AddWithValue("PDIAGNOSIS2", objClaimReimburseBO.PDIAGNOSIS2);
            Inscmd.Parameters.AddWithValue("ICD2", objClaimReimburseBO.ICD2);
            Inscmd.Parameters.AddWithValue("INVESTIGATION", objClaimReimburseBO.INVESTIGATION);
            Inscmd.Parameters.AddWithValue("CPTCODE1", objClaimReimburseBO.CPTCODE1);

            Inscmd.Parameters.AddWithValue("INTENSIVECARE", objClaimReimburseBO.INTENSIVECARE);
            Inscmd.Parameters.AddWithValue("CPTCODE2", objClaimReimburseBO.CPTCODE2);
            Inscmd.Parameters.AddWithValue("MEDICALMANGEMENT", objClaimReimburseBO.MEDICALMANGEMENT);
            Inscmd.Parameters.AddWithValue("CPTCODE3", objClaimReimburseBO.CPTCODE3);

            Inscmd.Parameters.AddWithValue("SURGICALMANAGEMENT", objClaimReimburseBO.SURGICALMANAGEMENT);
            Inscmd.Parameters.AddWithValue("CPTCODE4", objClaimReimburseBO.CPTCODE4);
            Inscmd.Parameters.AddWithValue("PROPOSEDOTHERS", objClaimReimburseBO.OTHERTREATMENT);
            Inscmd.Parameters.AddWithValue("CPTCODE5", objClaimReimburseBO.CPTCODE5);

            Inscmd.Parameters.AddWithValue("BP", objClaimReimburseBO.BP);
            Inscmd.Parameters.AddWithValue("CSV", objClaimReimburseBO.CSV);
            Inscmd.Parameters.AddWithValue("PA", objClaimReimburseBO.PA);
            Inscmd.Parameters.AddWithValue("RS", objClaimReimburseBO.RS);

            Inscmd.Parameters.AddWithValue("HYPERTENSION", objClaimReimburseBO.HYPERTENSION);
            Inscmd.Parameters.AddWithValue("DIABETICS", objClaimReimburseBO.DIABETICS);
            Inscmd.Parameters.AddWithValue("HEARTDISEASE", objClaimReimburseBO.HEARTDISEASE);
            Inscmd.Parameters.AddWithValue("COPD", objClaimReimburseBO.COPD);

            Inscmd.Parameters.AddWithValue("STD", objClaimReimburseBO.STD);
            Inscmd.Parameters.AddWithValue("ASTHMA", objClaimReimburseBO.ASTHMA);
            Inscmd.Parameters.AddWithValue("vOTHERDISEAS", objClaimReimburseBO.OTHERDISEAS);
            Inscmd.Parameters.AddWithValue("ALCOHOL_DRUGS", objClaimReimburseBO.ALCOHOL_DRUGS);

            Inscmd.Parameters.AddWithValue("G", objClaimReimburseBO.G);
            Inscmd.Parameters.AddWithValue("P", objClaimReimburseBO.P);
            Inscmd.Parameters.AddWithValue("L", objClaimReimburseBO.L);
            Inscmd.Parameters.AddWithValue("A", objClaimReimburseBO.A);

            Inscmd.Parameters.AddWithValue("LMP", objClaimReimburseBO.LMP);
            Inscmd.Parameters.AddWithValue("EDD", objClaimReimburseBO.EDD);
            Inscmd.Parameters.AddWithValue("EXPECTED", objClaimReimburseBO.EXPECTED);
            Inscmd.Parameters.AddWithValue("CAUSEOFINJURY", objClaimReimburseBO.CAUSEOFINJURY);

            Inscmd.Parameters.AddWithValue("DATEOFINJURY", objClaimReimburseBO.DATEOFINJURY);
            Inscmd.Parameters.AddWithValue("FIR", objClaimReimburseBO.FIR);
            Inscmd.Parameters.AddWithValue("ADATE", objClaimReimburseBO.ADATE);
            Inscmd.Parameters.AddWithValue("DDATE", objClaimReimburseBO.DDATE);

            Inscmd.Parameters.AddWithValue("ROOMTYPE", objClaimReimburseBO.ROOMTYPE);
            Inscmd.Parameters.AddWithValue("TREATDOCTOR", objClaimReimburseBO.TREATDOCTOR);
            Inscmd.Parameters.AddWithValue("DOCFEES", objClaimReimburseBO.DOCFEES);
            Inscmd.Parameters.AddWithValue("DOCPHNNO", objClaimReimburseBO.DOCPHONE);

            Inscmd.Parameters.AddWithValue("DOCREGNO", objClaimReimburseBO.DOC_REGNO);
            Inscmd.Parameters.AddWithValue("IMPLANT", objClaimReimburseBO.IMPLANTNAME);
            Inscmd.Parameters.AddWithValue("DURSTAY", objClaimReimburseBO.DURSTAY);
            Inscmd.Parameters.AddWithValue("ROOMRENT", objClaimReimburseBO.ROOMRENT);

            Inscmd.Parameters.AddWithValue("MEDICINE", objClaimReimburseBO.MEDICINE);
            Inscmd.Parameters.AddWithValue("SEREXPENCIES", objClaimReimburseBO.SEREXPENCIES);
            Inscmd.Parameters.AddWithValue("INVCHARGES", objClaimReimburseBO.INVCHARGES);
            Inscmd.Parameters.AddWithValue("OTHERS", objClaimReimburseBO.OTHERCHARGES);

            Inscmd.Parameters.AddWithValue("vPACKAGE_PRO", objClaimReimburseBO.PACKAGE_PRO);
            Inscmd.Parameters.AddWithValue("vPACKAGE_RATE", objClaimReimburseBO.PACKAGE_RATE);
            Inscmd.Parameters.AddWithValue("TREATMENTCOST", objClaimReimburseBO.TREATMENTCOST);
            Inscmd.Parameters.AddWithValue("TCINWORDS", objClaimReimburseBO.TCINWORDS);

            Inscmd.Parameters.AddWithValue("CASESHEET", objClaimReimburseBO.CASESHEET);
            Inscmd.Parameters.AddWithValue("USERID", objClaimReimburseBO.USERID);
            Inscmd.Parameters.AddWithValue("vCUS_REQUEST", objClaimReimburseBO.CUS_REQUEST);
            Inscmd.Parameters.AddWithValue("vCLAIMSTATUS", objClaimReimburseBO.CLAIMSTATUS);

            Inscmd.Parameters.AddWithValue("vHOSPREGNO", objClaimReimburseBO.HOSPREGNO);
            Inscmd.Parameters.AddWithValue("vHOSPSIZE", objClaimReimburseBO.HOSPSIZE);
            Inscmd.Parameters.AddWithValue("vIMPLANTCHARGES", objClaimReimburseBO.IMPLANTCHARGES);
            Inscmd.Parameters.AddWithValue("vSURGEONFEES", objClaimReimburseBO.SURGEONFEES);

            Inscmd.Parameters.AddWithValue("vNURSCHARGE", objClaimReimburseBO.NURSECHARGES);
            Inscmd.Parameters.AddWithValue("vICUCAP", objClaimReimburseBO.ICUCAP);
            Inscmd.Parameters.AddWithValue("vOTCHARGE", objClaimReimburseBO.OTCHARGE);
            Inscmd.Parameters.AddWithValue("vENCLOSEDODOCS", objClaimReimburseBO.ENCLOSEDDOC);

            Inscmd.Parameters.AddWithValue("vVISITTYPE", objClaimReimburseBO.VISITTYPE);
            Inscmd.Parameters.AddWithValue("vVILLAGE", objClaimReimburseBO.VILLAGE);
            Inscmd.Parameters.AddWithValue("vFAMILYTYPE", objClaimReimburseBO.FAMILYTYPE);
            Inscmd.Parameters.AddWithValue("vFAMILYCARDTYPE", objClaimReimburseBO.FAMILYCARDTYPE);

            Inscmd.Parameters.AddWithValue("vSP_CLAIMTYPE", objClaimReimburseBO.SP_CLAIMTYPE);
            Inscmd.Parameters.AddWithValue("vPRESENTILLNESSDUETO", objClaimReimburseBO.PRESENTILLNESSDUETO);
            Inscmd.Parameters.AddWithValue("vTYPEOFANESTHESIA", objClaimReimburseBO.TYPEOFANESTHESIA);
            Inscmd.Parameters.AddWithValue("vPULSE", objClaimReimburseBO.PULSE);

            Inscmd.Parameters.AddWithValue("vCNS", objClaimReimburseBO.CNS);
            Inscmd.Parameters.AddWithValue("vCONGENT_DISEASE", objClaimReimburseBO.CONGENT_DISEASE);
            Inscmd.Parameters.AddWithValue("vCONSANG_MARRIAGE", objClaimReimburseBO.CONSANG_MARRIAGE);
            Inscmd.Parameters.AddWithValue("vSMOKING", objClaimReimburseBO.SMOKING);

            Inscmd.Parameters.AddWithValue("vEPILEPSY", objClaimReimburseBO.EPILEPSY);
            Inscmd.Parameters.AddWithValue("vCANCER", objClaimReimburseBO.CANCER);
            Inscmd.Parameters.AddWithValue("vARTHRITIS", objClaimReimburseBO.ARTHRITIS);
            if (objClaimReimburseBO.DUTYDOC_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vDUTYDOC_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vDUTYDOC_CHARGES", objClaimReimburseBO.DUTYDOC_CHARGES);
            }

            if (objClaimReimburseBO.ASSTSURGEON_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vASSTSURGEON_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vASSTSURGEON_CHARGES", objClaimReimburseBO.ASSTSURGEON_CHARGES);
            }
            if (objClaimReimburseBO.ANESTHESIA_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vANESTHESIA_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vANESTHESIA_CHARGES", objClaimReimburseBO.ANESTHESIA_CHARGES);
            }
            if (objClaimReimburseBO.ICU_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vICU_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vICU_CHARGES", objClaimReimburseBO.ICU_CHARGES);
            }
            if (objClaimReimburseBO.BEDSIDE_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vBEDSIDE_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vBEDSIDE_CHARGES", objClaimReimburseBO.BEDSIDE_CHARGES);
            }

            if (objClaimReimburseBO.CONSUMABLES_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vCONSUMABLES_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vCONSUMABLES_CHARGES", objClaimReimburseBO.CONSUMABLES_CHARGES);
            }
            if (objClaimReimburseBO.DIET_CHARGES == 0)
            {
                Inscmd.Parameters.AddWithValue("vDIET_CHARGES", DBNull.Value);
            }
            else
            {
                Inscmd.Parameters.AddWithValue("vDIET_CHARGES", objClaimReimburseBO.DIET_CHARGES);
            }
            Inscmd.Parameters.AddWithValue("vPACKAGE_PROC2", objClaimReimburseBO.PACKAGE_PROC2);
            Inscmd.Parameters.AddWithValue("vPACKAGE_RATE2", objClaimReimburseBO.PACKAGE_RATE2);

            Inscmd.Parameters.AddWithValue("vPACKAGE_PROC3", objClaimReimburseBO.PACKAGE_PROC3);
            Inscmd.Parameters.AddWithValue("vPACKAGE_RATE3", objClaimReimburseBO.PACKAGE_RATE3);
            Inscmd.Parameters.AddWithValue("vPACKAGE_PROC4", objClaimReimburseBO.PACKAGE_PROC4);
            Inscmd.Parameters.AddWithValue("vPACKAGE_RATE4", objClaimReimburseBO.PACKAGE_RATE4);

            Inscmd.Parameters.AddWithValue("vPACKAGE_PROC5", objClaimReimburseBO.PACKAGE_PROC5);
            Inscmd.Parameters.AddWithValue("vPACKAGE_RATE5", objClaimReimburseBO.PACKAGE_RATE5);

            OleDbParameter Reffno = null;
            if (reqType.Equals("UPDATE"))
            {
                Inscmd.Parameters.AddWithValue("VFILES", objClaimReimburseBO.FILES);
                Inscmd.Parameters.AddWithValue("VFILEREMARKS", objClaimReimburseBO.FILE_REMARKS);
                Inscmd.Parameters.AddWithValue("VREFNO", objClaimReimburseBO.REFNO);
            }
            else
            {
                Reffno = new OleDbParameter("@REFF_NO", OleDbType.VarChar);
                Reffno.Direction = ParameterDirection.Output;
                Reffno.Size = 30;
                Inscmd.Parameters.Add(Reffno);
            }
            conn.Open();
            Inscmd.ExecuteNonQuery();
            conn.Close();

            if (reqType.Equals("REQUEST"))
            {
                reff_no = Reffno.Value.ToString();
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Inscmd != null) Inscmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return reff_no;
    }

    public void UpdateClaimReImbusementUploadedFile(string refno, string files, string fileremarks)
    {
        OleDbCommand Inscmd = null;
        try
        {
            Inscmd = new OleDbCommand("CLAIMREIMBURSE_FILE", conn);
            Inscmd.CommandType = CommandType.StoredProcedure;
            Inscmd.Parameters.AddWithValue("vrefno", refno);
            Inscmd.Parameters.AddWithValue("vFILES", files);
            Inscmd.Parameters.AddWithValue("vFILE_REMARKS", fileremarks);
            conn.Open();
            Inscmd.ExecuteNonQuery();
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
            if (Inscmd != null) Inscmd.Dispose();
        }
    }

    public DataTable FillClaimsReImbursement(string entitytype, string entitycode, string userid, string Condition, string sess_tpaZone, string tpaZone, string searchQry, string searchValue)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dtClaim = null;

        string query = "";

        try
        {
             query = @"SELECT REFNO,PR_MOBILE,PR_NAME,HOSPNAME,PR_TPA,PR_TPAID,TPAZONE,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                        CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)  REQTIME ,
                        CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7) AUTHORIZEDTIME,APPROVEDBY,
                        (CASE WHEN VREMARKS IS NULL THEN NULL ELSE SUBSTRING(VREMARKS,0,20)+'...' END) VREMARKS,DATETIME1 DATEORDER1,
                        AUTHORIZEDTIME DATEORDER2 FROM CLAIM_REIMBURSE ";

            if (entitytype.Equals("HS"))
            {
                query = query + " WHERE USERID=? ";
                if (searchQry.Length > 3)
                {
                    query = query + searchQry;
                }
                else if (Condition.Length > 3)
                {
                    query = query + Condition;
                }
            }
            else
            {
                if (sess_tpaZone.Equals(tpaZone))
                {
                    query = query + " WHERE PR_TPACODE=? AND TPAZONE=? " + Condition;
                }
                else
                {
                    query = query + " WHERE PR_TPACODE=?  ";
                    if (Condition.Length > 3)
                    {
                        query = query + Condition;
                    }
                    else if (searchQry.Length > 3)
                    {
                        query = query + searchQry;
                    }
                }
            }
            cmd = new OleDbCommand(query, conn);
            if (entitytype.Equals("HS"))
            {
                cmd.Parameters.AddWithValue("userid", userid);
                if (searchQry.Length > 3)
                {
                    cmd.Parameters.AddWithValue("searchValue1", searchValue);
                    cmd.Parameters.AddWithValue("searchValue2", searchValue);
                    cmd.Parameters.AddWithValue("searchValue3", searchValue);
                    cmd.Parameters.AddWithValue("searchValue4", searchValue);
                    cmd.Parameters.AddWithValue("searchValue5", searchValue);
                    cmd.Parameters.AddWithValue("searchValue6", searchValue);
                    cmd.Parameters.AddWithValue("searchValue7", searchValue);
                }
            }
            else
            {
                if (sess_tpaZone.Equals(tpaZone))
                {
                    cmd.Parameters.AddWithValue("entitycode", entitycode);
                    cmd.Parameters.AddWithValue("TPAZONE", sess_tpaZone);
                }
                else
                {
                    cmd.Parameters.AddWithValue("entitycode", entitycode);
                    if (searchQry.Length > 3)
                    {
                        cmd.Parameters.AddWithValue("searchValue1", searchValue);
                        cmd.Parameters.AddWithValue("searchValue2", searchValue);
                        cmd.Parameters.AddWithValue("searchValue3", searchValue);
                        cmd.Parameters.AddWithValue("searchValue4", searchValue);
                        cmd.Parameters.AddWithValue("searchValue5", searchValue);
                        cmd.Parameters.AddWithValue("searchValue6", searchValue);
                    }
                }
            }

            adpt = new OleDbDataAdapter(cmd);
            dtClaim = new DataTable();
            adpt.Fill(dtClaim);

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
        return dtClaim;
    }

    public void ClaimReimburseCancel(string refno, string entitytype, string canrem, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("CLAIMREIMBURSE_CANCEL", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vREFNO", refno);
            cmd.Parameters.AddWithValue("vENTITYTYPE", entitytype);
            cmd.Parameters.AddWithValue("vCancelRem", canrem);
            cmd.Parameters.AddWithValue("vCanelledBy", userid);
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

    public string GetClaimReimbursementTparesponse(string refno, string hid)
    {
        string tparesponse = "";
        OleDbDataReader rdr = null;
        OleDbCommand cmd = null;

        try
        {
            string Qry = "SELECT TPARESPONSE FROM CLAIM_REIMBURSE_HIST WHERE REFNO = ? and HID=? ";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("vhistoryId", hid);

            conn.Open();
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
                tparesponse = rdr["TPARESPONSE"].ToString();
            conn.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (rdr != null)
            {
                rdr.Close();
                rdr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return tparesponse;
    }

    public void ClaimsReimbursementValidation(string refno, string hid, string userid, string validationrem)
    {
        OleDbCommand Cmd = null;

        try
        {
            Cmd = new OleDbCommand("CLAIMREIMBURSE_VALIDATION", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("vrefno", refno);
            Cmd.Parameters.AddWithValue("vHID", hid);
            Cmd.Parameters.AddWithValue("vVID", userid);
            Cmd.Parameters.AddWithValue("vVREMARKS", validationrem);
            conn.Open();
            Cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public void InsertClaimsReimburseResponse(ClaimReimburseBO objClaimReimburseBO, string userole)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("CLAIMREIMBURSE_RESPONSE", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("RefNo", objClaimReimburseBO.REFNO);
            cmd.Parameters.AddWithValue("vCLAIMNO", objClaimReimburseBO.CLAIMNO);
            cmd.Parameters.AddWithValue("tparesponse", objClaimReimburseBO.TPARESPONSE);
            cmd.Parameters.AddWithValue("vCLAIMSTATUS", objClaimReimburseBO.CLAIMSTATUS);

            cmd.Parameters.AddWithValue("APPAMOUNT", objClaimReimburseBO.APPAMOUNT);
            cmd.Parameters.AddWithValue("APPAMOUNTWORDS", objClaimReimburseBO.APPAMOUNTWORDS);
            cmd.Parameters.AddWithValue("APPROVEDBY", objClaimReimburseBO.APPROVEDBY);
            cmd.Parameters.AddWithValue("REMARKS", objClaimReimburseBO.REMARKS);

            cmd.Parameters.AddWithValue("ROOMRENT", objClaimReimburseBO.ROOMRENT);
            cmd.Parameters.AddWithValue("DOCTORFEE", objClaimReimburseBO.DOCFEES);
            cmd.Parameters.AddWithValue("vTPAOTHERCAPS", objClaimReimburseBO.TPAOTHERCAPS);
            cmd.Parameters.AddWithValue("totalappamount", objClaimReimburseBO.TOTALAPPAMOUNT);

            cmd.Parameters.AddWithValue("vDISP_CLINICS", "");
            cmd.Parameters.AddWithValue("vADVISEDBY", "");
            cmd.Parameters.AddWithValue("vTPA_FILENO", "");
            cmd.Parameters.AddWithValue("vICUCAP", objClaimReimburseBO.ICUCAP);

            cmd.Parameters.AddWithValue("vMEDICINE_CAP", objClaimReimburseBO.MEDICINE_CAP);
            cmd.Parameters.AddWithValue("vINVESTIGATION_CAP", objClaimReimburseBO.INVESTIGATION_CAP);
            cmd.Parameters.AddWithValue("vSURGEON_CAP", objClaimReimburseBO.SURGEON_CAP);
            cmd.Parameters.AddWithValue("vASSTSURGEON_CAP", objClaimReimburseBO.ASSTSURGEON_CAP);

            cmd.Parameters.AddWithValue("vANESTHESIA_CAP", objClaimReimburseBO.ANESTHESIA_CAP);
            cmd.Parameters.AddWithValue("vOT_CAP", objClaimReimburseBO.OT_CAP);
            cmd.Parameters.AddWithValue("vDURSTAY_CAP", objClaimReimburseBO.DURSTAY_CAP);
            cmd.Parameters.AddWithValue("vOTPACKAGE_CAP", objClaimReimburseBO.OTPACKAGE_CAP);

            cmd.Parameters.AddWithValue("vuserole", userole);
            cmd.Parameters.AddWithValue("vSP_APPCLAIMTYPE", objClaimReimburseBO.SP_APPCLAIMTYPE);
            cmd.Parameters.AddWithValue("vSP_CLAIMTYPECAP", objClaimReimburseBO.SP_CLAIMTYPECAP);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception Ex)
        {
            throw;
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

    public DataTable FillReImbursementClaimMemberMultiView(string searchType, string memberid)
    {
        string Qry = "";

        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;

        try
        {
            switch (searchType)
            {
                case "Processed":
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=? AND TPARESPONSE IS NOT NULL";
                        break;
                    }
                case "UnProcessed":
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=? AND TPARESPONSE IS NULL";
                        break;
                    }
                case "IP":
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=? AND CLAIMTYPE=?";
                        break;
                    }
                case "OP":
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=? AND CLAIMTYPE=?";
                        break;
                    }
                case "SP":
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=? AND CLAIMTYPE=?";
                        break;
                    }
                default:
                    {
                        Qry = @"SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,
                          (CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(DATETIME,DATETIME1,100),7)) DATETIME,
                          (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(DATETIME,AUTHORIZEDTIME,100),7))AUTHORIZEDTIME,
                          APPROVEDBY,VREMARKS FROM CLAIM_REIMBURSE WHERE PR_TPAID=?";
                        break;
                    }
            }
            dt = new DataTable();
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@vPR_TPAID", memberid);
            if (searchType.Equals("OP") || searchType.Equals("IP") || searchType.Equals("SP"))
            {
                cmd.Parameters.AddWithValue("@vCLAIMTYPE", searchType);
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

    public DataTable FillReImbursementClaimHistory(string refno, string hid)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable claimdt = null;
        try
        {
            string sql = "SELECT * FROM CLAIM_REIMBURSE_HIST WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            adpt = new OleDbDataAdapter(cmd);
            claimdt = new DataTable();
            adpt.Fill(claimdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return claimdt;
    }

    public DataTable FillReImbursementOnlineAccesss(string policyno)
    {
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable claimdt = null;
        try
        {
            string sql = @"SELECT REFNO,CLAIMTYPE,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TREATMENTCOST,APPAMOUNT,CLAIMSTATUS,
                         (CONVERT(VARCHAR(10),DATETIME1,103) +' '+ RIGHT( CONVERT(VARCHAR(10),DATETIME1,103),7)) CLAIMSUBTIME,
                         (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103) +' '+ RIGHT( CONVERT(VARCHAR(10),AUTHORIZEDTIME ,103),7)) CLAIMPROTIME,APPROVEDBY FROM 
                         CLAIM_REIMBURSE where UPPER(PR_POLNO)=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@policyno", policyno);
            adpt = new OleDbDataAdapter(cmd);
            claimdt = new DataTable();
            adpt.Fill(claimdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return claimdt;
    }


    #region ClaimsMIS
    public DataTable GenerateMIS(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
        string condition = "";
        string query = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
            }
            if (claimsbo.edc_status != string.Empty)
            {
                condition += " AND edc_status=? ";

            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                }
            }
            if (claimsbo.BtnType.Equals("ED-CLAIMS"))
            {
                condition += " AND edc_status is not null ";
            }
            switch (entitytype)
            {
                case "T":
                    query = "SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)  REQTIME,CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7) AUTHORIZEDTIME,TIMEDIFF,APPROVEDBY,DATETIME1 DATEORDER1,AUTHORIZEDTIME DATEORDER2,NOMINEE FROM CLAIM_REIMBURSE a left outer join    PAYER_MEMBNOMINEE c  on  c.MEMBERID=A.PR_TPAID  AND PR_TPACODE=? " + condition + " " + dateQuery + " ORDER BY dateorder1 DESC";
                    break;
                case "I":
                    query = "SELECT REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,CLAIMTYPE,TREATMENTCOST,TOTALAPPAMOUNT,CLAIMSTATUS,CONVERT(VARCHAR(10),DATETIME1,103)+' '+ RIGHT(CONVERT(VARCHAR,DATETIME1,100),7)  REQTIME,CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7) AUTHORIZEDTIME,TIMEDIFF,APPROVEDBY,DATETIME1 DATEORDER1,AUTHORIZEDTIME DATEORDER2,'' NOMINEE FROM CLAIM_REIMBURSE  WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " ORDER BY dateorder1 DESC";
                    break;
            }

            cmd = new OleDbCommand(query, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE);
            }

            if (claimsbo.edc_status != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.edc_status.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }


            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    //msg = "This is the report between " + claimsbo.FromDate.Trim() + " and " + claimsbo.ToDate.Trim() + "";
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt;
    }

    public DataTable Generate_PieChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string sql = "";
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                //msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                //  msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                // msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                // msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                // msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                // msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                // msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                // msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    // msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'+?+'%'";
                    // msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                //  msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            //else
            //{
            //    msg = " wise Number of Cases for last 30 days " + msg;
            //}
            switch (entitytype)
            {
                case "T":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            sql = "SELECT datename(MONTH,datetime1) as MONTH,ROUND(COUNT(refno),0) COUNT,MAX(DATEPART(Month,DATETIME1)) orderdata FROM CLAIM_REIMBURSE  WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY  datename(MONTH,datetime1) ,DATEPART(Month,DATETIME1)";
                            // msg = " Month " + msg;
                        }
                        else
                        {
                            sql = "SELECT claimstatus,COUNT(refno)count FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY claimstatus";
                            msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        sql = "SELECT (case(hospcode) when 'OTHERS' THEN 'Other Hospitals' else MAX(HOSPNAME) END) HOSPNAME,COUNT(refno)count,hospcode FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        //msg = " Hospital " + msg;
                    }
                    break;
                case "I":
                    if (claimsbo.HOSPCODE != string.Empty)
                    {
                        if ((claimsbo.CLAIMSTATUS != string.Empty) && (claimsbo.HOSPCODE != string.Empty))
                        {
                            sql = "SELECT datename(MONTH,datetime1) as MONTH,ROUND(COUNT(refno),0) COUNT,MAX(DATEPART(Month,DATETIME1)) orderdata FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY TO_CHAR(DATETIME,'MONTH'),TO_CHAR(DATETIME,'MM')";
                            //  msg = " Month " + msg;
                        }
                        else
                        {
                            sql = "SELECT claimstatus,COUNT(refno)count FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY claimstatus";
                            // msg = " Status " + msg;
                        }
                    }
                    else
                    {
                        sql = "SELECT (case(hospcode) when 'OTHERS' THEN 'Other Hospitals' else MAX(HOSPNAME) END) HOSPNAME,COUNT(refno)count,hospcode FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY hospcode";
                        // msg = " Hospital " + msg;
                    }
                    break;
            }

            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable Generate_BarChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string sql = "";
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                // msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                //msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                // msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                //msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                // msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                // msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                //msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                //msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    // msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'||?||'%'";
                    // msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                //  msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                //  msg = " wise Number of Cases for last 30 days " + msg;
            }
            switch (entitytype)
            {
                case "T":
                    sql = "SELECT datename(MONTH,datetime1) as MONTH,MAX(YEAR(DATETIME1)) YEAR,ROUND(COUNT(refno),0) COUNT,MAX(left(convert(varchar,datetime1,111),7))orderdata  FROM CLAIM_REIMBURSE    WHERE PR_TPACODE=? " + condition + " " + dateQuery + " GROUP BY datename(MONTH,datetime1),left(convert(varchar,datetime1,111),7) ORDER BY orderdata ASC";
                    break;
                case "I":
                    sql = "  SELECT datename(MONTH,datetime1) as MONTH,MAX(YEAR(DATETIME1)) YEAR,ROUND(COUNT(refno),0) COUNT,MAX(left(convert(varchar,datetime1,111),7))orderdata  FROM CLAIM_REIMBURSE  WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " GROUP BY datename(MONTH,datetime1),left(convert(varchar,datetime1,111),7) ORDER BY orderdata ASC";
                    break;
            }
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateSPClaims(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
        string condition = "";
        string query = "";
        string inscompcode = "Select Insurance";
        string village = "Select Village";
        string familytype = "Select Family Type";
        string specialclaimtype = "Select Special Claim Type";
        string status = "Select Status";
        string zone = "Select TPA Zone";
        string hospcode = "Select Hospital/Lab";
        string tpacode = "0";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;

        try
        {
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                status = claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                hospcode = claimsbo.HOSPCODE;
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                zone = claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                tpacode = claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                inscompcode = claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                village = claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                familytype = claimsbo.FAMILYTYPE;
            }
            if (claimsbo.SP_CLAIMTYPE != string.Empty)
            {
                condition += " AND SP_CLAIMTYPE LIKE '%'+?+'%'";
                specialclaimtype = claimsbo.SP_CLAIMTYPE;
            }
            switch (entitytype)
            {
                case "T":
                    query = "SELECT SPCLAIMTYPE,COUNT(refno) total,SUM(reqamt) reqamt,SUM(appamt) appamt,'" + claimsbo.FromDate + "' as fromdate,'" + claimsbo.ToDate + "' as todate,'" + status + "' as status,'" + zone + "' as zone,'" + hospcode + "' as hospcode,'" + inscompcode + "' as inscompcode,'0' as tpacode,'" + village + "' as village,'" + familytype + "' as familytype,'" + specialclaimtype + "' as specialclaimtype FROM(SELECT  DISTINCT lTRIM(SUBSTRing(txt,CHARINDEX (txt, '|', 1) + 1,CHARINDEX (txt, '|', 1)- CHARINDEX (txt, '|', 1) -1 )) AS SPCLAIMTYPE,refno,reqamt,appamt FROM (SELECT '|'+SP_CLAIMTYPE+'|' AS txt,refno,SP_CLAIMTYPE,ISNULL((dbo.Translate(UPPER(ltrim(TREATMENTCOST)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) reqamt,ISNULL((dbo.Translate(UPPER(ltrim(APPAMOUNT )),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) appamt,DATETIME1 FROM CLAIM_REIMBURSE WHERE claimtype='SP' AND PR_TPACODE=? " + condition + " " + dateQuery + ")a CONNECT BY LEVEL <=dataLENGTH(txt)-dataLENGTH(REPLACE(txt,'|',''))-1 ) GROUP BY SPCLAIMTYPE ORDER BY SPCLAIMTYPE ";
                    break;
                case "I":
                    query = "SELECT SPCLAIMTYPE,COUNT(refno) total,SUM(reqamt) reqamt,SUM(appamt) appamt,'" + claimsbo.FromDate + "' as fromdate,'" + claimsbo.ToDate + "' as todate,'" + status + "' as status,'" + zone + "' as zone,'" + hospcode + "' as hospcode,'" + inscompcode + "' as inscompcode,'" + tpacode + "' as tpacode,'" + village + "' as village,'" + familytype + "' as familytype,'" + specialclaimtype + "' as specialclaimtype FROM(SELECT  DISTINCT lTRIM(SUBSTRing(txt,CHARINDEX(txt, '|', 1) + 1,CHARINDEX (txt, '|', 1)- CHARINDEX (txt, '|', 1) -1 )) AS SPCLAIMTYPE,refno,reqamt,appamt FROM (SELECT '|'+SP_CLAIMTYPE+'|' AS txt,refno,SP_CLAIMTYPE,ISNULL((dbo.Translate(UPPER(trim(TREATMENTCOST)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) reqamt,ISNULL((dbo.Translate(UPPER(ltrim(APPAMOUNT )),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')),0) appamt,DATETIME1 FROM CLAIM_REIMBURSE WHERE claimtype='SP' AND PR_INSCOMP=? " + condition + " " + dateQuery + ")a CONNECT BY LEVEL <=dataLENGTH(txt)-dataLENGTH(REPLACE(txt,'|',''))-1 ) GROUP BY SPCLAIMTYPE ORDER BY SPCLAIMTYPE";
                    break;
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }






            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }

            if (claimsbo.SP_CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
            }
            if ((claimsbo.FromDate != string.Empty) && (claimsbo.ToDate != string.Empty))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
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
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable Generate_TATChart(ReImbursementClaimsMISBO claimsbo, string entitytype, string entitycode)
    {
        string sql = "";
        string msg = "";
        string condition = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;


        try
        {
            string dateQuery = GetDateQuery(claimsbo.FromDate, claimsbo.ToDate, claimsbo.FilterType);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                condition += " AND CLAIMTYPE=? ";
                msg = " CLAIMTYPE : " + claimsbo.CLAIMTYPE;
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                condition += " AND CLAIMSTATUS=? ";
                msg += " , Status : " + claimsbo.CLAIMSTATUS;
            }
            if (claimsbo.HOSPCODE != string.Empty)
            {
                condition += " AND HOSPCODE=? ";
                msg += " , Hospital : " + claimsbo.HOSPCODE.Replace("'", "").Replace("&", "and");
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                condition += " AND TPAZONE=? ";
                msg += " , ZONE : " + claimsbo.TPAZONE;
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                condition += " AND PR_TPACODE=? ";
                msg += " , TPA : " + claimsbo.PR_TPACODE;
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                condition += " AND pr_inscomp=? ";
                msg += " , Insurance : " + claimsbo.pr_inscomp;
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                condition += " AND VILLAGE=?";
                msg += " , Village : " + claimsbo.VILLAGE;
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                condition += " AND FAMILYTYPE=? ";
                msg += " , Family Type : " + claimsbo.FAMILYTYPE;
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    condition += " AND VISITTYPE=? ";
                    msg += " , Visit Type : " + claimsbo.VISITTYPE;
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    condition += " AND SP_CLAIMTYPE LIKE '%'+?+'%'";
                    msg += " , Special Claim Type : " + claimsbo.SP_CLAIMTYPE;
                }
            }
            if (claimsbo.FromDate.Length == 10 && claimsbo.ToDate.Length == 10)
            {
                msg = " wise Number of Cases for " + msg + " between " + claimsbo.FromDate + " and " + claimsbo.ToDate;
            }
            else
            {
                msg = " wise Number of Cases for last 30 days " + msg;
            }
            switch (entitytype)
            {
                case "T":
                    sql = "SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,ROUND(COUNT(refno),0) COUNT,MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(datediff(MINUTE,AUTHORIZEDTIME,datetime1)) timediff,('TAT 0 to 4 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 0 AND 240 GROUP BY left(convert(varchar,datetime1,111),7) UNION SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,ROUND(COUNT(refno),0) COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata, MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 4 to 10 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 240 AND 600  GROUP BY left(convert(varchar,datetime1,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 10 to 24 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + " AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 600 AND 1440 GROUP BY left(convert(varchar,datetime1,111),7)" +
                "UNION SELECT  MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 1 to 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 1440 AND 14400 GROUP BY left(convert(varchar,datetime1,111),7)" +
                "UNION SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT > 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) >14400 GROUP BY left(convert(varchar,datetime1,111),7) ORDER BY orderdata ASC";

                    break;
                case "I":
                    sql = "SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,ROUND(COUNT(refno),0) COUNT,MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(datediff(MINUTE,AUTHORIZEDTIME,datetime1)) timediff,('TAT 0 to 4 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 0 AND 240 GROUP BY left(convert(varchar,datetime1,111),7)" +
                    "UNION SELECT     MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,ROUND(COUNT(refno),0) COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata, MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 4 to 10 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 240 AND 600  GROUP BY left(convert(varchar,datetime1,111),7)" +
                    "UNION SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 10 to 24 hour')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + " AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 600 AND 1440 GROUP BY left(convert(varchar,datetime1,111),7)" +
                    "UNION SELECT  MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT 1 to 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) BETWEEN 1440 AND 14400 GROUP BY left(convert(varchar,datetime1,111),7)" +
                    "UNION SELECT MAX(DATENAME(M,datetime1))MONTH,MAX(YEAR(datetime1)) as  YEAR,COUNT(refno)COUNT, MAX(left(convert(varchar,datetime1,111),7)) orderdata,MAX(Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0)) timediff,('TAT > 10 day')TAT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? " + condition + " " + dateQuery + "  AND Round((CAST((AUTHORIZEDTIME)-(DATETIME1)as numeric)*1440),0) >14400 GROUP BY left(convert(varchar,datetime1,111),7) ORDER BY orderdata ASC";

                    break;
            }
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());

                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());



                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());

                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());



                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());

                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());



                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (claimsbo.CLAIMTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimtype", claimsbo.CLAIMTYPE.Trim());
            }
            if (claimsbo.CLAIMSTATUS != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vclaimstatus", claimsbo.CLAIMSTATUS.Trim());
            }

            if (claimsbo.HOSPCODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vhospcode", claimsbo.HOSPCODE.Trim());
            }
            if (claimsbo.TPAZONE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpazone", claimsbo.TPAZONE.Trim());
            }
            if (claimsbo.PR_TPACODE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vtpacode", claimsbo.PR_TPACODE.Trim());
            }
            if (claimsbo.pr_inscomp != string.Empty)
            {
                cmd.Parameters.AddWithValue("@vinscode", claimsbo.pr_inscomp.Trim());
            }
            if (claimsbo.VILLAGE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@VILLAGE", claimsbo.VILLAGE.Trim());
            }
            if (claimsbo.FAMILYTYPE != string.Empty)
            {
                cmd.Parameters.AddWithValue("@FAMILYTYPE", claimsbo.FAMILYTYPE.Trim());
            }
            if (claimsbo.CLAIMTYPE == "OP")
            {
                if (claimsbo.VISITTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@VISITTYPE", claimsbo.VISITTYPE.Trim());
                }
            }
            if (claimsbo.CLAIMTYPE == "SP")
            {
                if (claimsbo.SP_CLAIMTYPE != string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SPCLAIMTYPE", claimsbo.SP_CLAIMTYPE.Trim());
                }
            }
            if ((claimsbo.FromDate.Length == 10) && (claimsbo.ToDate.Length == 10))
            {
                if (objHelperUI.IsDate(claimsbo.FromDate.Trim(), claimsbo.ToDate.Trim()))
                {
                    if (claimsbo.FilterType == "BT")
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@fromparam", claimsbo.FromDate.Trim());
                        cmd.Parameters.AddWithValue("@tillparam", claimsbo.ToDate.Trim());
                    }
                }
            }
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null)
                adpt.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    private string GetDateQuery(string FromDate, string txtToDate, string DateFilter)
    {
        HelperUI objHelperUI = new HelperUI();
        string dateQuery = "";
        string calender1 = FromDate.Trim();
        string calender2 = txtToDate.Trim();
        if (objHelperUI.IsDate(calender1, calender2))
        {
            if (DateFilter == "ST")
            {
                dateQuery = @" and DATETIME1 BETWEEN (CONVERT(datetime,?,103))  AND (CONVERT(datetime,?,103))+1 ";
            }
            else if (DateFilter == "AT")
            {
                dateQuery = @" and AUTHORIZEDTIME BETWEEN (CONVERT(datetime,?,103))  AND (CONVERT(datetime,?,103))+1 ";
            }
            else
            {
                dateQuery = @" AND ( (BETWEEN (CONVERT(datetime,?,103))  AND (CONVERT(datetime,?,103))+1) OR (BETWEEN (CONVERT(datetime,?,103))  AND (CONVERT(datetime,?,103))+1) ";
            }
        }
        else
        {
            if (DateFilter == "ST")
            {
                dateQuery = " AND DATETIME1 >=GETDATE()-30 ";
            }
            else if (DateFilter == "AT")
            {
                dateQuery = " AND AUTHORIZEDTIME >=GETDATE()-30 ";
            }
            else
            {
                dateQuery = " AND ( ( DATETIME1 >=GETDATE()-30) OR (AUTHORIZEDTIME >=GETDATE()-30) )";
            }
        }
        return dateQuery;
    }
    #endregion

    #region CLAIM EPAYMENT
    public DataTable FillEFTFiles(string searchquery, string condquery, string searchstr, string payercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT a.*,(CONVERT(VARCHAR(10),CREATIONTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,CREATIONTIME,100),7))CREATIONTIME1,(CONVERT(VARCHAR(10),CONFIRMTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,CONFIRMTIME,100),7))CONFIRMTIME1 FROM PAYER_REIMBEFTFILE a WHERE PAYERCODE=? " + searchquery + condquery;
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("ventitycode", payercode);
            if (searchquery.Length > 5)
            {
                cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
            }
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillPaymentData(string searchquery, string condquery, string hospcode, string searchstr, string payercode)
    {

        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = " SELECT z.* FROM (SELECT a.REFNO,PR_NAME, ENTITYNAME,PR_TPAID,CLAIMTYPE, BILLTOT, CLAIMAPPAMOUNT,CLAIMSTATUS, CLAIMPROTIME1,PR_TPACODE,HOSPCODE, CLAIMPROTIME,a.EFTFILEID,(CASE WHEN b.STATUS IS NULL THEN a.STATUS ELSE b.STATUS END) STATUS ,b.EFTREFID,b.CANCELTIME,b.CREATIONTIME, (CONVERT(VARCHAR(10),b.CREATIONTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.CREATIONTIME,100),7))CREATIONTIME1 ,b.CREATEDBY,b.CONFIRMBY,b.CONFIRMTIME, (CONVERT(VARCHAR(10),b.CONFIRMTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,b.CONFIRMTIME,100),7))CONFIRMTIME1,'N' CHKBOX FROM (SELECT a.REFNO,PR_NAME, ENTITYNAME,PR_TPAID,CLAIMTYPE, BILLTOT, CLAIMAPPAMOUNT,CLAIMSTATUS, CLAIMPROTIME1,PR_TPACODE,HOSPCODE, CLAIMPROTIME,b.EFTFILEID,(CASE WHEN b.PAYMENTSTATUS IS NULL THEN 'UNPAID' ELSE b.PAYMENTSTATUS END) STATUS   FROM (SELECT REFNO,PR_NAME,HOSPNAME ENTITYNAME,PR_TPAID,CLAIMTYPE,TREATMENTCOST BILLTOT,TOTALAPPAMOUNT CLAIMAPPAMOUNT,CLAIMSTATUS, (CONVERT(VARCHAR(10),AUTHORIZEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AUTHORIZEDTIME,100),7))CLAIMPROTIME1,PR_TPACODE,HOSPCODE,AUTHORIZEDTIME CLAIMPROTIME FROM CLAIM_REIMBURSE WHERE PR_TPACODE=? AND TOTALAPPAMOUNT>0 ) a LEFT OUTER JOIN PAYER_REIMB_EFTDATA b ON(a.refno=b.refno)) a LEFT OUTER JOIN PAYER_REIMBEFTFILE b ON(a.EFTFILEID=b.EFTFILEID))z WHERE refno IS NOT NULL  " + condquery + searchquery;
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("ventitycode", payercode);

            if (hospcode.Length > 1)
            {
                cmd.Parameters.AddWithValue("HOSPCODE", hospcode);
            }
            if (searchquery.Length > 5)
            {
                if ((searchstr.Length == 10) && searchstr.Contains("/"))
                {
                    cmd.Parameters.AddWithValue("vsearchstr1", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr2", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr3", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("vsearchstr4", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr5", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr6", searchstr);
                    cmd.Parameters.AddWithValue("vsearchstr7", searchstr);
                }
            }
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateConfYes(string confrem, string informdate, string Eftfileid, string userid, string entitycode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE PAYER_REIMBEFTFILE SET STATUS=?,CONFIRMBY=?,CONFIRMTIME=sysdatetime(),CONFIRMREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "PAID");
            cmd.Parameters.AddWithValue("vCONFIRMBY", userid);
            // cmd.Parameters.AddWithValue("vCONFIRMTIME",Convert.ToDateTime(informdate));
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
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

    public void UpdateCancelYes(string confrem, string Eftfileid, string userid, string entitycode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE PAYER_REIMBEFTFILE SET STATUS=?,CANCELMBY=?,CANCELTIME=SYSDATETIME(),CANCELREM=? WHERE EFTFILEID=? AND PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("vCONFIRMBY", userid);
            cmd.Parameters.AddWithValue("vCONFIRMREM", confrem);
            cmd.Parameters.AddWithValue("vEftfileid", Eftfileid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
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

    public DataTable FillEFTData()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT * FROM PAYER_REIMB_EFTDATA WHERE 1=2";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillClaimData(string refno, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT ROW_NUMBER() OVER (ORDER BY REFNO ASC) SLNO ,s.IFSCCODE,'' ACCTYPEID,s.ACCNO,s.PR_NAME BENEFICIARY,'' HNO,s.STREET,s.LOC,s.AREACODE,s.CLAIMAPPAMOUNT,s.REFNO+': '+s.PR_NAME,s.STATUS,s.REFNO,s.HOSPCODE,s.HOSPNAME,s.BILLTOT FROM(SELECT ROW_NUMBER() OVER (ORDER BY REFNO ASC) SLNO,a.IFSCCODE,a.ACCNO,a.LOC,a.CLAIMAPPAMOUNT,a.PR_NAME,'VALID' STATUS,(CASE WHEN a.ACCNO IS NULL THEN 1 ELSE 0 END) ORDERDATA,a.REFNO,a.HOSPCODE,a.HOSPNAME,a.BILLTOT,a.STREET,a.PR_PINCODE AREACODE FROM(SELECT REFNO,PR_NAME,HOSPNAME,HOSPCODE,TOTALAPPAMOUNT CLAIMAPPAMOUNT,ISNULL(TREATMENTCOST,0) BILLTOT,''IFSCCODE,PR_BANK,PR_MICRCODE,PR_ACCNO ACCNO,BANK_LOC LOC,PR_ADD STREET,PR_PINCODE FROM CLAIM_REIMBURSE WHERE  TOTALAPPAMOUNT>0 AND PR_TPACODE=?)a)s WHERE refno IN(" + refno + ") ORDER BY ORDERDATA ASC ";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetBankDetails(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        try
        {
            string sql = "select ISNULL(CAST(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HC_REFNO')  AS  nvarchar(max)), '') NEXTVAL,ACCNO,MGREMAIL,FMEMAIL,ENTITYNAME from PAYER_BANK a,MASTERBANK b where a.BANKCODE=b.ENTITYCODE AND PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        { }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void Insertreimbeftfile(string eftrefid, string entitycode, string strFile, double totalamt, int createcount, string userid, DataTable eftfiledt)
    {

        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "INSERT INTO PAYER_REIMBEFTFILE(EFTFILEID,PAYERCODE,EFTFILE,EFTREFID,TOTALAMT,TOTALCOUNT,STATUS,CREATIONTIME,CREATEDBY) VALUES(?,?,?,?,?,?,?,SYSDATETIME(),?)";



            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vEFTFILEID", eftrefid);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vEFTFILE", strFile);
            cmd.Parameters.AddWithValue("vEFTREFID", eftrefid);
            cmd.Parameters.AddWithValue("vTOTALAMT", totalamt);
            cmd.Parameters.AddWithValue("vTOTALCOUNT", createcount);
            cmd.Parameters.AddWithValue("vSTATUS", "UNPAID");
            cmd.Parameters.AddWithValue("vCREATEDBY", userid);

            conn.Open();
            cmd.ExecuteNonQuery();

            string sql1 = "SELECT * FROM PAYER_REIMB_EFTDATA WHERE 1=2";
            cmd1 = new OleDbCommand(sql1, conn);
            oda = new OleDbDataAdapter(cmd1);
            dt = new DataTable();
            oda.Fill(dt);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(oda);
            oda.Update(eftfiledt);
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

    public DataTable FillPaymentDetails(string EFTFILEID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string sql = "SELECT a.REFNO,PR_NAME,TPAZONE,HOSPNAME,PR_TPAID,CLAIMSTATUS,AUTHORIZEDTIME CLAIMPROTIME ,TOTALAPPAMOUNT CLAIMAPPAMOUNT, b.* FROM CLAIM_REIMBURSE a, ( SELECT REFNO,a.EFTFILEID,BILLAMT,STATUS,(CONVERT(VARCHAR(10),CREATIONTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,CREATIONTIME,100),7))CREATIONTIME,(CONVERT(VARCHAR(10),CONFIRMTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,CONFIRMTIME,100),7))CONFIRMTIME,TOTALAMT,TOTALCOUNT FROM PAYER_REIMB_EFTDATA a,PAYER_REIMBEFTFILE b  WHERE a.EFTFILEID=b.EFTFILEID AND b.EFTFILEID=? ) b WHERE a. refno=b.refno ORDER BY LOWER(HOSPNAME) ASC ";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@Eftid", EFTFILEID);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
