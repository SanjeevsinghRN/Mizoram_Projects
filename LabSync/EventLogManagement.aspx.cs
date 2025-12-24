/*'**************************************************************************************************
'   File Name			: LabSync_EventLogManagement.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				:Event Log Management  Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 24/5/2011          RekhaSingh           Created
' **************************************************************************************************/
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Globalization;
using System.Configuration;

public partial class LabSync_EventLogManagement : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EventLogManagementBO objbo = new EventLogManagementBO();
    EventLogManagementBAL objbal = new EventLogManagementBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    DataTable dt =null;
    DateTime lastsynctime = DateTime.Now.AddDays(-30);
    string cachekey = "EventLog";
    private const string ASCENDING = "ASC";
    private const string DESCENDING = "DESC";
    string btntype = string.Empty;
    #endregion

    #region PRIVATE PROPERTY
    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private String CurrentSortField
    {
        get
        {
            if (ViewState["CurrentSortField"] == null)
                ViewState["CurrentSortField"] = "EVENTTIME ";
            return ViewState["CurrentSortField"].ToString();
        }
        set { ViewState["CurrentSortField"] = value; }
    }

    private String CurrentSortDirection
    {
        get
        {
            if (ViewState["CurrentSortDirection"] == null)
                ViewState["CurrentSortDirection"] = " ASC";
            return ViewState["CurrentSortDirection"].ToString();
        }
        set { ViewState["CurrentSortDirection"] = value; }
    }
    #endregion

    #region PRIVATE METHODS
    private void Syn_DataBase()
    {
        objbal = new EventLogManagementBAL();
        EventLog objEventLog = null;
        ListItem[] list = EventLogNames();
        DateTime lastEventTimeSys = DateTime.Now.AddDays(-30);
        DateTime MAXEventTimeDB;
        if (objbal.GetMAXEventTime() == null)
        {
            MAXEventTimeDB = DateTime.Now.AddDays(-30);
        }
        else
        {
            MAXEventTimeDB = Convert.ToDateTime(objbal.GetMAXEventTime().ToString());
            if (lastsynctime > MAXEventTimeDB)
            {
                MAXEventTimeDB = lastsynctime;
            }

        }
        try
        {
            objbal = new EventLogManagementBAL();
            if ((DateTime.Now - lastsynctime) > TimeSpan.FromMinutes(10))
            {
                foreach (ListItem li in list)
                {
                    objEventLog = new EventLog(li.Text);

                    foreach (EventLogEntry entry in objEventLog.Entries)
                    {

                        if (entry.TimeGenerated > MAXEventTimeDB && entry.TimeGenerated > lastEventTimeSys)
                        {
                            if ((entry.EntryType == EventLogEntryType.Warning) || (entry.EntryType == EventLogEntryType.Error))
                            {
                                objbo = new EventLogManagementBO();
                                objbal = new EventLogManagementBAL();
                                objbo.EventID = Convert.ToString(entry.EventID);
                                objbo.EventLogType = objEventLog.LogDisplayName;
                                objbo.EventType = Convert.ToString(entry.EntryType);
                                objbo.EventTime = entry.TimeGenerated;
                                objbo.Location1 = Convert.ToString(entry.InstanceId);
                                if (objbo.Location1.Length > 50)
                                {
                                    objbo.Location1 = objbo.Location1.Substring(0, 50);
                                }
                                objbo.Source1 = entry.Source.Trim();
                                if (objbo.Source1.Length > 50)
                                {
                                    objbo.Source1 = objbo.Source1.Substring(0, 50);
                                }
                                objbo.Category1 = entry.Category.Trim();
                                if (objbo.Category1.Length > 50)
                                {
                                    objbo.Category1 = objbo.Category1.Substring(0, 50);
                                }
                                objbo.Type1 = Convert.ToString(entry.EntryType);
                                objbo.User1 = Convert.ToString(entry.UserName);
                                if (objbo.User1 != null)
                                {
                                    if (objbo.User1.Length > 50)
                                    {
                                        objbo.User1 = objbo.User1.Substring(0, 50).ToString();
                                    }
                                }
                                objbo.Computer = entry.MachineName.Trim();
                                if (objbo.Computer.Length > 50)
                                {
                                    objbo.Computer = objbo.Computer.Substring(0, 50);
                                }
                                objbo.Message = entry.Message.Trim();
                                if (objbo.Message.Length > 4000)
                                {
                                    objbo.Message = objbo.Message.Substring(0, 4000);
                                }

                                objbal.InsertEventLogInfo(objbo);

                            }
                        }

                    }
                }
            }
            lastsynctime = DateTime.Now;

            string cachekey = "EventLog";
            Cache.Remove(cachekey);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
           list = null;
           objEventLog = null;
        }

    }

    private ListItem[] EventLogNames()
    {
        ListItem[] objlist = new ListItem[2];
        objlist[0] = new ListItem("Application", "0");
        objlist[1] = new ListItem("System", "1");
        return objlist;

    }

    private void SortGridView(string sortExpression, string direction)
    {

        DataView dv = null;
        try
        {
            cachekey = "EventLog" + Session.SessionID + ViewState["btntype"];
            dt = new DataTable();

            if (Cache[cachekey] == null)
            {
                objbal = new EventLogManagementBAL();
                dt = objbal.GetEventLogInfo();
            }
            else
            {
                dt = (DataTable)Cache[cachekey];
            }

            dv = new DataView(dt);
            dv.Sort = sortExpression + " " + direction;
            GridMember.DataSource = dv;
            GridMember.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (dv != null) { dv.Dispose(); }
        }
    }

    private bool ValidateSearch()
    {
        bool result = true;
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string Searchkey = Textsearch.Text.Trim().ToUpper();

        if (Searchkey.Length < 3)
        {
            result = false;
            Lblmsg.Text = "Please enter search input of atleast 3 characters";
        }
        else if (Searchkey.Length > 0 && !objHelperBAL.checkSpecialChar(Searchkey))
        {
            Lblmsg.Text = specialCharError + " in Search Input.";
            result = false;
        }

        return result;
    }

    private void GetEventLogInfo()
    {
        objbal = new EventLogManagementBAL();
        dt = new DataTable();
        try
        {
            dt = objbal.GetEventLogInfo();
            cachekey = "EventLog" + Session.SessionID ;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objbal != null) objbal = null;
        }
    }

    private void search(string str,string btntype)
    {
        objbal = new EventLogManagementBAL();
        dt = new DataTable();
        cachekey = "EventLog" + Session.SessionID + btntype;
        try
        {
            if (btntype == "search")
            {
                dt = objbal.SearchEventLog(str);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.Zero);
            }
            else
            {
                
                if (Cache[cachekey] == null)
                {   
                    dt = objbal.SearchEventLog(str);
                    Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.Zero);
                }
                dt = (DataTable)Cache[cachekey];
                
            }
            GridMember.DataSource = dt;
            GridMember.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Data Found For " + str + ".";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objbal != null) objbal = null;
        }
    }

    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
        {
            Response.Redirect(logoutUrl);
        }
        else
        {
            try
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();

                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        dt = new DataTable();
                        cachekey = "EventLog" + Session.SessionID;
                        if (Cache[cachekey] == null)
                        {
                            Syn_DataBase();
                            GetEventLogInfo();
                        }
                        dt = (DataTable)Cache[cachekey];
                        GridMember.DataSource = dt;
                        GridMember.DataBind();
                        if (dt.Rows.Count < 1)
                        {
                            Lblmsg.Text = "No Data Found!";
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }

            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
            }
            finally
            {
                if (dt != null) dt.Dispose();
                if (objbal != null) objbal = null;
            }
        }
    }

    protected void GridMember_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {


        dt = new DataTable();
        try
        {
            string cachekey = "EventLog" + Session.SessionID + ViewState["btntype"];
            if (Cache[cachekey] == null)
            {
                GetEventLogInfo();
            }
            dt = (DataTable)Cache[cachekey];
            DataView dv = new DataView(dt);
            dv.Sort = CurrentSortField + " " + CurrentSortDirection;
            GridMember.DataSource = dt;
            GridMember.DataBind();
            GridMember.PageIndex = e.NewPageIndex;

        }

        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void GridMember_OnSorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                CurrentSortDirection = " DESC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                CurrentSortDirection = " ASC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be Network Exception. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }

    }

    protected void BtnApplication_Click(object sender, EventArgs e)
    {
        
        try
        {
            string btntype = "Application";
            ViewState["btntype"] = btntype;
            search(BtnApplication.Text, btntype);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
        }

    }

    protected void BtnSystem_Click(object sender, EventArgs e)
    {
        try
        {
            string btntype = "System";
            ViewState["btntype"] = btntype;
            search(BtnSystem.Text, btntype);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();

        }

    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (ValidateSearch())
            {
                string btntype = "search";
                ViewState["btntype"] = btntype;
                search(Textsearch.Text, btntype);
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
        }


    }

    protected void BtnWarn_Click(object sender, EventArgs e)
    {
        try
        {
            string btntype = "Warn";
            ViewState["btntype"] = btntype;
            search(BtnWarn.Text, btntype);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
        }

    }

    protected void BtnError_Click(object sender, EventArgs e)
    {
        try
        {
            string btntype = "Error";
            ViewState["btntype"] = btntype;
            search(BtnError.Text, btntype);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
        }

    }
    #endregion
}

 