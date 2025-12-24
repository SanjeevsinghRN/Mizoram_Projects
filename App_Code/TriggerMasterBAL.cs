using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TriggerMasterBAL
/// </summary>
public class TriggerMasterBAL
{
    TriggerMasterDAL TrigeerMasterDALobj = null;
    public TriggerMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable FillGrid()
    {
        TrigeerMasterDALobj = new TriggerMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TrigeerMasterDALobj.FillGrid();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TrigeerMasterDALobj != null) TrigeerMasterDALobj = null;
        }
        return dt;
    }

    public void SaveDetails(string triggerName, string isMandatory, string updatedBy)
    {
        TrigeerMasterDALobj = new TriggerMasterDAL();
        try
        {
            TrigeerMasterDALobj.SaveDetails( triggerName, isMandatory, updatedBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TrigeerMasterDALobj != null) TrigeerMasterDALobj = null;
        }
    }

    public void UpdateMandatoryFlag(string triggerId, string isMandatory, string updatedBy, DateTime updateTime, string ip)
    {
        TrigeerMasterDALobj = new TriggerMasterDAL();
        try
        {
            TrigeerMasterDALobj.UpdateMandatoryFlag(triggerId, isMandatory, updatedBy, updateTime, ip);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TrigeerMasterDALobj != null) TrigeerMasterDALobj = null;
        }
    }

    public string getTriggerStatus(string triggerName)
    {
        TrigeerMasterDALobj = new TriggerMasterDAL();
        string status = string.Empty;
        try
        {
            status = TrigeerMasterDALobj.getTriggerStatus(triggerName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TrigeerMasterDALobj != null) TrigeerMasterDALobj = null;
        }
        return status;
    }

    public DataTable FillGridReport()
    {
        TrigeerMasterDALobj = new TriggerMasterDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = TrigeerMasterDALobj.FillGridReport();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TrigeerMasterDALobj != null) TrigeerMasterDALobj = null;
        }
        return dt;
    }
}