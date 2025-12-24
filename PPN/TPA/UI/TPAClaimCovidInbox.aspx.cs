using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Configuration;
using System.Threading;


public partial class PPN_TPA_UI_TPAClaimCovidInbox : System.Web.UI.Page
{

    #region PRIVATE FIELDS
    int CacheExp = 10;
    string TNentitycode = "T_18193";
    ClaimsBAL objClaimBAL = null;
    ZoneBAL objZoneBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    PreAuthClaimsAgingMasterBAL objPreAuthClaimsAgingMasterB = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = null;
    HelperBAL objHelperBAL = null;
    PackageBAL objPackageBAL = null;
    //Added by nithya Hiding error log from user on 01/02/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "TPAClaimCovidInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
                if (!IsPostBack)
                {

                    txtRefNo.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                    txtUrnNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");

                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");
                    objHelperBAL = new HelperBAL();
                    objPackageBAL = new PackageBAL();
                    DataTable dtCategory = new DataTable();

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    Page.Form.DefaultButton = BTNsearch.UniqueID;
                    //ViewState["BtnType"] = "PageLoad";
                    Session["Claim_BtnType"] = "PageLoad";
                    string userrole = Convert.ToString(Session["userRole"]);
                    //Commented by Nithya on 8/12/2014 - trigger rules
                    /*if (!userrole.Trim().Equals("Viewer")) // Karthick changed on flagging 21-04-2014
                    {
                        dgrdsearch.Columns[2].Visible = true; // Karthick changed on flagging 21-04-2014
                    }*/
                    /*statusDDL.Items.AddRange(objHelperBAL.GetAllTpaHospitalStatus());
                    statusDDL.Items.Insert(0, "Select Status");
                    statusDDL.Items[0].Value = "0";
                    statusDDL.Items.RemoveAt(23); //VALIDATED*/
                    //added by Nithya on 10-12-2013
                    statusDDL.Items.AddRange(objHelperBAL.GetAllClaimsStatus());

                    //dtCategory = objPackageBAL.FillPackageCategory(entitycode);
                    dtCategory = objPackageBAL.FillPackageCategoryDayCareProcedure(entitycode);
                    DdlPkgCategory.DataSource = dtCategory;
                    if (dtCategory.Rows.Count > 0)
                    {
                        //DdlPkgCategory.DataTextField = Convert.ToString(dtCategory.Columns["CategoryName"]);
                        //DdlPkgCategory.DataValueField = Convert.ToString(dtCategory.Columns["CategoryId"]);
                        DdlPkgCategory.DataTextField = Convert.ToString(dtCategory.Columns["pkg_name"]);
                        DdlPkgCategory.DataValueField = Convert.ToString(dtCategory.Columns["pkg_category"]);


                        DdlPkgCategory.DataBind();
                        DdlPkgCategory.Items.Insert(0, "Select Category");
                        DdlPkgCategory.Items[0].Value = "0";
                    }
                    else
                    {
                        LabelPkgCategory.Visible = false;
                        DdlPkgCategory.Visible = false;
                    }
                    FillPackageSpeciality();

                    bool IsSeniorValidatorRoleEnable = false;
                    objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                    IsSeniorValidatorRoleEnable = objEnablePayerValidatorRoleBAL.isSeniorRoleEnable(entitycode);
                    if (IsSeniorValidatorRoleEnable == true)
                    {
                        if (userrole.Equals("Senior Validator"))
                        {
                            //   ViewState["BtnType"] = "Senior Validator";
                        }
                    }
                    if (Session["msg"] != null)
                    {
                        if (Session["msg"].ToString().Length > 3)
                        {
                            message.Text = Session["msg"].ToString();
                            Session["msg"] = "";
                            //Cache.Remove(Cachekey);
                        }
                    }

                    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                    {
                        dgrdsearch.Columns[12].Visible = true;   // Karthick changed on flagging 21-04-2014
                    }
                    else
                    {
                        dgrdsearch.Columns[12].Visible = false;    // Karthick changed on flagging 21-04-2014
                    }

                    if (TNentitycode == entitycode)
                    {
                        dgrdsearch.Columns[5].Visible = false;   // Karthick changed on flagging 21-04-2014
                    }

                    if (userrole.ToLower().Equals("payer financemanager") || userrole.ToLower().Equals("payer master manager"))
                    {
                        dgrdsearch.Columns[21].Visible = true;
                    }
                    else
                    {
                        dgrdsearch.Columns[21].Visible = false;
                    }

                    getTPAZOne();
                    string tpazone = Convert.ToString(Session["tpaZone"]);
                    if (tpazone.Length > 3)
                    {
                        if (DDLtpaZone.Items.FindByText(tpazone) != null)
                        {
                            DDLtpaZone.Items.FindByText(tpazone).Selected = true;
                        }
                    }

                    getAffHospitals();
                    UpdateSessionValues("PageLoad");
                    //Cache.Remove(Cachekey);  // Karthick changed on flagging updation 21-04-2014
                    FillClaimsGridView();
                }

                int pageIndex = 0;
                if (Session["Claim_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["Claim_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;

            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BTNsub_Click(object sender, EventArgs e)
    {
        try
        {
            dgrdsearch.Columns[12].Visible = false;    // Karthick changed on flagging 21-04-2014
            //ViewState["BtnType"] = "btnsubmitted";
            Session["Claim_BtnType"] = "btnsubmitted";

            string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);

            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsub_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsub_Click ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void BTNUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            //Session["Claim_PkgCategory"] = DdlPkgCategory.SelectedIndex;
            //Session["Claim_Status"] = statusDDL.SelectedIndex;
            //Session["Claim_HospCode"] = ddlhosp.SelectedIndex;
            ////ViewState["Claim_BtnType"] = "UnProcessed";
            //Session["Claim_BtnType"] = "claimunsubmitted";

            UpdateSessionValues("claimunsubmitted");
            ViewState["Claims_BtnType"] = "UnProcessed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);

            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNUnProcessed_Click ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void BTNProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            //ViewState["BtnType"] = "btnprocessed";

            //Session["Claim_BtnType"] = "btnprocessed";
            //Session["Claim_PkgCategory"] = DdlPkgCategory.SelectedIndex;
            //Session["Claim_Status"] = statusDDL.SelectedIndex;
            //Session["Claim_HospCode"] = ddlhosp.SelectedIndex;

            UpdateSessionValues("btnprocessed");
            ViewState["Claims_BtnType"] = "Processed";
            if (DDLtpaZone.SelectedIndex > 0)
            {
                string tpaZone = DDLtpaZone.SelectedItem.Text;
                tpaZone = tpaZone.Trim();
                int zoneIndex = DDLtpaZone.SelectedIndex;
                Session.Add("tpaZone", tpaZone);
                Session.Add("zoneIndex", zoneIndex);
            }
            else
            {
                Session.Add("tpaZone", "");
            }
            string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);

            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNProcessed_Click ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void dgrdsearch_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimsGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["Claim_PageIndex"] = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void BTNsearch_Click1(object sender, ImageClickEventArgs e)
    {
        DataTable globalDataTable = null;
        objClaimBAL = new ClaimsBAL();
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string userName = txtname.Value.Trim().ToUpper();
            string refno = txtRefNo.Value.Trim();
            string cardNo = txtCardNo.Value.Trim();
            string urnNo = txtUrnNo.Value.Trim();
            string category = string.Empty;
            string status = string.Empty;
            string subcategory = string.Empty;
            ViewState["Claims_BtnType"] = "Search";
            string btntype = Convert.ToString(ViewState["Claims_BtnType"]);
            if (DDLtpaZone.SelectedIndex > 0)
            {
                Session["tpaZone"] = DDLtpaZone.SelectedItem.Text.Trim();
            }
            if (FinalValidation_Search())
            {
                UpdateSessionValues("Search");


                string entitycode = Session["entitycode"].ToString();
                string tpaZone = Convert.ToString(Session["tpaZone"]);
                string ddlTpaZoneStr = "";
                string ddlTpaStr = "";
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    ddlTpaZoneStr = DDLtpaZone.SelectedItem.Text.Trim();
                }
                if (ddlhosp.SelectedIndex > 0)
                {
                    ddlTpaStr = ddlhosp.SelectedValue.Trim();
                }
                if (statusDDL.SelectedIndex != 0)
                {
                    status = statusDDL.SelectedItem.Text;
                }
                if (DdlPkgCategory.SelectedIndex != 0)
                {
                    category = DdlPkgCategory.SelectedItem.Text;
                }
                if (Ddlpkgsubcategory.SelectedIndex != 0)
                {
                    subcategory = Ddlpkgsubcategory.SelectedItem.Text;
                }

                string caseType = "all";
                //string noofStay = "noofstay";  //commented by Raju at 22Feb24
                string noofStay = "all";

                string ddlTpaName = string.Empty;
                if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
                {
                   ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
                }

                //globalDataTable = objClaimBAL.GetClaimsInboxSearch(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, subcategory, noofStay, ddlTpaName);
                globalDataTable = objClaimBAL.GetClaimsInboxSearch_DayCareProcedure(entitycode, userrole, caseType, refno, userName, urnNo, cardNo, ddlTpaZoneStr, ddlTpaStr, status, category, subcategory, noofStay, ddlTpaName);
                string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                dgrdsearch.AllowSorting = true;
                txtname.Value = "";

                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "There is no Item to Show.";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BTNsearch_Click1 ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }

    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string userrole = Convert.ToString(Session["userRole"]);
        string userName = txtname.Value.Trim().ToUpper();
        string refno = txtRefNo.Value.Trim();
        string cardNo = txtCardNo.Value.Trim();
        string urnNo = txtUrnNo.Value.Trim();
        string category = string.Empty;
        string status = string.Empty;
        string subcategory = string.Empty;

        if (userName.Contains("'"))
        {
            userName = userName.Replace("'", "''");
        }

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (ddlhosp.SelectedIndex > 0) || (statusDDL.SelectedIndex > 0) || (DdlPkgCategory.SelectedIndex > 0) || (Ddlpkgsubcategory.SelectedIndex > 0)))
        {
            //message.Text = "Please enter search input with minimum 3 characters or Select Status. !!";
            //return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            message.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            message.Text = specialCharError + " in Name.";
            return false;
        }

        if (urnNo.Length > 0 && !objHelperBAL.checkSpecialChar(urnNo))
        {
            message.Text = specialCharError + " in urnNo.";
            return false;
        }

        if (cardNo.Length > 0 && !objHelperBAL.checkSpecialChar(cardNo))
        {
            message.Text = specialCharError + " in CardNo.";
            return false;
        }

        return true;
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        DataTable ageDt = null;

        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    Control ctr = e.Row.FindControl("BtnPrint");
                    LinkButton lb = (LinkButton)ctr;
                    lb.CommandArgument = e.Row.RowIndex.ToString();
                    HyperLink hplink = (HyperLink)e.Row.Cells[3].Controls[0];  // Karthick changed on flagging 21-04-2014
                    string refno = hplink.Text;
                    string authtime = e.Row.Cells[9].Text.Replace("&nbsp;", "");  // Karthick changed on flagging 21-04-2014

                    if (authtime.Length > 5)
                    {
                        hplink.NavigateUrl = "~/CGHS/ClaimHistory.aspx?refno=" + refno;
                    }
                    hplink.NavigateUrl = QueryStringModule.Encrypt(hplink.NavigateUrl);

                    //Added by Nithya on 8/12/2014 - urn flag
                    ImageButton btn_msgCount = (ImageButton)e.Row.FindControl("imgbtn_msgU");
                    btn_msgCount.ToolTip = "URN";
                    btn_msgCount.ImageUrl = "~/images/blank.png";

                    Object obCnt = DataBinder.Eval(e.Row.DataItem, "urnCount");
                    int urnCount = Convert.ToInt32(obCnt.ToString());
                    if (urnCount > 1)
                    {
                        btn_msgCount.ImageUrl = "~/images/icon-flag_gn.png";
                    }

                    ImageButton btn_msgDischarge = (ImageButton)e.Row.FindControl("imgbtn_msgD");
                    btn_msgDischarge.ToolTip = "Death";
                    btn_msgDischarge.ImageUrl = "~/images/blank.png";

                    Object obdt = DataBinder.Eval(e.Row.DataItem, "DISCHARGE_TYPE");
                    string DISCHARGE_TYPE = obdt.ToString();
                    if (DISCHARGE_TYPE.ToString().ToLower() == "death")
                    {
                        btn_msgDischarge.ImageUrl = "~/images/icon-flag_bk.png";
                    }

                    //Msg Box    // Karthick changed on flagging  staRT 15-04-2014
                    bool IsMsgBox = true;
                    if (IsMsgBox)
                    {
                        Object ob = DataBinder.Eval(e.Row.DataItem, "INT_MSG_LASTPOSTEDBY");
                        String lastpost = ob.ToString();
                        Object obmsgstat = DataBinder.Eval(e.Row.DataItem, "INT_MSG_STATUS");
                        String lastmsg = obmsgstat.ToString();
                        Object obhid = DataBinder.Eval(e.Row.DataItem, "HIST_TABLE_SIZE");
                        string hid = obhid.ToString();
                        Object obpn = DataBinder.Eval(e.Row.DataItem, "pr_name");
                        string patient_name = obpn.ToString();

                        ImageButton btn_msg = (ImageButton)e.Row.Cells[2].Controls[1];
                        btn_msg.ID = "imgbtn_msg";
                        btn_msg.ToolTip = "click";

                        //Added by Nithya on 8/12/2014 - trigger rules - hide flag image in viewer role
                        if (Convert.ToString(Session["userRole"]).ToLower() == "viewer")
                            btn_msg.Visible = false;

                        string intmsg_lastpostedby = lastpost;
                        string intmsg_status = lastmsg;

                        if (intmsg_lastpostedby.Length > 2)
                        {
                            ////if (intmsg_lastpostedby == Convert.ToString(Session["userid"]))
                            ////{
                            ////    btn_msg.ImageUrl = "~/images/RepliedMail.gif";
                            ////}
                            ////else
                            ////{
                            ////    if (intmsg_status.Equals("Y"))
                            ////    {
                            ////        btn_msg.ImageUrl = "~/images/UnreadMail.gif";
                            ////    }
                            ////    else
                            ////    {
                            ////        btn_msg.ImageUrl = "~/images/ReadMail.gif";
                            ////    }
                            ////}
                            btn_msg.ImageUrl = "~/images/icon-flag.png";
                            string posturl = QueryStringModule.Encrypt("../../../CGHS/TPAInternalMail.aspx?refno=" + refno + "&patientname=" + patient_name + "&hid=" + hid + "&type=CLAIMS");
                            btn_msg.OnClientClick = "javascript:window.open('" + posturl.ToString() + "');";
                        }
                        else
                        {
                            btn_msg.ImageUrl = "~/images/blank.png";
                        }

                        ////string posturl = "../../../CGHS/TPAInternalMail.aspx?refno=" + reffno + "&patientname=" + patient_name + "&hid=" + hid;
                        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "OpenWindow", "window.open('" + ff.ToString() + "');", true);
                        ////btn_msg.OnClientClick = "javascript:window.open('" + posturl.ToString() + "');";         
                        //btn_msg.PostBackUrl = "~/PPN/TPA/UI/MessageBox.aspx?refno=" + reffno;
                    }   //  // Karthick changed on flagging end 15-04-2014


                    string preauthstatus = e.Row.Cells[10].Text.Trim();   // Karthick changed on flagging 21-04-2014
                    if (preauthstatus.Contains("APPROVED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(0, 100, 0);  //Green
                    }
                    else if (preauthstatus.Contains("ENHANCED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(35, 140, 35);  //Green1
                    }
                    else if (preauthstatus.Contains("DENIED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 0, 0);  //Red
                        e.Row.Cells[16].Text = "";
                    }
                    else if (preauthstatus.Contains("CANCELLED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 50, 50); //Red1
                        e.Row.Cells[16].Text = "";     // Package
                    }
                    else if (preauthstatus.Contains("NEED MORE INFO"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 165, 0);  //Orange 
                    }
                    else if (preauthstatus.Contains("SUBMITTED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 140, 0); //Orange1 
                    }
                    else if (preauthstatus.Contains("INFO SUBMITTED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 69, 0); //Orange2 
                    }
                    else if (preauthstatus.Contains("RECONSIDER"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 105, 180); //Pink
                    }
                    else if (preauthstatus.Contains("EMERGENCY"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(255, 20, 147);  //Pink1
                    }
                    else if (preauthstatus.Contains("VALIDATED"))
                    {
                        e.Row.Cells[10].ForeColor = Color.FromArgb(0, 0, 255);  //blue
                    }
                    if (preauthstatus.Equals("APPROVED-CLAIMS HEAD"))
                    {
                        e.Row.Cells[16].Text = "";

                    }

                    Button lnkUnLock = (Button)e.Row.FindControl("lnkUnLock");
                    lnkUnLock.CommandArgument = e.Row.RowIndex.ToString();
                    string userID = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userRole"]);
                    System.Web.UI.WebControls.Image imglock = (System.Web.UI.WebControls.Image)e.Row.Cells[1].Controls[1];
                    string cachkey = "CLAIM" + refno + userrole;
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

                    //Aging
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    cachkey = entitycode + "EnableAgingMaster";
                    if (Cache[cachkey] == null)
                    {
                        //Payer.GetAgingMaster(entitycode);
                        objPreAuthClaimsAgingMasterB = new PreAuthClaimsAgingMasterBAL();
                        objPreAuthClaimsAgingMasterB.GetAgingMaster(entitycode);
                    }
                    if (Convert.ToString(Cache[cachkey]) == "Y")
                    {
                        string cachekey1 = entitycode + "_AgingMaster";
                        if (Cache[cachekey1] != null)
                        {
                            ageDt = new DataTable();
                            ageDt = (DataTable)Cache[cachekey1];
                            if (ageDt.Rows.Count > 0)
                            {
                                Object ob_agevalue = DataBinder.Eval(e.Row.DataItem, "AGING");
                                double agevalue = 0;
                                double.TryParse(Convert.ToString(ob_agevalue).Replace("&nbsp;", ""), out agevalue);

                                double greenthresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(5));
                                double pinkhresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(6));
                                double orangethresh = Convert.ToDouble(ageDt.Rows[0].ItemArray.GetValue(7));

                                if (agevalue < greenthresh)
                                {
                                    e.Row.Cells[14].ForeColor = Color.Green;     // Karthick changed on flagging 21-04-2014
                                }
                                else if (agevalue < pinkhresh)
                                {
                                    e.Row.Cells[14].ForeColor = Color.DeepPink;
                                }
                                else if (agevalue < orangethresh)
                                {
                                    e.Row.Cells[14].ForeColor = Color.DarkOrange;
                                }
                                else if (agevalue >= orangethresh)
                                {
                                    e.Row.Cells[14].ForeColor = Color.Red;
                                }
                            }
                        }
                    }
                    //Aging


                    HyperLink HlinkRevert = (HyperLink)e.Row.FindControl("lnkRevert");
                    HlinkRevert.Visible = false;
                    string patientname = e.Row.Cells[4].Text;
                    if (preauthstatus.ToLower().Contains("head"))
                    {
                        HlinkRevert.Visible = true;
                        HlinkRevert.NavigateUrl = "javascript:loadRevertClaimsStatus('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("reqtype", "IP")) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patientname)) + "')";
                    }
                }
                catch (ThreadAbortException ex)
                {
                }
                catch (HttpException ex)
                {
                    //Added by nithya Hiding error log from user on 01/02/2016
                    //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
                    message.Text = Err_Text;
                    appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                }
                catch (Exception ex)
                {
                    //Added by nithya Hiding error log from user on 01/02/2016
                    //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
                    message.Text = Err_Text;
                    appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
                }
                finally
                {
                    objPreAuthClaimsAgingMasterB = null;
                    if (ageDt != null) { ageDt.Dispose(); }

                }
            }
        }
    }

    protected void BtnPrint_DataBinding(object sender, EventArgs e)
    {
        try
        {
            LinkButton lb = (LinkButton)sender;
            ScriptManager sm = (ScriptManager)Page.Master.FindControl("ScriptManager1");
            sm.RegisterPostBackControl(lb);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BtnPrint_DataBinding ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("BtnPrint_DataBinding ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void BtnPrint_OnClick(object sender, EventArgs e)
    {
        //LinkButton linkButton = (LinkButton)sender;
        //int rowindex =Convert.ToInt32(linkButton.CommandArgument.ToString());
        //HyperLink btn = (HyperLink)dgrdsearch.Rows[rowindex].Cells[1].Controls[0];
        //string refno = btn.Text;
        //string pname = dgrdsearch.Rows[rowindex].Cells[2].Text;
        //string provider = dgrdsearch.Rows[rowindex].Cells[3].Text;
        //Label lblhid = (Label)dgrdsearch.Rows[rowindex].Cells[10].FindControl("lblHid");
        //string hid = lblhid.Text;       
        //HtmlToPDF(refno, pname, provider, hid);
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLtpaZone.SelectedIndex > 0)
            {
                Session["tpaZone"] = DDLtpaZone.SelectedItem.Text;
            }
            else
            {
                Session["tpaZone"] = "";
            }
            FillClaimsGridView();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an HttpException. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("DDLtpaZone_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }

    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        string type = e.CommandName.ToString().Trim();
        try
        {
            if (type.Equals("UnLock"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string refno = dgrdsearch.DataKeys[index].Values["refno"].ToString();

                string userrole = Convert.ToString(Session["userRole"]);
                string cachkey = "CLAIM" + refno + userrole;
                Cache.Remove(cachkey);
                message.Text = "CLAIM for Ref No: " + refno + " has been Unlocked.";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text =  "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be problem in Network Connectivity. Please try again.");
        }
        catch (Exception ex)
        {
            //Added by nithya Hiding error log from user on 01/02/2016
            //message.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            message.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region PRIVATE METHODS

    public void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {

                    Application["TPAZONE"] = (DataTable)Cache["AffZone"];
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }

    }

    public void FillClaimsGridView()
    {
        DataTable globalDataTable = null;
        objClaimBAL = new ClaimsBAL();

        try
        {
            string category = "";
            string status = "";
            string subcategory = "";

            globalDataTable = new DataTable();
            dgrdsearch.Columns[14].Visible = true;       // Karthick changed on flagging 21-04-2014
            string entitycode = Session["entitycode"].ToString();
            string userrole = Convert.ToString(Session["userRole"]);
            //string btnType = ViewState["BtnType"].ToString();
            string btnType = ViewState["Claims_BtnType"] != null ? Convert.ToString(ViewState["Claims_BtnType"]) : "UnProcessed"; //Convert.ToString(Session["Claim_BtnType"]);
            string userName = txtname.Value.Trim();
            string tpazone = "";
            string tpahosp = "";
            if (Session["Claim_PkgCategory"] != null && Convert.ToInt32(Session["Claim_PkgCategory"]) != 0)
            {
                DdlPkgCategory.SelectedIndex = Convert.ToInt32(Session["Claim_PkgCategory"]);
            }
            if (Session["Claim_Status"] != null && Convert.ToInt32(Session["Claim_Status"]) != 0)
            {
                statusDDL.SelectedIndex = Convert.ToInt32(Session["Claim_Status"]);
            }

            if (Session["Claim_HospCode"] != null && Convert.ToUInt32(Session["Claim_HospCode"]) != 0)
            {
                //getAffHospitals();
                ddlhosp.SelectedIndex = Convert.ToInt32(Session["Claim_HospCode"]);
            }
            if (Session["Claim_PkgSpeciality"] != null && Convert.ToInt32(Session["Claim_PkgSpeciality"]) != 0)
            {
                Ddlpkgsubcategory.SelectedIndex = Convert.ToInt32(Session["Claim_PkgSpeciality"]);
            }

            if (statusDDL.SelectedIndex != 0)
            {
                status = statusDDL.SelectedItem.Text;
            }
            if (DdlPkgCategory.SelectedIndex != 0)
            {
                category = DdlPkgCategory.SelectedItem.Text;
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
                tpazone = DDLtpaZone.SelectedItem.Text;
            }
            if (ddlhosp.SelectedIndex > 0)
            {
                tpahosp = ddlhosp.SelectedValue.Trim();   
            }
            if (Ddlpkgsubcategory.SelectedIndex > 0)
            {
                subcategory = Ddlpkgsubcategory.SelectedItem.Text;
            }

            string ddlTpaName = "";

            if (ddlTPAName.SelectedItem.Text.ToUpper().Trim() != "-SELECT-")
            {
                ddlTpaName = ddlTPAName.SelectedItem.Text.ToUpper().Trim();
            }
            string Cachekey = "TPAClaimCovidInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                //globalDataTable = objClaimBAL.FillTPAClaimsGridView(btnType, userrole, entitycode, tpazone, tpaname, userName, status, category, subcategory);
                string BtnType = Convert.ToString(ViewState["Claims_BtnType"]);
                string caseType = "all";
                //string noofStay = "noofstay";
                string noofStay = "all";

                //globalDataTable = objClaimBAL.GetClaimsInbox(entitycode, userrole, BtnType, caseType, tpazone, tpaname, status, category, subcategory, noofStay);
                globalDataTable = objClaimBAL.GetClaimsInbox_DayCareProcedure(entitycode, userrole, BtnType, caseType, tpazone, tpahosp, status, category, subcategory, noofStay, ddlTpaName);

                //string Cachekey = "TPAClaimIbx_" + Session.SessionID;
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                if (globalDataTable.Rows.Count < 1)
                {
                    message.Text = "There is no Item to Show.";
                }
            }
        }
        finally
        {
            objClaimBAL = null;

            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }

    public void getAffHospitals()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        objNewEntityBAL = new NewEntityBAL();
        DataTable getAffHospDT = null;

        try
        {
            string keyEntityCodeCache = entitycode + "_AFF";

            if (Cache[keyEntityCodeCache] == null)
            {
                objNewEntityBAL.getAffEntities(entitycode, entitytype);
            }
            getAffHospDT = new DataTable();

            getAffHospDT = (DataTable)Cache[keyEntityCodeCache];
            if (getAffHospDT.Rows.Count > 0)
            {
                ddlhosp.DataSource = getAffHospDT;
                ddlhosp.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddlhosp.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                ddlhosp.DataBind();
                ddlhosp.Items.Insert(0, "  All ");
                getAffHospDT.Dispose();
                Cache.Insert(keyEntityCodeCache, getAffHospDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                message.Text = "There is no item to show...";
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }

        finally
        {
            objNewEntityBAL = null;
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }

    }

    private void UpdateSessionValues(string strType)
    {
        try
        {
            Session["Claim_BtnType"] = strType;
            Session["Claim_PkgCategory"] = DdlPkgCategory.SelectedIndex;
            Session["Claim_Status"] = statusDDL.SelectedIndex;
            Session["Claim_HospCode"] = ddlhosp.SelectedIndex;
            Session["Claim_PkgSpeciality"] = Ddlpkgsubcategory.SelectedIndex;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }
    private void FillPackageSpeciality()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPackageBAL = new PackageBAL();
            string entitycode = Session["entitycode"].ToString();
            dt = objPackageBAL.FillPackageSpecialityCategory(entitycode);
            if (dt.Rows.Count > 0)
            {
                Ddlpkgsubcategory.DataSource = dt;
                Ddlpkgsubcategory.DataTextField = Convert.ToString(dt.Columns["SPECIALITYNAME"]);
                Ddlpkgsubcategory.DataValueField = Convert.ToString(dt.Columns["SUBCATEGORYID"]);
                Ddlpkgsubcategory.DataBind();
            }
            Ddlpkgsubcategory.Items.Insert(0, "Select Sub-Category");
            Ddlpkgsubcategory.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion

}
