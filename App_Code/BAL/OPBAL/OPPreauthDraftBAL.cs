using System;
using System.Data;
using System.Collections;
using System.Web;

public class OPPreauthDraftBAL
{
    #region PRIVATE FIELDS
    OPPreauthDraftDAL objOPPreauthDraftDAL = null;
    #endregion

    #region CONSTRUCTOR
    public OPPreauthDraftBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public string SaveUpdatePreAuthDraft(OPPreauthDraftBO objOPPreauthDraftBO)
    {
        string refid = "";
        try
        {
            objOPPreauthDraftDAL = new OPPreauthDraftDAL();
            refid = objOPPreauthDraftDAL.SaveUpdatePreAuthDraft(objOPPreauthDraftBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return refid;
    }

    public void SavePreAuthDraftFiles(OPPreauthDraftBO objOPPreauthDraftBO, string refno)
    {
        try
        {
            objOPPreauthDraftDAL = new OPPreauthDraftDAL();
            objOPPreauthDraftDAL.SavePreAuthDraftFiles(objOPPreauthDraftBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
    }

    public string DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        string Status = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.DraftCurrentstatus(refno);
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
            objOPPreauthDraftDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return Status;
    }

    public DataTable FillDraftDetails(string refno, string providercode)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.FillDraftDetails(refno, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public string getinscode(string instext)
    {
        string inscode = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            inscode = objOPPreauthDraftDAL.getinscode(instext);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return inscode;
    }

    /*smart Card Verification*/
    public DataTable LoadMembInfo(string Policyno)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.LoadMembInfo(Policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.LoadFamilyCardMembInfo(familycardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.FillMemDetails(Policyno, memberid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string btntype)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public void CanclePreauthDraft(string remarks, string refno, string userid)
    {
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            objOPPreauthDraftDAL.CanclePreauthDraft(remarks, refno, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
    }

    public void GetReferredHospital(string entitycode)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        string cachekey = "";
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.GetReferredHospital(entitycode);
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
            if (objOPPreauthDraftDAL != null) objOPPreauthDraftDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public DataTable GetAffiliatedHospDetails(string hospcode)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.GetAffiliatedHospDetails(hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public string GetHospitalName(string hospcode)
    {
        string HospName = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            HospName = objOPPreauthDraftDAL.GetHospitalName(hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return HospName;
    }

    public DataTable FillPreauthEarlierRefno(string refno)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objOPPreauthDraftDAL = new OPPreauthDraftDAL();
            dtTable = objOPPreauthDraftDAL.FillPreauthEarlierRefno(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public string UpdatePreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo)
    {
        string Reffno = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            Reffno = objOPPreauthDraftDAL.UpdatePreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreauthDraftDAL != null)
            {
                objOPPreauthDraftDAL = null;
            }
        }
        return Reffno;
    }

    public void UpdateBrowseDetails(OPBrowserBO objOPBrowserBO)
    {
        string Reffno = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            objOPPreauthDraftDAL.UpdateBrowseDetails(objOPBrowserBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreauthDraftDAL != null)
            {
                objOPPreauthDraftDAL = null;
            }
        }
    }

    public string[] GetPPNInt()
    {
        string[] tpacode = { "UHCTPA", "DEMOTPA", "MEDIBNG" };
        return tpacode;
    }

    public void InsertReRequestPreAuthdetails(OPPatientInfoDetailsBO objOPPatientInfoDetailsBO, OPPatientMedicalDetailBO objOPPatientMedicalDetailBO, OPHospitalDetailsBO objOPHospitalDetailsBO, OPTPADetailsBO objOPTPADetailsBO, OPPPNPatientAdditionalInfoBO objOPPPNPatientAdditionalInfoBO, DataTable dtRelRefNo)
    {
        string Reffno = "";
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            objOPPreauthDraftDAL.InsertReRequestPreAuthdetails(objOPPatientInfoDetailsBO, objOPPatientMedicalDetailBO, objOPHospitalDetailsBO, objOPTPADetailsBO, objOPPPNPatientAdditionalInfoBO, dtRelRefNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreauthDraftDAL != null)
            {
                objOPPreauthDraftDAL = null;
            }
        }

    }

    public DataTable FillReRequestDetails(string DCCode, string refno)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.FillReRequestDetails(DCCode, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objOPPreauthDraftDAL != null)
            {
                objOPPreauthDraftDAL = null;
            }
        }
        return dt;
    }

    public DataTable GetBrowserDataByRefNo(String RefNo)
    {
        DataTable browserData = null;

        try
        {
            browserData = new DataTable();
            objOPPreauthDraftDAL = new OPPreauthDraftDAL();
            browserData = objOPPreauthDraftDAL.GetBrowserDataByRefNo(RefNo);
        }
        catch (Exception ex)
        {
            throw (ex);
        }

        return (browserData);
    }

    public void UpdatePreauthBrowserHistoryFiles(String updateQuery, String updateHistQuery, String refNo, DataRow filerow, string[] fnArr, String[] fileremarks, string hid)
    {
        try
        {
            objOPPreauthDraftDAL = new OPPreauthDraftDAL();
            objOPPreauthDraftDAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refNo, filerow, fnArr, fileremarks, hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillPreauthDraftViewerGrid(string hospcode, string zone, string SerachQuries, string entitycode, string condition1, string btntype)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.FillPreauthDraftViewerGrid(hospcode, zone, SerachQuries, entitycode, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable GetPreatuhDraftInbox(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno)
    {
        DataTable dt = null;
        objOPPreauthDraftDAL = new OPPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objOPPreauthDraftDAL.GetPreatuhDraftInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnno, cardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objOPPreauthDraftDAL = null;
        }
        return dt;
    }
    #endregion
}
