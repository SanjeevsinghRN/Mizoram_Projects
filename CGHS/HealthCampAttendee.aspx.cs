using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;


public partial class CGHS_HealthCampAttendee : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    HCAttendeeBAL objHCAttendeeBAL = null;
    ScheduleReminderTimeGapBAL objScheduleReminderTimeGapBAL = null;
    #endregion

    #region EVENT METHODS
    
    protected void Page_Load(object sender, EventArgs e)
    {
        string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HealthCampAttendeesData";
                gdAttendees.DataSourceID = "ObjectDataSource1";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (entitytype.Contains("T") || entitytype.Contains("H"))
                    {
                        FillAttendees();
                        if (Session["msg"] != null && Convert.ToString(Session["msg"]).Length > 3)
                        {
                            Lblmsg.Text = Convert.ToString(Session["msg"]);
                            Session["msg"] = "";
                            string CacheKey = "HealthCampAttendees_" + Session.SessionID;                            
                        }
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }
                }                
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        } 
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            string searchstr = Textsearch.Text.Trim();
            if (txtCampId.Text.Length>3 || searchstr.Length > 2)
            {
                SearchAttendees();
            }
            else
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void txtCampId_OnTextChanged(object sender, EventArgs e)
    {
        CultureInfo cul = new CultureInfo("ru-RU");
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            string refno = txtCampId.Text;
            lblAttendeeHeader.Text = " " + refno + " ";
            if (HidPayerId.Value != "")
            {
                DateTime HCDate = objHCAttendeeBAL.GetScheduledDate(refno);
                DateTime tym = Convert.ToDateTime(HCDate, cul);
                if (Convert.ToDateTime(DateTime.Now.ToString()) > tym)
                {
                    a_newattendee.Visible = true;
                }
                else
                {
                    a_newattendee.Visible = false;
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('New Attendee Cannot be added Before HealthCamp Scheduled Date');</script>", false);
                }
            }
            else
            {
                Lblmsg.Text = "Please Select Valid Camp Reference Number !!!";
            }

            a_newattendee.HRef = "HealthCampNewAttendee.aspx?refno=" + refno;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {

            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void gdAttendees_OnRowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        string refno = string.Empty;
        string attendeeid = string.Empty;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton LBRefferalCard = (LinkButton)e.Row.FindControl("LBRefferalCard");
            LBRefferalCard.CommandArgument = Convert.ToString(e.Row.RowIndex);
        }
    }

    protected void gdAttendees_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int index;
            if (e.CommandName.ToString().Equals("Download"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                string attendeeid = Convert.ToString(gdAttendees.DataKeys[index].Values["ATTENDEE_ID"]);          

                string refno = Convert.ToString(gdAttendees.DataKeys[index].Values["refno"]);

                if ((!string.IsNullOrEmpty(refno)) && (!string.IsNullOrEmpty(attendeeid)))
                {
                    string RefferalCard = "HealthCampAttendeePrint.aspx";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + RefferalCard + "?refno=" + refno + "&attendeeid=" + attendeeid + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('attendee not found !!')", true);
                }
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillAttendees()
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entityType = Convert.ToString(Session["entitytype"]);
        DataTable dt= null;       
        try
        {
            objHCAttendeeBAL = new HCAttendeeBAL();
            if (!String.IsNullOrEmpty(refno))
            {
                if (IsCampIdValid(refno, entityType, entitycode))
                {

                    txtCampId.Text = refno;
                    lblAttendeeHeader.Text = " " + refno + " ";
                    a_newattendee.HRef = "HealthCampNewAttendee.aspx?refno=" + refno;
                    string sessionkey = "HealthCampAttendee_RefNo";
                    string searchkey = "HealthCampAttendee_SearchString";
                    string CacheKey = "HealthCampAttendees_" + Session.SessionID;
                    dt = new DataTable();
                    string xxx = (string)Session[sessionkey];
                    if (Session[sessionkey] == null || (string)Session[sessionkey] != refno)
                    {
                        Session[sessionkey] = refno;
                        Session[searchkey] = "false";
                        dt = objHCAttendeeBAL.FillAttendees(refno, entitycode);
                        if (Cache[CacheKey] != null)
                        {
                            Cache.Remove(CacheKey);
                        }
                        Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                    }
                    else if ((string)Session[searchkey] == "true")
                    {
                        Session[sessionkey] = refno;
                        Session[searchkey] = "false";
                        dt = objHCAttendeeBAL.FillAttendees(refno, entitycode);
                        if (Cache[CacheKey] != null)
                        {
                            Cache.Remove(CacheKey);
                        }
                        Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                    }
                    else if (Cache[CacheKey] == null)
                    {
                        Session[sessionkey] = refno;
                        Session[searchkey] = "false";
                        dt = objHCAttendeeBAL.FillAttendees(refno, entitycode);
                        Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                    }
                    dt = (DataTable)Cache[CacheKey];
                    if (dt == null || dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no item to show.";
                    }
                }
                else
                {
                    string msg = "Invalid Camp Id !!";
                    Session["msg"] = msg;                    
                    string RedirectUrl = Request.UrlReferrer.AbsoluteUri;
                    Response.Redirect(RedirectUrl);
                }
            }
            else
            {
                a_newattendee.Visible = false;
            }
        }
        finally
        {
            if (objHCAttendeeBAL != null) { objHCAttendeeBAL = null; }
            if (dt != null) { dt.Dispose(); }
        }
    }

    private void SearchAttendees()
    {
        string refno = txtCampId.Text.ToUpper().Trim();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        string searchstr = "";
        try
        {
                txtCampId.Text = refno;
                searchstr = Textsearch.Text.Trim();
                objHCAttendeeBAL = new HCAttendeeBAL();
                dt = new DataTable();
                string sessionkey = "HealthCampAttendee_RefNo";
                string searchkey = "HealthCampAttendee_SearchString";
                string CacheKey = "HealthCampAttendees_" + Session.SessionID;
                Session[sessionkey] = refno;
                if (searchstr.Length > 3)
                {
                    Session[searchkey] = "true";
                }
                else
                {
                    Session[searchkey] = "false";
                }
                dt = objHCAttendeeBAL.SearchAttendees(refno, searchstr, entitycode);
                Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));                
                dt = (DataTable)Cache[CacheKey];                          
                if (dt==null || dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no item to show.";
                }           
        }
        finally
        {
            if (objHCAttendeeBAL != null) { objHCAttendeeBAL = null; }
            if (dt != null) { dt.Dispose(); }
        }
    }

    private bool IsCampIdValid(string refno, string entityType, string entityCode)
    {
        bool flag = false;
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            flag = objHCAttendeeBAL.IsCampIdValid(refno, entityType, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    #endregion
}
