using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for EmergencyPreauthDraftBAL
/// </summary>
public class EmergencyPreauthDraftBAL
{
    #region PRIVATE FIELDS
    EmergencyPreauthDraftDAL objEmergencyPreauthDraftDAL = null;
    #endregion

    #region CONSTRUCTOR
    public EmergencyPreauthDraftBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string SaveUpdatePreAuthDraft(EmergencyPreauthDraftBO objEmergencyPreauthDraftBO, string refnoprefix)
    {
        string refid = "";
        try
        {
            objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
            refid = objEmergencyPreauthDraftDAL.SaveUpdatePreAuthDraft(objEmergencyPreauthDraftBO, refnoprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return refid;
    }

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string btntype)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    public string EmergencyDraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        string Status = "";
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.EmergencyDraftCurrentstatus(refno);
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
            objEmergencyPreauthDraftDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return Status;
    }

    public string SaveUpdatePreAuthDraft_RTA(EmergencyPreauthDraftBO objEmergencyPreauthDraftBO, string refnoprefix)
    {
        string refid = "";
        try
        {
            objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
            refid = objEmergencyPreauthDraftDAL.SaveUpdatePreAuthDraft_RTA(objEmergencyPreauthDraftBO, refnoprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return refid;
    }

    public DataTable FillEmergencyDraftDetails(string refno, string payercode)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillEmergencyDraftDetails(refno, payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    public void CancleEmergencyPreauthDraft(string remarks, string refno, string userid)
    {
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            objEmergencyPreauthDraftDAL.CancleEmergencyPreauthDraft(remarks, refno, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
    }

    public DataTable FillEmergencyPreauthGrid(string providercode)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillEmergencyPreauthGrid(providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillPayerCoordDraftDetails(string refno, string providercode)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillPayerCoordDraftDetails(refno, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillAuditrialHistoryGrid(string refno)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillAuditrialHistoryGrid(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillPreauthAuditrial(string refno, string payercode, string hid)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.FillPreauthAuditrial(refno, payercode, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }
    public DataTable EmergencyDraftMis(string entitycode, string hospCode, string tpaZone, string refno, string name, string urnno, string cardno, string emergencyStatus, string preauthStatus, string claimStatus, string fromDate, string toDate)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.EmergencyDraftMis(entitycode, hospCode, tpaZone, refno, name, urnno, cardno, emergencyStatus, preauthStatus, claimStatus, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objEmergencyPreauthDraftDAL != null)
            {
                objEmergencyPreauthDraftDAL = null;
            }
        }
        return dt;
    }
    public int checkgovhosp(string providercode)
    {
        int i = 0;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            i = objEmergencyPreauthDraftDAL.checkgovhosp(providercode);
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return i;
    }

    public int checkgovhospname(string providercode)
    {
        int i = 0;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            i = objEmergencyPreauthDraftDAL.checkgovhospname(providercode);
        }
        catch (Exception ex)
        {
            i = 0;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return i;
    }

    public void SaveRequest(string refno, int hid, string requestjson, string responseJson, string hospname, string servicename)
    {
        
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            objEmergencyPreauthDraftDAL.SaveRequest(refno, hid, requestjson, responseJson, hospname, servicename);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
       
    }

    public string GetLocationNameBAL(string locationname)
    {
        string LocationName = "";
        try
        {
            objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
            LocationName = objEmergencyPreauthDraftDAL.GetLocationNameDAL(locationname); ;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return LocationName;
    }

    public DataTable GetTPADistBAL(string TPADist)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new EmergencyPreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objEmergencyPreauthDraftDAL.GetTPADistDAL(TPADist);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objEmergencyPreauthDraftDAL = null;
        }
        return dt;
    }

    #endregion
}
