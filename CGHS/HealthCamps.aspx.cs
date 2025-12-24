using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;
public partial class CGHS_HealthCamps : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneBAL objZoneBAL = null;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    HealthCampsBAL objHealthCampsBAL = null;
    MISBAL objMISBAL = null;
    HelperDateUI objHelperDateUI = new HelperDateUI();
    int CacheExp = 5;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string msgMailSent = "";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region PRIVATE PROPERTIES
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
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                ViewState["btntype"] = "pageload";
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    //ModalPopupExtender1.Enabled = true;
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    hidTpacode.Value = entitycode;
                    TxtHospital.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtHospital.Attributes.Add("OnKeyPress", "javascript:ClearHospcode();");
                    TxtHospital.Attributes.Add("OnPaste", "javascript:return false;");
                    string userrole = Convert.ToString(Session["userrole"]);
                   
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance"))|| (userrole.Contains("CampViewer")))
                    {                        
                        GetZones();
                        GetDistrict(entitycode);
                        GetSpeciality();
                        GetStatus();
                        FillHealthCamps();
                        if (Session["msg"] != null && Convert.ToString(Session["msg"]).Length > 3)
                        {
                            Lblmsg.Text = Convert.ToString(Session["msg"]);                          
                            string CacheKey1 = "HealthCamps_" + Session.SessionID;
                            if (Cache[CacheKey1] != null)
                            {
                                Cache.Remove(CacheKey1);
                                GridEntity.DataSource = null;
                                GridEntity.DataBind(); 

                            }
                            Session["msg"] = "";
                        }
                    }
                    else
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    } 
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }        
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        Lblmsg.Text = "";
        ViewState["btntype"] = "search";
        try
        {
            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length < 3)
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
                return;
            }
            if (searchstr.Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(searchstr))
                {
                    Lblmsg.Text = specialCharError + " in Search Text.";
                    return;
                }
            }

            if (searchstr.Length > 2)
            {
                if ((!string.IsNullOrEmpty(txtToDate.Value.Trim()) || txtToDate.Value.Length == 10) && (!string.IsNullOrEmpty(txtFromDate.Value.Trim()) || txtFromDate.Value.Length == 10))
                {
                    if (DdlZone.SelectedIndex > 0 || DdlDistrict.SelectedIndex > 0 || DdlSpeciality.SelectedIndex > 0 || DdlStatus.SelectedIndex > 0)
                    {
                        FillHealthCamps();
                    }
                    else
                    {
                        Lblmsg.Text = "Please Select Either Zone or District or Speciality or Status.";
                    }
                }
                else
                {
                    FillHealthCamps();
                }
            }
            else
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "unprocessed";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void dgrdsearch_onRowCommand(object sender, GridViewCommandEventArgs e)
    {
        //try
        //{
            //string commandname = e.CommandName.ToString();
            //int index = 0;
            //String refno = "";
            //if (commandname.Equals("UploadFiles"))
            //{
            //    refno = e.CommandArgument.ToString();
            //    ViewState["refno"] = refno;

            //    ModalPopupExtender2.Show();
            //}
       // }
    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "processed";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnAll_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "alltransactions";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnUnSubmitted_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "unsubmitted";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void btnApprovedSchedules_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "ApprovedSchedules";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void btnWeeklySchedules_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "WeeklySchedules";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void btnCancelled_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "Cancelled";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnRemind_Click(object sender, EventArgs e)
    {
        // Lblmsg.Text = "";
        // HealthCampReminder();
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHealthCampsBAL = new HealthCampsBAL();
        DataTable remindertimegapdt = null;
        DataTable scheduledt = null;
        DataTable refnotablepreschedule = null;
        DataTable refnotablepostschedule = null;
        DataTable emaillisttablepreschedule = null;
        DataTable emaillisttablepostschedule = null;
        try
        {

            remindertimegapdt = objHealthCampsBAL.GetReminderTimeGap(entitycode);
            scheduledt = objHealthCampsBAL.GetScheduleSubmitTime(entitycode);
            if (remindertimegapdt.Rows.Count > 0)
            {
                if (scheduledt.Rows.Count > 0)
                {
                    double Rmingap = Convert.ToDouble(remindertimegapdt.Rows[0][0]);
                    double Rmaxgap = Convert.ToDouble(remindertimegapdt.Rows[0][1]);
                    string refno = "";
                    string hid = "";
                    //refnotable used for storing the REF No's whose remindedby and reminedertime have to be updated
                    refnotablepreschedule = new DataTable();
                    DataColumn refNoColumnPre = new DataColumn("REFNO", System.Type.GetType("System.String"));
                    refnotablepreschedule.Columns.Add(refNoColumnPre);

                    refnotablepostschedule = new DataTable();
                    DataColumn refNoColumnPost = new DataColumn("REFNO", System.Type.GetType("System.String"));
                    refnotablepostschedule.Columns.Add(refNoColumnPost);

                    //emaillisttable used to store date,time,email-ids for sending email reminders before schedule date
                    emaillisttablepreschedule = new DataTable();
                    DataColumn emailIdColumnPre = new DataColumn("EMAILID", System.Type.GetType("System.String"));
                    emaillisttablepreschedule.Columns.Add(emailIdColumnPre);
                    DataColumn dateColumnPre = new DataColumn("FROMDATE", System.Type.GetType("System.String"));
                    emaillisttablepreschedule.Columns.Add(dateColumnPre);
                    DataColumn timeColumnPre = new DataColumn("FROMTIME", System.Type.GetType("System.String"));
                    emaillisttablepreschedule.Columns.Add(timeColumnPre);

                    //emaillisttable used to store date,email-ids for sending email reminders after schedule date
                    emaillisttablepostschedule = new DataTable();
                    DataColumn emailIdColumnPost = new DataColumn("EMAILID", System.Type.GetType("System.String"));
                    emaillisttablepostschedule.Columns.Add(emailIdColumnPost);
                    DataColumn dateColumnPost = new DataColumn("FROMDATE", System.Type.GetType("System.String"));
                    emaillisttablepostschedule.Columns.Add(dateColumnPost);
                    foreach (DataRow drr in scheduledt.Rows)
                    {
                        refno = "";
                        hid = "";
                        TimeSpan daysleft;
                        daysleft = Convert.ToDateTime(drr["HC_DATE_FROM"]).Subtract(DateTime.Now);
                        double totaldaysleft = daysleft.Days;
                        if (totaldaysleft >= Rmingap && totaldaysleft <= Rmaxgap)
                        {
                            string refid = Convert.ToString(drr["REFNO"]);
                            foreach (GridViewRow Gv in GridEntity.Rows)
                            {
                                CheckBox chk = Gv.FindControl("chkSelect") as CheckBox;
                                HyperLink RefLink = (HyperLink)Gv.Cells[1].Controls[0];
                                if (refid == RefLink.Text)
                                {
                                    if (chk.Checked == true)
                                    {
                                        DataRow refnorow = refnotablepreschedule.NewRow();
                                        refnorow["REFNO"] = RefLink.Text;
                                        refnotablepreschedule.Rows.Add(refnorow);

                                        DataRow drow = emaillisttablepreschedule.NewRow();
                                        drow["EMAILID"] = Convert.ToString(drr["EMAIL"]);
                                        drow["FROMDATE"] = Convert.ToString(drr["HC_DATE_FROM"]);
                                        drow["FROMTIME"] = Convert.ToString(drr["HC_TIME"]);
                                        emaillisttablepreschedule.Rows.Add(drow);
                                    }
                                }
                            }
                        }

                        TimeSpan daysover;
                        daysover = DateTime.Now.Subtract(Convert.ToDateTime(drr["HC_DATE_TO"]));
                        double totaldaysover = daysover.TotalDays;
                        if (totaldaysover >= Rmingap && totaldaysover <= Rmaxgap)
                        {
                            string refid = Convert.ToString(drr["REFNO"]);
                            foreach (GridViewRow Gv in GridEntity.Rows)
                            {
                                CheckBox chk = Gv.FindControl("chkSelect") as CheckBox;
                                HyperLink RefLink = (HyperLink)Gv.Cells[1].Controls[0];
                                if (refid == RefLink.Text)
                                {
                                    if (chk.Checked == true)
                                    {
                                        DataRow refnorow = refnotablepostschedule.NewRow();
                                        refnorow["REFNO"] = RefLink.Text;
                                        refnotablepostschedule.Rows.Add(refnorow);

                                        DataRow drow = emaillisttablepostschedule.NewRow();
                                        drow["EMAILID"] = Convert.ToString(drr["EMAIL"]);
                                        drow["FROMDATE"] = Convert.ToString(drr["HC_DATE_FROM"]);
                                        emaillisttablepostschedule.Rows.Add(drow);
                                    }
                                }
                            }
                        }
                    }
                    if (refnotablepreschedule.Rows.Count > 0)
                    {
                        UpdateRemindedByAndTime(refnotablepreschedule);
                    }
                    if (emaillisttablepreschedule.Rows.Count > 0)
                    {
                        SendEmailToHospitalsPreSchedule(emaillisttablepreschedule);
                    }
                    if (refnotablepostschedule.Rows.Count > 0)
                    {
                        UpdateRemindedByAndTime(refnotablepostschedule);
                    }
                    if (emaillisttablepostschedule.Rows.Count > 0)
                    {
                        SendEmailToHospitalsPostSchedule(emaillisttablepostschedule);
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Set Reminder Gap in Health Camp Masters.!";
            }
            foreach (GridViewRow Gv in GridEntity.Rows)
            {
                CheckBox chk = Gv.FindControl("chkSelect") as CheckBox;
                if (chk.Checked == true)
                {
                    chk.Checked = false;
                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
        finally
        {
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
            if (scheduledt != null) { scheduledt.Dispose(); }
            if (remindertimegapdt != null) { remindertimegapdt.Dispose(); }
            if (refnotablepreschedule != null) { refnotablepreschedule.Dispose(); }
            if (refnotablepostschedule != null) { refnotablepostschedule.Dispose(); }
            if (emaillisttablepreschedule != null) { emaillisttablepreschedule.Dispose(); }
            if (emaillisttablepostschedule != null) { emaillisttablepostschedule.Dispose(); }
             string CacheKey1 = "HealthCamps_" + Session.SessionID;
             if (Cache[CacheKey1] != null)
             {
                 Cache.Remove(CacheKey1);
             }
        }
    }

    protected void btnManualIndentation_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        ViewState["btntype"] = "Indent";
        try
        {
            FillHealthCamps();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void GridEntity_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string CacheKey = "HealthCamps_" + Session.SessionID;
            if (Cache[CacheKey] == null)
            {
                FillHealthCamps();
            }
            DataTable dt = (DataTable)Cache[CacheKey];
            GridEntity.PageIndex = e.NewPageIndex;
            GridEntity.DataSource = dt;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CultureInfo cul = new CultureInfo("ru-RU");
        if (!IsCallback)
        {
            string refno = "";
            string Hid = "";
            DataTable dt = null;
            try
            {
               // CheckBox chk = e.Row.FindControl("chkSelect") as CheckBox;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[13].Text == "SUBMIT")
                    {
                        e.Row.Cells[13].Text = "SUBMITTED";
                    }
                    if (e.Row.Cells[13].Text == "CANCEL")
                    {
                        e.Row.Cells[13].Text = "CANCELLED";
                    }
                    if (e.Row.Cells[13].Text == "SUBMIT INFO")
                    {
                        e.Row.Cells[13].Text = "INFO SUBMITTED";
                    }
                    if (e.Row.Cells[13].Text == "ACCEPT")
                    {
                        e.Row.Cells[13].Text = "ACCEPTED";
                    }
                    if (e.Row.Cells[13].Text == "OBJECT")
                    {
                        e.Row.Cells[13].Text = "OBJECTED";
                    }
                    string btntpe = Convert.ToString(ViewState["btntype"]);
                  //  ImageButton ImgSpl = (ImageButton)e.Row.FindControl("ImgSpl");
                    //ImgSpl.CommandArgument = e.Row.RowIndex.ToString();
                    HyperLink hplink = (HyperLink)e.Row.Cells[0].Controls[0];
                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl);
                    refno = hplink.Text;
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                   // HyperLink billLink = (HyperLink)e.Row.Cells[1].Controls[0];

                    DateTime tym = Convert.ToDateTime(e.Row.Cells[11].Text.Trim(), cul);
                    if (Convert.ToDateTime(DateTime.Now.ToString()) >= tym)
                    {
                        HyperLink lLink = (HyperLink)e.Row.Cells[18].Controls[0];
                        lLink.NavigateUrl = QueryStringModule.Encrypt(lLink.NavigateUrl);
                        if (e.Row.Cells[13].Text == "APPROVED")
                        {
                          
                            lLink.Visible = true;
                        }
                        else
                        {
                            lLink.Visible = false;
                        }
                    }
                    else
                    {
                        HyperLink lLink = (HyperLink)e.Row.Cells[18].Controls[0];
                        lLink.NavigateUrl = QueryStringModule.Encrypt(lLink.NavigateUrl);
                        lLink.Visible = false;
                    }
                    dt = new DataTable();
                    string CacheKey = "HealthCamps_" + Session.SessionID;
                    dt = (DataTable)Cache[CacheKey];
                    //if (dt != null || dt.Rows.Count > 0)
                    //{
                    //    string strSearchkey = "REFNO='"+refno+"'";
                    //    DataRow[] dr1 = dt.Select(strSearchkey);                         
                    //    foreach (DataRow dr in dr1)
                    //    {
                    //        if (dr != null)
                    //        {
                    //            if (Convert.ToString(dr["BILLREFNO"]) == null || Convert.ToString(dr["BILLREFNO"]) == String.Empty)
                    //            {
                    //                billLink.Visible = false;
                    //            }
                    //        } 
                    //    }
                    //}
                    //if (e.Row.Cells[14].Text == "ACCEPTED")
                    //{
                    //    chk.Visible = true;
                    //}
                    //else
                    //{
                    //    chk.Visible = false;
                    //}
                    if (ViewState["btntype"] == "unprocessed")
                    {
                        GridEntity.Columns[0].Visible = false;
                    }
                    else
                    {
                        GridEntity.Columns[0].Visible = true;
                    }
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            }
        }
    }

    protected void GridEntity_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = new DataTable();
        objHealthCampsBAL = new HealthCampsBAL();
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("Speciality"))
            {
                string refno = e.CommandArgument.ToString();
                lblrefno.Text = refno;
                 LinkButton lb = (LinkButton)e.CommandSource;
                 GridViewRow gvr = (GridViewRow)lb.NamingContainer;
                 string Hid =Convert.ToString( GridEntity.DataKeys[gvr.RowIndex].Values["HID"]);
                 ViewState["refid"] = e.CommandArgument.ToString();
                 ViewState["Hid"] = Hid;
                 dt = objHealthCampsBAL.GetSpecialityList(refno, Hid);
                 GvSpec.DataSource = dt;
                 GvSpec.DataBind();
                 ModalPopupExtender1.Show();
            }
        }         

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
           // if (dt != null) { dt.Dispose(); }
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }  

    protected void GridEntity_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnExcel_OnClick(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string Cachekey = "";
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            InsertMIS_DownoloadTrail();

            switch (entitytype)
            {
                case "T":
                    Cachekey = "HealthCamps_" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        FillHealthCamps();
                    }
                    break;
            }
            soDt = new DataTable();
            oDt = new DataTable();
            soDt = (DataTable)Cache[Cachekey];
            if (soDt != null)
            {
                oDt = soDt.Copy();
                if (oDt.Columns.Contains("REFNO"))
                {
                    oDt.Columns["REFNO"].ColumnName = " Camp Ref No.";
                }
                if (oDt.Columns.Contains("HID"))
                {
                    oDt.Columns.Remove("HID");
                }
                if (oDt.Columns.Contains("ENTITYNAME"))
                {
                    oDt.Columns["ENTITYNAME"].ColumnName = " Entity Name ";
                }
                if (oDt.Columns.Contains("TALUK"))
                {
                    oDt.Columns["TALUK"].ColumnName = " Taluk ";
                }
                if (oDt.Columns.Contains("DISTRICT"))
                {
                    oDt.Columns["DISTRICT"].ColumnName = "District ";
                }
                if (oDt.Columns.Contains("VILLAGE"))
                {
                    oDt.Columns["VILLAGE"].ColumnName = " Village ";
                }
                if (oDt.Columns.Contains("CAMPDOCTOR"))
                {
                    oDt.Columns["CAMPDOCTOR"].ColumnName = " Camp Doctor ";
                }
                if (oDt.Columns.Contains("PHONE1"))
                {
                    oDt.Columns["PHONE1"].ColumnName = " Mobile No. ";
                }
                if (oDt.Columns.Contains("CAMPTYPE"))
                {
                    oDt.Columns["CAMPTYPE"].ColumnName = " HC Purpose ";
                }
                if (oDt.Columns.Contains("FROMDATE"))
                {
                    oDt.Columns["FROMDATE"].ColumnName = "Camp From Date";
                }
                if (oDt.Columns.Contains("TODATE"))
                {
                    oDt.Columns["TODATE"].ColumnName = "Camp To Date";
                }
                if (oDt.Columns.Contains("CURRENTSTATUS"))
                {
                    oDt.Columns["CURRENTSTATUS"].ColumnName = "Current Status";
                }
                if (oDt.Columns.Contains("ZONE"))
                {
                    oDt.Columns["ZONE"].ColumnName = "Zone";
                }
                if (oDt.Columns.Contains("REMINDEDBY"))
                {
                    oDt.Columns["REMINDEDBY"].ColumnName = "Reminded By";
                }
                if (oDt.Columns.Contains("REMINDEDTIME"))
                {
                    oDt.Columns["REMINDEDTIME"].ColumnName = "Reminder Time";
                }
            }
                objHelperBAL = new HelperBAL();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }
    #endregion

    #region PRIVATE METHODS
  
    private void GetZones()
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DdlZone.Items.Insert(i, "Select Zone");
            DdlZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DdlZone.Items.Insert(i + 1, Zonename[i]);
                        DdlZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DdlZone.DataSource = zonedt;
                DdlZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DdlZone.DataBind();
                DdlZone.Items.Insert(0, "Select Zone");
                DdlZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    } 

    private void GetDistrict(string EntityCode)
    {
        DataTable DistrictDt = null;
        try
        {
            objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
            DistrictDt = new DataTable();
            DistrictDt = objEntityMemberDistrictBAL.GetEntityDistrict(EntityCode);
            DdlDistrict.DataSource = DistrictDt;
            DdlDistrict.DataTextField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataValueField = Convert.ToString(DistrictDt.Columns["DISTRICT"]);
            DdlDistrict.DataBind();
            DdlDistrict.Items.Insert(0, new ListItem("Select District", "0"));
        }
        finally
        {
            if (DistrictDt != null)
            {
                DistrictDt.Dispose();
            }
            objEntityMemberDistrictBAL = null;
        }
    }

    private void GetSpeciality()
    {
        string entitycode=Convert.ToString(Session["entitycode"]);
        DataTable specialitydt = null;
        try
        {
            objHelperBAL = new HelperBAL();
            specialitydt = new DataTable();
            string cachekey = "HealthCampsSpeciality_" + entitycode;
            if (Cache[cachekey] == null)
            {
                PackageBAL objPackageBAL = new PackageBAL();
                specialitydt = objPackageBAL.FillPackageCategory(entitycode);
             //   specialitydt = objHelperBAL.GetMedicalSpecialities();
                Cache.Insert(cachekey, specialitydt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            specialitydt = (DataTable)Cache[cachekey];
            DdlSpeciality.DataSource = specialitydt;
            DdlSpeciality.DataTextField = Convert.ToString(specialitydt.Columns["CATEGORYNAME"]);
            DdlSpeciality.DataValueField = Convert.ToString(specialitydt.Columns["CATEGORYID"]);
            DdlSpeciality.DataBind();
            DdlSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));
        }
        finally
        {
            if (specialitydt != null) { specialitydt.Dispose(); }
            if (objZoneBAL != null) { objZoneBAL = null; }

        }
    }

    private void GetStatus()
    {
        DataTable statusdt = null;
        try
        {
            statusdt = new DataTable(); 
            objHealthCampsBAL = new HealthCampsBAL();
            string userrole = Convert.ToString(Session["userrole"]);
            string workflow = "SCHEDULE";
            string cachekey = "HealthCampsStatus_" + workflow;
            if (Cache[cachekey] == null)
            {
                objHealthCampsBAL.GetStatusInbox(workflow, userrole);
            }
            statusdt = (DataTable)Cache[cachekey];
            DdlStatus.DataSource = statusdt;
            DdlStatus.DataTextField = Convert.ToString(statusdt.Columns["STATUS_DETAIL"]);
            DdlStatus.DataValueField = Convert.ToString(statusdt.Columns["STATUS_CODE"]);
            DdlStatus.DataBind();
            DdlStatus.Items.Insert(0, new ListItem("Select status", "0"));            
        }
        finally
        {
            if (statusdt != null) { statusdt.Dispose(); }
        }
    }

    private void FillHealthCamps()
    {
        DataTable dt=null;
        string HospCode = "";
        string zone = "";
        string district = "";
        string speciality = "";
        string status = "";
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string searchQuries = "";        
        string btntype = Convert.ToString(ViewState["btntype"]);
        string fromdate = "";
        string todate = "";
        string userrole = Convert.ToString(Session["userrole"]).Trim();        
        objHealthCampsBAL = new HealthCampsBAL();        
        try
        {
            if (TxtHospital.Text != "Enter Hospital Name" && TxtHospital.Text.Length > 3)
            {
                HospCode = HidHospcode.Value;
            }

            if (DdlZone.SelectedIndex > 0)
            {
                zone = DdlZone.SelectedItem.Text.Trim();
            }
            if (DdlDistrict.SelectedIndex > 0)
            {
                district = DdlDistrict.SelectedItem.Text.Trim();
            }
            if (DdlSpeciality.SelectedIndex > 0)
            {
                speciality = DdlSpeciality.SelectedItem.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.SelectedItem.Text.Trim();
            }
            if (!string.IsNullOrEmpty(txtFromDate.Value.Trim()))
            {
                fromdate = txtFromDate.Value.Trim();                
            }
            if(!string.IsNullOrEmpty(txtToDate.Value.Trim()))
            {
                todate=txtToDate.Value.Trim();                
            }
            if (btntype == "search")
            {
                if (Textsearch.Text.Length > 2)
                {
                    searchQuries = Textsearch.Text.Trim();
                }
            }
            dt = new DataTable();
            string CacheKey = "HealthCamps_" + Session.SessionID;
            if (ViewState["btntype"] != "Indent")
            {
                dt = objHealthCampsBAL.FillHealthCamps(btntype, HospCode, zone, district, speciality, status, searchQuries, fromdate, todate, entitycode, userrole);
                Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            else
            {
                dt = objHealthCampsBAL.GetUnprocessedIndent(btntype, HospCode, zone, district, speciality, status, searchQuries, fromdate, todate, entitycode, userrole);
                Cache.Insert(CacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dt = (DataTable)Cache[CacheKey];
            GridEntity.DataSource = dt;
            GridEntity.DataBind();            
            if ((dt == null || dt.Rows.Count < 1) && ViewState["btntype"] != "pageload")
            {            
                Lblmsg.Text = "There is no item to show.";
            }           
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }

    //private void HealthCampReminder()
    //{
    //    string entitycode = Convert.ToString(Session["entitycode"]);
    //    objHealthCampsBAL = new HealthCampsBAL();
    //    DataTable remindertimegapdt = null;
    //    DataTable scheduledt = null;
    //    DataTable refnotablepreschedule = null;
    //    DataTable refnotablepostschedule = null;
    //    DataTable emaillisttablepreschedule = null;
    //    DataTable emaillisttablepostschedule = null;
    //    //DataTable schedulereminderdt = null;
    //    try
    //    {
    //        remindertimegapdt = objHealthCampsBAL.GetReminderTimeGap(entitycode);
    //        scheduledt = objHealthCampsBAL.GetScheduleSubmitTime(entitycode);
    //        if (remindertimegapdt.Rows.Count > 0)
    //        {
    //            if (scheduledt.Rows.Count > 0)
    //            {
    //                double Rmingap = Convert.ToDouble(remindertimegapdt.Rows[0][0]);
    //                double Rmaxgap = Convert.ToDouble(remindertimegapdt.Rows[0][1]);
    //                string refno = "";
    //                string hid = "";
    //                //refnotable used for storing the REF No's whose remindedby and reminedertime have to be updated
    //                refnotablepreschedule = new DataTable();
    //                DataColumn refNoColumnPre = new DataColumn("REFNO", System.Type.GetType("System.String"));
    //                refnotablepreschedule.Columns.Add(refNoColumnPre);

    //                refnotablepostschedule = new DataTable();
    //                DataColumn refNoColumnPost = new DataColumn("REFNO", System.Type.GetType("System.String"));
    //                refnotablepostschedule.Columns.Add(refNoColumnPost);

    //                //emaillisttable used to store date,time,email-ids for sending email reminders before schedule date
    //                emaillisttablepreschedule = new DataTable();
    //                DataColumn emailIdColumnPre = new DataColumn("EMAILID", System.Type.GetType("System.String"));
    //                emaillisttablepreschedule.Columns.Add(emailIdColumnPre);
    //                DataColumn dateColumnPre = new DataColumn("FROMDATE", System.Type.GetType("System.String"));
    //                emaillisttablepreschedule.Columns.Add(dateColumnPre);
    //                DataColumn timeColumnPre = new DataColumn("FROMTIME", System.Type.GetType("System.String"));
    //                emaillisttablepreschedule.Columns.Add(timeColumnPre);

    //                //emaillisttable used to store date,email-ids for sending email reminders after schedule date
    //                emaillisttablepostschedule = new DataTable();
    //                DataColumn emailIdColumnPost = new DataColumn("EMAILID", System.Type.GetType("System.String"));
    //                emaillisttablepostschedule.Columns.Add(emailIdColumnPost);
    //                DataColumn dateColumnPost = new DataColumn("FROMDATE", System.Type.GetType("System.String"));
    //                emaillisttablepostschedule.Columns.Add(dateColumnPost);
    //                foreach (DataRow drr in scheduledt.Rows)
    //                {
    //                    refno = "";
    //                    hid = "";
    //                    TimeSpan daysleft;                                            
    //                    daysleft = Convert.ToDateTime(drr["HC_DATE_FROM"]).Subtract(DateTime.Now);                        
    //                    double totaldaysleft = daysleft.TotalDays;
                       
    //                    if (totaldaysleft >= Rmingap && totaldaysleft <= Rmaxgap)
    //                    {
    //                        DataRow refnorow = refnotablepreschedule.NewRow();
    //                        refnorow["REFNO"] = Convert.ToString(drr["REFNO"]);
    //                        refnotablepreschedule.Rows.Add(refnorow);

    //                        DataRow drow = emaillisttablepreschedule.NewRow();
    //                        drow["EMAILID"] = Convert.ToString(drr["EMAIL"]);
    //                        drow["FROMDATE"] = Convert.ToString(drr["HC_DATE_FROM"]);
    //                        drow["FROMTIME"] = Convert.ToString(drr["HC_TIME"]);
    //                        emaillisttablepreschedule.Rows.Add(drow);
    //                    }

    //                    TimeSpan daysover;
    //                    daysover = DateTime.Now.Subtract(Convert.ToDateTime(drr["HC_DATE_TO"]));                        
    //                    double totaldaysover = daysover.TotalDays;                        
    //                    if(totaldaysover >=Rmingap && totaldaysover <=Rmaxgap)
    //                    {
    //                        DataRow refnorow = refnotablepostschedule.NewRow();
    //                        refnorow["REFNO"] = Convert.ToString(drr["REFNO"]);
    //                        refnotablepostschedule.Rows.Add(refnorow);

    //                        DataRow drow = emaillisttablepostschedule.NewRow();
    //                        drow["EMAILID"] = Convert.ToString(drr["EMAIL"]);
    //                        drow["FROMDATE"] = Convert.ToString(drr["HC_DATE_FROM"]);
    //                        emaillisttablepostschedule.Rows.Add(drow);
    //                    }
    //                }
    //                if (refnotablepreschedule.Rows.Count > 0)
    //                {
    //                    UpdateRemindedByAndTime(refnotablepreschedule);
    //                }
    //                if (emaillisttablepreschedule.Rows.Count > 0)
    //                {
    //                    SendEmailToHospitalsPreSchedule(emaillisttablepreschedule);
    //                }
    //                if (refnotablepostschedule.Rows.Count > 0)
    //                {
    //                    UpdateRemindedByAndTime(refnotablepostschedule);
    //                }
    //                if (emaillisttablepostschedule.Rows.Count > 0)
    //                {
    //                    SendEmailToHospitalsPostSchedule(emaillisttablepostschedule);
    //                }
    //            }
    //        }
    //    }        
    //    finally
    //    {
    //        if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
    //        if (scheduledt != null) { scheduledt.Dispose(); }
    //        if (remindertimegapdt != null) { remindertimegapdt.Dispose(); }
    //        if (refnotablepreschedule != null) { refnotablepreschedule.Dispose(); }
    //        if (refnotablepostschedule != null) { refnotablepostschedule.Dispose(); }
    //        if (emaillisttablepreschedule != null) { emaillisttablepreschedule.Dispose(); }
    //        if (emaillisttablepostschedule != null) { emaillisttablepostschedule.Dispose(); }
    //    }
    //}

    private void UpdateRemindedByAndTime(DataTable dt)
    {
        objHealthCampsBAL = new HealthCampsBAL();
        try
        {
            string username = Convert.ToString(Session["username"]);            
            objHealthCampsBAL.UpdateRemindedByandTime(username, dt);            
        }
        finally
        {
            if (objHealthCampsBAL != null) { objHealthCampsBAL = null; }
        }
    }

    private void SendEmailToHospitalsPreSchedule(DataTable emailidlist)
    {
        string to = "";
        bool isMailSent = false;
        objHelperBAL = new HelperBAL();
        try
        {
            foreach (DataRow dr in emailidlist.Rows)
            {

                to = Convert.ToString(dr["EMAILID"]);
                if (to.Trim().Length > 3)
                {
                    string subject = "HEALTH CAMP REMINDER";
                    string message = "";
                    string entityname = "";
                    string cc = "";
                    message = "REMINDER: Your camp has been scheduled for " + Convert.ToDateTime(dr["FROMDATE"]).ToShortDateString() + " " + Convert.ToDateTime(dr["FROMTIME"]).ToShortTimeString() + ". Please do the needful. " 
                             + Environment.NewLine + Environment.NewLine 
                             + "\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" 
                             + Environment.NewLine+ " POWERED BY  www.remedinet.com .\n\n\n";                        
                    
                    //objHelperBAL.EmailGenerator(to, cc, subject, message);
                    objHelperBAL.EmailGenerator_Platform(to, subject, message, "HealthCamp");
                    isMailSent = true;
                }
            }
        }
        finally
        {
            if (isMailSent)
            {                
                msgMailSent += " Schedule Reminder is sent. ";
                Lblmsg.Text = msgMailSent;
            }
            if (objHelperBAL != null) { objHelperBAL = null; }
        }
    }

    private void SendEmailToHospitalsPostSchedule(DataTable emailidlist)
    {
        string to = "";
        bool isMailSent = false;
        objHelperBAL = new HelperBAL();
        try
        {
            foreach (DataRow dr in emailidlist.Rows)
            {

                to = Convert.ToString(dr["EMAILID"]);
                if (to.Trim().Length > 3)
                {
                    string subject = "HEALTH CAMP REMINDER";
                    string message = "";
                    string entityname = "";
                    string cc = "";
                    message = "REMINDER: Please submit your bills pending for the Camp conducted on " + Convert.ToDateTime(dr["FROMDATE"]).ToShortDateString() + "."
                        + Environment.NewLine + Environment.NewLine 
                        + "\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n"
                        + Environment.NewLine + "POWERED BY  www.remedinet.com .\n\n\n";                        
                    //objHelperBAL.EmailGenerator(to, cc, subject, message);
                    objHelperBAL.EmailGenerator_Platform(to, subject, message, "HealthCamp");
                    isMailSent = true;
                }
            }
        }
        finally
        {
            if (isMailSent)
            {
                msgMailSent += " Bill Reminder is sent. ";
                Lblmsg.Text = msgMailSent;            
            }
            if (objHelperBAL != null) { objHelperBAL = null; }
        }
    }

    private bool validatesearch()
    {
        if (DdlZone.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select zone.";
            return false;
        }

        if (DdlDistrict.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select district.";
            return false;
        }

        if (DdlSpeciality.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select speciality.";
            return false;
        }

        if (DdlStatus.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please select status.";
            return false;
        }
        if (string.IsNullOrEmpty(txtFromDate.Value.Trim()) || txtFromDate.Value.Length!=10)
        {
            
            Lblmsg.Text = "Please select date from.";
            return false;
        }
        if (string.IsNullOrEmpty(txtToDate.Value.Trim()) || txtToDate.Value.Length!=10)
        {
            Lblmsg.Text = "Please select date to.";
            return false;
        }
        //if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        //{
        //    Lblmsg.Text = "Please Enter Valid Sale Date[ Format: DD/MM/YYYY ]";
        //    return false;
        //}
        //if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt))
        //{
        //    Lblmsg.Text = "Please Enter Valid Sale Date[ Format: DD/MM/YYYY ]";
        //    return false;
        //}
        return true;
    }
    
    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null;
        DataView dv = null; 
        try
        {
            string Cachekey = "HealthCamps_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillHealthCamps();
            }
            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridEntity.DataSource = dv;
            GridEntity.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }

    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        try
        {
            string payer = "";
            string provider = "";
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            switch (entitytype)
            {
                case "H":
                    //payer = ddlTPA.SelectedItem.Text;
                    //provider = Session["entityname"].ToString();
                    break;
                case "T":
                    //payer = Session["entityname"].ToString();
                    //provider = HospitalDDL.SelectedItem.Text;
                    break;
            }

            BO.PAYER = "";
            BO.PROVIDER = "";
            BO.ENTITYCODE = entitycode;
            BO.USERID = Convert.ToString(Session["userid"]);
            BO.USERNAME = Convert.ToString(Session["username"]);
            BO.USERROLE = Convert.ToString(Session["userrole"]);
            BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                BO.TIMEFROM = txtFromDate.Value.Trim().ToString();
                BO.TIMETO = txtToDate.Value.Trim().ToString();
            }
            else
            {
                BO.TIMETO = DateTime.Now.ToString("dd/MM/yyyy");
                BO.TIMEFROM = DateTime.Now.AddDays(-15).ToString("dd/MM/yyyy");
            }
            objMISBAL = new MISBAL();
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    } 
    #endregion
}
