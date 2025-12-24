using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for ScheduleReminderTimeGapBAL
/// </summary>
public class ScheduleReminderTimeGapBAL
{
	public ScheduleReminderTimeGapBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS

    public void InsertScheduleReminderTimeGap(string entitycode, int schedulemingap, int schedulemaxgap, int remindermingap, int remindermaxgap, string Userid)
    {
        ScheduleReminderTimeGapDAL objScheduleReminderTimeGapDAL = new ScheduleReminderTimeGapDAL();
        try
        {
            objScheduleReminderTimeGapDAL.InsertScheduleReminderTimeGap(entitycode, schedulemingap, schedulemaxgap, remindermingap, remindermaxgap, Userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objScheduleReminderTimeGapDAL = null;
        }
    }

    public void UpdateScheduleReminderTimeGap(string entitycode, int schedulemingap, int schedulemaxgap, int remindermingap, int remindermaxgap, string Userid)
    {
        ScheduleReminderTimeGapDAL objScheduleReminderTimeGapDAL = new ScheduleReminderTimeGapDAL();
        try
        {
            objScheduleReminderTimeGapDAL.UpdateScheduleReminderTimeGap(entitycode, schedulemingap, schedulemaxgap, remindermingap, remindermaxgap, Userid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objScheduleReminderTimeGapDAL = null;
        }
    }

    public DataTable FillScheduleReminderTimeGap(string entitycode)
    {
        ScheduleReminderTimeGapDAL objScheduleReminderTimeGapDAL = new ScheduleReminderTimeGapDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objScheduleReminderTimeGapDAL.FillScheduleReminderTimeGap(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objScheduleReminderTimeGapDAL = null;
        }
        return dt;
    }

    #endregion
}
