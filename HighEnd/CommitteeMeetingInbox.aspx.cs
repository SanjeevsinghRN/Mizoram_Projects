using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HighEnd_CommitteeMeetingInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    NewEntityBAL objNewEntityBAL = null;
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
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HIGHEND_Inbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";

                string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                 
                    string entitycode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);                    

                    if (Convert.ToString(Session["msg"]).Length < 3)
                    {
                        LBLmsg.Text = "";
                    }
                    else
                    {
                        LBLmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                        Cache.Remove(Cachekey);
                    }

                    string entitytype = Session["entitytype"].ToString();
                    switch (entitytype)
                    {
                        case "H":
                            LblPayerProvider.Text = "TPA/Payer";
                            FillTpaDdl();
                            dgrdsearch.Columns[7].Visible = false;
                            dgrdsearch.Columns[9].Visible = false;
                            break;
                        case "T":
                            GetAllHighEndPackages(entitycode);
                            getAffHospitals();
                            LblPayerProvider.Text = "Hospital";
                            DdlProvider.Visible = false;
                            LblPayerProvider.Visible = false;
                            break;
                    }
                    
                    Cache.Remove(Cachekey);  
                    FillHighEndGridView();

                    

                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["HighEnd_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["HighEnd_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void GetAllHighEndPackages(string entitycode)
    {
        try
        {
            DataTable dt = new HighEndBAL().GetAllHighEndPackages(entitycode);
            ddlPackage.Items.Clear();
            ddlPackage.DataSource = dt;
            ddlPackage.DataTextField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataValueField = Convert.ToString(dt.Columns["PROCEDURENAME"]);
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, "Select");
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Session["entitytype"].ToString();
            if (entitytype.Equals("H"))
            {
                string entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : String.Empty;
                GetAllHighEndPackages(entitycode);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNunprocessed_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "UnProcessed";
           
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNunprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }

    protected void BTNprocessed_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "Processed";
            
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNprocessed_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnall_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ViewState["HighEnd_BtnType"] = "AllTransaction";
            
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillHighEndGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnall_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string entitytype = Session["entitytype"].ToString();
        if (entitytype.Equals("H") && DdlProvider.SelectedIndex == 0)
        {
            message.Text = "Please select Payer and proceed.";
            return false;
        }

        string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Value.ToString().Trim() : string.Empty;
        string meetingDate = txtDate.Text.Trim();
        string meetingHeldAt = txtMeetingHeldAt.Text.Trim();

        if (!((package.Length > 2) || (meetingHeldAt.Length > 2) || (meetingDate.Length > 2)))
        {
            message.Text = "Please enter search input with minimum 3 characters or Select Pacakge.";
            return false;
        }
        if (meetingHeldAt.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(meetingHeldAt))
            {
                message.Text = specialCharError + " in Committee Meeting Held At.";
                return false;
            }
        }

        if (meetingDate.Length > 0)
        {
            if (!objHelperBAL.checkDate(meetingDate))
            {
                message.Text = "Invalid Committee Meeting Date.";
                return false;
            }
        }

        return true;
    }

    protected void btnsearch_ServerClick(object sender, ImageClickEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Value.ToString().Trim() : string.Empty;
            string meetingDate = txtDate.Text.Trim();
            string meetingHeldAt = txtMeetingHeldAt.Text.Trim();

            ViewState["HighEnd_BtnType"] = "Search";
           
            string btntype = Convert.ToString(ViewState["HighEnd_BtnType"]);
            if(FinalValidation_Search())
            {
                string entitycode = string.Empty;
                string userid = Session["userid"].ToString();
                string searchQuery = Convert.ToString(ViewState["searchQuery"]);
                string caseType = "all";

                string entitytype = Session["entitytype"].ToString();
                if (entitytype.Equals("H"))
                {
                    entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : String.Empty;
                }
                else if (entitytype.Equals("T"))
                {
                    entitycode = Session["entitycode"].ToString();
                }

                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEnd_MeetingInboxSearch("MeetingProc", entitycode, userrole, userid, package, meetingDate, meetingHeldAt);
                string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                dgrdsearch.AllowSorting = true;

                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "There is no Item to Show.";
                }
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillHighEndGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["HighEnd_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "COMMITTEE_MEETING_ID");
                    string reffno = ob_reffno.ToString();                                                            

                    string entitytype = Session["entitytype"].ToString();
                    switch (entitytype)
                    {
                        case "H":

                            HyperLink hypreffno = (HyperLink)e.Row.Cells[3].Controls[0];
                            hypreffno.NavigateUrl = "";

                            hypreffno = (HyperLink)e.Row.Cells[8].Controls[0];
                            string entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value : string.Empty;
                            string hospcode = Session["entitycode"].ToString();
                            //string hospLetterUrl = "MeetingApproveLetterPrint.aspx?meetingId=" + reffno  + "&hospCode=" + hospcode + "&entitycode=" + entitycode + "&lettertype=hospital";
                            hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                            break;
                        case "T":
                            HyperLink hypreffno_T = (HyperLink)e.Row.Cells[3].Controls[0];
                            hypreffno_T.NavigateUrl = QueryStringModule.Encrypt(hypreffno_T.NavigateUrl);

                            hypreffno_T = (HyperLink)e.Row.Cells[7].Controls[0];
                            hypreffno_T.NavigateUrl = QueryStringModule.Encrypt(hypreffno_T.NavigateUrl);

                            hypreffno_T = (HyperLink)e.Row.Cells[8].Controls[0];
                            hypreffno_T.NavigateUrl = QueryStringModule.Encrypt(hypreffno_T.NavigateUrl);

                            hypreffno_T = (HyperLink)e.Row.Cells[9].Controls[0];
                            hypreffno_T.NavigateUrl = QueryStringModule.Encrypt(hypreffno_T.NavigateUrl);

                            break;
                    }

                    //Locking
                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.ImageButton imglock = (System.Web.UI.WebControls.ImageButton)e.Row.Cells[1].Controls[1];

                    string cachkey = "HIGHENDMEETING" + reffno + userrole;
                    if (userrole.Contains("Head"))
                    {
                        cachkey = "HIGHENDMEETING" + reffno + "Claims Head";
                    }
                    if (Cache[cachkey] != null)
                    {
                        string lockedby = Convert.ToString(Cache[cachkey]);
                        if (lockedby != userID)
                        {
                            imglock.ImageUrl = "~/images/lock.jpg";
                        }
                        else
                        {
                            imglock.Visible = false;
                            lnkUnLock.Visible = true;
                        }
                    }
                    else
                    {
                        imglock.Visible = false;
                    }
                    //Locking

                   
                }
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
            finally
            {
                if (ageDt != null) ageDt.Dispose();
            }
        }
    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = dgrdsearch.DataKeys[index].Values["COMMITTEE_MEETING_ID"].ToString();
                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "HIGHENDMEETING" + refno + userrole;
                Cache.Remove(cachkey);
                LBLmsg.Text = "HighEnd for Ref No: " + refno + " has been Unlocked.";
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void FillHighEndGridView()
    {
        DataTable globalDataTable = null;
        try
        {
            string status = "";
            string refno = "";
            string BtnType = Convert.ToString(ViewState["HighEnd_BtnType"]);
            string userid = Convert.ToString(Session["userid"]);
            string userrole = Convert.ToString(Session["userRole"]);
            string entitycode = string.Empty;
            
            string pacakge = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text.ToString().Trim() : String.Empty;

            string entitytype = Session["entitytype"].ToString();
            if (entitytype.Equals("H"))
            {
                entitycode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : String.Empty;
            }
            else if(entitytype.Equals("T"))
            {
                entitycode = Session["entitycode"].ToString();
            }

            string Cachekey = "HIGHEND_Inbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                string caseType = "all";
                objHighEndBAL = new HighEndBAL();
                globalDataTable = objHighEndBAL.GetHighEnd_MeetingInbox("MeetingProc",100, entitycode, userrole, userid, BtnType, pacakge);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "\n There is no Item to Show.";
                }
            }
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        string entitycode = "";
        string keyEntityCodeCahe = "";
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.GetPayerTPAAff2(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;

                GetAllHighEndPackages(DdlProvider.SelectedItem.Value);
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");            
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

}