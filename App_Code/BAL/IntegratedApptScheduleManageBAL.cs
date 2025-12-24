using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public class IntegratedApptScheduleManageBAL
{
    #region PRIVATE FIELDS
    IntegratedApptScheduleManageDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public IntegratedApptScheduleManageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public void InsertIntegratedApptSchedule(string entitycode)
    {
        try
        {
            DAL = new IntegratedApptScheduleManageDAL();
            DAL.InsertIntegratedApptSchedule(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void UpdateIntegratedApptSchedule(string entitycode,string status)
    {
        try
        {
            DAL = new IntegratedApptScheduleManageDAL();
            DAL.UpdateIntegratedApptSchedule(entitycode, status);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void FillGrid()
    {
        DataTable dt = null;
        try
        {
            DAL = new IntegratedApptScheduleManageDAL();
            dt = DAL.FillGrid();
            string Cachekey =HttpContext.Current.Session.SessionID + "_IntegratedSchEnabled";
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public void CreateIntegratedSchEnableCache(string entityCode)
    {
        try
        {
            DAL = new IntegratedApptScheduleManageDAL();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion

    


}
