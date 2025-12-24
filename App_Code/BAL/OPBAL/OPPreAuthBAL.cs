using System;
using System.Data;
using System.Collections;
using System.Web;


public class OPPreAuthBAL
{
    #region PRIVATE FIELDS
    OPPreAuthDAL objOPPreAuthDAL = null;
    #endregion

    #region CONSTRUCTOR
    public OPPreAuthBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public string SaveUpdatePreAuthDraft(OPPreauthDraftBO objOPPreauthDraftBO, string refnoprefix)
    {
        string refid = "";
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            refid = objOPPreAuthDAL.SaveUpdatePreAuthDraft(objOPPreauthDraftBO, refnoprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return refid;
    }

    public void SavePreAuthDraftFiles(OPPreauthDraftBO objOPPreauthDraftBO, string refno)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.SavePreAuthDraftFiles(objOPPreauthDraftBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public string DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        string Status = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.DraftCurrentstatus(refno);
            if (dt.Rows.Count > 0)
            {
                Status = dt.Rows[0]["CURRENT_STATUS"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return Status;
    }

    public DataTable FillDraftDetails(string refno, string providercode, string entitytype)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillDraftDetails(refno, providercode, entitytype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    //public string getinscode(string instext)
    public string FillInsuranceCompanyCode(string instext)
    {
        string inscode = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            //inscode = objOPPreAuthDAL.getinscode(instext);
            inscode = objOPPreAuthDAL.FillInsuranceCompanyCode(instext);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return inscode;
    }

    /*smart Card Verification*/
    //public DataTable LoadMembInfo(string Policyno)
    public DataTable FillMemberInformation(string Policyno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            //dt = objOPPreAuthDAL.LoadMembInfo(Policyno);
            dt = objOPPreAuthDAL.FillMemberInformation(Policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    //public DataTable LoadFamilyCardMembInfo(string familycardno)
    public DataTable FillFamilyCardMemberInformation(string familycardno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            //dt = objOPPreAuthDAL.LoadFamilyCardMembInfo(familycardno);
            dt = objOPPreAuthDAL.FillFamilyCardMemberInformation(familycardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillMemDetails(Policyno, memberid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string btntype)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public void CanclePreauthDraft(string remarks, string refno, string userid)
    {
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            objOPPreAuthDAL.CanclePreauthDraft(remarks, refno, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public void GetReferredHospital(string entitycode)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        string cachekey = "";
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.GetReferredHospital(entitycode);
            cachekey = entitycode + "_OP_REFERRED_HOSP";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                dt = null;
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null) objOPPreAuthDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    //public DataTable GetAffiliatedHospDetails(string hospcode)
    //{
    //    DataTable dt = null;
    //    objOPPreAuthDAL = new OPPreAuthDAL();
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objOPPreAuthDAL.GetAffiliatedHospDetails(hospcode);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        objOPPreAuthDAL = null;
    //    }
    //    return dt;
    //}

    public string GetHospitalName(string hospcode)
    {
        string HospName = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            HospName = objOPPreAuthDAL.GetHospitalName(hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return HospName;
    }

    public DataTable FillPreauthEarlierRefno(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dtTable = objOPPreAuthDAL.FillPreauthEarlierRefno(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dtTable;
    }

    public DataTable UpdatePreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        DataTable Reffno = new DataTable();
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            Reffno = objOPPreAuthDAL.UpdatePreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return Reffno;
    }

    public void UpdateBrowseDetails(OPBrowserBO objOPBrowserBO)
    {
        string Reffno = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            objOPPreAuthDAL.UpdateBrowseDetails(objOPBrowserBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
    }

    public string[] GetPPNInt()
    {
        string[] tpacode = { "UHCTPA", "DEMOTPA", "MEDIBNG" };
        return tpacode;
    }

    public string InsertReRequestPreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo, PmJayTransactionBO PmJayTranBO, string jsonPmjay)
    {
        string Reffno = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            Reffno= objOPPreAuthDAL.InsertReRequestPreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return Reffno;
    }

    public DataTable FillReRequestDetails(string DCCode, string refno, string IsDcPreauthEnable, string entitytype)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillReRequestDetails(DCCode, refno, IsDcPreauthEnable, entitytype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return dt;
    }
    public DataTable getLastApprovedPackages(string refno)
    {
        objOPPreAuthDAL = new OPPreAuthDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.getLastApprovedPackages(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
                objOPPreAuthDAL = null;
        }
        return dt;
    }
    public DataTable GetBrowserDataByRefNo(String RefNo)
    {
        DataTable browserData = null;

        try
        {
            browserData = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            browserData = objOPPreAuthDAL.GetBrowserDataByRefNo(RefNo);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return (browserData);
    }

    public void UpdatePreauthBrowserHistoryFiles(String updateQuery, String updateHistQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks, string hid)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refNo, filerow, fnArr, fileremarks, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
    }

    public DataTable GetTPAHospitalPatientDetails(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery, string dateQuery)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.GetTPAHospitalPatientDetails(entitycode, tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable SearchPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery, string userrole)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.SearchPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHositalPreauthInbox(string searchQuery, string selectQuery, string dateQuery, string provoider, int ProvoiderIndex, string name, string entitycode)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillHositalPreauthInbox(searchQuery, selectQuery, dateQuery, provoider, ProvoiderIndex, name, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHospitalTPAHistoryGrid(string refno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillHospitalTPAHistoryGrid(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPreauthHistoryView(string refno, string payercode)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.GetPreauthHistoryView(refno, payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    //public string GetHospitalName(string hospcode)
    //{
    //    string hospcode = "";
    //    try
    //    {
    //        objOPPreAuthDAL = new OPPreAuthDAL();
    //        hospcode = objOPPreAuthDAL.GetHospitalName(hospcode);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        objOPPreAuthDAL = null;
    //    }
    //    return hospcode;
    //}

    public DataTable FillReportsGrid(string refno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillReportsGrid(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    public DataTable FillReportsGridAutomove(string refno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillReportsGridAutomove(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHistoryReportGridView(string refno, string historyid)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillHistoryReportGridView(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetRefNOValidatorID(string refno, string hid)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.GetRefNOValidatorID(refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public void UpdateInsertCGHSPreauthValidation(string userid, string valRemarks, string refno, string hid, string isexist, string cancellationType)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.UpdateInsertCGHSPreauthValidation(userid, valRemarks, refno, hid, isexist, cancellationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public void UpdateInsertTPADetailsHistoryTable(string preauth_status, string refno, string hid, string cancellationType)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.UpdateInsertTPADetailsHistoryTable(preauth_status, refno, hid, cancellationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public DataTable FillTpaInformation(string refno, string hid)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = objOPPreAuthDAL.FillTpaInformation(refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPreAuthResponseAmount(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPreAuthResponseAmount(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public string TPAResponseNew(string entitycode, string authno, string payerremarks, string ddl, string appAmt, string appinwords, string userID, string totalAmt, string refno, string polno, string inscomp_code, string Claimno, string verifyFirstPreauthSubmit, PmJayTransactionBO PmJayTranBO, string jsonPmjay, string trnDate)
    {
        string referNo = string.Empty;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            referNo= objOPPreAuthDAL.TPAResponseNew(entitycode, authno, payerremarks, ddl, appAmt, appinwords, userID, totalAmt, refno, polno, inscomp_code, Claimno, verifyFirstPreauthSubmit, PmJayTranBO, jsonPmjay, trnDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return referNo;
    }
    public void CancelPreauth(string refno, decimal appamt, string userid, string remarks, string strCancelFile, string cancellationtype)
    {
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            objOPPreAuthDAL.CancelPreauth(refno, appamt, userid, remarks, strCancelFile, cancellationtype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
                objOPPreAuthDAL = null;
        }
    }
    public string GetTpaCode(string refno)
    {
        string tpacode = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            tpacode = objOPPreAuthDAL.GetTpaCode(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return tpacode;
    }

    public string GetDccode(string refno)
    {
        string Dccode = "";
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            Dccode = objOPPreAuthDAL.GetDccode(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return Dccode;
    }

    public DataTable FillTpaSearchInbox(string entitycode, string userName, string tpaZone, string TpaZone, string Tpa, string searchQuery)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.FillTpaSearchInbox(entitycode, userName, tpaZone, TpaZone, Tpa, searchQuery);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetHistoryInformation(string refno, string historyid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetHistoryInformation(refno, historyid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetBrowserFiles(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetBrowserFiles(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataSet GetBalanceSumAssured(string refno, string entitycode, string isPISEnable)
    {
        DataSet dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = new DataSet();
            dt = objOPPreAuthDAL.GetBalanceSumAssured(refno, entitycode, isPISEnable);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public string DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
    {
        string[] strSumValue = new string[2];
        string strTotalAppAmount = "";
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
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

            strSumValue = objOPPreAuthDAL.DisplayBalanceSumInsured(entitycode, strRcardno, strURN);

            string strTotalRcardAppAmount = strSumValue[0];
            string strTotalURNAppAmount = strSumValue[1];

            string strURNPolicySum = strSumValue[2];
            string  strRcardPolicySum = strSumValue[3];


            if (Double.TryParse(strTotalRcardAppAmount, out TotalRcardAppAmount))
            {
                TotalRcardAppAmount = Convert.ToDouble(strTotalRcardAppAmount);
            }
            if (Double.TryParse(strTotalURNAppAmount, out TotalURNAppAmount))
            {
                TotalURNAppAmount = Convert.ToDouble(strTotalURNAppAmount);
            }

            if (Double.TryParse(strURNPolicySum, out URNPolicySum))
            {
                URNPolicySum = Convert.ToDouble(strURNPolicySum);
            }

            if (Double.TryParse(strRcardPolicySum, out RcardPolicySum))
            {
                RcardPolicySum = Convert.ToDouble(strRcardPolicySum);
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
        finally
        {
            objOPPreAuthDAL = null;
        }
        return strTotalAppAmount;
    }

    

    #region Previous Claims
    public DataTable FillPreviousPreAuth(string entitycode, string membid, string cardno)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillPreviousPreAuth(entitycode, membid, cardno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    #region Earlier Related Preauth
    public DataTable FillEarlierRelatedPreauthData(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dtTable = objOPPreAuthDAL.FillEarlierRelatedPreauthData(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dtTable;
    }
    #endregion

    #region MessageBox
    public string[] mailstatus(string refno)
    {
        string[] strArr = new string[2];
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {

            strArr = objOPPreAuthDAL.mailstatus(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return strArr;
    }

    public void Updatepatientinfodetails(string refno)
    {
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            objOPPreAuthDAL.Updatepatientinfodetails(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
    }

    public string[] Patientinfodetails(string refno)
    {
        string[] strArr = new string[5];
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {

            strArr = objOPPreAuthDAL.Patientinfodetails(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return strArr;
    }

    public DataTable messagebox(string refno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.messagebox(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
        return dt;
    }

    public void InsertMessageboxDetails(string refno, string message, string Username)
    {
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            objOPPreAuthDAL.InsertMessageboxDetails(refno, message, Username);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreAuthDAL != null)
            {
                objOPPreAuthDAL = null;
            }
        }
    }
    #endregion

    #region TPA Internal Messages
    public DataTable GetPPNMsgStatus(string refno)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPPNMsgStatus(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public void UpdatePPNPatMsgStatus(string refno)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.UpdatePPNPatMsgStatus(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public void UpdateInsertPPNInternalMessage(string refno, string entitycode, string hid, string subject, string message, string userrole, string userid,string msgtype)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.UpdateInsertPPNInternalMessage(refno, entitycode, hid, subject, message, userrole, userid, msgtype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public DataTable GetPPNInternalMessage(string refno, string entitycode, string type)
    {
        DataTable dt = null; ;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPPNInternalMessage(refno, entitycode, type);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    #region Authorization Letter
    public DataTable ViewLBApprovalLetter(string refno, string historyId)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.ViewLBApprovalLetter(refno, historyId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    #region OPMIS
    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            globalDataTable = objOPPreAuthDAL.SearchMISReport(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return globalDataTable;

    }

    public DataTable HospitalCasevolume(string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.HospitalCasevolume(RequestType, dateQuery, ToDate, FromDate, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataSet TPACasevolume(string entitycode, string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = new DataSet();
            objOPPreAuthDAL = new OPPreAuthDAL();
            ds = objOPPreAuthDAL.TPACasevolume(entitycode, RequestType, dateQuery, ToDate, FromDate, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return ds;
    }

    public DataTable TPABillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.TPABillMIS(RequestType, dateQuery, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable HospitalBillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.HospitalBillMIS(RequestType, dateQuery, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable PaqckageMIS(string entitycode, string entitytype, string tpazone, string TpaCode, string hospcode, string InsCode, string FromDate, string ToDate, string ValidDate)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.PaqckageMIS(entitycode, entitytype, tpazone, TpaCode, hospcode, InsCode, FromDate, ToDate, ValidDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.ExpandMIS(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    #endregion

    # region Transaction Trial
    public DataTable FillTPAClaimsGridView(string entitycode, string tablename, string username, string tpaname, bool issearch, string userrole)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.FillTPAClaimsGridView(entitycode, tablename, username, tpaname, issearch, userrole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable FillHsTransactionTrailDetail(string refno)
    {
        DataTable dt = null;
        objOPPreAuthDAL = new OPPreAuthDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreAuthDAL.FillHsTransactionTrailDetail(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetDCPreauth_Documents(string REFNO)
    {
        DataTable dtTable = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dtTable = new DataTable();
            dtTable = objOPPreAuthDAL.GetDCPreauth_Documents(REFNO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dtTable;
    }
    #endregion


    public void Preauth_SaveBy_Validator(string refno, string hid, string userid, string valRemarks, string preauthStatus, string cancellationType, string isexist)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.Preauth_SaveBy_Validator(refno, hid, userid, valRemarks, preauthStatus, cancellationType, isexist);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public DataTable GetPeratuhInbox_Hospital(string hospCode, string btnType, string entityCode, string inwardType, string rtpcrType,string tpaname)
    {
        DataTable dt = null;        
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPeratuhInbox_Hospital(hospCode, btnType, entityCode, inwardType, rtpcrType, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPeratuhInboxSearch_Hospital(string hospCode, string refno, string name, string urnno, string cardno, string entityCode, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPeratuhInboxSearch_Hospital(hospCode, refno, name, urnno, cardno, entityCode, inwardType, rtpcrType, ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPeratuhInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPeratuhInbox(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, inwardType, rtpcrType, ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public DataTable GetPeratuhInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string inwardType, string rtpcrType, string ddlTpaName)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GetPeratuhInboxSearch(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, inwardType, rtpcrType,ddlTpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }

    public void PreauthDraftBulkUpload(string entitycode, string hospcode, string userid, string tranDate, DataTable dt)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.PreauthDraftBulkUpload(entitycode, hospcode, userid, tranDate, dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public void PreauthDraftBulkImport(string entitycode, string hospcode)
    {
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            objOPPreAuthDAL.PreauthDraftBulkImport(entitycode, hospcode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
    }

    public DataTable GenerateMis_UnsentDraft(string TpaCode, string FromDate, string ToDate, string HospCode)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            dt = objOPPreAuthDAL.GenerateMis_UnsentDraft(TpaCode, FromDate, ToDate, HospCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return dt;
    }
    public int GetPackageForAutoApproval(string package)
    {
        int flag = 0;
        try
        {
            objOPPreAuthDAL = new OPPreAuthDAL();
            flag = objOPPreAuthDAL.GetPackageForAutoApproval(package);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreAuthDAL = null;
        }
        return flag;
    }
    #endregion
}