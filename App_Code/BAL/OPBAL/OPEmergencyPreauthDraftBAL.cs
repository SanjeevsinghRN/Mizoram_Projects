using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for EmergencyPreauthDraftBAL
/// </summary>
public class OPEmergencyPreauthDraftBAL
{
    #region PRIVATE FIELDS
    OPEmergencyPreauthDraftDAL objEmergencyPreauthDraftDAL = null;
    #endregion

    #region CONSTRUCTOR
    public OPEmergencyPreauthDraftBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string SaveUpdatePreAuthDraft(OPEmergencyPreauthDraftBO objEmergencyPreauthDraftBO, string refnoprefix)
    {
        string refid = "";
        try
        {
            objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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

    public DataTable FillEmergencyDraftDetails(string refno, string payercode)
    {
        DataTable dt = null;
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
        objEmergencyPreauthDraftDAL = new OPEmergencyPreauthDraftDAL();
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
    #endregion
}
