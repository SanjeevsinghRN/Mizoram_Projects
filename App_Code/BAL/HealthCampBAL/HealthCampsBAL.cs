using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HealthCampsBAL
/// </summary>
public class HealthCampsBAL
{
    #region PRIVATE FIELDS
    HealthCampsDAL objHealthCampsDAL = null;
    #endregion

    #region CONSTRUCTORS
    public HealthCampsBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillHealthCamps(string btntype,string HospCode,string zone, string district, string speciality, string status, string searchstr,string fromdate, string todate,string entitycode,string userrole)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.FillHealthCamps(btntype, HospCode, zone, district, speciality, status, searchstr, fromdate, todate, entitycode, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public DataTable GetStatus(string userrole,string workflow)
    {
        DataTable dt = null;        
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetStatus(userrole,workflow);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public void GetStatusInbox(string workflow,string userid)
    {
        DataTable dt = null;
        try
        {
            string cachekey = "HealthCampsStatus_" + workflow;
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetStatusInbox(workflow, userid);
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
    }

    public DataTable GetScheduleSubmitTime(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetScheduleSubmitTime(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public DataTable GetReminderTimeGap(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetReminderTimeGap(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public void UpdateRemindedByandTime(string user, DataTable dt)
    {        
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            objHealthCampsDAL.UpdateRemindedByandTime(user, dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }        
    }

    public DataTable GetSpecialityList(string refno, string hid)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetSpecialityList(refno,hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public DataTable GetRefNoAuto()
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetRefNoAuto();
            string cachkey = "HealthCampRefNo" + Convert.ToString(HttpContext.Current.Session["entitycode"]);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public DataTable GetUnprocessedIndent(string btntype, string HospCode, string zone, string district, string speciality, string status, string searchstr, string fromdate, string todate, string entitycode, string userrole)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetUnprocessedIndent(btntype, HospCode, zone, district, speciality, status, searchstr, fromdate, todate, entitycode, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }

    public DataTable GetNCDCamp(string btntype, string HospCode, string zone, string district, string speciality, string status, string searchstr, string fromdate, string todate, string entitycode, string userrole)
    {
        DataTable dt = null;
        try
        {
            objHealthCampsDAL = new HealthCampsDAL();
            dt = objHealthCampsDAL.GetNCDCamp(btntype, HospCode, zone, district, speciality, status, searchstr, fromdate, todate, entitycode, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHealthCampsDAL != null) { objHealthCampsDAL = null; }
        }
        return dt;
    }
    #endregion
}
