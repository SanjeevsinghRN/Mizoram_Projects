 using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class CGHS_HealthCampSchedule_ReminderTimeGap : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ScheduleReminderTimeGapBAL objScheduleReminderTimeGapBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        if (Session["userid"] == null)
        {
            Response.Redirect(logOutURL);
        }
        else
        {
            if (!IsPostBack)
            {
                try
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        txtgreen.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtpink.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtorange.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");
                        txtred.Attributes.Add("OnkeyPress", "javascript:return KeyValidate(event)");

                        FillScheduleReminderTimeGap();

                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = "There seems to be a Network Problem !!" + ex.ToString();
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
                }
            }
        }

    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        objScheduleReminderTimeGapBAL = new ScheduleReminderTimeGapBAL();
        try
        {
            if (FinalValidation())
            {
                dt = new DataTable();
                string entitycode = Convert.ToString(Session["entitycode"]);
                int schedulemingap;
                if (Int32.TryParse(txtgreen.Text.Trim(), out schedulemingap))
                {                    
                }
                int schedulemaxgap;
                if (Int32.TryParse(txtpink.Text.Trim(), out schedulemaxgap))
                {                   
                }
                int remindermingap;
                if (Int32.TryParse(txtorange.Text.Trim(), out remindermingap))
                {                   
                }
                int remindermaxgap;
                if (Int32.TryParse(txtred.Text.Trim(), out remindermaxgap))
                {
                }
                dt = objScheduleReminderTimeGapBAL.FillScheduleReminderTimeGap(entitycode);               
                string userid = Convert.ToString(Session["userid"]);
                if (dt.Rows.Count >0)
                {
                    objScheduleReminderTimeGapBAL.UpdateScheduleReminderTimeGap(entitycode, schedulemingap, schedulemaxgap, remindermingap, remindermaxgap, userid);
                    Lblmsg.Text = "Camp Schedule and Reminder Time Gap Updated !!";
                }
                else
                {
                    objScheduleReminderTimeGapBAL.InsertScheduleReminderTimeGap(entitycode, schedulemingap, schedulemaxgap, remindermingap, remindermaxgap, userid);
                    Lblmsg.Text = "Camp Schedule and Reminder Time Gap saved !!";
                }
                    FillScheduleReminderTimeGap();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
        finally
        {
            objScheduleReminderTimeGapBAL = null;
        }
    }

    #endregion

    #region PRIVATE FIELDS   
    
    private void FillScheduleReminderTimeGap()
    {
        DataTable dt = null;
        objScheduleReminderTimeGapBAL = new ScheduleReminderTimeGapBAL();
        try
        {
            dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = objScheduleReminderTimeGapBAL.FillScheduleReminderTimeGap(entitycode);
            if (dt.Rows.Count >0)
            {
                txtgreen.Text = Convert.ToString(dt.Rows[0][0]);
                txtpink.Text = Convert.ToString(dt.Rows[0][1]);
                txtorange.Text = Convert.ToString(dt.Rows[0][2]);
                txtred.Text = Convert.ToString(dt.Rows[0][3]);                
            }
            else
            {
                Lblmsg.Text = "No Items To Show !!";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objScheduleReminderTimeGapBAL = null;
        }
    }

    private bool FinalValidation()
    {
        try
        {
            if (txtgreen.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Schedule Min Gap Value !!";
                return false;
            }
            if (txtpink.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Schedule Max Gap Value !!";
                return false;
            }
            if (txtorange.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Reminder Min Gap Value !!";
                return false;
            }
            if (txtred.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Reminder Max Gap Value!!";
                return false;
            }
            int schedulemingap;
            if (!Int32.TryParse(txtgreen.Text.Trim(), out schedulemingap))
            {
                Lblmsg.Text = "Please Enter Schedule Min Gap Value !!";
                return false;
            }
            int schedulemaxgap;
            if (!Int32.TryParse(txtpink.Text.Trim(), out schedulemaxgap))
            {
                Lblmsg.Text = "Please Enter Schedule Min Gap Value !!";
                return false;
            }
            int remindermingap;
            if (!Int32.TryParse(txtorange.Text.Trim(), out remindermingap))
            {
                Lblmsg.Text = "Please Enter Reminder Min Gap Value !!";
                return false;
            }
            int remindermaxgap;
            if (!Int32.TryParse(txtred.Text.Trim(), out remindermaxgap))
            {
                Lblmsg.Text = "Please Enter Reminder Min Gap Value !!";
                return false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return true;
    }

    #endregion
}
